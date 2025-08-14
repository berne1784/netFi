<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pruebagrid.aspx.cs" Inherits="pruebagrid" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>GridView con estilo css</title>
    <link href="Styles/misEstilos.css" rel="stylesheet" />
</head>
<body>
<form id="form2" runat="server">
<div>
<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" GridLines="None"
AllowPaging="true" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
PageSize="7" >
<Columns>
<asp:BoundField DataField="EmpId" HeaderText="ID" />
<asp:BoundField DataField="Name" HeaderText="Nombre" />
<asp:BoundField DataField="Address" HeaderText="Dirección" />
<asp:BoundField DataField="Date" HeaderText="Fecha" />
</Columns>
</asp:GridView>
</div>
</form>
</body>
</html>