_DEPENDENCIES: dict[str, list[str]] = {
    "hotel.book":  ["flight.book"],
    "car.book":    ["flight.book"],
    "payment.charge": ["flight.book"],
}


def check_dependencies(tool: str, state: dict) -> tuple[bool, str]:
    completed: list[str] = state.get("completed", [])
    required = _DEPENDENCIES.get(tool, [])
    for dep in required:
        if dep not in completed:
            return False, "dependency_unmet"
    return True, "ok"
