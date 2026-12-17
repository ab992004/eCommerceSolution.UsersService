using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class DependencyInjection

{
  /// <summary>
  /// Adds infrastructure services to the service collection.The service collection to add infrastructure services to.The same service collection so that calls can be chained.
  /// </summary>
  /// <param name="services"></param>
  /// <param name="configuration"></param>
  /// <returns></returns>
  public static IServiceCollection AddInfrastructure(this IServiceCollection services)
  {
    services.AddTransient<IUsersRepository, UsersRepositories>();
    services.AddTransient<DapperDbContext>();
    return services;
  }
}

