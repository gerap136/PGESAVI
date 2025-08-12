using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PGESAVI.CapaVistas
{
    public partial class Detalles : Page
    {
        private string conexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDetalles();
                VerificarPermisos();
            }
        }

        private void CargarDetalles()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string query = "SELECT * FROM DetallesReparacion";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        private void VerificarPermisos()
        {
            if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                bool esAdmin = rol == 2;

                btnGuardar.Enabled = esAdmin;
                btnEliminar.Enabled = esAdmin;
                btnModificar.Enabled = esAdmin;
            }
            else
            {
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = false;
                btnModificar.Enabled = false;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador())
            {
                // Opcional: Mostrar mensaje que no tiene permisos
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string query = @"INSERT INTO DetallesReparacion 
                                 (ReparacionID, Descripcion, FechaInicio, FechaFin, Estado) 
                                 VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin, @Estado)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReparacionID", tRepacionID.Text.Trim());
                    cmd.Parameters.AddWithValue("@Descripcion", tDescripcion.Text.Trim());

                    DateTime fechaInicio, fechaFin;
                    DateTime.TryParse(tFechaInicio.Text.Trim(), out fechaInicio);
                    DateTime.TryParse(tFechaFin.Text.Trim(), out fechaFin);

                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio != DateTime.MinValue ? (object)fechaInicio : DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin != DateTime.MinValue ? (object)fechaFin : DBNull.Value);

                    cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LimpiarCampos();
            CargarDetalles();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador())
            {
                // Opcional: Mostrar mensaje que no tiene permisos
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string query = "DELETE FROM DetallesReparacion WHERE DetalleID = @DetalleID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DetalleID", DetalleID.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LimpiarCampos();
            CargarDetalles();
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador())
            {
                // Opcional: Mostrar mensaje que no tiene permisos
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string query = @"UPDATE DetallesReparacion SET 
                                    ReparacionID = @ReparacionID,
                                    Descripcion = @Descripcion,
                                    FechaInicio = @FechaInicio,
                                    FechaFin = @FechaFin,
                                    Estado = @Estado
                                 WHERE DetalleID = @DetalleID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DetalleID", DetalleID.Text.Trim());
                    cmd.Parameters.AddWithValue("@ReparacionID", tRepacionID.Text.Trim());
                    cmd.Parameters.AddWithValue("@Descripcion", tDescripcion.Text.Trim());

                    DateTime fechaInicio, fechaFin;
                    DateTime.TryParse(tFechaInicio.Text.Trim(), out fechaInicio);
                    DateTime.TryParse(tFechaFin.Text.Trim(), out fechaFin);

                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio != DateTime.MinValue ? (object)fechaInicio : DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin != DateTime.MinValue ? (object)fechaFin : DBNull.Value);

                    cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LimpiarCampos();
            CargarDetalles();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string query = "SELECT * FROM DetallesReparacion WHERE DetalleID = @DetalleID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DetalleID", DetalleID.Text.Trim());

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        tRepacionID.Text = dr["ReparacionID"].ToString();
                        tDescripcion.Text = dr["Descripcion"].ToString();

                        DateTime fechaInicio, fechaFin;
                        if (DateTime.TryParse(dr["FechaInicio"].ToString(), out fechaInicio))
                            tFechaInicio.Text = fechaInicio.ToString("yyyy-MM-dd");
                        else
                            tFechaInicio.Text = "";

                        if (DateTime.TryParse(dr["FechaFin"].ToString(), out fechaFin))
                            tFechaFin.Text = fechaFin.ToString("yyyy-MM-dd");
                        else
                            tFechaFin.Text = "";

                        string estado = dr["Estado"].ToString();
                        if (ddlEstado.Items.FindByValue(estado) != null)
                            ddlEstado.SelectedValue = estado;
                        else
                            ddlEstado.SelectedIndex = 0;
                    }
                    else
                    {
                        LimpiarCampos();
                    }
                }
            }
        }

        private void LimpiarCampos()
        {
            DetalleID.Text = "";
            tRepacionID.Text = "";
            tDescripcion.Text = "";
            tFechaInicio.Text = "";
            tFechaFin.Text = "";
            ddlEstado.SelectedIndex = 0;
        }

        private bool EsAdministrador()
        {
            if (Session["RolID"] != null && int.TryParse(Session["RolID"].ToString(), out int rol))
            {
                return rol == 2;
            }
            return false;
        }
    }
}
