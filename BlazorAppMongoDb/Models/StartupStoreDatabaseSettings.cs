namespace BlazorAppMongoDb.Models
{
    public class StartupStoreDatabaseSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string Startup_logCollectionName { get; set; } = null!;
    }
}
