<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="Constructora.WebForm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
      .auto-style1 {}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
          Fecha Inicio<br />
          <asp:TextBox ID="TextBox1" TextMode="date" runat="server"></asp:TextBox>
          <br />
          <br />
          Fecha Final<br />
          <asp:TextBox ID="TextBox2" TextMode="date" runat="server" OnTextChanged="TextBox2_TextChanged"></asp:TextBox>
          <br />
        </div>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />
        <p>
          <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        </p>
        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="auto-style1" Height="16px" Width="240px">
        </asp:DropDownList>
        <asp:GridView ID="GridView1" runat="server">
        </asp:GridView>
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Button" />
    </form>
</body>
</html>
