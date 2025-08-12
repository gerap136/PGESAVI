using System;
using PGESAVI.CapaDatos;

namespace PGESAVI.CapaVistas
{
    public partial class Asignaciones : System.Web.UI.Page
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
            GridView1.DataSource = AsignacionesDAO.ObtenerTodos();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            AsignacionesDAO.Insertar(
                int.Parse(tReparacionID.Text),
                int.Parse(tTecnicoID.Text),
                tFechaAsignacion.Text
            );
            Limpiar();
            CargarGrid();
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            AsignacionesDAO.Actualizar(
                int.Parse(tAsignacionID.Text),
                int.Parse(tReparacionID.Text),
                int.Parse(tTecnicoID.Text),
                tFechaAsignacion.Text
            );
            Limpiar();
            CargarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador()) return;

            AsignacionesDAO.Eliminar(int.Parse(tAsignacionID.Text));
            Limpiar();
            CargarGrid();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            var dt = AsignacionesDAO.ObtenerPorID(int.Parse(tAsignacionID.Text));
            if (dt.Rows.Count > 0)
            {
                tReparacionID.Text = dt.Rows[0]["ReparacionID"].ToString();
                tTecnicoID.Text = dt.Rows[0]["TecnicoID"].ToString();
                tFechaAsignacion.Text = Convert.ToDateTime(dt.Rows[0]["FechaAsignacion"]).ToString("yyyy-MM-dd");
            }
        }

        void Limpiar()
        {
            tAsignacionID.Text = tReparacionID.Text = tTecnicoID.Text = tFechaAsignacion.Text = "";
        }

        private bool EsAdministrador()
        {
            if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                if (rol == 2) return true;
            }
            // Opcional: podrías mostrar un mensaje aquí avisando que no tiene permiso.
            return false;
        }
    }
}
