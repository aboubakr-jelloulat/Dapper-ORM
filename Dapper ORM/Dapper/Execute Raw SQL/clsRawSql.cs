using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;


namespace Dapper.Execute_Raw_SQL
{
    internal class clsRawSql
    {

        public static void RawSqlORM()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
                

            IDbConnection db = new SqlConnection(configuration.GetSection("constr").Value);

            var sql = "SELECT * FROM WALLETS";

            Console.WriteLine("---------------- using Dynamic Query -------------");
            var resultAsDynamic = db.Query(sql);


        }

    }
}
