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
            SqlConnection conn = null;
            SqlCommand cmd = null;
            SqlDataAdapter adapter = null;

            try
            {
                conn = GetConnection();
                cmd = new SqlCommand(query, conn);

                if (parameters != null)
				{
					cmd.Parameters.AddRange(parameters);
				}
   
                adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            finally
            {
                if (adapter != null) adapter.Dispose();
                if (cmd != null) cmd.Dispose();
                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }

            return dt;
        }
    }
}
