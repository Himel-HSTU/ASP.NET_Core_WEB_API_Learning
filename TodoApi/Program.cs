using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using HealthChecks.UI.Client;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthorization(opts=>
{
    // This will make sure that all endpoints require authentication unless explicitly specified not to require authentication. like the [AllowAnonymous] attribute on the controller or action method.
    opts.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
}
);

builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("Default") );

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration.GetValue<string>("Authentication:Issuer"),
            ValidAudience = builder.Configuration.GetValue<string>("Authentication:Audience"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration.GetValue<string>("Authentication:SecretKey")))
        };
    });

builder.Services.AddHealthChecksUI(opt => {     
    opt.AddHealthCheckEndpoint("Overall Health Check", "/health");
    opt.SetEvaluationTimeInSeconds(5);
    opt.SetMinimumSecondsBetweenFailureNotifications(10); 
}).AddInMemoryStorage();

var app = builder.Build();

// Configure the HTTP request pipeline.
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

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
}).AllowAnonymous();

app.MapHealthChecksUI().AllowAnonymous();

app.Run();


// JWT BEARER AUTHENTICATION
// - AddAuthentication("Bearer") sets the default authentication scheme.
// - AddJwtBearer() registers the JWT handler to extract and validate incoming JWTs.
// - TokenValidationParameters defines what must be checked:
//
//   ValidateIssuer            -> Check who issued the token.
//   ValidateAudience          -> Check whether the token is intended for our API.
//   ValidateIssuerSigningKey  -> Verify the token's signature.
//
//   ValidIssuer               -> Expected issuer (from User Secrets).
//   ValidAudience             -> Expected audience (from User Secrets).
//   IssuerSigningKey          -> Secret key used to verify the JWT signature.
//
// IMPORTANT:
// Use the same Issuer, Audience and SecretKey used when generating the JWT.
// Client sends the token in the HTTP header:
// Authorization: Bearer <JWT_TOKEN>




/* HEALTH CHECKS UI SETUP

1. Install NuGet packages:
   - AspNetCore.HealthChecks.SqlServer
   - AspNetCore.HealthChecks.UI
   - AspNetCore.HealthChecks.UI.Client

2. Register health checks:
   - AddHealthChecks()
   - AddSqlServer() / AddCheck<T>() for custom checks.

3. Register Health Checks UI:
   - AddHealthChecksUI()
   - AddHealthCheckEndpoint() to monitor /health.
   - SetEvaluationTimeInSeconds() to set check interval.
   - AddInMemoryStorage() to store monitoring history.

4. Map endpoints after app.Build():
   - MapHealthChecks("/health") -> Health status API.
   - MapHealthChecksUI() -> Visual dashboard.

5. Access:
   - /health          -> Health status (JSON)
   - /healthchecks-ui -> Dashboard

6. If using Authorization FallbackPolicy:
   - Add .AllowAnonymous() to both endpoints.

*/
