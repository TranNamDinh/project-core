using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Casper.Library.FireBase.DependencyInjection;
using Casper.Library.Helpers.HttpClients;
using Casper.Library.Helpers.HttpClients.Models;
using Casper.Library.Localization;
using Casper.Library.RabbitMq;
using Casper.Library.Redis;
using Casper.Library.Services.Hosted;
using Casper.Library.SettingOptions;
using CP.Warranty.Application.Common.Behaviors;
using CP.Warranty.Application.Common.Middlewares;
using CP.Warranty.Infrastructure.DependencyInjection.Service;
using CP.Warranty.Job.Service;
using CP.Warranty.Persistence.Data;
using CP.Warranty.Persistence.Interceptors;
using CP.Warranty.Presentation.Configurations;
using CP.Warranty.Presentation.Job;
using CP.Warranty.Presentation.Middlewares;
using CP.Warranty.Presentation.Middlewares.Extensions;
using CP.Warranty.Service.Common.Models;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using RabbitMQ.Client;
using Scrutor;
using StackExchange.Redis;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Add Configuration to the container.
builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", true, true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
    .AddJsonFile("logconfigs.json", optional: true, reloadOnChange: true)
    .Build();

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new RouteTokenTransformerConvention(new LowercaseControllerTransformer()));
    options.Conventions.Insert(0, new RoutePrefixConvention("warranty-service/api/"));
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
})
.AddNewtonsoftJson(options =>
{
    //options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
    options.SerializerSettings.Converters.Add(new StringEnumConverter());
})
.ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = c =>
    {
        return new JsonResult(new
        {
            ErrorCode = "Validation",
            Errors = c.ModelState.Keys.SelectMany(key => c.ModelState[key].Errors.Select(x => new ValidationErrorModel(key, x.ErrorMessage))).ToList()
        })
        {
            StatusCode = 400
        };
        //BadRequestObjectResult
    };
});

// Add Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Giữ lại log bạn muốn
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.None);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.None);


builder.Services.AddMediatR(CP.Warranty.Application.AssemblyReference.Assembly);
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(HandleBehavior<,>));
builder.Services.AddScoped<UpdateAuditableEntitiesInterceptor>();
// Cấu hình backgroud job
RegisterJobExtention.AddJobServices(builder.Services);

#region redis

var config = builder.Configuration.GetSection("Redis").Get<RedisSettings>();
var configOptions = new ConfigurationOptions
{
    EndPoints = { config.Host! },
    Password = config.Password,
    Ssl = config.SSL,
    AbortOnConnectFail = config.AbortOnConnectFail,
    DefaultDatabase = config.DefaultDb,
    AllowAdmin = false,
    ConnectRetry = config.ConnectRetry
};
var multiplexer = ConnectionMultiplexer.Connect(configOptions);
builder.Services.AddSingleton<IDatabase>(x => multiplexer.GetDatabase());
builder.Services.AddSingleton<IRedisService, RedisService>();
#endregion

#region rabitmq
var rabbitSettings = builder.Configuration
    .GetSection("RabbitMQ")
    .Get<RabbitMqSettings>();

// Tạo factory từ config
var factory = new ConnectionFactory
{
    HostName = rabbitSettings.HostName,
    Port = rabbitSettings.Port,
    UserName = rabbitSettings.UserName,
    Password = rabbitSettings.Password,
    VirtualHost = rabbitSettings.VirtualHost,
    //DispatchConsumersAsync = true
};

// ⚡ Tạo connection duy nhất
var connection = await factory.CreateConnectionAsync();

// Đăng ký vào DI
builder.Services.AddSingleton<IConnection>(connection);
builder.Services.AddSingleton<IRabbitMqService, RabbitMqService>();
//builder.Services.AddRabbitMqMessaging(builder.Configuration);
#endregion

//firebase  
// Add PushNotification
builder.Services.AddPushNotification();

#region automapper
builder.Services.AddAutoMapper(typeof(CP.Warranty.Service.AssemblyReference).Assembly);
#endregion


#region fluent validation
builder.Services.AddValidatorsFromAssembly(
    CP.Warranty.Application.AssemblyReference.Assembly,
    includeInternalTypes: true);
#endregion
//

builder
    .Services
    .Scan(
        selector => selector
            .FromAssemblies(
                CP.Warranty.Infrastructure.AssemblyReference.Assembly,
                CP.Warranty.Persistence.AssemblyReference.Assembly,
                CP.Warranty.Service.AssemblyReference.Assembly)
            .AddClasses(false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

builder.Services.AddScoped<SyncUserService>();
// Add DbContext + Identity

#region DbContext

builder.Services.AddDbContext<SysDbReadContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbRead")));
builder.Services.AddDbContext<SysDbWriteContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbWrite"));
});

#endregion

#region Service
builder.Services.AddServices();
builder.Services.AddWebServicesExtension(builder.Configuration, builder.Environment);
#endregion

builder.Services.AddSwaggerGen(c =>
{
    //  c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
    // ignores api view swagger
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        List<string> apiIgnores = new List<string>()
        {
            "user-service/api/v1/permission/loadpermission",
            "user-service/api/v1/permission/synchronized"
        };
        return !apiIgnores.Contains(apiDesc.RelativePath.ToLower());
    });
    // Include XML comments
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();
#region API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;

    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddEndpointsApiExplorer();
#endregion
#region AddLocalization
builder.Services.AddLocalization();
builder.Services.AddScoped<JsonStringLocalizer>();
builder.Services.AddScoped<IStringLocalizer, JsonStringLocalizer>();
builder.Services.AddDistributedMemoryCache();
#endregion

#region cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", builder =>
    {
        builder
            .WithOrigins("http://localhost:4200",
            "https://localhost:4200",
            "http://localhost:4300",
            "https://localhost:4300",
            "https://warranty-dev2.casper-electric.com",
            "https://gateway-api-dev.casper-electric.com",
            "https://usermanagerment-dev.casper-electric.com") // Angular dev server
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // nếu bạn dùng cookie / signalR
    });
});
#endregion

#region
builder.Services.Configure<ApiClientOptions>(builder.Configuration.GetSection("ApiService"));
builder.Services.Configure<ServiceOptions>(builder.Configuration.GetSection("Service"));
builder.Services.Configure<AuditOptions>(builder.Configuration.GetSection("Audit"));
builder.Services.Configure<Casper.Library.SettingOptions.LocalizationOptions>(builder.Configuration.GetSection("Localization"));
#endregion

#region
builder.Services.AddHttpClient<IApiClientService, ApiClientService>();
builder.Services.AddHostedService<LocalizerService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
#endregion

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            results = report.Entries.Select(e => new
            {
                key = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description
            })
        };
        await context.Response.WriteAsJsonAsync(result);
    }
});

app.MapGet("/", (IConfiguration config) =>
{
    var setting = config["MySetting"];
    return $"Environment: {builder.Environment.EnvironmentName}, MySetting: {setting}";
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}
app.UseSwagger();
var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
app.UseSwaggerUI(
    c =>
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            c.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToLowerInvariant());
        }
    }
);
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<ErrorCustomizeHandlingMiddleware>();
app.UseMiddleware<JwtMiddleware>();
//app.UseMiddleware<AuthClientMiddleware>();
app.UseHttpsRedirection();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
app.Use((ctx, next) =>
{
    ctx.Request.Scheme = "https"; // ép tất cả request thành https
    return next();
});
app.UseCors("AllowAngular");   // phải đặt sau UseRouting

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// khi shutdown thì deregister
//app.Lifetime.ApplicationStopping.Register(() =>
//{
//    consulClient.Agent.ServiceDeregister(serviceId).Wait();
//});

app.Run();
