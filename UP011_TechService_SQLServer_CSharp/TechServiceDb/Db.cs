using System.Configuration;
using Microsoft.Data.SqlClient;
namespace TechServiceDb;
internal static class Db
{
    public static SqlConnection Open()
    {
        string cs = ConfigurationManager.ConnectionStrings["TechServiceDb"]?.ConnectionString
            ?? throw new InvalidOperationException("Не найдена строка подключения TechServiceDb.");
        var cn = new SqlConnection(cs);
        cn.Open();
        return cn;
    }
}
