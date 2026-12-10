# Latency Playground

A playground for experimenting with HTTP API latency and performance under load.

This repository provides a self-contained environment to run multiple web apis, orchestrate their dependencies, and execute load tests using [k6](https://k6.io/).

The goal is to make performance experiments easy to reproduce, allowing different implementations and architectural approaches to be evaluated under consistent conditions.

## Architecture

The environment consists of two Web APIs, an Aspire AppHost, and a k6 load-testing project.

```mermaid
flowchart TD
    K6["k6 Load Tests"]
    A["Web API A"]
    B["Web API B"]

    K6 -->|GET /foo| A
    A -->|GET /bar| B
```

### Components

| Component | Description |
|---|---|
| **Web API A** | Entry-point API. Exposes `/foo` and makes an HTTP request to Web API B. |
| **Web API B** | Downstream API. Exposes `/bar` and returns a simple response. |
| **Aspire AppHost** | Orchestrates the APIs, service references, Scalar, and load-testing execution. |
| **k6** | Executes HTTP load tests against the application. |
| **Scalar** | Provides interactive API documentation for both APIs. |

## Technology Stack

- [.NET](https://dotnet.microsoft.com/)
- [Aspire](https://aspire.dev/)
- [k6](https://k6.io/)
- [Scalar](https://scalar.com/)

## Getting Started

### Prerequisites

- .NET SDK compatible with the Aspire AppHost dependencies.
- [Aspire CLI](https://aspire.dev/get-started/install-cli/).
- Docker-compatible container runtime for running k6.

### Running the environment

Start the Aspire application:

```bash
aspire run
```

Aspire starts the Web APIs, Scalar API reference, and k6 load-testing resource according to the AppHost configuration.

### Load testing

The k6 scenario is located in `load-tests/main.js`.

The current scenario:

1. Sends an HTTP GET request to Web API A (`/foo`).
2. Web API A forwards the request to Web API B (`/bar`).
3. Waits one second before the next iteration.

The AppHost configures the load test with **50 virtual users** and a full execution summary.

## Experiments

This repository is intended to evolve as a collection of performance experiments.

Potential areas of investigation include:

- HTTP request overhead and latency.
- Service-to-service communication.
- Different architectural and implementation approaches.
- Throughput, response time, and resource consumption.

Each experiment should aim to keep the workload and execution conditions consistent, making comparisons meaningful and reproducible.