# Praxis.SDK

Shared contracts, abstractions, and core functionality used throughout the Praxis ecosystem.

## Purpose

Praxis.SDK provides common interfaces, models, utilities, and services consumed by Praxis projects to ensure consistent behavior and reduce duplication.

## Consumers

- Praxis.FIM
- Praxis.API
- Praxis.CLI
- Future Praxis components

## Public API

The consumer-facing integrity API is the static `Praxis.Integrity` type:

```csharp
var entries = Praxis.Integrity.CreateBaseline(
    path, Praxis.Integrity.HashAlgorithm.SHA256, recursive: true, cancellationToken);
var baseline = Praxis.Integrity.LoadBaseline(path, Praxis.Integrity.BaselineFormat.Json);
var alerts = Praxis.Integrity.ScanBaseline(
    baseline, Praxis.Integrity.MonitoringMode.Polling, cancellationToken);
```

The API supports baseline entry creation, local or Azure baseline loading, one-time scans, and continuous monitoring. Baseline creation returns entries; it does not create or save a serialized baseline document. Additional domain types such as `Praxis.Intelligence` or `Praxis.Graph` should be added when corresponding implementations exist.

## Structure

- `Praxis.Api`: consumer-facing SDK surface
- `Praxis.Core`: domain contracts and models
- `Praxis.Infrastructure`: concrete providers and operations

## Development

The SDK is currently consumed as a project reference and local package during development. Public NuGet distribution may be considered in the future.

## License

MIT
