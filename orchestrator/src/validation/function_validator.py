from typing import Any

_TOOL_SCHEMAS: dict[str, dict] = {
    "flight.search": {
        "required": ["origin", "destination", "departureDate"],
        "properties": {"origin", "destination", "departureDate", "returnDate", "passengers", "cabinClass"},
    },
    "flight.book": {
        "required": ["hold_id", "passenger_ids", "idempotency_key"],
        "properties": {"hold_id", "passenger_ids", "idempotency_key"},
    },
    "hotel.search": {
        "required": ["location", "checkIn", "checkOut"],
        "properties": {"location", "checkIn", "checkOut", "guests"},
    },
    "hotel.book": {
        "required": ["rate_id", "guest_ids", "idempotency_key"],
        "properties": {"rate_id", "guest_ids", "idempotency_key"},
    },
    "car.search": {
        "required": ["pickupLocation", "pickupDate", "returnDate"],
        "properties": {"pickupLocation", "pickupDate", "returnDate"},
    },
    "payment.charge": {
        "required": ["amount", "currency", "booking_id"],
        "properties": {"amount", "currency", "booking_id"},
    },
    "notification.send": {
        "required": ["recipient", "message"],
        "properties": {"recipient", "message", "channel"},
    },
}

_SERVER_TOOLS = {
    "flight":       {"flight.search", "flight.book"},
    "hotel":        {"hotel.search", "hotel.book"},
    "car":          {"car.search"},
    "payment":      {"payment.charge"},
    "notification": {"notification.send"},
}


class FunctionValidator:
    def __init__(self, registry: set[str] | None = None):
        self._registry = registry if registry is not None else set(_TOOL_SCHEMAS.keys())
        self._errors: list[str] = []

    def validate_tool(self, tool: str, arguments: dict[str, Any]) -> tuple[bool, list[str]]:
        errors: list[str] = []

        if tool not in self._registry:
            return False, [f"unknown_tool:{tool}"]

        schema = _TOOL_SCHEMAS.get(tool)
        if schema:
            for req in schema["required"]:
                if req not in arguments:
                    errors.append(f"required:{req}")
            extra = set(arguments.keys()) - schema["properties"]
            if extra:
                errors.append(f"additionalProperties:{extra}")

        return len(errors) == 0, errors

    # ── used by McpHost ──────────────────────────────────────────────────────
    def validate(self, proposal: Any, ctx: dict) -> bool:
        allowed = set()
        for tools in _SERVER_TOOLS.values():
            allowed |= tools
        ok, self._errors = self.validate_tool(proposal.tool, proposal.arguments)
        return ok

    def last_errors(self, proposal: Any) -> list[str]:
        return list(self._errors)
