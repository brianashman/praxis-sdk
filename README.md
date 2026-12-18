# Vyko.SDK

Vyko SDK modules and their public client APIs.

## Purpose

Vyko.SDK provides modular services consumed by Vyko projects. Each module contains its public API, domain contracts, and implementation, while `Vyko.Api` optionally aggregates the available modules.

## Consumers

- Vyko.FIM
- Vyko.API
- Vyko.CLI
- Future Vyko components

## Public API

The Integrity module can be used independently through Microsoft.Extensions.DependencyInjection:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Vyko.Integrity;

var services = new ServiceCollection();
services.AddVykoIntegrity();
using var provider = services.BuildServiceProvider();
var integrity = provider.GetRequiredService<IIntegrityService>();

var entries = integrity.CreateBaseline(
    path, HashAlgorithm.SHA256, recursive: true, cancellationToken);
var baseline = integrity.LoadBaseline(path, BaselineFormat.Json);
var alerts = integrity.ScanBaseline(baseline, MonitoringMode.Polling, cancellationToken);
```

`AddVykoIntegrity()` registers the built-in Integrity services and logging. Applications remain responsible for their host and service-provider lifetime. The API supports baseline entry creation, local or Azure baseline loading, one-time scans, and continuous monitoring. Baseline creation returns entries; it does not create or save a serialized baseline document.

Applications that prefer a single facade can register all available modules through `Vyko.Api`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Vyko.Api;
using Vyko.Api.DependencyInjection;

var services = new ServiceCollection();
services.AddVyko();
using var provider = services.BuildServiceProvider();
var integrity = provider.GetRequiredService<IVyko>().Integrity;
```

`Vyko.Integrity` is a standalone module containing its API, domain contracts, and implementation. `Vyko.Api` is an optional facade and DI aggregator; future modules can expose their own `AddVykoProjectName()` registration method and be surfaced through `IVyko`.

## Development

The SDK is currently consumed as a project reference and local package during development. Public NuGet distribution may be considered in the future.

## License

MIT
