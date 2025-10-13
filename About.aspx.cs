using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using acceso_datos;
using Negocio;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;


namespace Consultorio1._0
{
    public partial class About : Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarGrilla();

                // Mostrar mensaje si se agregó un nuevo paciente
                if (Request.QueryString["nuevo"] == "1")
                    mostrarMensaje("✅ Se agregó un nuevo paciente correctamente.", "success");
            }
        }

        // 📋 Cargar turnos desde la base de datos (SP: Listar_Turnos)

        private void cargarGrilla()

        {

            try
            {
                ClinicaNegocio negocio = new ClinicaNegocio();

                DataTable tabla = negocio.ListarTurnosSP();
                gvTurnos.DataSource = tabla;
                gvTurnos.DataBind();
            }
            catch (Exception ex)
            {
                mostrarMensaje("❌ Error al cargar los turnos: " + ex.Message, "danger");
            }
        }

        // 💬 Mostrar mensajes Bootstrap
        private void mostrarMensaje(string mensaje, string tipo)
        {
            string html = $@"
                <div class='alert alert-{tipo} alert-dismissible fade show mt-3' role='alert'>
                    {mensaje}
                    <button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button>
                </div>";
            mensajeLiteral.Text = html;
        }

        // 🎯 Evento para reservar un turno
        protected void btnReservar_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();

            // ✅ Convertir tipos correctamente
            DateTime fecha = DateTime.Parse(txtFecha.Text);
            TimeSpan hora = TimeSpan.Parse(txtHora.Text);

            if (string.IsNullOrEmpty(dni))
            {
                mostrarMensaje("Debe ingresar el DNI del paciente.", "warning");
                return;
            }

            try
            {
                ClinicaNegocio negocio = new ClinicaNegocio();

                int? idPaciente = negocio.BuscarPacientePorDni(dni);

                if (idPaciente == null)
                {
                    mostrarMensaje("El paciente no existe en el sistema.", "danger");
                    return;
                }

                // ✅ Llamada correcta con tipos DateTime y TimeSpan
                negocio.AgregarTurno(idPaciente.Value, fecha, hora, "Reservado");

                mostrarMensaje("✅ Turno agregado correctamente.", "success");
                cargarGrilla();
            }
            catch (FormatException)
            {
                mostrarMensaje("⚠️ Formato de fecha u hora inválido. Verifique los campos.", "warning");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) // Error RAISERROR del SP
                    mostrarMensaje(ex.Message, "warning");
                else
                    mostrarMensaje("❌ Error al registrar el turno: " + ex.Message, "danger");
            }
        }


        protected void btnNuevoPaciente_Click(object sender, EventArgs e)
        {
            // Redirige a la página de pacientes
            Response.Redirect("NuevoPaciente.aspx");
        }


        protected void gvTurnos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CancelarTurno")
            {
                int idTurno = Convert.ToInt32(e.CommandArgument);

                try
                {
                    ClinicaNegocio negocio = new ClinicaNegocio();
                    negocio.EliminarTurno(idTurno); // 🔹 Llama al SP Eliminar_Turno

                    mostrarMensaje("🗑️ Turno cancelado correctamente.", "success");
                    cargarGrilla(); // 🔄 Refresca la grilla
                }
                catch (Exception ex)
                {
                    mostrarMensaje("❌ Error al cancelar el turno: " + ex.Message, "danger");
                }
            }
        }
        protected void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que haya un turno seleccionado
                if (ViewState["TurnoSeleccionado"] == null)

                {
                    mostrarMensaje("⚠️ Debe seleccionar un turno de la grilla para cancelar.", "warning");
                    return;
                }

                int idTurno = Convert.ToInt32(ViewState["TurnoSeleccionado"]);


                ClinicaNegocio negocio = new ClinicaNegocio();
                negocio.EliminarTurno(idTurno); // 🔹 Llama al SP Eliminar_Turno

                mostrarMensaje("🗑️ Turno cancelado correctamente.", "success");
                cargarGrilla(); // 🔄 Refresca la grilla
            }
            catch (Exception ex)
            {
                mostrarMensaje("❌ Error al cancelar el turno: " + ex.Message, "danger");
            }
        }

        protected void gvTurnos_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Obtener el ID del turno seleccionado
                int idTurno = Convert.ToInt32(gvTurnos.SelectedDataKey.Value);

                // Obtener los valores de la fila seleccionada
                GridViewRow fila = gvTurnos.SelectedRow;

                string nombre = fila.Cells[2].Text;
                string apellido = fila.Cells[3].Text;
                string dni = fila.Cells[4].Text;
                string fecha = fila.Cells[5].Text;
                string hora = fila.Cells[6].Text;
                string estado = fila.Cells[7].Text;

                // Mostrar un resumen en pantalla (podés también llenar los TextBox)
                mostrarMensaje($"📋 Turno seleccionado: {nombre} {apellido} - {fecha} {hora} ({estado})", "info");

                // Ejemplo: cargar en los TextBox si querés modificar
                txtDni.Text = dni;
                txtFecha.Text = DateTime.Parse(fecha).ToString("yyyy-MM-dd");
                txtHora.Text = hora;
            }
            catch (Exception ex)
            {
                mostrarMensaje("❌ Error al seleccionar el turno: " + ex.Message, "danger");
            }
        }


        protected void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            GridViewRow fila = (GridViewRow)chk.NamingContainer;

            // Deseleccionamos otros checks (solo uno activo a la vez)
            foreach (GridViewRow row in gvTurnos.Rows)
            {
                CheckBox otroChk = (CheckBox)row.FindControl("chkSeleccionar");
                if (otroChk != chk)
                    otroChk.Checked = false;
            }

            // Aplicamos efecto visual
            if (chk.Checked)
            {
                fila.BackColor = System.Drawing.Color.LightCoral;
                fila.Font.Bold = true;

                int idTurno = Convert.ToInt32(gvTurnos.DataKeys[fila.RowIndex].Value);
                ViewState["TurnoSeleccionado"] = idTurno;

                mostrarMensaje("⚠️ Turno seleccionado para cancelación.", "warning");
            }
            else
            {
                fila.BackColor = System.Drawing.Color.White;
                fila.Font.Bold = false;
                ViewState["TurnoSeleccionado"] = null;
            }
        }




    }



}





//METODO LLAMANDO DIRECTAMENTE A LA BASE DE DATOS EN CADA PASO
//    public partial class About : Page
//    {
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (!IsPostBack)
//            {
//                cargarGrilla();

//                // Si viene de agregar un paciente, mostramos mensaje
//                if (Request.QueryString["nuevo"] == "1")
//                {
//                    mostrarMensaje("Se agregó un nuevo paciente correctamente.", "success");
//                }
//            }
//        }

//        // ✅ Método mejorado con SweetAlert2
//        private void mostrarMensaje(string mensaje, string tipo)
//        {
//            string icono = "info";

//            switch (tipo)
//            {
//                case "success":
//                    icono = "success";
//                    break;
//                case "warning":
//                    icono = "warning";
//                    break;
//                case "danger":
//                    icono = "error";
//                    break;
//            }

//            string script = $@"
//            <script>
//                Swal.fire({{
//                    icon: '{icono}',
//                    title: '{mensaje.Replace("'", "\\'")}',
//                    showConfirmButton: false,
//                    timer: 3000
//                }});
//            </script>";

//            ScriptManager.RegisterStartupScript(this, GetType(), "alertaSweet", script, false);
//        }

//        // 🔹 Carga de la grilla de turnos
//        private void cargarGrilla()
//        {
//            string connectionString = ConfigurationManager.ConnectionStrings["cadenaConexion"].ConnectionString;

//            using (SqlConnection conexion = new SqlConnection(connectionString))
//            {
//                string query = "SELECT T.id_turno, P.nombre, P.apellido, P.dni, T.fecha, T.hora, T.estado " +
//                               "FROM Turnos T INNER JOIN Pacientes P ON T.id_paciente = P.id_paciente";

//                SqlCommand comando = new SqlCommand(query, conexion);
//                conexion.Open();

//                SqlDataReader reader = comando.ExecuteReader();
//                gvTurnos.DataSource = reader;
//                gvTurnos.DataBind();
//            }
//        }

//        protected void btnReservar_Click(object sender, EventArgs e)
//        {
//            string dni = txtDni.Text.Trim();
//            string fecha = txtFecha.Text.Trim();
//            string hora = txtHora.Text.Trim();

//            // 🔹 Validación de campos vacíos
//            if (string.IsNullOrEmpty(dni) || string.IsNullOrEmpty(fecha) || string.IsNullOrEmpty(hora))
//            {
//                mostrarMensaje("Por favor complete todos los campos.", "warning");
//                return;
//            }

//            string connectionString = ConfigurationManager.ConnectionStrings["cadenaConexion"].ConnectionString;

//            try
//            {
//                using (SqlConnection conexion = new SqlConnection(connectionString))
//                {
//                    conexion.Open();

//                    // 🔹 Buscar paciente por DNI



//                    SqlCommand buscar = new SqlCommand("SELECT id_paciente FROM Pacientes WHERE dni = @dni", conexion);
//                    buscar.Parameters.AddWithValue("@dni", dni);
//                    object idPacienteObj = buscar.ExecuteScalar();

//                    if (idPacienteObj == null)
//                    {
//                        mostrarMensaje("El paciente no existe en el sistema.", "danger");
//                        return;
//                    }

//                    int idPaciente = Convert.ToInt32(idPacienteObj);

//                    // 🔹 Validar que no exista ningún turno en la misma fecha y hora
//                    SqlCommand validar = new SqlCommand(
//                        "SELECT COUNT(*) FROM Turnos WHERE fecha = @fecha AND hora = @hora", conexion);
//                    validar.Parameters.AddWithValue("@fecha", fecha);
//                    validar.Parameters.AddWithValue("@hora", hora);

//                    int turnoOcupado = (int)validar.ExecuteScalar();

//                    if (turnoOcupado > 0)
//                    {
//                        mostrarMensaje("⚠️ Ya existe un turno registrado en esa fecha y hora.", "warning");
//                        return;
//                    }

//                    // 🔹 Insertar nuevo turno
//                    SqlCommand insertar = new SqlCommand(
//                        "INSERT INTO Turnos (id_paciente, fecha, hora, estado) VALUES (@id_paciente, @fecha, @hora, @estado)", conexion);
//                    insertar.Parameters.AddWithValue("@id_paciente", idPaciente);
//                    insertar.Parameters.AddWithValue("@fecha", fecha);
//                    insertar.Parameters.AddWithValue("@hora", hora);
//                    insertar.Parameters.AddWithValue("@estado", "Reservado");

//                    insertar.ExecuteNonQuery();

//                    mostrarMensaje("✅ Turno registrado correctamente.", "success");
//                }

//                // 🔹 Refrescar la grilla después de insertar
//                cargarGrilla();
//            }
//            catch (SqlException ex)
//            {
//                // Captura de errores SQL específicos (clave duplicada)
//                if (ex.Number == 2627 || ex.Number == 2601)
//                    mostrarMensaje("⚠️ Ya existe un turno registrado en esa fecha y hora.", "warning");
//                else
//                    mostrarMensaje("❌ Error al registrar el turno: " + ex.Message, "danger");
//            }
//            catch (Exception ex)
//            {
//                mostrarMensaje("❌ Error inesperado: " + ex.Message, "danger");
//            }
//        }










//        protected void btnNuevoPaciente_Click(object sender, EventArgs e)
//        {
//            // Redirige a la página de pacientes
//            Response.Redirect("NuevoPaciente.aspx");
//        }

//    }
//}

