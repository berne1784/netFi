<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfretencion.aspx.cs" Inherits="printpdfretencion"  UICulture="es" Culture="es-MX"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    

    
  
</head>
<body style="height: 498px; margin-right: 10px">
    <form id="form1" runat="server" >
        <div>
            <table style="width: 100%; height: 285px; margin-top: 0px;">
                <tr>
                    <td colspan="2" style="text-align: center; font-size: 24px;" 
                        class="auto-style1">&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center; font-size: 24px;" 
                        class="auto-style1">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">Periodo Fiscal:&nbsp;&nbsp;&nbsp;
                        2014</td>
                    <td class="auto-style11">Factura:&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblNumReteDoc" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">Nombre o Razon Social:&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblRazonSocial" runat="server"></asp:Label>
                    </td>
                    <td class="auto-style9">Cedula o RUC:
                        <asp:Label ID="lblCedulaRuc" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2"></td>
                    <td class="auto-style11">Telefono: 
                        <asp:Label ID="lblTelefono" runat="server"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style11">&nbsp;Fecha:
                        <asp:Label ID="lblFecha" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style11">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style11">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style11">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style11">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td rowspan="2" style="vertical-align: top">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                </tr>
            </table>
        </div>
        <asp:GridView ID="grdDetalleRet" runat="server" AutoGenerateColumns="False" 
            ShowFooter="True" Style="font-size: small; margin-top: 9px;" Width="91%" GridLines="Vertical" 
            OnRowDataBound="grdDetalleRet_RowDataBound" BorderColor="Black" 
            BorderStyle="Inset" BorderWidth="1px" Font-Names="Courier New" 
            Font-Size="10pt" CellSpacing="-1" Height="144px">
            <Columns>
                <asp:BoundField DataField="Tipo" HeaderText="Tipo" HeaderStyle-Width="10px" ItemStyle-Width="10px" FooterStyle-Width="10px">
                    <FooterStyle Width="10px"/>

                 <HeaderStyle BackColor="#FFFFFF" Font-Bold="True" ForeColor="Black" 
                    BorderColor="#000084" Font-Size="12pt" BorderWidth="1px"/>

<ItemStyle Width="10px" Font-Names="Courier New" Font-Size="12pt"></ItemStyle>
                </asp:BoundField>
                <asp:BoundField DataField="Clase" HeaderText="Clase" HeaderStyle-Width="10px" ItemStyle-Width="10px" FooterStyle-Width="10px">
                    <FooterStyle Width="10px"></FooterStyle>
                 <HeaderStyle BackColor="#FFFFFF" Font-Bold="True" ForeColor="Black" BorderColor="#000084" Font-Size="12pt"/>
                    <ItemStyle Width="10px" Font-Names="Courier New" Font-Size="12pt"></ItemStyle>
                </asp:BoundField>
                <asp:BoundField DataField="Descripcion" HeaderText="Descripcion">
                 <HeaderStyle BackColor="#FFFFFF" Font-Bold="True" ForeColor="Black" BorderColor="#000084" Font-Size="12pt"/>
                <ItemStyle Font-Names="Courier New" Font-Size="12pt" />
                </asp:BoundField>
                <asp:BoundField DataField="Base" HeaderText="Base" ItemStyle-Width="10px" HeaderStyle-Width="10px" FooterStyle-Width="10px">
                    <FooterStyle Width="10px"></FooterStyle>
                 <HeaderStyle BackColor="#FFFFFF" Font-Bold="True" ForeColor="Black" BorderColor="#000084" Font-Size="12pt"/>
                    <ItemStyle Width="12px" Font-Names="Courier New" Font-Size="12pt"></ItemStyle>
                </asp:BoundField>
                <asp:TemplateField HeaderText="Proc." ItemStyle-Width="10px" HeaderStyle-Width="10px" FooterStyle-Width="10px">
                    <ItemTemplate>
                        <asp:Label ID="lblProc" Text='<%# Bind("Porcentaje") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="Label2" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                    <FooterStyle Width="10px" Font-Names="Courier New" Font-Size="12pt"></FooterStyle>
                 <HeaderStyle BackColor="#FFFFFF" Font-Bold="True" ForeColor="Black" BorderColor="#000084" Font-Size="12pt"/>
                    <ItemStyle Width="12px" Font-Names="Courier New" Font-Size="12pt"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Valor" ItemStyle-Width="10px" HeaderStyle-Width="10px" FooterStyle-Width="10px">
                    <ItemTemplate>
                        <asp:Label ID="lblValor" Text='<%# Bind("Valor") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblValorTotal" runat="server"></asp:Label>
                    </FooterTemplate>
                    <FooterStyle Width="10px" Font-Names="Courier New" Font-Size="12pt"></FooterStyle>
                 <HeaderStyle BackColor="#FFFFFF" Font-Bold="True" ForeColor="Black" BorderColor="#000084" Font-Size="12pt"/>
                    <ItemStyle Width="10px" Font-Names="Courier New" Font-Size="12pt"></ItemStyle>
                </asp:TemplateField >
            </Columns>
        </asp:GridView >
    </form>
</body>
</html>
