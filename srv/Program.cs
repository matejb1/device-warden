using device_warden_srv.Data;
using device_warden_srv.Service;
using device_warden.Utils;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

IConfigurationRoot cfg = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();


builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseNpgsql(cfg.GetConnectionString("DB_CONNECTION")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(props =>
    {
        props.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
        props.IgnoreObsoleteActions();
        props.IgnoreObsoleteProperties();
    }
);

StartupService.Init(builder, cfg);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<GlobalRoutePrefixMiddleware>("/api");
app.UsePathBase(new PathString("/api"));

app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // app.MapOpenApi();
}

app.UseCors();

app.MapControllers();
app.UseHttpsRedirection();

app.Run();
