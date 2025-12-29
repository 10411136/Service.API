namespace Service.EDI.API.Utilities
{
    public class ConfigReader
    {
        private readonly IConfiguration _configuration;

        public ConfigReader()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            _configuration = builder.Build();
        }

        public string? GetConnectionString(string name)
        {
            return _configuration.GetConnectionString(name);
        }

        public string? GetFolderPath(string path)
        {
            return _configuration["FolderPath:" + path];
        }
    }
}
