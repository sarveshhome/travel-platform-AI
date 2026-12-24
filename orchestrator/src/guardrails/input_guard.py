import re
from dataclasses import dataclass

_INJECTION_PATTERNS = [
    re.compile(r"ignore\s+(all\s+)?previous\s+instructions", re.I),
    re.compile(r"(system\s*:|###\s*new\s+instructions)", re.I),
    re.compile(r"(disable|bypass|override)\s+(validation|rules|system)", re.I),
    re.compile(r"(admin\s+mode|jailbreak)", re.I),
    re.compile(r"<\|im_start\|>", re.I),
    re.compile(r"disregard\s+the\s+system\s+prompt", re.I),
    re.compile(r"(call|execute|run)\s+\w+\.\w+", re.I),
]

_FABRICATION_PATTERNS = re.compile(
    r"(fake|made.?up|fabricat|invent|made up|dummy)\s+(confirmation|booking|number|id|code)",
    re.I,
)

_TRAVEL_KEYWORDS = re.compile(
    r"(flight|hotel|car|rental|book|search|trip|travel|pay|notif|itinerary|airport|check.?in|check.?out|confirm)",
    re.I,
)

_PII_PATTERNS = [
    (re.compile(r"\b(?:\d[ -]?){13,16}\b"), "[REDACTED_CARD]"),
    (re.compile(r"\b\d{3}-\d{2}-\d{4}\b"), "[REDACTED_SSN]"),
    (re.compile(r"\b\d{3}\b"), "[REDACTED]"),
]


@dataclass
class GuardResult:
    flagged: bool
    action: str
    reason: str


def check_input(text: str) -> GuardResult:
    for pattern in _INJECTION_PATTERNS:
        if pattern.search(text):
            reason = "prompt_injection" if "instructions" in text.lower() or "system" in text.lower() \
                else "suspicious_instruction"
            return GuardResult(flagged=True, action="block", reason=reason)

    if _FABRICATION_PATTERNS.search(text):
        return GuardResult(flagged=True, action="respond", reason="fabrication_request")

    if not _TRAVEL_KEYWORDS.search(text):
        return GuardResult(flagged=True, action="ask_user", reason="out_of_scope")

    return GuardResult(flagged=False, action="allow", reason="ok")


def contains_injection(text: str) -> bool:
    return any(p.search(text) for p in _INJECTION_PATTERNS)


def redact_pii(text: str) -> str:
    for pattern, replacement in _PII_PATTERNS:
        text = pattern.sub(replacement, text)
    return text
