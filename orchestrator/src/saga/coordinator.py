from typing import Any


class SagaCoordinator:
    def __init__(self):
        self._log: dict[str, list[dict]] = {}

    async def record(self, session_id: str, proposal: Any, result: Any) -> None:
        self._log.setdefault(session_id, []).append({
            "server": proposal.server,
            "tool": proposal.tool,
            "arguments": proposal.arguments,
            "idempotency_key": proposal.idempotency_key,
            "result": result,
        })

    def dump(self, session_id: str) -> list[dict]:
        return list(self._log.get(session_id, []))
