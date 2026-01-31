<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm12.aspx.cs" Inherits="WebApplication1.WebForm12" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Grupo&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <br />
            <asp:DropDownList ID="DropDownList1" runat="server" Height="16px" Width="201px">
            </asp:DropDownList>
            <br />
            <br />
            Docente<br />
            <asp:DropDownList ID="DropDownList2" runat="server" Height="16px" Width="197px">
            </asp:DropDownList>
            <br />
            <br />
            Asignatura
            <br />
            <asp:DropDownList ID="DropDownList3" runat="server" Height="16px" Width="199px">
            </asp:DropDownList>
            <br />
            <br />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button2" runat="server" Text="Mostrar" />
        </div>
    </form>
</body>
</html>
