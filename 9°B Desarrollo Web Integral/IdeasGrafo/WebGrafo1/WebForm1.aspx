<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebGrafo1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
      <h2>Probando un grafo sencillo</h2>
        <div>
          <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Crear gafo" />
          <br />
        </div>
      <asp:Button ID="Button2" runat="server" Text="Crear arístas" />
      <br />
      <br />
      <asp:Button ID="Button3" runat="server" Text="Mostrar vértices" />
      <br />
      <br />
    </form>
</body>
</html>
