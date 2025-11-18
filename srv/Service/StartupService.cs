using device_warden_srv.Repository;
using device_warden.Interface;
using device_warden.Interface.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace device_warden_srv.Service;

public class StartupService
{
    public static void Init(WebApplicationBuilder builder, IConfigurationRoot conf)
    {
        IServiceCollection Services = builder.Services;

        InitServices(Services);
        InitRepositories(Services);
        SetupCors(Services);
        SetupAuth(Services, conf);
    }

    private static void SetupAuth(IServiceCollection services, IConfigurationRoot conf)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
            {
                o.Authority = conf["KEYCLOAK:DOCKER_RELAM_URL"];
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false
                };
                o.MetadataAddress = conf["KEYCLOAK:METADATA_ADDRESS"]!;

                o.RequireHttpsMetadata = false;

                o.TokenValidationParameters.ValidIssuers = new[]
                {
                    conf["KEYCLOAK:DOCKER_RELAM_URL"],
                    conf["KEYCLOAK:VALID_ISSUER"],
                };
            });
    }

    private static void InitServices(IServiceCollection Services)
    {
        Services.AddScoped<IDeviceService, DeviceService>();
        Services.AddScoped<IRemoteProtocolService, RemoteProtocolService>();
        Services.AddScoped<IOsService, OsService>();
        Services.AddScoped<IDeviceTypeService, DeviceTypeService>();
        Services.AddScoped<IApplicationTypeService, ApplicationTypeService>();
        Services.AddScoped<IDeviceRemoteProtocolService, DeviceRemoteProtocolService>();
        Services.AddScoped<IDeviceApplicationTypeService, DeviceApplicationTypeService>();
        Services.AddScoped<ICryptoSecurityService, CryptoSecurityService>();
        Services.AddScoped<IShortcutService, ShortcutService>();
    }

    private static void InitRepositories(IServiceCollection Services)
    {
        Services.AddScoped<IDeviceRepository, DeviceRepository>();
        Services.AddScoped<IRemoteProtocolRepository, RemoteProtocolRepository>();
        Services.AddScoped<IDeviceTypeRepository, DeviceTypeRepository>();
        Services.AddScoped<IOsRepository, OsRepository>();
        Services.AddScoped<IDriverRepository, DriverRepository>();
        Services.AddScoped<IApplicationTypeRepository, ApplicationTypeRepository>();
        Services.AddScoped<IDeviceRemoteProtocolRepository, DeviceRemoteProtocolRepository>();
        Services.AddScoped<IDeviceApplicationTypeRepository, DeviceApplicationTypeRepository>();
    }

    private static void SetupCors(IServiceCollection Services)
    {
        Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                {
                    policy //
                        .AllowAnyHeader() //
                        .AllowAnyOrigin() //
                        .AllowAnyMethod();
                });
        });
    }


}