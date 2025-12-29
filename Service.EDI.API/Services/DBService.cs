using Dapper;
using Oracle.ManagedDataAccess.Client;
using Service.EDI.API.Utilities;

namespace Service.EDI.API.Services
{
    public class DBService
    {
        private readonly string _connectionString;

        public DBService(string connectionName)
        {
            var configReader = new ConfigReader();
            _connectionString = configReader.GetConnectionString(connectionName);
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException($"Connection string '{connectionName}' not found.");
            }
        }

        public Customer GetApiCustomer(string key_no)
        {
            Customer result = new();

            string sSQL = @"
                SELECT 
                    CUST_KEY        AS customerKeyNo,
                    CUSTOMER_ID     AS customerId,
                    CUSTOMER_DESC   AS customerDesc,
                    REMARKS     AS remarks,
                    IN_DATE     AS inDate,
                    API_KEY     AS apiKey
                FROM 
                    WEBEDI.API_CUSTOMER A
                WHERE 
                    CUST_KEY = :P_CUST_KEY
            ";

            using (var objConn = new OracleConnection(_connectionString))
            {
                result = (Customer)objConn.Query<Customer>(sSQL, new { P_CUST_KEY = key_no }).SingleOrDefault();
            }

            return result;
        }
    }
}
