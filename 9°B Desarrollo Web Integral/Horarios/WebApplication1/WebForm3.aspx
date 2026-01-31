<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="WebApplication1.WebForm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Edificios<br />
            <br />
            <asp:TextBox ID="TextBox3" runat="server" Width="365px"></asp:TextBox>
            <br />
            Nombre Edificio:<br />
        </div>
        <asp:TextBox ID="TextBox1" runat="server" Width="358px"></asp:TextBox>
        <br />
        <br />
        Division:<br />
        <br />
        <asp:DropDownList ID="DropDownList1" runat="server" Height="16px" Width="361px">
            <asp:ListItem Value="1">Tecnologías de la Información y Comunicación</asp:ListItem>
        </asp:DropDownList>
        <br />
        <br />
        Descripcion:<br />
        <br />
        <asp:TextBox ID="TextBox2" runat="server" Width="349px" Height="16px"></asp:TextBox>
        <br />
        <br />
        Seleccionona uno para eliminar<br />
        <br />
        <asp:DropDownList ID="DropDownList2" runat="server" Height="16px" Width="359px">
        </asp:DropDownList>
        <br />
        <br />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
             <Columns>
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                <asp:BoundField DataField="DivisionId" HeaderText="ID División" />
             </Columns>
        </asp:GridView>
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Viualizar" />
        <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Eliminar" />
        <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Modificar" />
    </form>
</body>
</html>
