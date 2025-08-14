<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfdiariogeneral.aspx.cs" Inherits="Contabilidad_printpdfdiariogeneral"  UICulture="es" Culture="es-MX"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
<%--    <style type="text/css">
        .auto-style2
        {
            font-size: medium;
            border-left-color: #A0A0A0;
            border-right-color: #C0C0C0;
            border-top-color: #A0A0A0;
            border-bottom-color: #C0C0C0;
            padding: 1px;
        }
        .auto-style3
        {
            font-size: medium;
        }
    </style>--%>
 <%--   <style type="text/css">
        .auto-style1
        {
            font-size: 10pt;
        }
    </style>--%>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table style="width: 100%;">
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="font-size: 20px; text-align: center;">
                                    <asp:Label ID="Label2" runat="server" Font-Size="10pt" 
                                        Text="Cooperativa de Ahorro y Credito"></asp:Label>
                                    <span class="auto-style1">&nbsp;</span><asp:Label 
                                        ID="lblEmpresa" runat="server" CssClass="auto-style3" Font-Size="10pt"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblSucursal" runat="server" CssClass="auto-style3" 
                                        Font-Size="10pt"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblFecha" runat="server" CssClass="auto-style3" Font-Size="10pt"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:DataList ID="dtLstDiarioGeneral" runat="server" DataKeyField="COM_NUMERO" OnItemDataBound="dtLstDiarioGeneral_ItemDataBound" Width="100%" Style="font-size: small">
                                        <ItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 50px">Fecha:</td>
                                                    <td>
                                                        <asp:Label ID="lblFecha0" runat="server" Text='<%# Bind("COM_FECHA") %>'></asp:Label>
                                                    </td>
                                                    <td style="width: 50px">Comprobante:</td>
                                                    <td>
                                                        <asp:Label ID="lblComprobante" runat="server" Text='<%# Bind("COM_NUMERO") %>'></asp:Label>
                                                    </td>
                                                    <td style="width: 50px">Estado:</td>
                                                    <td>
                                                        <asp:Label ID="lblEstado" runat="server" Text='<%# Bind("COM_ESTADO") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="6">
                                                        <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdDetalle_RowDataBound" ShowFooter="True" Width="100%">
                                                            <Columns>
                                                                <asp:BoundField DataField="CUE_CODIGO" HeaderText="Código">
                                                                    <HeaderStyle Width="100px" />
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="CUE_DESCRIPCION" HeaderText="Descripción" />
                                                                <asp:TemplateField HeaderText="Concepto">
                                                                    <FooterTemplate>
                                                                        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Text="TOTAL-------&gt;"></asp:Label>
                                                                    </FooterTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConcepto" runat="server" Text='<%# Bind("COM_CONCEPTO") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Débito">
                                                                    <FooterTemplate>
                                                                        <asp:Label ID="lblTotalDebito" runat="server" Font-Bold="True" Font-Size="Small"></asp:Label>
                                                                    </FooterTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDebito" runat="server" Text='<%# Bind("DEBITO") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" Width="100px" />
                                                                    <HeaderStyle Width="100px" />
                                                                    <ItemStyle HorizontalAlign="Right" Width="100px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Crédito">
                                                                    <FooterTemplate>
                                                                        <asp:Label ID="lblTotalCredito" runat="server" Font-Bold="True" Font-Size="Small"></asp:Label>
                                                                    </FooterTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCredito" runat="server" Text='<%# Bind("CREDITO") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" Width="100px" />
                                                                    <HeaderStyle Width="100px" />
                                                                    <ItemStyle HorizontalAlign="Right" Width="100px" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;</td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: right"><span class="auto-style40"><strong>TOTAL GENERAL -----------------&gt;</strong></span><asp:Label ID="lblTotalGD" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblTotalGC" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
