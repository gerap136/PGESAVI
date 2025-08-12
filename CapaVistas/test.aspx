<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Test.aspx.cs" Inherits="PGESAVI.CapaVistas.Test" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Test Button</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Button ID="btnTest" runat="server" Text="Click Me" OnClick="btnTest_Click" OnClientClick="alert('Clicked!');" />
        <br />
        <asp:Label ID="lblResult" runat="server" />
    </form>
</body>
</html>

