using System;
using System.Data;
using System.Data.SqlClient;

namespace ShopManagementSystem
{
    public class DataAccess
    {
        private readonly string ConnStr;

        public DataAccess()
        {
            ConnStr = @"Server=.\SQLEXPRESS;Database=ShopManagementDB;User Id=sa;Password=symon;";
        }

        public SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(ConnStr);
            conn.Open();
            return conn;
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
    }
}
