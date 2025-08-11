using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Phoenix.WebFramework.Api;
using System;
using System.Linq;
using System.Reflection;

namespace Phoenix.WebFramework.CustomMapping
{
    public static class AutoMapperConfiguration
    {
        public static IServiceCollection AddCustomAutoMapper(this IServiceCollection services, params Assembly[] assemblies)
        {
            services.AddAutoMapper(cfg =>
            {
                // Ignore سراسری فیلدهای حساس
                cfg.ShouldMapProperty = p =>
                {
                    var name = p.Name.ToLower();
                    if (name.Contains("password") || name.Contains("token") || name.Contains("secret"))
                        return false;
                    return true;
                };

                var allTypes = assemblies.SelectMany(a => a.GetExportedTypes()).ToArray();

                // اضافه کردن پروفایل‌های Hand-Coded
                var profiles = allTypes
                    .Where(t => typeof(Profile).IsAssignableFrom(t) && !t.IsAbstract)
                    .ToList();

                foreach (var profile in profiles)
                    cfg.AddProfile(profile);

                // اضافه کردن پروفایل‌های Dynamic از IHaveCustomMapping
                var customMappingTypes = allTypes
                    .Where(t => typeof(IHaveCustomMapping).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
                    .ToList();

                foreach (var type in customMappingTypes)
                {
                    var instance = Activator.CreateInstance(type) as IHaveCustomMapping;
                    if (instance != null)
                    {
                        var profile = new DynamicProfile(type.FullName, instance);
                        cfg.AddProfile(profile);
                    }
                }
            }, assemblies);

            // ست کردن ServiceLocator بعد از Build
            services.AddSingleton<IStartupFilter>(new AutoMapperStartupFilter());

            return services;
        }
    }

    public class DynamicProfile : Profile
    {
        public DynamicProfile(string profileName, IHaveCustomMapping mappingInstance) : base(profileName)
        {
            mappingInstance.CreateMappings(this);
        }
    }

    public class AutoMapperStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return app =>
            {
                ServiceLocator.SetLocatorProvider(app.ApplicationServices);
                next(app);
            };
        }
    }
}
