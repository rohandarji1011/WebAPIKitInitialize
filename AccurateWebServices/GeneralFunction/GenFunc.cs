using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PSoft_API.GeneralFunction
{
    public static class GenFunc
    {
        private static string conStr = ConfigurationManager.ConnectionStrings["Sql_Con"].ConnectionString;

        public static DataTable GenTableLoadFunction(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}