<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Detalles.aspx.cs" Inherits="PGESAVI.CapaVistas.Detalles" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="/css/estilo.css" rel="stylesheet" />
    <link href="/css/tabla.css" rel="stylesheet" />
    <link href="/css/formulario.css" rel="stylesheet" />
    <title>Detalles de Reparación</title>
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

<div></div>

        <h1>Detalles Reparación</h1>

        <div>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="tabla-moderna">
                <Columns>
                    <asp:BoundField DataField="DetalleID" HeaderText="DetalleID" />
                    <asp:BoundField DataField="ReparacionID" HeaderText="ReparacionID" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="FechaInicio" HeaderText="Fecha Inicio" />
                    <asp:BoundField DataField="FechaFin" HeaderText="Fecha Fin" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="campo-formulario">
            <label for="DetalleID">DetalleID</label>
            <asp:TextBox ID="DetalleID" CssClass="form-input" runat="server" placeholder="Ingrese el código de Detalle de Reparación..." />
        </div>

        <div class="campo-formulario">
            <label for="tRepacionID">ReparacionID</label>
            <asp:TextBox ID="tRepacionID" CssClass="form-input" runat="server" placeholder="Ingrese el código de Reparación..." />
        </div>

        <div class="campo-formulario">
            <label for="tDescripcion">Descripción</label>
            <asp:TextBox ID="tDescripcion" CssClass="form-input" runat="server" placeholder="Descripción" />
        </div>

        <div class="campo-formulario">
            <label for="tFechaInicio">Fecha de Inicio</label>
            <asp:TextBox ID="tFechaInicio" CssClass="form-input" runat="server" TextMode="Date" placeholder="Ingrese la fecha de Inicio..." />
        </div>

        <div class="campo-formulario">
            <label for="tFechaFin">Fecha de Fin</label>
            <asp:TextBox ID="tFechaFin" CssClass="form-input" runat="server" TextMode="Date" placeholder="Ingrese la fecha de finalización..." />
        </div>

        <div class="campo-formulario">
            <label for="ddlEstado">Estado</label>
            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-input">
                <asp:ListItem Text="Pendiente" Value="Pendiente" />
                <asp:ListItem Text="En proceso" Value="En proceso" />
                <asp:ListItem Text="Reparado" Value="Reparado" />
            </asp:DropDownList>
        </div>

        <div class="botones-horizontal">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="form-button" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="form-button" OnClick="btnEliminar_Click" />
            <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="form-button" OnClick="btnModificar_Click" />
            <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="form-button" OnClick="btnConsultar_Click" />
        </div>

    </form>
</body>
</html>
