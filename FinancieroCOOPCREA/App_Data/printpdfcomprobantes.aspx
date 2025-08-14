<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfcomprobantes.aspx.cs" Inherits="printpdfcomprobantes"  UICulture="es" Culture="es-MX"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    
</head>
<body>
    <form id="form1" runat="server">
        <table style="width: 100%">
            <tr>
                <td style="font-size: 14px; text-align: center;" colspan="4">
                    <asp:Label ID="lblEmpresa" runat="server" style="font-weight: 700"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" colspan="4">
                    <asp:Label ID="lblNumComprobante" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="font-size: 12pt">
                    <asp:Label ID="Label8" runat="server" style="font-size: 10pt; font-weight: 100" Text="Beneficiario:"></asp:Label>
                </td>
                <td style="font-size: small" >
                    <asp:Label ID="lblBeneficiario" runat="server" style="font-size: 10pt"></asp:Label>
                </td>
                <td style="font-size: 12px; text-align: right;">
                    <asp:Label ID="Label1" runat="server" style="font-size: 10pt; font-weight: 100" Text="Agencia:"></asp:Label>
                </td>
                <td style="font-size: 12px">
                    <asp:Label ID="lblAgencia" runat="server" style="font-size: 10pt"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="font-size: 12px">
                    <asp:Label ID="Label3" runat="server" style="font-weight: 100; font-size: 10pt;" Text="Fecha:"></asp:Label>
                </td>
                <td style="font-size: 12px">
                    <asp:Label ID="lblFecha" runat="server" style="font-size: 10pt"></asp:Label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td style="font-size: 12px">
                    <asp:Label ID="Label4" runat="server" style="font-weight: 700; font-size: 10pt;" Text="Concepto:"></asp:Label>
                </td>
                <td rowspan="2" style="vertical-align: top">
                    <asp:Label ID="lblConcepto" runat="server" style="font-size: 8pt"></asp:Label>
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
                            <td style="font-size: 12px">
                                <asp:Label ID="Label5" runat="server" style="font-weight: 700; font-size: 10pt;" Text="Banco:"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblBanco" runat="server" style="font-size: 10pt"></asp:Label>
                            </td>
                            <td style="font-size: 12px">
                                <asp:Label ID="Label6" runat="server" style="font-weight: 700; font-size: 10pt;" Text="Cuenta:"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCuenta" runat="server" style="font-size: 10pt"></asp:Label>
                            </td>
                            <td style="font-size: 12px">
                                <asp:Label ID="Label7" runat="server" style="font-weight: 700; font-size: 10pt;" Text="Cheque:"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCheque" runat="server" style="font-size: 10pt"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" Width="100%" Style="font-size: 11pt" GridLines="None"
                        OnRowDataBound="grdDetalle_RowDataBound" ShowFooter="True">
                        <Columns>
                            <asp:BoundField DataField="Codigo" HeaderText="Nro.Cta." HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                <FooterStyle Width="20px"></FooterStyle>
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
                              <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                         </tr>
                          <tr> 
                             <td style="text-align: center">
                                 <asp:Label ID="Label13" runat="server" Text="___________"></asp:Label>
                              </td>
                            <td style="text-align: center">
                                <asp:Label ID="Label14" runat="server" Text="___________"></asp:Label>
                              </td>
                            <td style="text-align: center">
                                <asp:Label ID="Label15" runat="server" Text="___________"></asp:Label>
                              </td>
                            <td style="text-align: center">
                                <asp:Label ID="Label16" runat="server" Text="___________"></asp:Label>
                              </td>
                         </tr>
                        <tr>
                            <td style="font-weight: bold; font-size: 12px; text-align: center;">
                                <asp:Label ID="Label9" runat="server" style="font-size: 10pt" Text="ELABORADO"></asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 12px; text-align: center;">
                                <asp:Label ID="Label10" runat="server" style="font-size: 10pt" Text="REVISADO"></asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 12px; text-align: center;">
                                <asp:Label ID="Label11" runat="server" style="font-size: 10pt" Text="GERENTE"></asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 12px; text-align: center;">
                                <asp:Label ID="Label12" runat="server" style="font-size: 10pt" Text="BENEFICIARIO"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style1">
                                <asp:Label ID="lblElaborado" runat="server" style="font-size: 10pt"></asp:Label>
                            </td>
                            <td class="auto-style1"></td>
                            <td class="auto-style1"></td>
                            <td class="auto-style1"></td>
                        </tr>
                        <tr>
                            <td class="auto-style1" colspan="4">
                                <asp:Label ID="lblFechaImp" runat="server" style="font-size: 9pt"></asp:Label>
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
