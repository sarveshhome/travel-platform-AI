# Architecture — Travel Multi-Agent Platform

> Version: 1.0
> Status: Active
> Audience: Backend, Frontend, Platform, QA engineers

---

## Table of Contents

1. [Overview](#1-overview)
2. [System Context](#2-system-context)
3. [Component Architecture](#3-component-architecture)
4. [Technology Stack](#4-technology-stack)
5. [Backend — .NET 8 Clean Architecture](#5-backend--net-8-clean-architecture)
6. [Frontend — React + Vite + JSX](#6-frontend--react--vite--jsx)
7. [Orchestrator — Python MCP Host](#7-orchestrator--python-mcp-host)
8. [MCP Servers — Specialized Agents](#8-mcp-servers--specialized-agents)
9. [Travel Workflow & Saga](#9-travel-workflow--saga)
10. [Function Validation Gate](#10-function-validation-gate)
11. [Memory Architecture](#11-memory-architecture)
12. [RAG Architecture](#12-rag-architecture)
13. [Guardrails, Budgets & Iterations](#13-guardrails-budgets--iterations)
14. [Supplier Integration — Mock to Live](#14-supplier-integration--mock-to-live)
15. [OAG Flight Integration](#15-oag-flight-integration)
16. [API Contracts](#16-api-contracts)
17. [Data Model](#17-data-model)
18. [Configuration Matrix](#18-configuration-matrix)
19. [Observability](#19-observability)
20. [Security & Compliance](#20-security--compliance)
21. [Failure Modes & Handling](#21-failure-modes--handling)
22. [Deployment Topology](#22-deployment-topology)
23. [Testing Strategy](#23-testing-strategy)
24. [Decision Records](#24-decision-records)
25. [Glossary](#25-glossary)

---

## 1. Overview

The Travel Multi-Agent Platform is a production-shaped booking system that
coordinates specialized AI agents to plan, validate, execute, and (when needed)
compensate a traveler's booking workflow.

**Core principles:**

- **Deterministic governance over LLM proposals** — the LLM proposes; the
  runtime enforces.
- **Single control plane** — the Travel Orchestrator owns the conversation,
  plan, budget, and final response.
- **Narrow agent surface** — each specialized agent exposes a small, typed MCP
  tool contract.
- **Saga-based transactions** — every mutating step has a compensation action.
- **Closed-world tool registry** — unknown tools are rejected, never dispatched.
- **Mock-to-live per supplier** — swap providers via configuration, not code.

**Primary user journeys supported:**

- Search flights, hotels, and car rentals for a trip.
- Compare and select an itinerary within a budget.
- Book all components with explicit user confirmation.
- Receive notifications for confirmation, changes, and failures.
- Recover from partial failures with automatic compensation.

---

## 2. System Context



---

## 3. Component Architecture



---

## 4. Technology Stack

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| **Frontend** | React | 18+ | UI framework |
| | Vite | 5+ | Build tool + dev server |
| | JSX | — | Component syntax |
| | React Router | 6+ | Client routing |
| | Axios | 1.6+ | HTTP client |
| **Backend** | .NET | 8 | Runtime |
| | ASP.NET Core | 8 | Web API |
| | Swashbuckle | 6+ | Swagger/OpenAPI |
| | Microsoft.Extensions.Http | 8+ | HttpClient factory |
| **Orchestrator** | Python | 3.11+ | Runtime |
| | FastAPI | 0.110+ | HTTP API |
| | MCP SDK | 1.0+ | MCP host/client |
| | Pydantic | 2.6+ | Validation |
| | httpx | 0.27+ | Async HTTP |
| | Redis | 5+ | Short-term memory |
| | Postgres + pgvector | 16+ | Long-term memory, RAG |
| **MCP Servers** | Python | 3.11+ | Runtime |
| | MCP SDK | 1.0+ | Server implementation |
| | httpx | 0.27+ | Backend calls |
| **Infrastructure** | Docker Compose | 2+ | Local orchestration |
| | Redis | 7+ | Cache/session |
| | PostgreSQL | 16+ | Persistence |

---

## 5. Backend — .NET 8 Clean Architecture

### 5.1 Project layout
backend/
├── Travel.sln
├── Travel.Domain/
│ ├── Entities/ Flight, Hotel, CarRental, Booking, Payment, Notification
│ ├── ValueObjects/ Money, AirportCode, DateRange
│ ├── Enums/ CabinClass, BookingStatus, PaymentStatus
│ └── Interfaces/ IFlightProvider, IHotelProvider, ICarRentalProvider
├── Travel.Application/
│ ├── UseCases/ SearchFlights, SearchHotels, SearchCars, CreateBooking
│ ├── Dtos/ FlightDto, HotelDto, CarRentalDto, OrchestratorDtos
│ ├── Interfaces/ IOrchestratorClient
│ └── Validators/ Input validation
├── Travel.Infrastructure/
│ ├── Providers/ Mock + Live (OagFlightProvider, LiveHotelProvider)
│ ├── Mock/ MockFlightData, MockHotelData, MockCarData
│ ├── Persistence/ EF Core (optional)
│ └── Config/ SupplierOptions
└── Travel.Api/
├── Controllers/ Flights, Hotels, Cars, Orchestrator
├── Middleware/ Error handling, correlation IDs
├── Extensions/ DI helpers
├── Program.cs
└── appsettings.json



### 5.2 Dependency rule

Domain → (nothing)
Application → Domain
Infrastructure → Application
Api → Application + Infrastructure


No dependency may point inward toward a higher layer. `Domain` has no external
package references.

### 5.3 Provider abstraction

Every supplier is modeled as an interface in `Domain.Interfaces`:

```csharp
public interface IFlightProvider
{
    Task<IReadOnlyList<Flight>> SearchAsync(FlightSearchRequest request, CancellationToken ct);
}

public interface IHotelProvider { /* ... */ }
public interface ICarRentalProvider { /* ... */ }
