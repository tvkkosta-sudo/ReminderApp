using System.Data;
using System.Data.SqlClient;

namespace ReminderApp
{
    public static class Db
    {
        public static string ConnectionString =
            @"Data Source=LUCTROX\SQLEXPRESS;Initial Catalog=ReuRequests;Integrated Security=True;TrustServerCertificate=True;";

        public static DataTable Query(string sql)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void Exec(string sql)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}