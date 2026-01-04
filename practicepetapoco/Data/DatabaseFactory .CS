using PetaPoco;
using practicepetapoco.Data.Interface;

namespace practicepetapoco.Data
{
    public class DatabaseFactory : IDatabaseFactory
    {
        private readonly IConfiguration _configuration;

        public DatabaseFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Database Create()
        {
            return new Database(_configuration.GetConnectionString("MySql"), "MySqlConnector");
        }
    }
}
