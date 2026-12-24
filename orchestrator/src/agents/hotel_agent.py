from typing import Any
import httpx


class HotelAgent:
    name = "hotel"

    def __init__(self, backend_url: str):
        self._url = backend_url

    async def call(self, tool: str, arguments: dict[str, Any],
                   idempotency_key: str | None = None) -> dict[str, Any]:
        if tool == "hotel.search":
            async with httpx.AsyncClient(timeout=15) as c:
                r = await c.get(f"{self._url}/api/hotels/search", params=arguments)
                r.raise_for_status()
                return {"hotels": r.json()}
        raise ValueError(f"Unknown tool: {tool}")
