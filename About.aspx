<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="About.aspx.cs"
    Inherits="Consultorio1._0.About" %>


<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">



    <asp:Literal ID="mensajeLiteral" runat="server"></asp:Literal>



    <h2 class="text-center text-primary mb-4">Gestión de Turnos</h2>

    <!-- Grilla de Turnos -->
    <div class="mb-4">


        <asp:GridView ID="gvTurnos" runat="server"  AutoGenerateColumns ="false"  CssClass="table table-striped" DataKeyNames="Id_turno" 
                      OnSelectedIndexChanged  ="gvTurnos_SelectedIndexChanged">

            <Columns>
                <asp:BoundField DataField="Id_turno" HeaderText="N° Turno" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                <asp:BoundField DataField="Dni" HeaderText="DNI" />
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="Hora" HeaderText="Hora" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                
                <asp:TemplateField HeaderText="Elegir">
                <ItemTemplate>
                <asp:CheckBox ID="chkSeleccionar" runat="server" 
                 AutoPostBack="true" 
                 OnCheckedChanged="chkSeleccionar_CheckedChanged" />
               </ItemTemplate>
               </asp:TemplateField>


            </Columns>
        </asp:GridView>
    </div>

    <!-- Formularios lado a lado -->
    <div class="row">
       <%-- <!-- Formulario Pacientes -->
        <div class="col-md-6">
            <h3 class="text-primary">Registrar nuevo paciente</h3>
            <div class="card p-4 bg-light shadow-sm mb-4">
                <div class="mb-3">
                    <label for="txtNombre" class="form-label">Nombre</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="txtApellido" class="form-label">Apellido</label>
                    <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="txtDniPaciente" class="form-label">DNI</label>
                    <asp:TextBox ID="txtDniPaciente" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="txtTelefono" class="form-label">Teléfono</label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="txtEmail" class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                </div>
                <asp:Button ID="btnAgregarPaciente" runat="server" Text="Agregar Paciente"
                            CssClass="btn btn-success w-100" OnClick="btnAgregarPaciente_Click" />
            </div>
        </div>--%>

        <!-- Formulario Turnos -->
        <div class="col-md-6">
    <h3 class="text-primary">Reservar nuevo turno</h3>
    <div class="card p-4 shadow-sm bg-light mb-4">
        <div class="mb-3">
            <label for="txtDni" class="form-label">DNI del paciente</label>
            <asp:TextBox ID="txtDni" runat="server" CssClass="form-control" placeholder="Ingrese el DNI del paciente"></asp:TextBox>
        </div>
        <div class="mb-3">
            <label for="txtFecha" class="form-label">Fecha del turno</label>
            <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
        </div>
        <div class="mb-3">
            <label for="txtHora" class="form-label">Hora del turno</label>
            <asp:TextBox ID="txtHora" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
        </div>

        <!-- Botones -->
      

       <div class="d-flex justify-content-between">
        <asp:Button ID="Button2" runat="server" Text="Nuevo paciente"
                        CssClass="btn btn-success w-50" OnClick="btnNuevoPaciente_Click" />


        <div class="d-flex justify-content-between">
            <asp:Button ID="btnReservar" runat="server" Text="Reservar Turno"
                        CssClass="btn btn-primary w-50 me-2" OnClick="btnReservar_Click" />
          
            <asp:Button ID="Button1" runat="server" Text="Cancelar turno seleccionado"
                CssClass="btn btn-danger w-33" OnClick="btnCancelarTurno_Click" />
            <!-- Nuevo botón para ir a la sección de pacientes -->
         
        </div>
             
            
        <div>
                
        </div>
        </div>

        

</asp:Content>
