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
*(To be updated as services are added)*

Currently, only the orchestration foundation is present. Once services are added, you can start the entire distributed application by running the AppHost:

```bash
dotnet run --project src/Pulse.AppHost/Pulse.AppHost.csproj
```
*(Alternatively, you can run `dotnet run` from inside the `src/Pulse.AppHost` directory).*

## Current Architecture
* **Pulse.AppHost:** The Orchestrator. This project wires up containers and microservices using fluent C# code.
* **Pulse.ServiceDefaults:** A shared library containing boilerplate for OpenTelemetry (metrics, tracing, logging) and default resilience policies.
* *(Services coming soon)*
