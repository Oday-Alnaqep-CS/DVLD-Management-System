using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DVLD_DataAccess
{
    public class clsDataConnectionSettings
    {

        public static string ConnectionString = @"Server=.\MYSQLSERVER1; Database=DVLD_DBM; User Id=app_admin; Password=Optimistic; TrustServerCertificate=True;";
    }

}

