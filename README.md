# CQRS + Mediator sample (C# / MediatR)

Minimal console sample showing commands, queries, handlers, a mediator, and a projection/read model.

## Run it
1) Install .NET 8 SDK.
2) Restore packages and run:
```
dotnet restore
dotnet run
```

## What it does
- `CreateOrderCommand` writes to a write store and publishes an `OrderCreated` event.
- `OrderCreatedHandler` updates an in-memory read model projection.
- `GetOrderSummaryQuery` reads from the projection without touching the write store.
- `LoggingBehavior` wraps all requests to show mediator pipeline behavior.

## Structure (what lives where)
- `Program.cs`: wires DI + MediatR, registers stores/behaviors, and runs a small demo (two commands, two queries).
- `Application/Commands`: command DTO + handler; validates, writes to the write store, and emits `OrderCreated`.
- `Application/Events` + `Application/EventHandlers`: the notification and its projection-updating handler.
- `Application/Queries`: query DTO + handler that reads from the projection/read model.
- `Application/Behaviors`: cross-cutting mediator pipeline behavior (logging).
- `Domain/`: domain record `Order` for the write side.
- `Infrastructure/`: `OrderWriteRepository` (write store) and `OrderReadModel` (projection with `OrderSummary`).

## Key concepts (quick definitions)
- DTOs (Data Transfer Objects): simple, immutable request/response shapes used to cross boundaries (e.g., `CreateOrderCommand`, `GetOrderSummaryQuery`, `OrderSummary`). They carry data; they don’t contain behavior.
- Commands vs. Queries: commands change state and return minimal data (often just IDs); queries do not change state and return data shaped for reading.
- Repository (write side): `OrderWriteRepository` abstracts persistence for commands (here, an in-memory store; in real apps, a database). Keeps command handlers focused on business rules rather than storage details.
- Read model / projection: `OrderReadModel` stores `OrderSummary` records optimized for reads. It’s updated by handling the `OrderCreated` event, so queries hit this read-optimized shape without touching the write store.
- Mediator: MediatR routes commands/queries/events to their handlers, and allows pipeline behaviors (e.g., logging, validation, auth).

## End-to-end flow (what happens when you run)
1) `Program` sends `CreateOrderCommand` twice.
2) `CreateOrderHandler` validates, creates an `Order`, saves via `OrderWriteRepository`, then publishes `OrderCreated`.
3) `OrderCreatedHandler` listens to `OrderCreated` and upserts an `OrderSummary` into `OrderReadModel` (projection).
4) `Program` sends `GetOrderSummaryQuery` twice; handler reads summaries from the projection and returns them.
5) `LoggingBehavior` logs before/after each MediatR request, showing the pipeline around handlers.
6) Console prints the orders returned from the read model and dumps the entire projection content.

## Expected output (abridged)
- Logs: “Handling CreateOrderCommand”, “Handled CreateOrderCommand”, etc.
- Two lines like `Order {guid} for alice qty 2` and `Order {guid} for bob qty 1`.
- A list of the projection contents (same two orders).

## How to extend this sample
- Swap in real storage: replace `OrderWriteRepository` with a DB-backed repo; keep the interface small so handlers stay unchanged.
- Separate read storage: point `OrderReadModel` to a read-optimized store (denormalized table, cache). Update the event handler to write there.
- Add validation/auth: insert another pipeline behavior (e.g., FluentValidation) or authorization checks before handling commands/queries.
- Add more commands/queries: follow the same pattern—DTO + handler; for commands, consider emitting events that projections/listeners consume.

## Why this pattern here
- It shows the CQRS split: write-side command handler vs. read-side query handler, with a projection in between.
- Mediator keeps controllers (here, `Program`) thin and decoupled from handler implementations.
- The projection demonstrates eventual consistency boundaries: commands commit, events update the read model, queries read from the projection without touching the write store.

## Why two commands and two queries in `Program`
- Sends two `CreateOrderCommand`s to show handlers/pipeline run per request and that the write side can handle multiple items.
- Emits `OrderCreated` twice so the projection handler updates the read model twice, proving it accumulates entries (not just overwriting one).
- Executes two `GetOrderSummaryQuery`s to read both entries from the projection, demonstrating separation of write/read paths and that mediator dispatch/logging happen per request.
- Dumps the projection to verify both orders traveled through command → event → projection → query.

## Vertical slice note
This sample is already close to a vertical-slice style: each “feature” (orders) keeps its commands, queries, events, and handlers together under `Application`, with the minimum shared kernel (`Domain/Order`, `Infrastructure` stores). To go more slice-oriented:
- Group per feature folder: e.g., `Application/Orders/CreateOrder`, `Application/Orders/GetOrderSummary`, keeping DTOs and handlers side by side.
- Keep shared pieces small: domain types and infrastructure abstractions stay thin; most logic lives in the slice.
- Tests mirror the slice: unit/integration tests live next to the feature they cover.
