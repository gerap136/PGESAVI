using PGESAVI.CapaLogica;
using System;
using System.Data;
using System.Data.SqlClient;

namespace PGESAVI.CapaDatos
{
    public class EquiposDAO
    {
        public static DataTable ObtenerTodos() =>
            Conexion.EjecutarDataTable("SELECT * FROM Equipos");

        public static DataTable ObtenerPorID(int id)
        {
            SqlParameter[] p = { new SqlParameter("@EquipoID", id) };
            return Conexion.EjecutarDataTable("SELECT * FROM Equipos WHERE EquipoID=@EquipoID", p);
        }

        public static int Insertar(string tipo, string modelo, int usuarioID)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@TipoEquipo", tipo),
                new SqlParameter("@Modelo", modelo),
                new SqlParameter("@UsuarioID", usuarioID)
            };
            return Conexion.EjecutarNonQuery("INSERT INTO Equipos (TipoEquipo,Modelo,UsuarioID) VALUES (@TipoEquipo,@Modelo,@UsuarioID)", p);
        }

        public static int Actualizar(int id, string tipo, string modelo, int usuarioID)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@EquipoID", id),
                new SqlParameter("@TipoEquipo", tipo),
                new SqlParameter("@Modelo", modelo),
                new SqlParameter("@UsuarioID", usuarioID)
            };
            return Conexion.EjecutarNonQuery("UPDATE Equipos SET TipoEquipo=@TipoEquipo,Modelo=@Modelo,UsuarioID=@UsuarioID WHERE EquipoID=@EquipoID", p);
        }

        public int Eliminar(int id)
        {
            // Obtener cadena de conexión desde web.config
            string cadena = System.Configuration.ConfigurationManager
            .ConnectionStrings["conexion"].ConnectionString;


            // Verificar si hay reparaciones asociadas
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmdCheck = new SqlCommand(
                    "SELECT COUNT(*) FROM Reparaciones WHERE EquipoID = @id", conn);
                cmdCheck.Parameters.AddWithValue("@id", id);

                int count = (int)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    throw new InvalidOperationException("No se puede eliminar el equipo porque tiene reparaciones registradas.");
                }
            }

            // Eliminar el equipo si no tiene reparaciones
            string query = "DELETE FROM Equipos WHERE EquipoID = @id";
            SqlParameter[] parametros = new SqlParameter[]
            {
        new SqlParameter("@id", id)
            };

            // Llamamos al método estático de tu clase Conexion
            return Conexion.EjecutarNonQuery(query, parametros, CommandType.Text);
        }



    }
}
