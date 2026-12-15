# Praxis.SDK

Praxis SDK modules and their public client APIs.

## Purpose

Praxis.SDK provides modular services consumed by Praxis projects. Each module contains its public API, domain contracts, and implementation, while `Praxis.Api` optionally aggregates the available modules.

## Consumers

- Praxis.FIM
- Praxis.API
- Praxis.CLI
- Future Praxis components

## Public API

The Integrity module can be used independently through Microsoft.Extensions.DependencyInjection:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Praxis.Integrity;

var services = new ServiceCollection();
services.AddPraxisIntegrity();
using var provider = services.BuildServiceProvider();
var integrity = provider.GetRequiredService<IIntegrityService>();

var entries = integrity.CreateBaseline(
    path, HashAlgorithm.SHA256, recursive: true, cancellationToken);
var baseline = integrity.LoadBaseline(path, BaselineFormat.Json);
var alerts = integrity.ScanBaseline(baseline, MonitoringMode.Polling, cancellationToken);
```

`AddPraxisIntegrity()` registers the built-in Integrity services and logging. Applications remain responsible for their host and service-provider lifetime. The API supports baseline entry creation, local or Azure baseline loading, one-time scans, and continuous monitoring. Baseline creation returns entries; it does not create or save a serialized baseline document.

Applications that prefer a single facade can register all available modules through `Praxis.Api`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Praxis.Api;

var services = new ServiceCollection();
services.AddPraxis();
using var provider = services.BuildServiceProvider();
var integrity = provider.GetRequiredService<IPraxis>().Integrity;
```

`Praxis.Integrity` is a standalone module containing its API, domain contracts, and implementation. `Praxis.Api` is an optional facade and DI aggregator; future modules can expose their own `AddPraxisProjectName()` registration method and be surfaced through `IPraxis`.

## Development

The SDK is currently consumed as a project reference and local package during development. Public NuGet distribution may be considered in the future.

## License

MIT
