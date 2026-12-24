from dataclasses import dataclass, field
from typing import Any


@dataclass
class ToolProposal:
    server: str
    tool: str
    arguments: dict[str, Any]
    idempotency_key: str | None = None


@dataclass
class PlanStep:
    server: str
    tool: str
    arguments: dict[str, Any] = field(default_factory=dict)


@dataclass
class Plan:
    steps: list[PlanStep]


class Planner:
    def create_plan(self, ctx: dict) -> Plan:
        """Derive a minimal plan from the user message."""
        msg = ctx.get("user_message", "").lower()
        steps: list[PlanStep] = []
        if any(w in msg for w in ("flight", "fly", "plane")):
            steps.append(PlanStep("flight", "flight.search", self._flight_args(ctx)))
        if any(w in msg for w in ("hotel", "stay", "room")):
            steps.append(PlanStep("hotel", "hotel.search", self._hotel_args(ctx)))
        if any(w in msg for w in ("car", "rental", "drive")):
            steps.append(PlanStep("car", "car.search", self._car_args(ctx)))
        return Plan(steps=steps)

    def propose(self, step: PlanStep, ctx: dict) -> ToolProposal:
        import uuid
        return ToolProposal(
            server=step.server,
            tool=step.tool,
            arguments=step.arguments,
            idempotency_key=str(uuid.uuid4()),
        )

    # ── simple argument extraction ──────────────────────────────────────────
    def _flight_args(self, ctx: dict) -> dict:
        return {"origin": "JFK", "destination": "LAX", "departureDate": "2025-09-01"}

    def _hotel_args(self, ctx: dict) -> dict:
        return {"location": "Los Angeles", "checkIn": "2025-09-01", "checkOut": "2025-09-05"}

    def _car_args(self, ctx: dict) -> dict:
        return {"pickupLocation": "LAX", "pickupDate": "2025-09-01", "returnDate": "2025-09-05"}


class BudgetGovernor:
    def __init__(self, max_budget: float, max_iterations: int):
        self.max_budget = max_budget
        self.max_iterations = max_iterations
        self.planner = Planner()

    def exhausted(self, ctx: dict) -> bool:
        spent = ctx.get("total_cost", 0.0)
        iterations = len(ctx.get("history", []))
        return spent >= self.max_budget or iterations >= self.max_iterations
