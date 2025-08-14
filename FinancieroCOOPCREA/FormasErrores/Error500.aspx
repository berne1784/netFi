<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Error500.aspx.cs" Inherits="FormasErrores_Error500" %>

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
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width: 100%">
            <table style="width: 100%">
                <tr>
                    <td style="text-align: center">
                        <asp:Image ID="Image1" runat="server" Width="30%" ImageUrl="~/imagenes/CreaLogo.png" />
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center">
                        <asp:Label ID="Label1" ForeColor="#ffffff" Font-Size="Large" Font-Bold="True" runat="server" Text="Internal server error.<br> Por favor intentelo mas tarde" Font-Names="Californian FB"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
