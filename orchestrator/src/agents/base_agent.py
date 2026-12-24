from typing import Any, Protocol


class BaseAgent(Protocol):
    name: str

    async def call(self, tool: str, arguments: dict[str, Any],
                   idempotency_key: str | None = None) -> dict[str, Any]:
        ...