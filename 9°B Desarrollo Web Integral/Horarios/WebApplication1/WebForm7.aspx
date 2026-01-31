<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm7.aspx.cs" Inherits="WebApplication1.WebForm7" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
      <form id="form1" runat="server">
      <div>
          Asignaturas<br />
          <br />
          <asp:TextBox ID="TextBox3" runat="server" Width="365px"></asp:TextBox>
          <br />
          Nombre Asignatura:<br />
      </div>
      <asp:TextBox ID="TextBox1" runat="server" Width="358px"></asp:TextBox>
      <br />
      <br />
          Horas por semana:<br />
          <br />
          <asp:TextBox ID="TextBox4" runat="server" Width="348px"></asp:TextBox>
          <br />
          <br />
          Cuatrimestre:<br />
      <br />
          <asp:TextBox ID="TextBox5" runat="server" Width="344px"></asp:TextBox>
      <br />
      <br />
      Descripcion:<br />
      <br />
      <asp:TextBox ID="TextBox2" runat="server" Width="349px" Height="16px"></asp:TextBox>
          <br />
          <br />
          Seleccionona uno para eliminar<br />
      <br />
      <asp:DropDownList ID="DropDownList1" runat="server" Height="16px" Width="361px">
      </asp:DropDownList>
          <br />
      <br />
      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
           <Columns>
              <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
              <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
              <asp:BoundField DataField="hrSemana" HeaderText="Hora por semana" />
              <asp:BoundField DataField="cuatri" HeaderText="Cuatrimestre" />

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
