<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfbalancecomprobacion.aspx.cs" Inherits="Contabilidad_printpdfbalancecomprobacion" UICulture="es" Culture="es-MX" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <table style="width: 100%;">
                <tr>
                    <td style="font-size: 20px; text-align: center;">
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    &nbsp;<asp:Label ID="Label1" runat="server" Font-Size="10pt" Text="Cooperativa de Ahorro y Credito  "></asp:Label>
&nbsp;<asp:Label ID="lblEmpresa" runat="server" Font-Size="10pt"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblSucursal" runat="server" Font-Size="10pt"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblFecha" runat="server" Font-Size="10pt"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="grdBalance" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None" Style="font-size: small">
                                        <Columns>
                                            <asp:BoundField DataField="CUE_CODIGO" HeaderText="Codigo">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Left" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CUE_DESCRIPCION" HeaderText="Descripción">
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="sid" HeaderText="Sal Ant D">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Right" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="sia" HeaderText="Sal Ant A">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Right" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="mov_debitos" HeaderText="Débitos">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Right" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="mov_creditos" HeaderText="Créditos">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Right" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="saldo_deudor" HeaderText="Sal D">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Right" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="saldo_acreedor" HeaderText="Sal A">
                                                <ControlStyle Width="40px" />
                                                <FooterStyle Width="40px" />
                                                <HeaderStyle Width="40px" />
                                                <ItemStyle HorizontalAlign="Right" Width="40px" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="font-size: small; font-weight: bold; text-align: center">&nbsp;</td>
                                <td style="font-size: small; font-weight: bold; text-align: center">Saldos Anteriores <br />
                                    Deudor</td>
                                <td style="font-size: small; font-weight: bold; text-align: center">Saldos Anteriores 
                                    <br />
                                    Acredor</td>
                                <td style="font-size: small; font-weight: bold; text-align: center">Mov. Per. 
                                    <br />
                                    Debitos</td>
                                <td style="font-size: small; font-weight: bold; text-align: center">Mov. Per. <br />
                                    Creditos</td>
                                <td style="font-size: small; font-weight: bold; text-align: center">Saldos<br />
&nbsp;Deudor</td>
                                <td style="font-size: small; font-weight: bold; text-align: center">Saldos 
                                    <br />
                                    Acreedor</td>
                            </tr>
                            <tr>
                                <td style="text-align: right; font-size: x-large"><font size="3"><strong>Totales:</strong></font>&nbsp;&nbsp; </td>
                                <td style="font-size: large; font-weight: bold; text-align: right">
                                    <asp:Label ID="lblSalAntDeudor" runat="server" Font-Size="8pt"></asp:Label>
                                </td>
                                <td style="font-size: large; font-weight: bold; text-align: right">
                                    <asp:Label ID="lblSalAntAcredor" runat="server" Font-Size="8pt"></asp:Label>
                                </td>
                                <td style="font-size: large; font-weight: bold; text-align: right">
                                    <asp:Label ID="lblMovPerDebitos" runat="server" Font-Size="8pt"></asp:Label>
                                </td>
                                <td style="font-size: large; font-weight: bold; text-align: right">
                                    <asp:Label ID="lblMovPerCreditos" runat="server" Font-Size="8pt"></asp:Label>
                                </td>
                                <td style="font-size: large; font-weight: bold; text-align: right">
                                    <asp:Label ID="lblSaldosDeudor" runat="server" Font-Size="8pt"></asp:Label>
                                </td>
                                <td style="font-size: large; font-weight: bold; text-align: right">
                                    <asp:Label ID="lblSaldosAcredor" runat="server" Font-Size="8pt"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblMensaje" runat="server" style="font-size: 12pt"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
