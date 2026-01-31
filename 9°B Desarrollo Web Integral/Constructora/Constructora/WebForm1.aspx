<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Constructora.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
      .auto-style1 {}
      .auto-style3 {}
      .auto-style4 {}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:TextBox ID="TextBox5" runat="server" CssClass="auto-style1" Height="16px"></asp:TextBox>
        <div>

          <br />
          Nombre</div>
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <br />
        <br />
        Marca<br />
        <asp:TextBox ID="TextBox2" runat="server" OnTextChanged="TextBox2_TextChanged"></asp:TextBox>
        <br />
        <br />
        Categoria<br />
        <asp:DropDownList ID="DropDownList2" runat="server" CssClass="auto-style4" Height="16px" Width="130px">
        </asp:DropDownList>
        <br />
        <br />
        Unidad/Medida<br />
        <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        <br />
        <br />
        <asp:DropDownList ID="DropDownList1" runat="server"  Height="16px" Width="335px">
        </asp:DropDownList>
        <br />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
                 <Columns>
 <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
<asp:BoundField DataField="Marca" HeaderText="Narca" />
<asp:BoundField DataField="unidadmedida" HeaderText=" Unidad/Medida" />
<asp:BoundField DataField="Categoria" HeaderText="Categoria" />
    </Columns>
        </asp:GridView>
        <p>
          <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
          <asp:Button ID="Button2" runat="server" Text="Mostrar" OnClick="Button2_Click" />
        </p>
    </form>
</body>
</html>
