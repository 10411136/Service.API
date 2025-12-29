using Service.EDI.API.Utilities;

namespace Service.EDI.API.Dao
{
    public class ApiDao
    {
        static ConfigReader configReader = new ConfigReader();
        static string? myConnectionString = configReader.GetConnectionString("DefaultConnection");

        public string getConnectionString() {
            return myConnectionString;
        }
    }
}
