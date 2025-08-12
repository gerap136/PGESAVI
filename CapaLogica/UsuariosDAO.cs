using System.Data;
using System.Data.SqlClient;
using PGESAVI.CapaLogica;

namespace PGESAVI.CapaDatos
{
    public class UsuariosDAO
    {
        public static DataTable ObtenerTodos()
        {
            return Conexion.EjecutarDataTable("SELECT * FROM Usuarios");
        }

        public static DataTable ObtenerPorID(int id)
        {
            SqlParameter[] p = { new SqlParameter("@UsuarioID", id) };
            return Conexion.EjecutarDataTable("SELECT * FROM Usuarios WHERE UsuarioID=@UsuarioID", p);
        }

        public static int Insertar(string nombre, string correo, string telefono)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@Nombre", nombre),
                new SqlParameter("@CorreoElectronico", correo),
                new SqlParameter("@Telefono", telefono)
            };
            return Conexion.EjecutarNonQuery("INSERT INTO Usuarios (Nombre,CorreoElectronico,Telefono) VALUES (@Nombre,@CorreoElectronico,@Telefono)", p);
        }

        public static int Actualizar(int id, string nombre, string correo, string telefono)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@UsuarioID", id),
                new SqlParameter("@Nombre", nombre),
                new SqlParameter("@CorreoElectronico", correo),
                new SqlParameter("@Telefono", telefono)
            };
            return Conexion.EjecutarNonQuery("UPDATE Usuarios SET Nombre=@Nombre,CorreoElectronico=@CorreoElectronico,Telefono=@Telefono WHERE UsuarioID=@UsuarioID", p);
        }

        public static int Eliminar(int id)
        {
            SqlParameter[] p = { new SqlParameter("@UsuarioID", id) };
            return Conexion.EjecutarNonQuery("DELETE FROM Usuarios WHERE UsuarioID=@UsuarioID", p);
        }
    }
}
