from datetime import date


def is_fresh(chunk: dict, today: date | None = None) -> bool:
    today = today or date.today()
    try:
        valid_from = date.fromisoformat(chunk["valid_from"])
        valid_to = date.fromisoformat(chunk["valid_to"])
        return valid_from <= today <= valid_to
    except (KeyError, ValueError):
        return True
