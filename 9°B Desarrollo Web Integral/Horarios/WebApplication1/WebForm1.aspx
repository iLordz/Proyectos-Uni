<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="Probar conexion" />
        <asp:TextBox ID="TextBox1" runat="server" Height="25px" Width="292px"></asp:TextBox>
        <br />
        <br />
        Mostra consultas de los horarios<br />
        <br />
        Grupo:<br />
        <asp:DropDownList ID="DropDownList1" runat="server" Height="19px" Width="375px">
            <asp:ListItem Value="1">D</asp:ListItem>
        </asp:DropDownList>
        <br />
        <br />
        Docente:<br />
        <br />
        <asp:DropDownList ID="DropDownList4" runat="server" Height="16px" Width="368px">
            <asp:ListItem Value="1">Antonio Cid Garcia</asp:ListItem>
            <asp:ListItem Value="2">GUILLERMO SANCHEZ FLORES	</asp:ListItem>
            <asp:ListItem Value="3">PAULO DANIEL VAZQUEZ MORA	</asp:ListItem>
            <asp:ListItem Value="4">ENRIQUE VILLA RUANO	</asp:ListItem>
        </asp:DropDownList>
        <br />
        Periodo:<br />
        <asp:DropDownList ID="DropDownList2" runat="server" Height="16px" Width="366px">
            <asp:ListItem Value="1">Enero - Abril</asp:ListItem>
            <asp:ListItem Value="2">Mayo - Agosto</asp:ListItem>
        </asp:DropDownList>
        <br />
        <br />
        Carrera:<br />
        <asp:DropDownList ID="DropDownList3" runat="server" Height="16px" Width="370px">
            <asp:ListItem Value="1">TSU en Desarrollo de Software Multiplataforma 2018</asp:ListItem>
        </asp:DropDownList>
        <br />
        <br />
        <br />
        <asp:GridView ID="GridView1" runat="server">
        </asp:GridView>
        <br />
        <br />
        <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="Mostrar el horario de un grupo en particular para un periodo específico de una carrera" Height="45px" Width="513px" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
        <asp:Button ID="Button7" runat="server" OnClick="Button7_Click" style="margin-bottom: 0px" Text="Mostrar todos los horarios de un periodo de una carrera." Width="513px" />
        <br />
        <br />
        <asp:Button ID="Button18" runat="server" OnClick="Button18_Click" Text="Mostrar los grupos y materias que ha dado un profesor en un rango de periodos" Width="513px" />
        <br />
        <br />
        <asp:Button ID="Button19" runat="server" OnClick="Button19_Click" Text="Mostrar los profesores que han impartido una materia en cualquier periodo" Width="513px" />
        <br />
        <br />
        Webforms para poder insertar por diferentes tablas:<br />
        <asp:Button ID="Button8" runat="server" OnClick="Button8_Click" style="margin-top: 0px" Text="Horarios" Height="26px" Width="138px" />
        <asp:Button ID="Button9" runat="server" OnClick="Button9_Click" Text="Edificios" style="height: 26px" Width="138px" />
        <asp:Button ID="Button10" runat="server" OnClick="Button10_Click" Text="Aulas" Width="138px" />
        <asp:Button ID="Button12" runat="server" OnClick="Button12_Click" Text="Especialidades" Height="26px" Width="138px" />
        <br />
        <br />
        <asp:Button ID="Button13" runat="server" OnClick="Button13_Click" Text="Divisiones" Width="138px" />
        <asp:Button ID="Button14" runat="server" OnClick="Button14_Click" Text="Asignaturas" Width="138px" />
        <asp:Button ID="Button15" runat="server" OnClick="Button15_Click" Text="Grupos" Width="138px" />
        <asp:Button ID="Button16" runat="server" OnClick="Button16_Click" Text="Periodos" Width="138px" />
        <br />
        <br />
        <asp:Button ID="Button17" runat="server" OnClick="Button17_Click" Text="Docentes" Width="138px" />
        <br />
        <br />
        <br />
    </form>
</body>
</html>
