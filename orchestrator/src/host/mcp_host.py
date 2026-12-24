from typing import Any
from ..agents.base_agent import BaseAgent
from ..validation.function_validator import FunctionValidator
from ..saga.coordinator import SagaCoordinator
from ..governor.budget import BudgetGovernor
from ..memory.short_term import ShortTermMemory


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
        ctx = await self.memory.load(session_id)
        ctx["user_message"] = user_message

        if self.governor.exhausted(ctx):
            return {"action": "escalate", "reason": "budget_or_iteration_limit"}

        plan = self.governor.planner.create_plan(ctx)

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
            await self.saga.record(session_id, proposal, result)
            ctx = await self.memory.append_tool_result(ctx, proposal, result)

        await self.memory.summarize_and_store(ctx)
        return {"action": "respond", "message": "Trip workflow completed",
                "result": self.memory.latest_result(ctx)}