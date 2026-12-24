import httpx

BACKEND_URL = "http://localhost:5080/api"

async def search_flights(origin: str, destination: str, departureDate: str,
                         returnDate: str | None = None, passengers: int = 1,
                         cabinClass: str = "Economy") -> dict:
    params = {
        "origin": origin, "destination": destination,
        "departureDate": departureDate, "passengers": passengers,
        "cabinClass": cabinClass,
    }
    if returnDate:
        params["returnDate"] = returnDate
    async with httpx.AsyncClient(timeout=15) as c:
        r = await c.get(f"{BACKEND_URL}/flights/search", params=params)
        r.raise_for_status()
        return {"flights": r.json()}