using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using eCommerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Core;

public static class DependencyInjection

{
  /// <summary>
  /// Adds core services to the service collection.The service collection to add core services to.The same service collection so that calls can be chained.
  /// </summary>
  /// <param name="services"></param>
  /// <param name="configuration"></param>
  /// <returns></returns>
  public static IServiceCollection AddCore(this IServiceCollection services)
  {
    services.AddTransient<IUsersService,UsersService>();

    services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

    return services;
  }
}

