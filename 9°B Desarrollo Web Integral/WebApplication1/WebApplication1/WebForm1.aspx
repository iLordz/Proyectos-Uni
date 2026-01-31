<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <br />
            <asp:TextBox ID="TextBox2" runat="server" Height="17px" Width="224px"></asp:TextBox>
            <br />
            <br />
            Obra<br />
        </div>
        <asp:DropDownList ID="DropDownList1" runat="server" Height="21px" Width="231px">
        </asp:DropDownList>
        <br />
        <br />
        <asp:Calendar ID="Calendar1" runat="server"></asp:Calendar>
        <br />
        <br />
        Extra <br />
        <asp:TextBox ID="TextBox1" runat="server" Height="19px" Width="183px"></asp:TextBox>
        <br />
        <br />
        <br />
        <asp:GridView ID="GridView1" runat="server" Height="137px" Width="194px">
        </asp:GridView>
        <br />
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Mostrar" />
        <br />
        <br />
        -------------------------------------------------------------------------------------------------<br />
        <%--<br />
        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        <br />
        <br />
        Obra<br />
        <asp:DropDownList ID="DropDownList2" runat="server" Height="17px" Width="223px">
        </asp:DropDownList>
        <br />
        <br />
        Nota<br />
        <asp:DropDownList ID="DropDownList3" runat="server" Height="16px" Width="213px">
        </asp:DropDownList>
        <br />
        <br />
        Total<br />
        <asp:DropDownList ID="DropDownList4" runat="server" Height="16px" Width="213px">
        </asp:DropDownList>
        <br />
        <br />
        Pagada<br />
        <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        <br />
        <asp:GridView ID="GridView2" runat="server">
       
        </asp:GridView>
        <br />
        Extra<br />
        <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
        <br />
        <br />
        <br />
        <br />
        <br />
        <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Insertar" />
&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Mostrar" />
&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button5" runat="server" Text="Eliminar" />
        <br />
        <br />--%>
    </form>
</body>
</html>
