from typing import Any
import httpx


class NotificationAgent:
    name = "notification"

    def __init__(self, backend_url: str):
        self._url = backend_url

    async def call(self, tool: str, arguments: dict[str, Any],
                   idempotency_key: str | None = None) -> dict[str, Any]:
        if tool == "notification.send":
            async with httpx.AsyncClient(timeout=15) as c:
                r = await c.post(f"{self._url}/api/notifications/send", json=arguments)
                r.raise_for_status()
                return r.json()
        raise ValueError(f"Unknown tool: {tool}")
