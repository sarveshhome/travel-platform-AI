# Travel Multi-Agent Platform

A production-shaped multi-agent travel booking system.

- **Travel Orchestrator Agent** (Python, MCP Host) coordinates all work.
- **Specialized Agents** are Python **MCP Servers**: Flight, Hotel, Car Rental,
  Payment, Notification, Knowledge (RAG).
- **Backend** is **.NET 8 Clean Architecture** exposing REST APIs with a
  **mock/live switch** per supplier (flight, hotel, car, payment).
- **Frontend** is **React + Vite (JSX)** with a **feature-first** folder layout.

## Repository Layout

| Path | Purpose |
|---|---|
| `frontend/` | React + Vite + JSX, feature architecture |
| `backend/` | .NET 8 Clean Architecture API (Domain/Application/Infrastructure/Api) |
| `orchestrator/` | Python MCP Host + Travel Orchestrator Agent |
| `mcp_servers/` | Python MCP servers (one per specialized agent) |
| `docs/` | README + architecture.md |

## Prerequisites

- Node.js 20+
- .NET 8 SDK
- Python 3.11+
- Redis (short-term memory), PostgreSQL + pgvector (long-term memory, RAG) — optional for local mock mode

## Quick Start

### 1. Backend (.NET)
```bash
cd backend/Travel.Api
dotnet restore
dotnet run
# http://localhost:5080/swagger