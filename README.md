# Pulse - Intelligent Distributed Logistics

## Overview
Pulse is a cloud-native logistics platform designed to demonstrate **.NET Aspire** as an orchestration solution, while showcasing modern **C# 14** domain capabilities. 

This project explores:
- Orchestration as Code (.NET Aspire)
- Message-Driven Architecture (MassTransit / RabbitMQ)
- High-Performance C# Algorithms (Frozen Collections, Pattern Matching)
- Observability and Resilience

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
