# Travel Multi-Agent Platform

A production-shaped multi-agent travel booking system that coordinates specialized AI agents to search, validate, book, and compensate a traveler's full itinerary.

## How It Works

- **Travel Orchestrator** (Python, MCP Host) owns the conversation, plan, budget, and final response.
- **Specialized MCP Servers** (Python) expose typed tool contracts — one per domain: Flight, Hotel, Car Rental, Payment, Notification, Knowledge (RAG).
- **Backend** (.NET 9, Clean Architecture) serves REST APIs with a mock/live switch per supplier.
- **Frontend** (React 19 + Vite) uses a feature-first folder layout.

## Repository Layout

```
travel-platform/
├── frontend/           React 19 + Vite, feature-first (flights, hotels, cars, payment, notifications)
├── backend/            .NET 9 Clean Architecture (Domain / Application / Infrastructure / Api)
├── orchestrator/       Python MCP Host + Travel Orchestrator Agent
├── mcp_servers/        Python MCP Servers — flight, hotel, car, payment, notification, knowledge
├── docs/               architecture.md
├── docker-compose.yml
├── startapplication.sh One-shot script to start all services
└── .env.example
```

### Backend layers

```
backend/
├── Travel.Domain/          Entities, Interfaces, ValueObjects, Enums
├── Travel.Application/     UseCases, DTOs, Validators, IOrchestratorClient
├── Travel.Infrastructure/  Mock + Live providers, DI registration
└── Travel.Api/             Controllers (Flights, Hotels, Cars, Orchestrator), Program.cs
```

### Orchestrator internals

```
orchestrator/src/
├── agents/       flight, hotel, car, payment, notification agents
├── governor/     budget + iteration limits
├── guardrails/   input / output / tool guards
├── host/         MCP host, client pool, lifecycle
├── memory/       short-term (Redis), long-term (pgvector), summarizer
├── rag/          indexer, retriever, reranker
├── saga/         coordinator, compensation, transaction log
└── validation/   function + global validators
```

## Tech Stack

| Layer | Technology | Version |
|---|---|---|
| Frontend | React | 19 |
| | Vite | 8+ |
| | React Router | 6+ |
| Backend | .NET / ASP.NET Core | 9 |
| | Swashbuckle (Swagger) | 6+ |
| Orchestrator | Python | 3.11+ |
| | FastAPI + Uvicorn | 0.110+ |
| | MCP SDK | 1.0+ |
| | Pydantic | 2.6+ |
| | Redis | 5+ (short-term memory) |
| | PostgreSQL + pgvector | 16+ (long-term memory / RAG) |
| MCP Servers | Python + MCP SDK | 3.11+ / 1.0+ |

## Prerequisites

- Node.js 20+
- .NET 9 SDK
- Python 3.11+
- Redis + PostgreSQL with pgvector — optional, only needed outside mock mode

## Quick Start

### Option A — Start everything at once

```bash
chmod +x startapplication.sh
./startapplication.sh
```

This starts the backend, all 6 MCP servers, the orchestrator, and the frontend. Each Python service gets its own `.venv` on first run.

| Service | URL |
|---|---|
| Backend Swagger | http://localhost:5080/swagger |
| Frontend | http://localhost:5173 |

### Option B — Start services individually

**Backend**
```bash
cd backend/Travel.Api
dotnet run
# → http://localhost:5080/swagger
```

**MCP Server (example: flight)**
```bash
cd mcp_servers/flight_server
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
python -m src.server
```

**Orchestrator**
```bash
cd orchestrator
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
python src/main.py
```

**Frontend**
```bash
cd frontend
npm install
npm run dev
# → http://localhost:5173
```

## Configuration

Copy `.env.example` to `.env` and fill in values as needed.

Supplier mode is controlled per-service in `backend/Travel.Api/appsettings.json`:

```json
"Suppliers": {
  "Flights": { "Mode": "Mock" },
  "Hotels":  { "Mode": "Mock" },
  "Cars":    { "Mode": "Mock" },
  "Payment": { "Mode": "Mock" }
}
```

Change `"Mock"` to `"Live"` and provide the corresponding `BaseUrl` / `ApiKey` to switch a supplier to a real provider without touching code.

## Key Design Decisions

- **Saga pattern** — every mutating step has a registered compensation action; partial failures roll back automatically.
- **Closed-world tool registry** — the orchestrator rejects any tool call not in the known registry before it reaches an MCP server.
- **Deterministic governance** — LLM proposes a plan; budget and iteration governors enforce hard limits before execution.
- **Mock-to-live per supplier** — providers are swapped via config, not code changes.

## Docs

See [`docs/architecture.md`](docs/architecture.md) for the full architecture reference including component diagrams, API contracts, data model, observability, and failure modes.
