<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfestadocuenta.aspx.cs" Inherits="Contabilidad_printpdfestadocuenta"  UICulture="es" Culture="es-MX"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
  <%--  <style type="text/css">
      
        .auto-style2
        {
            font-size: 10pt;
            border-left-color: #A0A0A0;
            border-right-color: #C0C0C0;
            border-top-color: #A0A0A0;
            border-bottom-color: #C0C0C0;
            padding: 1px;
        }
      
    </style>--%>
</head>
<body>
    <form id="form1" runat="server">

        <table style="width: 100%;">
            <tr>
                <td>
                    <table style="width: 100%;">
                        <tr>
                            <td style="font-size: 20px; text-align: center;">
                                <asp:Label ID="Label2" runat="server" Font-Size="10pt" 
                                    Text="Cooperativa de Ahorro y Credito"></asp:Label>
                                &nbsp;<asp:Label ID="lblEmpresa" 
                                    runat="server" Font-Size="10pt" style="font-size: medium"></asp:Label>
                                <br />
                                <asp:Label ID="lblSucursal" runat="server" Font-Size="10pt"></asp:Label>
                                <br />
                                <asp:Label ID="lblFecha" runat="server" Font-Size="10pt"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:DataList ID="dtlEstadoCta" runat="server" DataKeyField="cue_codigo" OnItemDataBound="dtlEstadoCta_ItemDataBound" Width="100%" Style="font-size: xx-small">
                                    <ItemTemplate>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="font-size: small; font-weight: bold; width: 30px;">
                                                    Cuenta:&nbsp;
                                                    <asp:Label ID="lblNumCuenta" runat="server" Text='<%# Bind("cue_codigo") %>'></asp:Label>
                                                </td>
                                                <td style="font-size: small; font-weight: bold" class="auto-style1">
                                                    &nbsp;</td>
                                                <td style="width: 50px; font-size: small; font-weight: bold">
                                                    Saldo A:&nbsp;
                                                    <asp:Label ID="lblSaldoAnterior" runat="server" Text='<%# Bind("saldo_anterior") %>'></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="font-size: small; font-weight: bold;">
                                                    <asp:Label ID="lblDescripcion" runat="server" Text='<%# Bind("descripcion") %>'></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="font-size: small; font-weight: bold;">
                                                    <asp:GridView ID="grdEstadoCta" runat="server" AutoGenerateColumns="False" 
                                                        OnRowDataBound="grdBalance_RowDataBound" ShowFooter="True" Width="100%" 
                                                        Style="font-size: small" BackColor="White" BorderColor="White" 
                                                        BorderStyle="None" BorderWidth="1px" CellPadding="0" ForeColor="Black" 
                                                        GridLines="Vertical" CellSpacing="1">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="com_fecha" HeaderText="Fecha" >
                                                            <ControlStyle Width="40px" />
                                                            <FooterStyle Width="40px" />
                                                            <HeaderStyle Width="40px" HorizontalAlign="Center" />
                                                            <ItemStyle Width="40px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="com_numero" HeaderText="Comprob." >
                                                            <ControlStyle Width="40px" />
                                                            <FooterStyle Width="40px" />
                                                            <HeaderStyle Width="40px" HorizontalAlign="Center" />
                                                            <ItemStyle Width="40px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="com_beneficiario" HeaderText="Benefi." >
                                                            <ControlStyle Width="40px" />
                                                            <FooterStyle Width="40px" />
                                                            <HeaderStyle Width="40px" HorizontalAlign="Center" />
                                                            <ItemStyle Width="40px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="com_concepto" HeaderText="Concepto" >                                                           
                                                            </asp:BoundField>
                                                            <asp:TemplateField HeaderText="Cheque">
                                                                <FooterTemplate>
                                                                    <asp:Label ID="Label1" runat="server" Text="Totales ------&gt;"></asp:Label>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCheques" runat="server" Text='<%# Bind("com_cheque") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ControlStyle Width="50px" />
                                                                <FooterStyle Width="50px" />
                                                                <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                                                <ItemStyle Width="50px" HorizontalAlign="Right" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Debito">
                                                                <FooterTemplate>
                                                                    <asp:Label ID="lblTotalDebito" runat="server"></asp:Label>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDebito0" runat="server" Text='<%# Bind("debito") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterStyle HorizontalAlign="Right" />
                                                                <ControlStyle Width="50px" />
                                                                <FooterStyle Width="50px" />
                                                                <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                                                <ItemStyle Width="50px" HorizontalAlign="Right"/>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Credito">
                                                                <FooterTemplate>
                                                                    <asp:Label ID="lblTotalCredito" runat="server"></asp:Label>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCredito0" runat="server" Text='<%# Bind("credito") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ControlStyle Width="50px" />
                                                                <FooterStyle HorizontalAlign="Right" Width="50px" />
                                                                <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                                                <ItemStyle HorizontalAlign="Right" Width="50px" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="saldo" HeaderText="Saldo">
                                                                <ControlStyle Width="50px" />
                                                                <FooterStyle HorizontalAlign="Right" Width="50px" />
                                                                <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                                                <ItemStyle HorizontalAlign="Right" Width="50px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="com_Estado" HeaderText="E" >
                                                            <ControlStyle Width="10px" />
                                                            <FooterStyle Width="10px" />
                                                            <HeaderStyle Width="10px" HorizontalAlign="Center" />
                                                            <ItemStyle Width="10px" HorizontalAlign="Center" />
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <FooterStyle BackColor="#CCCC99" />
                                                        <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                                                        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                        <RowStyle BackColor="#F7F7DE" />
                                                        <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                        <SortedAscendingCellStyle BackColor="#FBFBF2" />
                                                        <SortedAscendingHeaderStyle BackColor="#848384" />
                                                        <SortedDescendingCellStyle BackColor="#EAEAD3" />
                                                        <SortedDescendingHeaderStyle BackColor="#575357" />
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 100%;">
                        <tr>
                            <td>&nbsp;</td>
                            <td style="font-size: medium; font-weight: bold">Debito</td>
                            <td style="font-size: medium; font-weight: bold">Credito</td>
                        </tr>
                        <tr>
                            <td style="font-size: large; font-weight: bolder">Totales------&gt;</td>
                            <td>
                                <asp:Label ID="lblDebito" runat="server" Style="font-size: medium; font-weight: 700"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCredito" runat="server" Style="font-size: medium; font-weight: 700"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
        </table>

        <div>
        </div>
    </form>
</body>
</html>
