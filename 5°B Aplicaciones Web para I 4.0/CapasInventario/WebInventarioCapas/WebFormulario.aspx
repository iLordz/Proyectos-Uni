<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormulario.aspx.cs" Inherits="WebInventarioCapas.WebFormulario" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Desarrollo en Capa</h1>
            <p>Modelo <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </p>
            <p>Tipo Forma
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </p>
            <p>Marca de gabinete
                <asp:DropDownList ID="DropDownList1" runat="server" Height="40px" Width="172px">
                </asp:DropDownList>
            </p>
        </div>
    </form>
</body>
</html>
