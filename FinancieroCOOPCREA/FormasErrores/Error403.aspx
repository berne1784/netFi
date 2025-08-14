<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Error403.aspx.cs" Inherits="FormasErrores_Error403" %>

<style type="text/css">
    <!--
    body {
        color: #000000;
        background-color: #0072C6;
        margin: 0;
    }

    #container {
        margin-left: auto;
        margin-right: auto;
        text-align: center;
    }

    a img {
        border: none;
    }

    -->
</style>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="width:100%">
        <div style="width:100%; text-align:center">
            <asp:Image ID="Image1" runat="server" Width="15%" ImageUrl="~/imagenes/CreaLogo.png" />
        </div>
        <table style="width:100%">
            <tr>
                <td style="text-align:center">
                    
                </td>
            </tr>
            <tr>
                <td style="text-align:center">
                    <asp:Image ID="Image2" runat="server" Width="30%" ImageUrl="~/imagenes/Error_403.png" />
                </td>
            </tr>
            <tr>
                <td style="text-align:center">
                    <asp:Label ID="Label1" ForeColor="#ffffff" Font-Size="Large" Font-Bold="True" runat="server" Text="Lo sentimos, acceso denegado" Font-Names="Californian FB"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="text-align:center">
                    <asp:Button ID="btnSalir" runat="server" Text="SALIR" CssClass="col-big btn naranja" Width="200px" Font-Bold="true" Height="30px" OnClick="btnSalir_Click" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
