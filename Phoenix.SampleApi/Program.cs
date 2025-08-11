using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using ElmahCore.Mvc;
using NLog.Web;
using Phoenix.Common;
using Phoenix.WebFramework.Api;
using Phoenix.WebFramework.Configuration;
using Phoenix.WebFramework.CustomMapping;
using Phoenix.WebFramework.Middlewares;

var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();
try
{
    logger.Info("شروع برنامه");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.AddServices();
    });
    // اضافه کردن AutoMapper با اسکن اسمبلی
    builder.Services.AddCustomAutoMapper(typeof(Program).Assembly);

    var siteSettings = builder.Configuration
                              .GetSection("SiteSettings")
                              .Get<SiteSettings>();

    builder.Services.Configure<SiteSettings>(builder.Configuration.GetSection("SiteSettings"));

    builder.Logging.ClearProviders();
    builder.Host.UseNLog();


    builder.Services.AddControllers();

    //builder.Services.AddDbContext<ApplicationDbContext>(options =>
    //{
    //    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    //});


    builder.Services.AddDbContext(builder.Configuration);

    builder.Services.AddCustomIdentity(siteSettings.IdentitySettings);

    //builder.Services.AddMvc(options =>
    //{
    //    options.Filters.Add(new AuthorizeFilter());
    //});
    builder.Services.AddMinimalMvc();
    //builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
    //builder.Services.AddScoped<IUserRepository, UserRepository>();
    //builder.Services.AddScoped<IJwtService, JwtService>();

    builder.Services.AddJwtAuthentication(siteSettings.JwtSettings);

    builder.Services.AddEndpointsApiExplorer();
    // Swagger + Versioning Filter
    builder.Services.AddSwaggerGen(c =>
    {
        c.OperationFilter<ApiVersioningOperationFilter>();
    });

    // اضافه کردن API Versioning جدید
     builder.Services.AddCustomApiVersioning();

    //// -------------------- API VERSIONING --------------------
    //builder.Services
    // .AddApiVersioning(options =>
    // {
    //     options.DefaultApiVersion = new ApiVersion(1, 0);
    //     options.AssumeDefaultVersionWhenUnspecified = true;
    //     options.ReportApiVersions = true;
    //     options.ApiVersionReader = ApiVersionReader.Combine(
    //         new UrlSegmentApiVersionReader(),
    //         new QueryStringApiVersionReader("api-version"),
    //         new HeaderApiVersionReader("x-api-version")
    //     );
    // })
    // .AddApiExplorer(options =>
    // {
    //     options.GroupNameFormat = "'v'VVV";  // v1, v1.1, ...
    //     options.SubstituteApiVersionInUrl = true;
    // });


    //builder.Services.AddElmah<SqlErrorLog>(options =>
    //{
    //    options.Path = "elmah";
    //    options.ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    //    options.OnPermissionCheck = context => true; // اجازه ورود همه، قابل تغییر
    //});

    builder.Services.AddElmah(builder.Configuration, siteSettings);



    var app = builder.Build();

    app.UseCustomExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant()
                );
            }
        });
    }

    app.UseElmah();

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "برنامه به دلیل خطا متوقف شد");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
