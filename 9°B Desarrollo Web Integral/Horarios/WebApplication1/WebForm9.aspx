<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm9.aspx.cs" Inherits="WebApplication1.WebForm9" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
     <form id="form1" runat="server">
      <div>
          Periodos<br />
          <br />
          <asp:TextBox ID="TextBox3" runat="server" Width="365px"></asp:TextBox>
          <br />
          Nombre Periodo:<br />
      </div>
      <asp:TextBox ID="TextBox1" runat="server" Width="358px"></asp:TextBox>
      <br />
      <br />
         Periodo de inico<br />
      <br />
         <asp:TextBox ID="TextBox4" runat="server" Width="362px" type="date"></asp:TextBox>
      <br />
      <br />
         Periodo final<br />
      <br />
      <asp:TextBox ID="TextBox2" runat="server" Width="349px" Height="16px" type="date"></asp:TextBox>
         <br />
         <br />
         Año:<br />
         <br />
         <asp:TextBox ID="TextBox5" runat="server" Width="338px"></asp:TextBox>
      <br />
         <br />
         Seleccionona uno para eliminar<br />
      <br />
         <asp:DropDownList ID="DropDownList1" runat="server" Height="16px" Width="342px">
         </asp:DropDownList>
         <br />
      <br />
     <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
    <Columns>
        <asp:BoundField DataField="idPeriodo" HeaderText="ID Período" />
        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
        <asp:BoundField DataField="P_inicio" HeaderText="Inicio" DataFormatString="{0:yyyy-MM-dd}" />
        <asp:BoundField DataField="P_fin" HeaderText="Fin" DataFormatString="{0:yyyy-MM-dd}" />
        <asp:BoundField DataField="Año" HeaderText="Año" />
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
