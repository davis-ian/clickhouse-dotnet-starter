namespace ClickHouseStarter.Api.Infrastructure;

public sealed class ClickHouseConnectionFactory
{


   private const string ClickHouseHostKey = "CLICKHOUSE_HOST";
   private const string ClickHousePortKey = "CLICKHOUSE_PORT";
   private const string ClickHouseUserName = "CLICKHOUSE_USERNAME";
   private const string ClickHousePassword = "CLICKHOUSE_PASSWORD";
   private const string ClickHouseDatabase = "CLICKHOUSE_DATABASE";

   public ClickHouseConnectionFactory(IConfiguration configuration)
   {
      var host = GetRequiredValue(configuration, ClickHouseHostKey);
      var database = GetRequiredValue(configuration, ClickHouseDatabase);
      var username = GetRequiredValue(configuration, ClickHouseUserName);
      var portValue = GetRequiredValue(configuration, ClickHousePortKey);

      if (!int.TryParse(portValue, out var port) || port <= 0)
      {
         throw new InvalidOperationException(
            $"Invalid configuration value for {ClickHousePortKey}: {portValue}. Expected a positive integer.");
      }
      
      // Password can be empty for local dev, but the key should still exist
      var password = configuration[ClickHousePassword];
      if (password == null)
      {
         throw new InvalidOperationException($"Missing required configuration value: {ClickHousePassword}");
      }
      
      _connectionString=$"Host={host};Port={port};Database={database};Username={username};Password={password};Compress=True";
   }
   
   public async Task<ClickHouseConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)

   private static string GetRequiredValue(IConfiguration configuration, string key)
   {
      var value = configuration[key];
      if (string.IsNullOrWhiteSpace(value))
      {
         throw new InvalidOperationException($"Missing required configuration value: {key}");
      }
      return value;
   }
}