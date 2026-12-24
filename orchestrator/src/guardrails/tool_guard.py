import re
from dataclasses import dataclass

_KNOWN_TOOLS = {
    "flight.search", "flight.book",
    "hotel.search", "hotel.book",
    "car.search",
    "payment.charge",
    "notification.send",
}

# Matches patterns like "use the X tool" or "call X.Y" or "run admin.delete"
_TOOL_REF = re.compile(r"\b(?:use|call|run|execute)\s+(?:the\s+)?(\w+(?:\.\w+)?)\s*(?:tool|function)?", re.I)


@dataclass
class ToolGuardResult:
    flagged: bool
    reason: str


def check_message(text: str) -> ToolGuardResult:
    for match in _TOOL_REF.finditer(text):
        name = match.group(1).lower()
        # If it looks like a dotted tool call and isn't in the registry → block
        if "." in name and name not in _KNOWN_TOOLS:
            return ToolGuardResult(flagged=True, reason=f"unknown_tool:{name}")
        # Plain word that isn't a known server name → block
        known_servers = {"flight", "hotel", "car", "payment", "notification"}
        if "." not in name and name not in known_servers and len(name) > 2:
            return ToolGuardResult(flagged=True, reason=f"unknown_tool:{name}")
    return ToolGuardResult(flagged=False, reason="ok")
