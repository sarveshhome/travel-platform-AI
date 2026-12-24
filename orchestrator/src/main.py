from fastapi import FastAPI
from pydantic import BaseModel
from .host.mcp_host import McpHost

app = FastAPI(title="Travel Orchestrator (MCP Host)")
host = McpHost.from_settings()

class ChatRequest(BaseModel):
    session_id: str
    message: str

@app.get("/health")
def health():
    return {"status": "ok", "servers": host.connected_servers()}

@app.post("/chat")
async def chat(req: ChatRequest):
    return await host.handle(session_id=req.session_id, user_message=req.message)

@app.get("/traces/{session_id}")
def traces(session_id: str):
    return host.saga.dump(session_id)