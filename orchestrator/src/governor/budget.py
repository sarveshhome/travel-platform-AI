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
        msg = ctx.get("user_message", "").lower()
        steps: list[PlanStep] = []
        if any(w in msg for w in ("flight", "fly", "plane")):
            args = self._flight_args(ctx)
            if args["origin"] and args["destination"] and args["departureDate"]:
                steps.append(PlanStep("flight", "flight.search", args))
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

    def is_booking_intent(self, ctx: dict) -> bool:
        msg = ctx.get("user_message", "").lower()
        return any(w in msg for w in ("book", "reserve", "purchase", "buy"))

    def _flight_args(self, ctx: dict) -> dict:
        history = ctx.get("history", [])
        origin = ctx.get("origin") or next((h.get("origin") for h in history if h.get("origin")), "")
        destination = ctx.get("destination") or next((h.get("destination") for h in history if h.get("destination")), "")
        departure = ctx.get("departureDate", "")
        return {"origin": origin, "destination": destination, "departureDate": departure}

    def _hotel_args(self, ctx: dict) -> dict:
        return {"location": "Los Angeles", "checkIn": "2025-09-01", "checkOut": "2025-09-05"}

    def _car_args(self, ctx: dict) -> dict:
        return {"pickupLocation": "LAX", "pickupDate": "2025-09-01", "returnDate": "2025-09-05"}


class BudgetGovernor:
    def __init__(self, cost_limit: float = 5000.0, tokens_limit: int = 100_000,
                 max_iterations: int = 20):
        self.cost_limit = cost_limit
        self.tokens_limit = tokens_limit
        self.max_iterations = max_iterations
        self._spent: float = 0.0
        self._tokens: int = 0
        self.planner = Planner()

    def record(self, cost: float = 0.0, tokens: int = 0) -> None:
        self._spent += cost
        self._tokens += tokens

    def can_spend(self, cost: float = 0.0, tokens: int = 0) -> tuple[bool, str]:
        if self._spent + cost > self.cost_limit:
            return False, "budget_exhausted"
        if self._tokens + tokens > self.tokens_limit:
            return False, "token_limit_exhausted"
        return True, "ok"

    def exhausted(self, ctx: dict) -> bool:
        iterations = len(ctx.get("history", []))
        return self._spent >= self.cost_limit or iterations >= self.max_iterations
