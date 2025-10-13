using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Consultorio1._0
{
    public partial class Pacientes : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPacientes();

                // Si venimos de agregar un paciente, mostrar alerta
                if (Request.QueryString["nuevo"] == "1")
                    MostrarMensaje("✅ Paciente agregado correctamente.", "success");
            }
        }

        private void CargarPacientes()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cadenaConexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                string query = "SELECT id_paciente, dni, nombre, apellido, telefono, email FROM Pacientes ORDER BY apellido, nombre";
                SqlCommand comando = new SqlCommand(query, conexion);

                conexion.Open();
                SqlDataReader lector = comando.ExecuteReader();
                gvPacientes.DataSource = lector;
                gvPacientes.DataBind();
            }
        }

        private void MostrarMensaje(string mensaje, string tipo)
        {
            string script = $@"
                <div class='alert alert-{tipo} alert-dismissible fade show' role='alert'>
                    {mensaje}
                    <button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button>
                </div>";
            mensajeLiteral.Text = script;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("About.aspx");
        }
    }
}
