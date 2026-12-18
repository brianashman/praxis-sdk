using Microsoft.Extensions.DependencyInjection.Extensions;
using Vyko.Core.Integrity.Baseline.Serialize;
using Vyko.Core.Integrity.Baseline.Storage;
using Vyko.Core.Integrity.Files;
using Vyko.Core.Integrity.Hashing;
using Vyko.Core.Integrity.Monitoring;
using Vyko.Infrastructure.Integrity.Baseline.Creation;
using Vyko.Infrastructure.Integrity.Baseline.Format;
using Vyko.Infrastructure.Integrity.Baseline.Format.Json;
using Vyko.Infrastructure.Integrity.Baseline.Format.Xml;
using Vyko.Infrastructure.Integrity.Baseline.Loading;
using Vyko.Infrastructure.Integrity.Files;
using Vyko.Infrastructure.Integrity.Hashing;
using Vyko.Infrastructure.Integrity.Monitoring;
using Vyko.Infrastructure.Integrity.Monitoring.Baseline;
using Vyko.Integrity;
using Vyko.Integrity.Application.Baseline;
using Vyko.Integrity.Application.Loading;
using Vyko.Integrity.Application.Monitoring;
using InfrastructureStorage = Vyko.Infrastructure.Integrity.Baseline.Storage;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers Vyko Integrity services with a dependency injection container.</summary>
public static class VykoIntegrityServiceCollectionExtensions
{
	/// <summary>Registers the Integrity module and its built-in implementations.</summary>
	/// <param name="services">The service collection to add Integrity services to.</param>
	/// <returns>The service collection for chaining registrations.</returns>
	public static IServiceCollection AddVykoIntegrity(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);
		services.AddLogging();

		services.TryAddTransient<IFileProvider, FileSystemProvider>();

		services.TryAddEnumerable(ServiceDescriptor.Transient<IHashProvider, MD5HashProvider>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IHashProvider, SHA1HashProvider>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IHashProvider, SHA256HashProvider>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IHashProvider, SHA384HashProvider>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IHashProvider, SHA512HashProvider>());
		services.TryAddTransient<IHashProviderFactory, HashProviderFactory>();

		services.TryAddEnumerable(ServiceDescriptor.Transient<IBaselineSerializer, JsonBaselineSerializer>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IBaselineSerializer, XmlBaselineSerializer>());
		services.TryAddTransient<IBaselineSerializerFactory, BaselineSerializerFactory>();

		services.TryAddEnumerable(ServiceDescriptor.Transient<IBaselineDeserializer, JsonBaselineDeserializer>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IBaselineDeserializer, XmlBaselineDeserializer>());
		services.TryAddTransient<IBaselineDeserializerFactory, BaselineDeserializerFactory>();

		services.TryAddEnumerable(ServiceDescriptor.Transient<IBaselineStorageProvider, InfrastructureStorage.LocalBaselineStorageProvider>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IBaselineStorageProvider, InfrastructureStorage.AzureBlobBaselineStorageProvider>());
		services.TryAddTransient<IBaselineStorageProviderFactory, InfrastructureStorage.BaselineStorageProviderFactory>();

		services.TryAddTransient<BaselineCreator>();
		services.TryAddTransient<BaselineLoader>();
		services.TryAddTransient<CreateBaselineUseCase>();
		services.TryAddTransient<LoadBaselineUseCase>();
		services.TryAddTransient<MonitorBaselineUseCase>();

		services.TryAddEnumerable(ServiceDescriptor.Transient<IIntegrityMonitor, EventBaselineFileMonitor>());
		services.TryAddEnumerable(ServiceDescriptor.Transient<IIntegrityMonitor, PollingBaselineFileMonitor>());
		services.TryAddTransient<IIntegrityMonitorFactory, IntegrityMonitorFactory>();

		services.TryAddTransient<IIntegrityService>(provider => new Vyko.Integrity.IntegrityService(
			provider.GetRequiredService<CreateBaselineUseCase>(),
			provider.GetRequiredService<LoadBaselineUseCase>(),
			provider.GetRequiredService<MonitorBaselineUseCase>()));

		return services;
	}
}
