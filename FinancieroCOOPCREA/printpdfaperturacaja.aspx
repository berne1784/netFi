<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfaperturacaja.aspx.cs" Inherits="printpdfaperturacaja" UICulture="es" Culture="es-MX" %>

<!DOCTYPE html>



<html xmlns="http://www.w3.org/1999/xhtml">



<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    
</head>



<body>
    <form id="form1" runat="server">
       



        <table style="width:100%;">
            <tr>
                <td colspan="2" style="text-align: center; font-size: x-large; font-weight: bold"><asp:Label ID="lblEmpresa" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>APERTURA CAJA</td>
                <td>
                    <asp:Label ID="lblNumApertura" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Oficina</td>
                <td>
                        <asp:Label ID="lblOficina" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Fecha/ Hora Apertura</td>
                <td>
                    <asp:Label ID="lblFechaApertura" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Fecha/ Hora Impresion</td>
                <td>
                    <asp:Label ID="lblFechaImpr" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Moneda</td>
                <td>
                    <asp:Label ID="lblMoneda" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Num Secuencia</td>
                <td>
                    <asp:Label ID="lblSecuencia" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView ID="grdEfectivo" runat="server" Width="100%" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                            <asp:BoundField DataField="cantidad" HeaderText="Cantidad" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>Total Desglose Moneda:</td>
                <td>
                    <asp:Label ID="lblTotalDesglose" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Total Moneda:</td>
                <td>
                    <asp:Label ID="lblTotalMoneda" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView ID="grdCheque" runat="server" Width="100%" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="banco" HeaderText="Nombre Banco" />
                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                            <asp:BoundField DataField="numero_cheque" HeaderText="# Cheque" />
                            <asp:BoundField DataField="numero_cuenta" HeaderText="# Cuenta" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>Total Desglose Cheque:</td>
                <td>
                    <asp:Label ID="lblTotalChequeDesglose" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>





    <div style="text-align: center">
    
        <asp:Label ID="lblCajero" runat="server"></asp:Label>
    
    </div>
    </form>
</body>
</html>


