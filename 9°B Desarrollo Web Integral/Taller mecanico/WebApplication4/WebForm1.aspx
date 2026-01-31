<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication4.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {}
        .auto-style2 {}
        .auto-style3 {}
        .auto-style4 {}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Cliente<br />
            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="auto-style3" Height="44px" Width="532px">
            </asp:DropDownList>
            <br />
            <br />
            Auto<br />
            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="auto-style4" Height="48px" Width="530px">
            </asp:DropDownList>
            <br />
            <br />
            Fecha</div>
        <asp:Calendar ID="Calendar1" runat="server"></asp:Calendar>
        <p>
            Falla</p>
        <p>
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        </p>
        <p>
            Extra</p>
        <p>
            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
        </p>
        <p>
            &nbsp;</p>
        <p>
            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="auto-style2" Height="23px" Width="409px">
            </asp:DropDownList>
        </p>
        <asp:GridView ID="GridView1" runat="server" CssClass="auto-style1" Height="120px" Width="410px" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                                                <Columns>
 <asp:BoundField DataField="nombre" HeaderText="Nombre" />
 <asp:BoundField DataField="App" HeaderText=" Apellido Paterno" />
<asp:BoundField DataField="Apm" HeaderText="Apellido Materno" />
<asp:BoundField DataField="auto" HeaderText="Modelo" />
<asp:BoundField DataField="marca" HeaderText="Marca" />
<asp:BoundField DataField="año" HeaderText="Año" />
<asp:BoundField DataField="color" HeaderText="Color" />
<asp:BoundField DataField="placas" HeaderText="Placas" />
<asp:BoundField DataField="estado" HeaderText="Estado" />
<asp:BoundField DataField="fecha" HeaderText=" Fecha" />
<asp:BoundField DataField="falla" HeaderText="Falla" />
                                 <asp:BoundField DataField="extra" HeaderText="Extra" />
    </Columns>          
        </asp:GridView>
        <p>
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Mostrar" />
        </p>
    </form>
</body>
</html>
