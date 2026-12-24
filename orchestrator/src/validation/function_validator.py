from typing import Any

KNOWN_TOOLS = {
    "flight":       {"flight.search"},
    "hotel":        {"hotel.search"},
    "car":          {"car.search"},
    "payment":      {"payment.charge"},
    "notification": {"notification.send"},
}


class FunctionValidator:
    def __init__(self):
        self._errors: list[str] = []

    def validate(self, proposal: Any, ctx: dict) -> bool:
        self._errors = []
        allowed = KNOWN_TOOLS.get(proposal.server, set())
        if proposal.tool not in allowed:
            self._errors.append(f"Tool '{proposal.tool}' not in registry for server '{proposal.server}'")
        return len(self._errors) == 0

    def last_errors(self, proposal: Any) -> list[str]:
        return list(self._errors)
