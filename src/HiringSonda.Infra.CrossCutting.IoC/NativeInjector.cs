using HiringSonda.Domain.UserAggregate;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HiringSonda.Application.Person.Services;
using Microsoft.Data.SqlClient;
using HiringSonda.Infra.Data;
using Microsoft.EntityFrameworkCore;
using EFCoreSecondLevelCacheInterceptor;


namespace HiringSonda.Infra.Repository
{
    public static class NativeInjector
    {

        public static void AddLocalServices(this IServiceCollection services, IConfiguration configuration)
        {

            #region Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            #endregion

            #region Services
            services.AddScoped<IUserService, UserService>();
            #endregion
        }

    }
}
