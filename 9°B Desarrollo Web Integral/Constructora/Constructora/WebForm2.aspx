<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="Constructora.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
      .auto-style1 {}
      .auto-style2 {}
      .auto-style3 {}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
          <asp:TextBox ID="TextBox5" runat="server" OnTextChanged="TextBox5_TextChanged"></asp:TextBox>
          <br />
          <br />
          Recibido</div>
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <br />
        Entrega<br />
        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        <br />
        Cantidad<br />
        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        <br />
        Fecha entrega<br />
        <asp:TextBox ID="TextBox4" TextMode="date" runat="server"></asp:TextBox>
        <br >
        Material<br />
        <asp:DropDownList ID="DropDownList4" runat="server" CssClass="auto-style2" Height="16px" Width="123px">
        </asp:DropDownList>
        <br />
        Proveedor<br />
        <asp:DropDownList ID="DropDownList2" runat="server" CssClass="auto-style3" Height="19px" Width="123px">
        </asp:DropDownList>
        <br />
        Obra<br />
        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="auto-style1" Width="128px" Height="16px">
        </asp:DropDownList>
        <br />
        <br />
        <asp:GridView ID="GridView1" runat="server">
        </asp:GridView>
        <br />
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Mostrar" />
    </form>
</body>
</html>
