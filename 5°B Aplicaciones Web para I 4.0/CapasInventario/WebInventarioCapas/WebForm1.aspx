<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebInventarioCapas.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    </head>
<body>
    <form id="form1" runat="server">
        <h1>Prueba capas con entidad Marca</h1>
            Insercion de una marca<br />
            <br />
            Nombre de la marca
            <asp:TextBox ID="txtMarca" runat="server"></asp:TextBox>
            <br />
            <br />
            Componentes de la marca
            <asp:DropDownList ID="DropComponente" runat="server" Height="16px" Width="171px">
                <asp:ListItem Value="1">Procesadores</asp:ListItem>
                <asp:ListItem Value="2">Discos Duros</asp:ListItem>
                <asp:ListItem Value="3">Accesorios</asp:ListItem>
                <asp:ListItem Value="4">Computadoras</asp:ListItem>
                <asp:ListItem Value="5">Memorias</asp:ListItem>
            </asp:DropDownList>
            <br />
            <br />
            Extra
            <asp:TextBox ID="txtExtra" runat="server" Width="170px"></asp:TextBox>
            <br />
            <br />
            <br />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar BD" />
            <br />
            <br />
            <asp:TextBox ID="TextBox1" runat="server" Width="515px"></asp:TextBox>
            <asp:Button ID="Button2" runat="server" Text="Button" />
        <br />
        <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="Horizontal" Width="579px">
            <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
            <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
            <SortedAscendingCellStyle BackColor="#F7F7F7" />
            <SortedAscendingHeaderStyle BackColor="#4B4B4B" />
            <SortedDescendingCellStyle BackColor="#E5E5E5" />
            <SortedDescendingHeaderStyle BackColor="#242121" />
        </asp:GridView>
&nbsp;&nbsp;&nbsp;
        </form>
</body>
</html>
