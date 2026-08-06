# ADR 0006: MediatR for the Application Layer

## Status
Accepted

## Context
Having chosen CQRS-lite (ADR 0002), an implementation mechanism is needed for dispatching Commands/Queries to their Handlers and composing cross-cutting Pipeline Behaviors around them.

## Decision
Use the MediatR library rather than hand-rolling a dispatcher. MediatR is the de facto standard implementation of this pattern in the .NET ecosystem, is well-documented, and its `IPipelineBehavior<TRequest,TResponse>` abstraction directly supports the Validation/Logging (and later Audit) behaviors this project needs.

## Consequences
- Controllers depend only on `IMediator`, never directly on handlers — keeps the Api layer thin, as intended.
- A well-known library is instantly recognizable to any engineer reviewing the code, versus a custom in-house dispatcher that would need its own explanation.
- Adds one external dependency; accepted given how central and standard this pattern is to the chosen architecture.
