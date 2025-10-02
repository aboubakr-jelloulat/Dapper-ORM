using Dapper.Execute_Raw_SQL;
using Microsoft.Extensions.Configuration;

namespace DapperORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            clsRawSql.RawSqlORM();


            Console.ReadLine();
        }
    }
}
