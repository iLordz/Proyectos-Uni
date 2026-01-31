<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm8.aspx.cs" Inherits="WebApplication1.WebForm8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
      <form id="form1" runat="server">
      <div>
          Grupos<br />
          <br />
          <asp:TextBox ID="TextBox3" runat="server" Width="365px"></asp:TextBox>
          <br />
          Grupo:<br />
      </div>
          <asp:DropDownList ID="DropDownList7" runat="server" Height="16px" Width="375px">
              <asp:ListItem Value="2">C</asp:ListItem>
              <asp:ListItem Value="1">D</asp:ListItem>
          </asp:DropDownList>
          <br />
          <br />
          Cuatrimestre:<br />
      <br />
          <asp:TextBox ID="TextBox4" runat="server" Width="354px"></asp:TextBox>
      <br />
          Turno:<br />
      <br />
      <asp:DropDownList ID="DropDownList1" runat="server" Height="16px" Width="361px">
          <asp:ListItem Value="Matutino">Matutino</asp:ListItem>
          <asp:ListItem Value="Vespertino">Vespertino</asp:ListItem>
      </asp:DropDownList>
          <br />
          <br />
          Periodo:<br />
      <br />
          <asp:DropDownList ID="DropDownList3" runat="server" Height="16px" Width="360px">
              <asp:ListItem Value="1">Enero - Abril</asp:ListItem>
              <asp:ListItem Value="2">Mayo - Agosto</asp:ListItem>
              <asp:ListItem Value="3">Septiembre - Diciembre</asp:ListItem>
          </asp:DropDownList>
      <br />
          Aula:<br />
      <br />
          <asp:DropDownList ID="DropDownList4" runat="server" Height="16px" Width="352px">
              <asp:ListItem Value="1">d5-211</asp:ListItem>
              <asp:ListItem Value="2">k5-102</asp:ListItem>
              <asp:ListItem Value="3">k5-107</asp:ListItem>
              <asp:ListItem Value="4">d5-206</asp:ListItem>
              <asp:ListItem Value="5">d5-205</asp:ListItem>
              <asp:ListItem Value="6">d5-202</asp:ListItem>
              <asp:ListItem Value="7">K5-108</asp:ListItem>
              <asp:ListItem Value="8">d5-Electronica</asp:ListItem>
          </asp:DropDownList>
          <br />
          <br />
          Tutor:<br />
          <br />
          <asp:DropDownList ID="DropDownList5" runat="server" Height="16px" Width="351px">
              <asp:ListItem Value="1">ANTONIO	 CID GARCI</asp:ListItem>
              <asp:ListItem Value="2">GUILLERMO SANCHEZ FLORES	</asp:ListItem>
              <asp:ListItem Value="3">Paulo Daniel Vazquez Mora</asp:ListItem>
              <asp:ListItem Value="4">Enrique Villa Ruano</asp:ListItem>
          </asp:DropDownList>
          <br />
          <br />
          Especialidad:<br />
      <br />
          <asp:DropDownList ID="DropDownList2" runat="server" Height="16px" Width="358px">
              <asp:ListItem Value="1">TSU en Desarrollo de Software Multiplataforma 2018</asp:ListItem>
              <asp:ListItem Value="2">TSU en Infraestructura de Redes Digitales 2018</asp:ListItem>
          </asp:DropDownList>
          <br />
          <br />
          Seleccionona uno para eliminar<br />
          <br />
          <asp:DropDownList ID="DropDownList6" runat="server" Height="36px" Width="354px">
          </asp:DropDownList>
      <br />
      <br />
      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
           <Columns>
              <asp:BoundField DataField="nomGrupo" HeaderText="Grupo" />
              <asp:BoundField DataField="cuatrimestre" HeaderText="Cuatrimestre" />
              <asp:BoundField DataField="turno" HeaderText="Turno" />
              <asp:BoundField DataField="periodo" HeaderText="Periodo" />
              <asp:BoundField DataField="aula" HeaderText="Aula" />
              <asp:BoundField DataField="tutor" HeaderText="Tutor" />
              <asp:BoundField DataField="especialidad" HeaderText="Especialidad" />

           </Columns>
      </asp:GridView>
      <br />
      <br />
      <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Insertar" />
      <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Viualizar" />
      <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Eliminar" />
  </form>
</body>
</html>
