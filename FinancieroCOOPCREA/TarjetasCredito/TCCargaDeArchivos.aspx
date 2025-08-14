<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TCCargaDeArchivos.aspx.cs" Inherits="TarjetasCredito_TCCargaDeArchivos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="btnCargarArchivos" runat="server" Text="Archivo" OnClick="btnCargarArchivos_Click" />
        </div>
        <div>
            <asp:Button ID="btnCargarArchiContaNew" runat="server" Text="Cargar Archivos" OnClick="btnCargarArchiContaNew_Click" />
        </div>
    </form>
</body>
</html>
