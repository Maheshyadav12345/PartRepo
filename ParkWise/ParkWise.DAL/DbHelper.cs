using System;
using System.Data;
using System.Data.SqlClient;

namespace ParkWise.DAL
{
    /// <summary>Small ADO.NET helpers. Every value reaches SQL Server through a SqlParameter (no string concatenation).</summary>
    internal static class DbHelper
    {
        public static SqlCommand Cmd(SqlConnection con, string sql, SqlTransaction tx = null,
                                     CommandType type = CommandType.Text)
        {
            var cmd = new SqlCommand(sql, con, tx);
            cmd.CommandType = type;
            return cmd;
        }

        public static SqlCommand With(this SqlCommand cmd, string name, SqlDbType type, object value)
        {
            SqlParameter p = cmd.Parameters.Add(name, type);
            p.Value = value ?? DBNull.Value;
            return cmd;
        }

        public static DataTable Query(DbConnectionFactory factory, string sql, Action<SqlCommand> bind = null,
                                      CommandType type = CommandType.Text)
        {
            var table = new DataTable();
            using (SqlConnection con = factory.CreateConnection())
            using (SqlCommand cmd = Cmd(con, sql, null, type))
            {
                if (bind != null) bind(cmd);
                using (var adapter = new SqlDataAdapter(cmd)) adapter.Fill(table);
            }
            return table;
        }

        public static int NonQuery(DbConnectionFactory factory, string sql, Action<SqlCommand> bind = null)
        {
            using (SqlConnection con = factory.CreateConnection())
            using (SqlCommand cmd = Cmd(con, sql))
            {
                if (bind != null) bind(cmd);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(DbConnectionFactory factory, string sql, Action<SqlCommand> bind = null)
        {
            using (SqlConnection con = factory.CreateConnection())
            using (SqlCommand cmd = Cmd(con, sql))
            {
                if (bind != null) bind(cmd);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static bool IsDuplicateKey(SqlException ex)
        {
            return ex.Number == 2627 || ex.Number == 2601;
        }
    }
}
