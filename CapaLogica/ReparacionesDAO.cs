using PGESAVI.CapaLogica;
using System.Data.SqlClient;

namespace PGESAVI.CapaDatos
{
    public class ReparacionesDAO
    {
        public static System.Data.DataTable ObtenerTodos() =>
            Conexion.EjecutarDataTable("SELECT * FROM Reparaciones");

        public static System.Data.DataTable ObtenerPorID(int id)
        {
            SqlParameter[] p = { new SqlParameter("@ReparacionID", id) };
            return Conexion.EjecutarDataTable("SELECT * FROM Reparaciones WHERE ReparacionID=@ReparacionID", p);
        }

        public static int Insertar(int equipoID, string fecha, string estado)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@EquipoID", equipoID),
                new SqlParameter("@FechaSolicitud", fecha),
                new SqlParameter("@Estado", estado)
            };
            return Conexion.EjecutarNonQuery("INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado) VALUES (@EquipoID, @FechaSolicitud, @Estado)", p);
        }

        public static int Actualizar(int id, int equipoID, string fecha, string estado)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@ReparacionID", id),
                new SqlParameter("@EquipoID", equipoID),
                new SqlParameter("@FechaSolicitud", fecha),
                new SqlParameter("@Estado", estado)
            };
            return Conexion.EjecutarNonQuery("UPDATE Reparaciones SET EquipoID=@EquipoID, FechaSolicitud=@FechaSolicitud, Estado=@Estado WHERE ReparacionID=@ReparacionID", p);
        }

        // Método para que solo el técnico actualice el estado
        public static int ActualizarEstado(int id, string estado)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@ReparacionID", id),
                new SqlParameter("@Estado", estado)
            };
            return Conexion.EjecutarNonQuery("UPDATE Reparaciones SET Estado=@Estado WHERE ReparacionID=@ReparacionID", p);
        }

        public static int Eliminar(int id)
        {
            SqlParameter[] p = { new SqlParameter("@ReparacionID", id) };
            return Conexion.EjecutarNonQuery("DELETE FROM Reparaciones WHERE ReparacionID=@ReparacionID", p);
        }
    }
}
