# Pulse - Intelligent Distributed Logistics 📦🚀

> **Note:** This is a didactic playground and Proof of Concept (POC) project. It is specifically designed as a learning journey for experienced developers (particularly those transitioning from Java/Spring) to explore the modern .NET and Vue ecosystems.

## Table of Contents
- [Overview](#overview)
- [Architecture](#architecture)
- [The Rosetta Stone (Java to .NET / Vue)](#the-rosetta-stone-java-to-net--vue)
- [Component Breakdown](#component-breakdown)
- [Streaming Model (SSE vs SignalR)](#streaming-model-sse-vs-signalr)
- [Getting Started & Verification](#getting-started--verification)
  - [Prerequisites](#prerequisites)
  - [Running the Project](#running-the-project)

## Overview
Pulse is a cloud-native logistics platform built to demonstrate **.NET Aspire** as a complete orchestration solution, alongside a modern **Nuxt 4 + Vue 3.5** real-time frontend dashboard. Rather than just a standard CRUD app, it focuses on real-time event processing, decoupled messaging, high-performance algorithms, and a reactive frontend architecture.

This project explores and maps concepts between ecosystems:
- **Orchestration as Code:** .NET Aspire (analogous to Docker Compose + Spring Cloud).
- **Message-Driven Architecture:** MassTransit with RabbitMQ (analogous to Spring Cloud Stream).
- **High-Performance C# Algorithms:** `FrozenSet` and Pattern Matching for pure, side-effect-free domain logic.
- **Data Persistence:** Entity Framework Core with PostgreSQL.
- **Observability and Resilience:** Distributed OpenTelemetry tracing and standardized health checks.
- **Reactive Frontend:** Nuxt 4 BFF, Vue Composables (Domain), and Pinia (State) for a clean separation of concerns.

## Architecture

```mermaid
graph TD
    UI((Browser)) <-->|1. HTTP / SSE| Dash(Pulse.Dash<br/>Nuxt 4 BFF)
    Dash <-->|2. Proxy HTTP / SSE| API(Pulse.IngestApi<br/>Minimal API)
    
    subgraph Infrastructure
        Redis[(Redis Cache)]
        RabbitMQ((RabbitMQ Broker))
        Postgres[(PostgreSQL)]
    end
    
    API <-->|3. Deduplication| Redis
    API -->|4. Publish| RabbitMQ
    
    RabbitMQ -->|5. Consume| Processor(Pulse.Processor<br/>Worker)
    
    subgraph Domain Logic
        Evaluator{PackageEvaluator<br/>Pure C# Rules}
    end
    
    Processor <-->|6. Evaluate| Evaluator
    Processor -->|7. Persist| Postgres
    Processor -->|8. Publish Event| RabbitMQ
    RabbitMQ -->|9. Consume Event| API
    API -->|10. Stream to Client| Dash

    AppHost["Pulse.AppHost (.NET Aspire)"] -.->|Orchestrates, Injects & Synchronizes| Infrastructure
    AppHost -.->|Orchestrates| Dash
```
*(Note: Steps 8/9/10 represent the real-time telemetry stream flow)*

## The Rosetta Stone (Java to .NET / Vue)

For developers coming from the JVM, here is how the core concepts map in this project:

| Concept | Java / Spring Equivalent |
| :--- | :--- |
| **.NET Aspire** | Docker Compose + Spring Cloud / Testcontainers |
| **Minimal APIs** | Spring WebFlux / `@RestController` |
| **MassTransit** | Spring Cloud Stream / `@RabbitListener` |
| **Entity Framework Core** | Spring Data JPA / Hibernate |
| **Primary Constructors (C# 12)** | Lombok `@RequiredArgsConstructor` |
| **FrozenSet (C# 12)** | Guava `ImmutableSet` / `Set.copyOf` |
| **Nuxt server routes** | Spring BFF / API Gateway layer |
| **Pinia setup store** | Application-scoped stateful service (`@Service` Singleton) |
| **Vue composable** | Headless reactive domain service |
| **useEventSource (VueUse)** | Browser-side subscription client for SSE |

## Component Breakdown

*   **Pulse.AppHost:** The Orchestrator. Provisions Redis, RabbitMQ, PostgreSQL containers, and the Nuxt frontend. It automatically wires connection strings and environment variables into dependent services and uses `.WaitFor()` to manage startup order and avoid race conditions.
*   **Pulse.ServiceDefaults:** Shared cross-cutting concerns, providing unified OpenTelemetry tracing, health checks, and resilience policies.
*   **Pulse.IngestApi:** The Producer & Broadcaster. A high-throughput Minimal API that accepts telemetry payloads, performs atomic deduplication using Redis (via `SETNX`), asynchronously publishes messages to RabbitMQ using MassTransit, and exposes an SSE endpoint (`/stream`) for real-time dashboard updates.
*   **Pulse.Processor (Logic Core & Consumer):** A MassTransit worker that consumes messages from RabbitMQ. It applies pure domain logic (`PackageEvaluator`) using `FrozenSet` and C# Switch Expressions to evaluate package risk, then persists the result to PostgreSQL using an EF Core `DbContext`.
*   **Pulse.Dash (Frontend):** A Nuxt 4 + Vue 3.5 real-time dashboard. Uses Nuxt server routes as a BFF (Backend-For-Frontend) to proxy the SSE stream, Vue Composables (`useTelemetryStream`, `useRiskAnalyzer`) for reactive domain logic, and Pinia (`useLogisticsStore`) for global app state, completely separating business logic from presentational Tailwind v4 components.
*   **Pulse.Tests (Integration Testing):** An xUnit project that uses `Aspire.Hosting.Testing` to spin up ephemeral instances of the entire backend architecture.
*   **Pulse.Processor.Tests (Unit Testing):** A dedicated xUnit project for the pure domain logic in `Pulse.Processor`.

## Streaming Model (SSE vs SignalR)

For the real-time telemetry feed, we use **Server-Sent Events (SSE)** instead of SignalR.
- **Why SSE?** The dashboard only needs unidirectional, backend-to-browser telemetry pushes. SSE is standards-based, simpler to inspect and debug over plain HTTP, and avoids introducing a second protocol stack. Nuxt can cleanly proxy SSE through a BFF route, and VueUse provides a seamless `useEventSource` wrapper for the client.
- **When to use SignalR?** SignalR would be appropriate if we needed collaborative commands, operator acknowledgements, or server-initiated duplex workflows. For this telemetry feed, SSE keeps the architecture lean and efficient.

## Getting Started & Verification

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (10.0 or latest stable)
- Node.js (v20+) and npm (for the Nuxt frontend)
- Docker Desktop or equivalent container runtime (required by .NET Aspire to spin up backing services)

### Running the Project

1. Ensure Docker is running, then start the orchestrator from the repository root:
```bash
aspire start
```
*(If you prefer the CLI, `dotnet run --project src/Pulse.AppHost/Pulse.AppHost.csproj` also works).*

2. **Open the Aspire Dashboard:** Look at the terminal output and click the link to the Aspire Dashboard (e.g., `https://localhost:12345`). 
3. **Open Pulse Dash:** In the Aspire dashboard's "Resources" tab, locate the `frontend` (or `pulse-dash`) project and click its endpoint link to open the Vue dashboard.
4. **Find the API Port:** Also in the "Resources" tab, find the `api` project and copy its HTTP endpoint port.
5. **Send a Telemetry Payload:** Open a new terminal and fire this cURL command (replace `[API_PORT]` with your actual port). We are sending a temperature of `40.0` to trigger our business rules:

```bash
curl -X POST http://localhost:[API_PORT]/telemetry \
     -H "Content-Type: application/json" \
     -d '{
           "PackageId": "11111111-2222-3333-4444-555555555555",
           "Origin": "RegionA",
           "Weight": 10.5,
           "Temperature": 40.0,
           "Timestamp": "2026-05-28T12:00:00Z"
         }'
```

6. **Witness the Updates:** 
   - Check the **Pulse Dash** browser tab. The new package event will appear live on the screen!
   - Check the **Aspire Dashboard -> Traces**. You will see the complete distributed trace of the event flowing from the HTTP POST, through Redis and RabbitMQ, into PostgreSQL, and eventually triggering the SSE broadcast.
