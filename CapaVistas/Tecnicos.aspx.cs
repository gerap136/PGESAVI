using System;
using PGESAVI.CapaDatos;

namespace PGESAVI.CapaVistas
{
    public partial class Tecnicos : System.Web.UI.Page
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
            GridView1.DataSource = TecnicosDAO.ObtenerTodos();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            TecnicosDAO.Insertar(tNombre.Text, tEspecialidad.Text);
            Limpiar();
            CargarGrid();
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            TecnicosDAO.Actualizar(int.Parse(tTecnicoID.Text), tNombre.Text, tEspecialidad.Text);
            Limpiar();
            CargarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            TecnicosDAO.Eliminar(int.Parse(tTecnicoID.Text));
            Limpiar();
            CargarGrid();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            var dt = TecnicosDAO.ObtenerPorID(int.Parse(tTecnicoID.Text));
            if (dt.Rows.Count > 0)
            {
                tNombre.Text = dt.Rows[0]["Nombre"].ToString();
                tEspecialidad.Text = dt.Rows[0]["Especialidad"].ToString();
            }
        }

        void Limpiar()
        {
            tTecnicoID.Text = tNombre.Text = tEspecialidad.Text = "";
        }

        private bool EsAdministrador()
        {
            if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                if (rol == 2)
                    return true;
            }
            // Opcional: mostrar mensaje o alerta de permiso denegado
            return false;
        }
    }
}
