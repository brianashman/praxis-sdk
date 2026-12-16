using Microsoft.Extensions.DependencyInjection.Extensions;
using Praxis.Core.Integrity.Baseline.Serialize;
using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Core.Integrity.Files;
using Praxis.Core.Integrity.Hashing;
using Praxis.Core.Integrity.Monitoring;
using Praxis.Infrastructure.Integrity.Baseline.Creation;
using Praxis.Infrastructure.Integrity.Baseline.Format;
using Praxis.Infrastructure.Integrity.Baseline.Format.Json;
using Praxis.Infrastructure.Integrity.Baseline.Format.Xml;
using Praxis.Infrastructure.Integrity.Baseline.Loading;
using Praxis.Infrastructure.Integrity.Files;
using Praxis.Infrastructure.Integrity.Hashing;
using Praxis.Infrastructure.Integrity.Monitoring;
using Praxis.Infrastructure.Integrity.Monitoring.Baseline;
using Praxis.Integrity;
using Praxis.Integrity.Application.Baseline;
using Praxis.Integrity.Application.Loading;
using Praxis.Integrity.Application.Monitoring;
using InfrastructureStorage = Praxis.Infrastructure.Integrity.Baseline.Storage;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers Praxis Integrity services with a dependency injection container.</summary>
public static class PraxisIntegrityServiceCollectionExtensions
{
	/// <summary>Registers the Integrity module and its built-in implementations.</summary>
	/// <param name="services">The service collection to add Integrity services to.</param>
	/// <returns>The service collection for chaining registrations.</returns>
	public static IServiceCollection AddPraxisIntegrity(this IServiceCollection services)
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

		services.TryAddTransient<IIntegrityService>(provider => new Praxis.Integrity.IntegrityService(
			provider.GetRequiredService<CreateBaselineUseCase>(),
			provider.GetRequiredService<LoadBaselineUseCase>(),
			provider.GetRequiredService<MonitorBaselineUseCase>()));

		return services;
	}
}
