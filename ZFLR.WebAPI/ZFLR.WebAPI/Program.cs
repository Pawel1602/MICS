using Microsoft.AspNetCore.Authentication.Negotiate;
using ZFLR.BLL;
using ZFLR.WebAPI.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#region Configure logging
builder.Configuration.AddJsonFile($"appsettings.{builder.Configuration.GetValue<string>(AppSettingsKeys.APPSETTINGS_FILE)}.json");
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");

#endregion

builder.Services.AddTransient<IWorkflowService, WorkflowService>();

builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
   .AddNegotiate();

builder.Services.AddAuthorization(options =>
{
    // By default, all incoming requests will be authorized according to the default policy.
    options.FallbackPolicy = options.DefaultPolicy;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
