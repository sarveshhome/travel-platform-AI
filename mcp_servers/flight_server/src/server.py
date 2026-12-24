import asyncio
from mcp.server import Server
from mcp.server.stdio import stdio_server
from mcp.types import Tool, TextContent
from .tools import search_flights

server = Server("flight-agent")

@server.list_tools()
async def list_tools():
    return [
        Tool(
            name="flight.search",
            description="Search flights between two airports.",
            inputSchema={
                "type": "object",
                "required": ["origin", "destination", "departureDate"],
                "properties": {
                    "origin":        {"type": "string"},
                    "destination":   {"type": "string"},
                    "departureDate": {"type": "string"},
                    "returnDate":    {"type": "string"},
                    "passengers":    {"type": "integer", "default": 1},
                    "cabinClass":    {"type": "string", "default": "Economy"}
                }
            }
        )
    ]

@server.call_tool()
async def call_tool(name: str, arguments: dict):
    if name == "flight.search":
        result = await search_flights(**arguments)
        return [TextContent(type="text", text=str(result))]
    raise ValueError(f"Unknown tool: {name}")

async def main():
    async with stdio_server() as (r, w):
        await server.run(r, w, server.create_initialization_options())

if __name__ == "__main__":
    asyncio.run(main())