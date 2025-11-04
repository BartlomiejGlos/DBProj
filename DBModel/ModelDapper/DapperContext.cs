using Microsoft.Data.SqlClient;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModel.ModelDapper
{
    public class DapperDbContext
    {
        readonly string _connectionString;
        public DapperDbContext()
        {
            _connectionString = @"Server=tcp:tdcnkpbarek.database.windows.net,1433;
                                 Initial Catalog=ItemsDb;
                                 Persist Security Info=False;
                                 User ID=nightooi;Password=ILSpy7474;
                                 MultipleActiveResultSets=False;
                                 Encrypt=True;
                                 TrustServerCertificate=False;
                                 Connection Timeout=30;";
        }
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}

