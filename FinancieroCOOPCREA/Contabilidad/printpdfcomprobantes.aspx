<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfcomprobantes.aspx.cs" Inherits="printpdfcomprobantes"  UICulture="es" Culture="es-MX"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <style type="text/css">
        .auto-style2
        {
            font-size: small;
            border-left-color: #A0A0A0;
            border-right-color: #C0C0C0;
            border-top-color: #A0A0A0;
            border-bottom-color: #C0C0C0;
            padding: 1px;
        }
        .auto-style3
        {
            font-size: medium;
            border-left-color: #A0A0A0;
            border-right-color: #C0C0C0;
            border-top-color: #A0A0A0;
            border-bottom-color: #C0C0C0;
            padding: 1px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table style="width: 100%;">
            <tr>
                <td style="font-size: 20px; text-align: center;" colspan="4">
                    <span class="auto-style3">Cooperativa de Ahorro y Crédito</span><span 
                        class="auto-style2"> </span>
                    <asp:Label ID="lblEmpresa" runat="server" style="font-size: medium"></asp:Label>
                    <br />
                    <asp:Label ID="lblNumComprobante" runat="server" style="font-size: medium"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" colspan="4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="width: 10px">Beneficiario:</td>
                <td>
                    <asp:Label ID="lblBeneficiario" runat="server"></asp:Label>
                </td>
                <td style="width: 10px">Agencia:</td>
                <td>
                    <asp:Label ID="lblAgencia" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Fecha:</td>
                <td>
                    <asp:Label ID="lblFecha" runat="server"></asp:Label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>Concepto:</td>
                <td rowspan="2" style="vertical-align: top">
                    <asp:Label ID="lblConcepto" runat="server"></asp:Label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="4">
                    <table style="width: 100%;">
                        <tr>
                            <td style="width: 50px">Banco:</td>
                            <td>
                                <asp:Label ID="lblBanco" runat="server"></asp:Label>
                            </td>
                            <td style="width: 50px">Cuenta:</td>
                            <td>
                                <asp:Label ID="lblCuenta" runat="server"></asp:Label>
                            </td>
                            <td style="width: 50px">Cheque:</td>
                            <td>
                                <asp:Label ID="lblCheque" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" Width="100%" Style="font-size: medium" GridLines="None"
                        OnRowDataBound="grdDetalle_RowDataBound" ShowFooter="True">
                        <Columns>
                            <asp:BoundField DataField="Codigo" HeaderText="Num Cuenta" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                <ControlStyle Width="150px" />
                                <FooterStyle Width="120px"></FooterStyle>
                                <HeaderStyle Width="20px"></HeaderStyle>
                                <ItemStyle Width="20px"></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Cuenta">
                                <ItemTemplate>
                                    <asp:Label ID="lblDebe" Text='<%# Bind("Cuenta") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalC" Text="Totales " runat="server" Font-Bold="True"></asp:Label>
                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Debe" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                <ItemTemplate>
                                    <asp:Label ID="lblDebe" Text='<%# Bind("Debe") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalD" runat="server" Font-Bold="True"></asp:Label>
                                </FooterTemplate>
                                <FooterStyle Width="20px"></FooterStyle>
                                <HeaderStyle Width="20px"></HeaderStyle>
                                <ItemStyle Width="20px"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Haber" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                <ItemTemplate>
                                    <asp:Label ID="lblHaber" Text='<%# Bind("Haber") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalH" runat="server" Font-Bold="True"></asp:Label>
                                </FooterTemplate>
                                <FooterStyle Width="20px"></FooterStyle>
                                <HeaderStyle Width="20px"></HeaderStyle>
                                <ItemStyle Width="20px"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="4">&nbsp;</td>
            </tr>
            <tr>
                <td colspan="4">
                    <table style="width: 100%;">
                        <tr>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold; font-size: 12px;">ELABORADO</td>
                            <td style="font-weight: bold; font-size: 12px;">REVISADO</td>
                            <td style="font-weight: bold; font-size: 12px;">GERENTE</td>
                            <td style="font-weight: bold; font-size: 12px;">BENEFICIARIO</td>
                        </tr>
                        <tr>
                            <td class="auto-style1">
                                <asp:Label ID="lblElaborado" runat="server"></asp:Label>
                            </td>
                            <td class="auto-style1"></td>
                            <td class="auto-style1"></td>
                            <td class="auto-style1"></td>
                        </tr>
                        <tr>
                            <td class="auto-style1" colspan="4">
                                <asp:Label ID="lblFechaImp" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Panel ID="Panel1" runat="server">
                        <table style="width: 100%;">
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="3">Presupestario</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <asp:GridView ID="grdPresupuestos" runat="server" AutoGenerateColumns="False" Width="100%" Style="font-size: small" GridLines="None" OnRowDataBound="grdPresupuestos_RowDataBound" ShowFooter="True">
                                        <Columns>
                                            <asp:BoundField DataField="Codigo" HeaderText="Partida" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                                <FooterStyle Width="20px"></FooterStyle>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                                <ItemStyle Width="20px"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Cuenta" HeaderText="Descripcion" HeaderStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Comp" HeaderText="Comp" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                                <FooterStyle Width="20px"></FooterStyle>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                                <ItemStyle Width="20px"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DI" HeaderText="Deg I" HeaderStyle-Width="30px" ItemStyle-Width="30px" FooterStyle-Width="30px">
                                                <FooterStyle Width="30px"></FooterStyle>
                                                <HeaderStyle Width="30px"></HeaderStyle>
                                                <ItemStyle Width="30px"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DG" HeaderText="Deg G" HeaderStyle-Width="40px" ItemStyle-Width="40px" FooterStyle-Width="40px">
                                                <FooterStyle Width="40px"></FooterStyle>
                                                <HeaderStyle Width="40px"></HeaderStyle>
                                                <ItemStyle Width="40px"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Debe" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDebe" Text='<%# Bind("Debe") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalD" runat="server" Font-Bold="True"></asp:Label>
                                                </FooterTemplate>
                                                <FooterStyle Width="20px"></FooterStyle>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                                <ItemStyle Width="20px"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Haber" HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblHaber" Text='<%# Bind("Haber") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalH" runat="server" Font-Bold="True"></asp:Label>
                                                </FooterTemplate>
                                                <FooterStyle Width="20px"></FooterStyle>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                                <ItemStyle Width="20px"></ItemStyle>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
