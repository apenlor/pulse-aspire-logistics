# Pulse - Intelligent Distributed Logistics 📦🚀

> **Note:** This is a didactic playground and Proof of Concept (POC) project. It is specifically designed as a learning journey for experienced developers (particularly those transitioning from Java/Spring) to explore the modern .NET ecosystem.

## Table of Contents
- [Overview](#overview)
- [Architecture](#architecture)
- [The Rosetta Stone (Java to .NET)](#the-rosetta-stone-java-to-net)
- [Component Breakdown](#component-breakdown)
- [Getting Started & Verification](#getting-started--verification)
  - [Prerequisites](#prerequisites)
  - [Running the Project](#running-the-project)

## Overview
Pulse is a cloud-native logistics platform built to demonstrate **.NET Aspire** as a complete orchestration solution, while simultaneously showcasing modern **C# 14** domain capabilities. Rather than just a standard CRUD app, it focuses on real-time event processing, decoupled messaging, and high-performance algorithms.

This project explores and maps concepts between ecosystems:
- **Orchestration as Code:** .NET Aspire (analogous to Docker Compose + Spring Cloud).
- **Message-Driven Architecture:** MassTransit with RabbitMQ (analogous to Spring Cloud Stream).
- **High-Performance C# Algorithms:** `FrozenSet` and Pattern Matching for pure, side-effect-free domain logic.
- **Data Persistence:** Entity Framework Core with PostgreSQL.
- **Observability and Resilience:** Distributed OpenTelemetry tracing and standardized health checks.

## Architecture

```mermaid
graph TD
    Client((Client)) -->|POST /telemetry| API(Pulse.IngestApi<br/>Minimal API)
    
    subgraph Infrastructure
        Redis[(Redis Cache)]
        RabbitMQ((RabbitMQ Broker))
        Postgres[(PostgreSQL)]
    end
    
    API <-->|1. Deduplication| Redis
    API -->|2. Publish| RabbitMQ
    
    RabbitMQ -->|3. Consume| Processor(Pulse.Processor<br/>Worker)
    
    subgraph Domain Logic
        Evaluator{PackageEvaluator<br/>Pure C# Rules}
    end
    
    Processor <-->|4. Evaluate| Evaluator
    Processor -->|5. Persist| Postgres

    AppHost["Pulse.AppHost (.NET Aspire)"] -.->|Orchestrates, Injects & Synchronizes| Infrastructure
```

## The Rosetta Stone (Java to .NET)

For developers coming from the JVM, here is how the core concepts map in this project:

| .NET Concept | Java / Spring Equivalent |
| :--- | :--- |
| **.NET Aspire** | Docker Compose + Spring Cloud / Testcontainers |
| **Minimal APIs** | Spring WebFlux / `@RestController` |
| **MassTransit** | Spring Cloud Stream / `@RabbitListener` |
| **Entity Framework Core** | Spring Data JPA / Hibernate |
| **Primary Constructors (C# 12)** | Lombok `@RequiredArgsConstructor` |
| **FrozenSet (C# 12)** | Guava `ImmutableSet` / `Set.copyOf` |
| **Extension Methods** | *No direct equivalent (Static utils)* |
| **xUnit (`[Fact]`, `[Theory]`)** | JUnit 5 (`@Test`, `@ParameterizedTest`) |
| **Aspire.Hosting.Testing** | `@SpringBootTest` + Testcontainers |

## Component Breakdown

*   **Pulse.AppHost:** The Orchestrator. Provisions Redis, RabbitMQ, and PostgreSQL containers. It automatically wires connection strings into dependent services and uses `.WaitFor()` to manage startup order and avoid race conditions.
*   **Pulse.ServiceDefaults:** Shared cross-cutting concerns, providing unified OpenTelemetry tracing, health checks, and resilience policies.
*   **Pulse.IngestApi:** The Producer. A high-throughput Minimal API that accepts telemetry payloads, performs atomic deduplication using Redis (via `SETNX`), and asynchronously publishes messages to RabbitMQ using MassTransit.
*   **Pulse.Processor (Logic Core & Consumer):** A MassTransit worker that consumes messages from RabbitMQ. It applies pure domain logic (`PackageEvaluator`) using `FrozenSet` and C# Switch Expressions to evaluate package risk, then persists the result to PostgreSQL using an EF Core `DbContext`.
*   **Pulse.Tests (Integration Testing):** An xUnit project that uses `Aspire.Hosting.Testing` to spin up ephemeral instances of the entire architecture (Redis, RabbitMQ, Postgres, API, and Processor). It executes full End-to-End (E2E) flows to validate data ingestion and asynchronous eventual consistency.
*   **Pulse.Processor.Tests (Unit Testing):** A dedicated xUnit project for the pure domain logic in `Pulse.Processor`. It validates rule evaluation quickly and deterministically without Aspire, Docker, or any external infrastructure.

## Integration Testing & Eventual Consistency

We use `Aspire.Hosting.Testing` (`DistributedApplicationTestingBuilder`) to dynamically boot up Docker containers for all our dependencies (Postgres, RabbitMQ, Redis) and our microservices without needing a separate Testcontainers dependency.

**The Race Conditions:** In an asynchronous event-driven architecture, returning `202 Accepted` from an API does not mean the data is in the database. Our tests handle two fundamental race conditions:
    *   *Infrastructure Race Condition:* We poll Postgres metadata (`information_schema.tables`) to wait for EF Core migrations (executed by the worker on startup) to finish before attempting business queries.
    *   *Business Race Condition:* We implement an Awaitility-like polling loop to wait for the message to travel through RabbitMQ and be persisted by the background worker.

To run the integration tests:
```bash
dotnet test src/Pulse.Tests/Pulse.Tests.csproj
```

## Unit Testing The Domain

The project also includes fast unit tests for the pure rule engine in `Pulse.Processor`. These tests do not start containers and are intended to validate domain behavior in isolation.

To run the unit tests:
```bash
dotnet test src/Pulse.Processor.Tests/Pulse.Processor.Tests.csproj
```

## Getting Started & Verification

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (10.0 or latest stable)
- Docker Desktop or equivalent container runtime (required by .NET Aspire to spin up backing services)

### Running the Project

1. Ensure Docker is running, then start the orchestrator from the repository root:
```bash
aspire start
```
*(If you prefer the CLI, `dotnet run --project src/Pulse.AppHost/Pulse.AppHost.csproj` also works).*

2. **Open the Aspire Dashboard:** Look at the terminal output and click the link to the Aspire Dashboard (e.g., `https://localhost:12345`). 
3. **Find the API Port:** In the dashboard's "Resources" tab, find the `api` project and copy its HTTP endpoint port.
4. **Send a Telemetry Payload:** Open a new terminal and fire this cURL command (replace `[API_PORT]` with your actual port). We are sending a temperature of `40.0` to trigger our business rules:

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

5. **Witness Distributed Tracing:** Go back to the Aspire Dashboard, click on **Traces**, and marvel at the magic. You should see a single distributed trace encompassing:
   - The HTTP `POST` hitting the API.
   - The Redis `SET` command checking deduplication.
   - The MassTransit message being published to RabbitMQ.
   - The Processor consuming the message from RabbitMQ.
   - The EF Core executing an `INSERT` statement in PostgreSQL.