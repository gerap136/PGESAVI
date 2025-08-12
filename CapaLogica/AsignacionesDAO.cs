using System.Data;
using System.Data.SqlClient;
using PGESAVI.CapaLogica;

namespace PGESAVI.CapaDatos
{
    public class AsignacionesDAO
    {
        public static DataTable ObtenerTodos() =>
            Conexion.EjecutarDataTable("SELECT * FROM Asignaciones");

        public static DataTable ObtenerPorID(int id)
        {
            SqlParameter[] p = { new SqlParameter("@AsignacionID", id) };
            return Conexion.EjecutarDataTable("SELECT * FROM Asignaciones WHERE AsignacionID=@AsignacionID", p);
        }

        public static int Insertar(int reparacionID, int tecnicoID, string fecha)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@ReparacionID", reparacionID),
                new SqlParameter("@TecnicoID", tecnicoID),
                new SqlParameter("@FechaAsignacion", fecha)
            };
            return Conexion.EjecutarNonQuery("INSERT INTO Asignaciones (ReparacionID,TecnicoID,FechaAsignacion) VALUES (@ReparacionID,@TecnicoID,@FechaAsignacion)", p);
        }

        public static int Actualizar(int id, int reparacionID, int tecnicoID, string fecha)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@AsignacionID", id),
                new SqlParameter("@ReparacionID", reparacionID),
                new SqlParameter("@TecnicoID", tecnicoID),
                new SqlParameter("@FechaAsignacion", fecha)
            };
            return Conexion.EjecutarNonQuery("UPDATE Asignaciones SET ReparacionID=@ReparacionID,TecnicoID=@TecnicoID,FechaAsignacion=@FechaAsignacion WHERE AsignacionID=@AsignacionID", p);
        }

        public static int Eliminar(int id)
        {
            SqlParameter[] p = { new SqlParameter("@AsignacionID", id) };
            return Conexion.EjecutarNonQuery("DELETE FROM Asignaciones WHERE AsignacionID=@AsignacionID", p);
        }
    }
}
