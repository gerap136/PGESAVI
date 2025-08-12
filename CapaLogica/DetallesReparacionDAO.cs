using System.Data;
using System.Data.SqlClient;
using PGESAVI.CapaLogica;

namespace PGESAVI.CapaDatos
{
    public class DetallesReparacionDAO
    {
        public static DataTable ObtenerTodos() =>
            Conexion.EjecutarDataTable("SELECT * FROM DetallesReparacion");

        public static DataTable ObtenerPorID(int id)
        {
            SqlParameter[] p = { new SqlParameter("@DetalleID", id) };
            return Conexion.EjecutarDataTable("SELECT * FROM DetallesReparacion WHERE DetalleID=@DetalleID", p);
        }

        public static int Insertar(int reparacionID, string descripcion, string fechaInicio, string fechaFin, string estado)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@ReparacionID", reparacionID),
                new SqlParameter("@Descripcion", descripcion),
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin),
                new SqlParameter("@Estado", estado)
            };
            return Conexion.EjecutarNonQuery("INSERT INTO DetallesReparacion (ReparacionID,Descripcion,FechaInicio,FechaFin,Estado) VALUES (@ReparacionID,@Descripcion,@FechaInicio,@FechaFin,@Estado)", p);
        }

        public static int Actualizar(int id, int reparacionID, string descripcion, string fechaInicio, string fechaFin, string estado)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@DetalleID", id),
                new SqlParameter("@ReparacionID", reparacionID),
                new SqlParameter("@Descripcion", descripcion),
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin),
                new SqlParameter("@Estado", estado)
            };
            return Conexion.EjecutarNonQuery("UPDATE DetallesReparacion SET ReparacionID=@ReparacionID,Descripcion=@Descripcion,FechaInicio=@FechaInicio,FechaFin=@FechaFin,Estado=@Estado WHERE DetalleID=@DetalleID", p);
        }

        public static int Eliminar(int id)
        {
            SqlParameter[] p = { new SqlParameter("@DetalleID", id) };
            return Conexion.EjecutarNonQuery("DELETE FROM DetallesReparacion WHERE DetalleID=@DetalleID", p);
        }
    }
}
