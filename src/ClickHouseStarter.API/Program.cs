var builder = WebApplication.CreateBuilder(args);

// Expected environment variables:
// - CLICKHOUSE_HOST
// - CLICKHOUSE_PORT
// - CLICKHOUSE_DATABASE
// - CLICKHOUSE USERNAME
// - CLICKHOUSE_PASSWORD
builder.Configuration.AddEnvironmentVariables();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

