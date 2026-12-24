using Travel.Application.UseCases.SearchFlights;
using Travel.Application.UseCases.SearchHotels;
using Travel.Application.UseCases.SearchCars;
using Travel.Infrastructure;
using Travel.Application.Interfaces;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Providers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173")
    .AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddScoped<SearchFlightsHandler>();
builder.Services.AddScoped<SearchHotelsHandler>();
builder.Services.AddScoped<SearchCarsHandler>();
builder.Services.AddInfrastructure(builder.Configuration);

var flightsMode = builder.Configuration["Suppliers:Flights:Mode"] ?? "Mock";
if (flightsMode.Equals("Live", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddHttpClient<IFlightProvider, OagFlightProvider>();
else
    builder.Services.AddSingleton<IFlightProvider, MockFlightProvider>();

builder.Services.AddHttpClient<IOrchestratorClient, HttpOrchestratorClient>()
    .AddStandardResilienceHandler();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", ts = DateTime.UtcNow }));
app.Run();
