# Pulse - Intelligent Distributed Logistics 📦🚀

> **Note:** This is a didactic playground and Proof of Concept (POC) project. It is specifically designed as a learning journey for experienced developers (particularly those transitioning from Java/Spring) to explore the modern .NET ecosystem. 

## Overview
Pulse is a cloud-native logistics platform built to demonstrate **.NET Aspire** as a complete orchestration solution, while simultaneously showcasing modern **C# 14** domain capabilities. Rather than just a standard CRUD app, it focuses on real-time event processing and high-performance algorithms.

This project explores and maps concepts between ecosystems:
- **Orchestration as Code:** .NET Aspire (analogous to Docker Compose + Spring Cloud).
- **Message-Driven Architecture:** MassTransit with RabbitMQ (analogous to Spring Cloud Stream).
- **High-Performance C# Algorithms:** `FrozenSet` and Pattern Matching for pure, side-effect-free domain logic.
- **Observability and Resilience:** Distributed OpenTelemetry tracing and standardized health checks.

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (10.0 or latest stable)
- Docker Desktop or equivalent container runtime (required by .NET Aspire for provisioning local resources)

### Running the Project
The project uses the Aspire CLI for a detached, compose-like experience.

1. Ensure Docker Desktop is running.
2. Start the orchestrator in the background:
```bash
aspire start --apphost src/Pulse.AppHost/Pulse.AppHost.csproj
```
3. Open the Dashboard URL printed in the terminal.

To stop the environment:
```bash
aspire stop
```

## Current Architecture
* **Pulse.AppHost:** The Orchestrator. Provisions Redis and RabbitMQ containers and automatically wires connection strings into dependent services via environment variables.
* **Pulse.ServiceDefaults:** Shared cross-cutting concerns, providing unified OpenTelemetry tracing, health checks, and resilience policies.
* **Pulse.IngestApi:** The Producer. A high-throughput Minimal API that accepts telemetry payloads, performs atomic deduplication using Redis (via `SETNX`), and asynchronously publishes messages to RabbitMQ via MassTransit.
* **Pulse.Processor (Logic Core):** A pure domain logic engine. It uses high-performance `FrozenSet` lookups and modern C# Switch Expressions to evaluate package risk based on incoming telemetry data, completely decoupled from infrastructure concerns.
