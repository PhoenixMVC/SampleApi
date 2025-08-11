using System;

namespace Phoenix.WebFramework.Api
{
    public static class ServiceLocator
    {
        public static IServiceProvider Instance { get; private set; }

        public static void SetLocatorProvider(IServiceProvider serviceProvider)
        {
            Instance = serviceProvider;
        }
    }
}
