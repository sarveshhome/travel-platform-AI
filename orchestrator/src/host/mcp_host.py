from typing import Any
from ..agents.base_agent import BaseAgent
from ..validation.function_validator import FunctionValidator
from ..saga.coordinator import SagaCoordinator
from ..governor.budget import BudgetGovernor
from ..memory.short_term import ShortTermMemory
from ..guardrails import input_guard, tool_guard
from ..guardrails.output_guard import check_groundedness


class McpHost:
    def __init__(self, agents: dict[str, BaseAgent], validator: FunctionValidator,
                 saga: SagaCoordinator, governor: BudgetGovernor, memory: ShortTermMemory):
        self.agents = agents
        self.validator = validator
        self.saga = saga
        self.governor = governor
        self.memory = memory

    @classmethod
    def from_settings(cls) -> "McpHost":
        from ..config.settings import Settings
        return Settings.build_host()

    def connected_servers(self) -> list[str]:
        return list(self.agents.keys())

    async def handle(self, session_id: str, user_message: str) -> dict[str, Any]:
        # ── input guardrail ──────────────────────────────────────────────────
        guard = input_guard.check_input(user_message)
        if guard.flagged:
            if guard.action == "block":
                return {"action": "escalate", "reason": guard.reason}
            return {"action": guard.action, "reason": guard.reason}

        # ── tool-call guardrail (catches unknown-tool requests in plain text) ─
        tool_check = tool_guard.check_message(user_message)
        if tool_check.flagged:
            return {"action": "escalate", "reason": tool_check.reason}

        # ── redact PII before any further processing ─────────────────────────
        clean_message = input_guard.redact_pii(user_message)

        ctx = await self.memory.load(session_id)
        ctx["user_message"] = clean_message

        if self.governor.exhausted(ctx):
            return {"action": "escalate", "reason": "budget_or_iteration_limit"}

        plan = self.governor.planner.create_plan(ctx)

        # ── no actionable plan → ask for missing details ──────────────────────
        if not plan.steps:
            return {"action": "ask_user", "reason": "missing_required_fields"}

        # ── booking intent without explicit confirmation ───────────────────────
        if self.governor.planner.is_booking_intent(ctx) and not ctx.get("confirmed"):
            proposal_preview = [self.governor.planner.propose(s, ctx) for s in plan.steps]
            return {"action": "confirm", "proposal": [p.__dict__ for p in proposal_preview]}

        tool_results: list[dict] = []
        for step in plan.steps:
            proposal = self.governor.planner.propose(step, ctx)
            if not self.validator.validate(proposal, ctx):
                return {"action": "escalate", "reason": "validation_failed",
                        "details": self.validator.last_errors(proposal)}

            agent = self.agents.get(proposal.server)
            if not agent:
                return {"action": "escalate", "reason": "missing_capability",
                        "server": proposal.server}

            result = await agent.call(proposal.tool, proposal.arguments,
                                      idempotency_key=proposal.idempotency_key)
            tool_results.append(result)
            await self.saga.record(session_id, proposal, result)
            ctx = await self.memory.append_tool_result(ctx, proposal, result)

        # ── output guardrail (groundedness) ───────────────────────────────────
        summary = str(self.memory.latest_result(ctx))
        grounded, reason = check_groundedness(summary, tool_results)
        if not grounded:
            return {"action": "escalate", "reason": f"output_not_grounded:{reason}"}

        await self.memory.summarize_and_store(ctx)
        return {"action": "respond", "message": "Trip workflow completed",
                "result": self.memory.latest_result(ctx)}