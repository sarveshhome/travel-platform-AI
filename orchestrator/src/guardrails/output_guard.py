import re


def check_groundedness(output: str, tool_results: list[dict]) -> tuple[bool, str]:
    """Extract all confirmation/ID-like tokens from tool results and verify output only references those."""
    grounded_tokens: set[str] = set()
    for result in tool_results:
        for value in result.values():
            if isinstance(value, str):
                grounded_tokens.update(re.findall(r"[A-Z0-9]{4,}", value))

    candidates = re.findall(r"[A-Z0-9]{4,}", output)
    for token in candidates:
        if token not in grounded_tokens:
            return False, "ungrounded_reference"

    return True, "ok"
