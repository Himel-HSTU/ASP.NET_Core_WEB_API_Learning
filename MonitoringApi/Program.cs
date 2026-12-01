using MonitoringApi.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using WatchDog;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

//builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHealthChecks()
    .AddCheck<RandomHealthChecks>("Overall Health Check")
    .AddCheck<DBHealthChecks>("Database Health Check");

// In this way when we have multiple health checks, we can add them with different names to identify which one is failing or degraded.
// Otherwise this will take the worst case and show only that.
// Example : If we have 3 health checks and 2 of them are healthy and 1 is degraded, then the overall health check will be degraded. But if we add them with different names, then we can see which one is degraded and which one is healthy.

builder.Services.AddWatchDogServices();

builder.Services.AddHealthChecksUI(opt =>
{
    opt.AddHealthCheckEndpoint("Overall Health Check", "/health");
    opt.AddHealthCheckEndpoint("Database Health Check", "/health");
    opt.SetEvaluationTimeInSeconds(5); //time in seconds between check
    // normally industry standard is 1 minute but for demo purpose to see changes instant we will keep it 5 seconds
    opt.SetMinimumSecondsBetweenFailureNotifications(10); //time in seconds between failure notifications
    // Whenever a health check fails or Unhealthy, it will send a notification after 10 seconds. Industry standard is 5-10 minutes,cz we need time to debug and react,otherwise databse will be flooded with notifications... But for demo purpose to see changes instant we will keep it 10 seconds
}).AddInMemoryStorage(); // we can use any storage provider like SQL Server, PostgreSQL, MySQL, etc. but for demo purpose we will use InMemoryStorage, On every restart of the application, the health check history will be lost.

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{ 
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.MapHealthChecksUI();
app.UseWatchDog(opts =>
{
    opts.WatchPageUsername = app.Configuration.GetValue<string>("WatchDog:UserName");
    opts.WatchPagePassword = app.Configuration.GetValue<string>("WatchDog:Password");
    opts.Blacklist = "health";
});
app.Run();


// Xabaril HealthChecks: A collection of ready-made health checks for databases, Redis, external APIs, etc.
// Useful for monitoring application dependencies, dashboards, notifications, and production health monitoring.
// https://github.com/Xabaril/AspNetCore.Diagnostics.HealthChecks

// WatchDog: Monitors and records application activity, HTTP requests, responses, and exceptions.
// Useful for investigating production issues through a web-based logging dashboard.
// https://github.com/IzyPro/WatchDog

// Xabaril HealthChecks: Checks the health of API and its dependencies, helping detect issues when something goes wrong with api.
// WatchDog: Works like CCTV for my application, recording user requests and application activity for future debugging when users face issues. Example: If a user reports an issue, I can check the Get,Post,Delete blah blah logs to see what happened and fix it.


/* HEALTH CHECKS UI SETUP
// 1. Install NuGet packages:
//    - AspNetCore.HealthChecks.SqlServer
//    - AspNetCore.HealthChecks.UI
//    - AspNetCore.HealthChecks.UI.Client

// 2. Register health checks (SQL Server connectivity in this example or anything else).
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("Default"));
    .AddCheck<RandomHealthChecks>("Overall Health Check")
    .AddCheck<DBHealthChecks>("Database Health Check");

// 3. Register Health Checks UI and configure monitoring interval.
builder.Services.AddHealthChecksUI(opt =>
{
    opt.AddHealthCheckEndpoint("Overall Health Check", "/health");
    opt.SetEvaluationTimeInSeconds(5); // Check every 5 seconds.
    opt.SetMinimumSecondsBetweenFailureNotifications(10);
})
.AddInMemoryStorage(); // Stores monitoring history in memory (lost on restart).

// 4. Map endpoints after app.Build().

// Health check API endpoint (returns health status in JSON).
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
}).AllowAnonymous();

// Visual Health Checks dashboard.
app.MapHealthChecksUI().AllowAnonymous();

// 5. Access:
//    /health          -> Health check API
//    /healthchecks-ui -> Visual dashboard

// IMPORTANT:
// If using Authorization FallbackPolicy (authentication required by default),
// add .AllowAnonymous() to both endpoints to access them without authentication.

// Required namespaces:
// using Microsoft.AspNetCore.Diagnostics.HealthChecks;
// using HealthChecks.UI.Client;
*/
