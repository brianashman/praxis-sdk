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

The consumer-facing Integrity API is instance-based and can be registered with Microsoft.Extensions.DependencyInjection:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Praxis.Integrity;

var services = new ServiceCollection();
services.AddPraxis();
using var provider = services.BuildServiceProvider();
var integrity = provider.GetRequiredService<IIntegrityService>();

var entries = integrity.CreateBaseline(
    path, HashAlgorithm.SHA256, recursive: true, cancellationToken);
var baseline = integrity.LoadBaseline(path, BaselineFormat.Json);
var alerts = integrity.ScanBaseline(baseline, MonitoringMode.Polling, cancellationToken);
```

`AddPraxis()` registers the built-in Integrity implementation and logging; applications remain responsible for their host and service-provider lifetime. The API supports baseline entry creation, local or Azure baseline loading, one-time scans, and continuous monitoring. Baseline creation returns entries; it does not create or save a serialized baseline document. Additional domains such as `Praxis.Intelligence` or `Praxis.Graph` should be added when corresponding implementations exist.

## Structure

- `Praxis.Api`: consumer-facing SDK surface
- `Praxis.Core`: domain contracts and models
- `Praxis.Infrastructure`: concrete providers and operations

## Development

The SDK is currently consumed as a project reference and local package during development. Public NuGet distribution may be considered in the future.

## License

MIT
