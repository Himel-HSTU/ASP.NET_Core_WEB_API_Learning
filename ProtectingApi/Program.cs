using AspNetCoreRateLimit;
using ProtectingApi.StartupConfig;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddResponseCaching(); 

builder.Services.AddMemoryCache();  

builder.AddRateLimitServices(); // This method is defined in ServicesConfig.cs and adds the required services for rate limiting.

//builder.Services.Configure<IpRateLimitOptions>(
//    builder.Configuration.GetSection("IpRateLimiting")); 

//builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>(); 

//builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>(); 

//builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>(); 

//builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>(); 

//builder.Services.AddInMemoryRateLimiting(); 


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

app.UseResponseCaching();

app.UseAuthorization();

app.MapControllers();

app.UseIpRateLimiting(); // This middleware enforces the rate limiting rules defined in appsettings.json.

app.Run();




/*
 * RATE LIMITING CONFIGURATION
 *
 * Rate limiting controls how frequently clients (IP addresses)
 * can send requests to our API.
 *
 * Required services:
 *
 * 1. AddMemoryCache()
 *    Provides in-memory storage for caching data.
 *
 * 2. Configure<IpRateLimitOptions>()
 *    Loads rate-limiting settings from appsettings.json.
 *
 * 3. AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>()
 *    Stores IP rate-limiting policies in memory.
 *
 * 4. AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>()
 *    Tracks the number of requests made by each IP address.
 *
 * 5. AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>()
 *    Provides the configuration required by the rate-limiting middleware.
 *
 * 6. AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>()
 *    Handles concurrent requests safely when updating rate-limit counters.
 *
 * 7. AddInMemoryRateLimiting()
 *    Registers the rate-limiting services required by the package.
 *
 * NOTE:
 * This configuration uses in-memory storage.
 * Rate limits are maintained separately on each server instance.
 * For multiple servers sharing the same limits, use distributed storage
 * such as Redis.
 */
