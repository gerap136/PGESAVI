using PGESAVI.CapaDatos;
using System;
using System.Web.UI.WebControls;

namespace PGESAVI.CapaVistas
{
    public partial class Equipos : System.Web.UI.Page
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
                bool esAdmin = rol == 2;
                btnGuardar.Enabled = esAdmin;
                btnModificar.Enabled = esAdmin;
                btnEliminar.Enabled = esAdmin;
            }
            else
            {
                btnGuardar.Enabled = false;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        void CargarGrid()
        {
            GridView1.DataSource = EquiposDAO.ObtenerTodos();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            EquiposDAO.Insertar(tTipoEquipo.Text, tmodelo.Text, int.Parse(tUsuarioID.Text));
            Limpiar();
            CargarGrid();
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            EquiposDAO.Actualizar(int.Parse(tEquipoID.Text), tTipoEquipo.Text, tmodelo.Text, int.Parse(tUsuarioID.Text));
            Limpiar();
            CargarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            int id;
            if (!int.TryParse(tEquipoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Por favor ingrese un ID válido (número entero).";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                EquiposDAO dao = new EquiposDAO();
                dao.Eliminar(id);

                lblMensaje.Text = "Equipo eliminado correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;

                Limpiar();
                CargarGrid();
            }
            catch (InvalidOperationException ex)
            {
                lblMensaje.Text = ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            var dt = EquiposDAO.ObtenerPorID(int.Parse(tEquipoID.Text));
            if (dt.Rows.Count > 0)
            {
                tTipoEquipo.Text = dt.Rows[0]["TipoEquipo"].ToString();
                tmodelo.Text = dt.Rows[0]["Modelo"].ToString();
                tUsuarioID.Text = dt.Rows[0]["UsuarioID"].ToString();
            }
        }

        void Limpiar()
        {
            tEquipoID.Text = tTipoEquipo.Text = tmodelo.Text = tUsuarioID.Text = "";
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
