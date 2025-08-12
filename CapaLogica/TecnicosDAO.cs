using System.Data;
using System.Data.SqlClient;
using PGESAVI.CapaLogica;

namespace PGESAVI.CapaDatos
{
    public class TecnicosDAO
    {
        public static DataTable ObtenerTodos() =>
            Conexion.EjecutarDataTable("SELECT * FROM Tecnicos");

        public static DataTable ObtenerPorID(int id)
        {
            SqlParameter[] p = { new SqlParameter("@TecnicoID", id) };
            return Conexion.EjecutarDataTable("SELECT * FROM Tecnicos WHERE TecnicoID=@TecnicoID", p);
        }

        public static int Insertar(string nombre, string especialidad)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@Nombre", nombre),
                new SqlParameter("@Especialidad", especialidad)
            };
            return Conexion.EjecutarNonQuery("INSERT INTO Tecnicos (Nombre,Especialidad) VALUES (@Nombre,@Especialidad)", p);
        }

        public static int Actualizar(int id, string nombre, string especialidad)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@TecnicoID", id),
                new SqlParameter("@Nombre", nombre),
                new SqlParameter("@Especialidad", especialidad)
            };
            return Conexion.EjecutarNonQuery("UPDATE Tecnicos SET Nombre=@Nombre,Especialidad=@Especialidad WHERE TecnicoID=@TecnicoID", p);
        }

        public static int Eliminar(int id)
        {
            SqlParameter[] p = { new SqlParameter("@TecnicoID", id) };
            return Conexion.EjecutarNonQuery("DELETE FROM Tecnicos WHERE TecnicoID=@TecnicoID", p);
        }
    }
}
