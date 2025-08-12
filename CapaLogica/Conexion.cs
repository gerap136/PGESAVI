using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace PGESAVI.CapaLogica
{
    public static class Conexion
    {
        private static readonly string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }

        public static int EjecutarNonQuery(string query, SqlParameter[] parametros = null, CommandType tipo = CommandType.Text)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = tipo;
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable EjecutarDataTable(string query, SqlParameter[] parametros = null, CommandType tipo = CommandType.Text)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = tipo;
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static SqlDataReader EjecutarDataReader(string query, SqlParameter[] parametros = null, CommandType tipo = CommandType.Text)
        {
            SqlConnection conn = ObtenerConexion();
            SqlCommand cmd = new SqlCommand(query, conn)
            {
                CommandType = tipo
            };
            if (parametros != null)
                cmd.Parameters.AddRange(parametros);
            conn.Open();
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
    }
}
