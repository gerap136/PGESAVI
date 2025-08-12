using PGESAVI.CapaDatos;
using System;
using System.Data;
using System.Web.UI;

namespace PGESAVI.CapaVistas
{
    public partial class Reparaciones : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEstados();
                CargarEquipos();
                CargarGrid();

                if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
                {
                    if (rol == 1) // Técnico: solo puede modificar estado
                    {
                        btnGuardar.Enabled = false;
                        btnEliminar.Enabled = false;
                        ddlEquipos.Enabled = false;
                        txtFechaSolicitud.Enabled = false;
                    }
                    else if (rol == 2) // Administrador: todo habilitado
                    {
                        btnGuardar.Enabled = true;
                        btnEliminar.Enabled = true;
                        ddlEquipos.Enabled = true;
                        txtFechaSolicitud.Enabled = true;
                    }
                }
                else
                {
                    lblMensaje.Text = "No hay sesión iniciada, algunas funciones están deshabilitadas.";
                    btnGuardar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnModificar.Enabled = false;
                    btnConsultar.Enabled = false;
                }
            }
        }

        private void CargarEstados()
        {
            ddlEstado.Items.Clear();
            ddlEstado.Items.Add(new System.Web.UI.WebControls.ListItem("Pendiente", "Pendiente"));
            ddlEstado.Items.Add(new System.Web.UI.WebControls.ListItem("En proceso", "En proceso"));
            ddlEstado.Items.Add(new System.Web.UI.WebControls.ListItem("Reparado", "Reparado"));
        }

        private void CargarEquipos()
        {
            DataTable dtEquipos = EquiposDAO.ObtenerTodos();

            dtEquipos.Columns.Add("Nombre", typeof(string), "TipoEquipo + ' ' + Modelo");

            ddlEquipos.DataSource = dtEquipos;
            ddlEquipos.DataTextField = "Nombre";
            ddlEquipos.DataValueField = "EquipoID";
            ddlEquipos.DataBind();
        }

        private void CargarGrid()
        {
            GridView1.DataSource = ReparacionesDAO.ObtenerTodos();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Session["RolID"] == null || !int.TryParse(Session["RolID"].ToString(), out int rol) || rol != 2)
            {
                lblMensaje.Text = "No tiene permiso para agregar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int equipoID = int.Parse(ddlEquipos.SelectedValue);
            string fecha = txtFechaSolicitud.Text;
            string estado = ddlEstado.SelectedValue;

            int resultado = ReparacionesDAO.Insertar(equipoID, fecha, estado);

            if (resultado > 0)
            {
                lblMensaje.Text = "Reparación agregada correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                CargarGrid();
                LimpiarCampos();
            }
            else
            {
                lblMensaje.Text = "Error al agregar la reparación.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Session["RolID"] == null || !int.TryParse(Session["RolID"].ToString(), out int rol) || rol != 2)
            {
                lblMensaje.Text = "No tiene permiso para eliminar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!int.TryParse(txtReparacionID.Text.Trim(), out int id))
            {
                lblMensaje.Text = "Ingrese un ID válido para eliminar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int resultado = ReparacionesDAO.Eliminar(id);

            if (resultado > 0)
            {
                lblMensaje.Text = "Reparación eliminada correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                CargarGrid();
                LimpiarCampos();
            }
            else
            {
                lblMensaje.Text = "Error al eliminar la reparación.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtReparacionID.Text.Trim(), out int id))
            {
                lblMensaje.Text = "Ingrese un ID válido para modificar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (Session["RolID"] == null || !int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                lblMensaje.Text = "No tiene sesión iniciada.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string estado = ddlEstado.SelectedValue;

            if (rol == 1)
            {
                // Técnico solo puede modificar estado
                int resultado = ReparacionesDAO.ActualizarEstado(id, estado);

                if (resultado > 0)
                {
                    lblMensaje.Text = "Estado actualizado correctamente.";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    CargarGrid();
                    LimpiarCampos();
                }
                else
                {
                    lblMensaje.Text = "Error al actualizar estado.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
            else if (rol == 2)
            {
                if (!int.TryParse(ddlEquipos.SelectedValue, out int equipoID))
                {
                    lblMensaje.Text = "Seleccione un equipo válido.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string fecha = txtFechaSolicitud.Text;
                int resultado = ReparacionesDAO.Actualizar(id, equipoID, fecha, estado);

                if (resultado > 0)
                {
                    lblMensaje.Text = "Reparación actualizada correctamente.";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    CargarGrid();
                    LimpiarCampos();
                }
                else
                {
                    lblMensaje.Text = "Error al actualizar reparación.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblMensaje.Text = "No tiene permisos para modificar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtReparacionID.Text.Trim(), out int id))
            {
                lblMensaje.Text = "Ingrese un ID válido para consultar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            DataTable dt = ReparacionesDAO.ObtenerPorID(id);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtReparacionID.Text = row["ReparacionID"].ToString();
                ddlEquipos.SelectedValue = row["EquipoID"].ToString();

                if (DateTime.TryParse(row["FechaSolicitud"].ToString(), out DateTime fecha))
                    txtFechaSolicitud.Text = fecha.ToString("yyyy-MM-dd");
                else
                    txtFechaSolicitud.Text = "";

                ddlEstado.SelectedValue = row["Estado"].ToString();
                lblMensaje.Text = "";
            }
            else
            {
                lblMensaje.Text = "No se encontró la reparación con ese ID.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            txtReparacionID.Text = "";
            ddlEquipos.ClearSelection();
            txtFechaSolicitud.Text = "";
            ddlEstado.ClearSelection();
        }
    }
}
