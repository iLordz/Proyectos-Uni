<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="WebApplication1.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <br />
            Insertar horario</div>
        <br />
        <asp:TextBox ID="TextBox6" runat="server" Width="280px"></asp:TextBox>
        <br />
        <p>
            Dia:</p>
        <p>
            <asp:DropDownList ID="DropDownList2" runat="server" Height="16px" Width="268px">
                <asp:ListItem Value="1">Lunes</asp:ListItem>
                <asp:ListItem Value="2">Martes</asp:ListItem>
                <asp:ListItem Value="3">Miercoles</asp:ListItem>
                <asp:ListItem Value="4">Jueves</asp:ListItem>
                <asp:ListItem Value="5">Viernes</asp:ListItem>
                <asp:ListItem Value="6">Sabado</asp:ListItem>
            </asp:DropDownList>
        </p>
        <p>
            Hora Inicio:</p>
        <p>
            <asp:TextBox ID="TextBox4" runat="server" TextMode="Time" style="margin-bottom: 0px" Width="254px"></asp:TextBox>
        </p>
        <p>
            Hora final:</p>
        <p>
            <asp:TextBox ID="TextBox5" runat="server" TextMode="Time" style="margin-bottom: 0px" Width="254px"></asp:TextBox>
        </p>
        <p>
            Aula:</p>
        <p>
            <asp:DropDownList ID="DropDownList3" runat="server" Height="16px" Width="272px">
                <asp:ListItem Value="1">d5-211</asp:ListItem>
<asp:ListItem Value="2">k5-102</asp:ListItem>
<asp:ListItem Value="3">k5-107</asp:ListItem>
<asp:ListItem Value="4">d5-206</asp:ListItem>
<asp:ListItem Value="5">d5-205</asp:ListItem>
<asp:ListItem Value="6">d5-202</asp:ListItem>
<asp:ListItem Value="7">K5-108</asp:ListItem>
<asp:ListItem Value="8">d5-Electronica</asp:ListItem>
            </asp:DropDownList>

        </p>
        <p>
            &nbsp;</p>
        <p>
            Seleccionona uno&nbsp; para eliminar</p>
        <p>
            <asp:DropDownList ID="DropDownList4" runat="server" Height="18px" Width="263px">
            </asp:DropDownList>

        </p>
        <p>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
     <Columns>
         <asp:BoundField DataField="dia" HeaderText="Dia" />
        <asp:BoundField DataField="hrinicio" HeaderText="Hora Inicio" />
        <asp:BoundField DataField="hrfinal" HeaderText="Hora Final" />
        <asp:BoundField DataField="aula" HeaderText="Aula" />

     </Columns>
</asp:GridView>

        </p>
        <p>
            &nbsp;</p>
        <p>
            &nbsp;</p>
        <p>
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click1" style="height: 26px" Text="Insertar" />
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Visualizar" />
            <asp:Button ID="Button3" runat="server" Text="Eliminar" OnClick="Button3_Click" />
        </p>
        <p>
            &nbsp;</p>
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
