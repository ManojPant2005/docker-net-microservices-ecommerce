using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ProductService.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplication(this IServiceCollection services)
		{
			var assembly = typeof(DependencyInjection).Assembly;

			// Register handlers for commands and queries
			var handlerTypes = assembly.GetTypes()
				.Where(t => t is { IsClass: true, IsAbstract: false })
				.SelectMany(t => t.GetInterfaces()
					.Where(i => i.IsGenericType &&
						(i.GetGenericTypeDefinition() == typeof(Abstractions.ICommandHandler<,>) ||
						 i.GetGenericTypeDefinition() == typeof(Abstractions.IQueryHandler<,>)))
					.Select(i => (Service: i, Impl: t)));

			foreach (var (service, impl) in handlerTypes)
				services.AddScoped(service, impl);

			services.AddValidatorsFromAssembly(assembly);
			return services;
		}
	}
}