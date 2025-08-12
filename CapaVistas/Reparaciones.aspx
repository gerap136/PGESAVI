<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="PGESAVI.CapaVistas.Reparaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Reparaciones GESAVI</title>
    <link href="/css/estilo.css" rel="stylesheet" />
    <link href="/css/tabla.css" rel="stylesheet" />
    <link href="/css/formulario.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="menu">
            <ul>
                <li><a class="active" href="Inicio.aspx">Inicio</a></li>
                <li><a href="Equipos.aspx">Equipos</a></li>
                <li><a href="Usuarios.aspx">Usuarios</a></li>
                <li><a href="Tecnicos.aspx">Tecnicos</a></li>
                <li><a href="Reparaciones.aspx">Reparaciones</a></li>
                <li><a href="Asignaciones.aspx">Asignaciones</a></li>
                <li><a href="Detalles.aspx">Detalles de Reparación</a></li>
              </ul>
        </div>

        <h1>Reparación GESAVI</h1>

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="tabla-moderna">
            <Columns>
                <asp:BoundField DataField="ReparacionID" HeaderText="ReparacionID" />
                <asp:BoundField DataField="EquipoID" HeaderText="EquipoID" />
                <asp:BoundField DataField="FechaSolicitud" HeaderText="FechaSolicitud" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
            </Columns>
        </asp:GridView>

        <div class="campo-formulario">
            <label for="txtReparacionID">ReparacionID</label>
            <asp:TextBox ID="txtReparacionID" CssClass="form-input" runat="server" placeholder="Ingrese el código de Reparacion..." />
        </div>

        <div class="campo-formulario">
            <label for="ddlEquipos">Equipo</label>
            <asp:DropDownList ID="ddlEquipos" runat="server" CssClass="form-input" />
        </div>

        <div class="campo-formulario">
            <label for="txtFechaSolicitud">Fecha Solicitud</label>
            <asp:TextBox ID="txtFechaSolicitud" CssClass="form-input" runat="server" TextMode="Date" placeholder="Ingrese la fecha de solicitud..." />
        </div>

        <div class="campo-formulario">
            <label for="ddlEstado">Estado</label>
            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-input">
                <asp:ListItem Text="Pendiente" Value="Pendiente" />
                <asp:ListItem Text="En proceso" Value="En proceso" />
                <asp:ListItem Text="Reparado" Value="Reparado" />
            </asp:DropDownList>
        </div>

        <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" CssClass="mensaje" />

        <div class="botones-horizontal">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="form-button" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="form-button" OnClick="btnEliminar_Click" />
            <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="form-button" OnClick="btnModificar_Click" />
            <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="form-button" OnClick="btnConsultar_Click" />
        </div>
    </form>
</body>
</html>
