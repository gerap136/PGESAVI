using System;
using PGESAVI.CapaDatos;

namespace PGESAVI.CapaVistas
{
    public partial class Usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                VerificarPermisos();
                CargarGrid();
            }
        }

        void VerificarPermisos()
        {
            if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                // Solo administrador (rol 2) puede guardar, modificar, eliminar
                bool esAdmin = rol == 2;

                btnGuardar.Enabled = esAdmin;
                btnModificar.Enabled = esAdmin;
                btnEliminar.Enabled = esAdmin;
            }
            else
            {
                // Sin sesión o sin rol válido, deshabilitar botones
                btnGuardar.Enabled = false;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        void CargarGrid()
        {
            GridView1.DataSource = UsuariosDAO.ObtenerTodos();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            UsuariosDAO.Insertar(tNombre.Text, tcorreo.Text, ttelefono.Text);
            Limpiar();
            CargarGrid();
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            UsuariosDAO.Actualizar(int.Parse(tUsuarioID.Text), tNombre.Text, tcorreo.Text, ttelefono.Text);
            Limpiar();
            CargarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            UsuariosDAO.Eliminar(int.Parse(tUsuarioID.Text));
            Limpiar();
            CargarGrid();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            var dt = UsuariosDAO.ObtenerPorID(int.Parse(tUsuarioID.Text));
            if (dt.Rows.Count > 0)
            {
                tNombre.Text = dt.Rows[0]["Nombre"].ToString();
                tcorreo.Text = dt.Rows[0]["CorreoElectronico"].ToString();
                ttelefono.Text = dt.Rows[0]["Telefono"].ToString();
            }
        }

        void Limpiar()
        {
            tUsuarioID.Text = tNombre.Text = tcorreo.Text = ttelefono.Text = "";
        }

        private bool EsAdministrador()
        {
            if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                if (rol == 2)
                    return true;
            }
            // Opcional: mostrar mensaje o alertar que no tiene permisos
            return false;
        }
    }
}
