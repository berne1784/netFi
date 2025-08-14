<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfbalancegeneral.aspx.cs" Inherits="Contabilidad_printpdfbalancegeneral" UICulture="es" Culture="es-MX" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
   <%-- <style type="text/css">
        .auto-style1
        {
            font-size: medium;
            border-left-color: #A0A0A0;
            border-right-color: #C0C0C0;
            border-top-color: #A0A0A0;
            border-bottom-color: #C0C0C0;
            padding: 1px;
        }
        .auto-style2
        {
            font-size: small;
            border-left-color: #A0A0A0;
            border-right-color: #C0C0C0;
            border-top-color: #A0A0A0;
            border-bottom-color: #C0C0C0;
            padding: 1px;
        }
    </style>--%>
  <%--  <style type="text/css">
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
                    <td style="font-size: 20px; text-align: center;" colspan="5">
                        <table style="width: 100%;">
                            <tr>
                                <td colspan="1" rowspan="1">
                                    &nbsp;<asp:Label ID="Label1" 
                                        runat="server" Font-Size="10pt" Text="Cooperativa de Ahorro y Credito  "></asp:Label>
&nbsp;<asp:Label ID="lblEmpresa" runat="server" Font-Size="10pt" Font-Bold="False" 
                                        Font-Underline="False" TabIndex="1"></asp:Label>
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
                                    <asp:GridView ID="grdBalance" runat="server" Width="100%" 
                                        OnRowDataBound="grdBalance_RowDataBound" Style="font-size: small" 
                                        AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" 
                                        BorderStyle="None" BorderWidth="1px" CellPadding="0" ForeColor="Black" 
                                        GridLines="Vertical">
                                        <AlternatingRowStyle Width="60px" />
                                        <Columns>
                                            <asp:BoundField DataField="Cuenta" HeaderText="Cuenta">
                                            <ControlStyle Width="60px" BorderStyle="None" />
                                            <FooterStyle Width="30px" BorderStyle="Outset" />
                                            <HeaderStyle Width="30px" />
                                            <ItemStyle Width="40px" HorizontalAlign="Left" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" 
                                                ApplyFormatInEditMode="True" FooterText="hola mundo">
                                            <ControlStyle Width="150px" BorderColor="White" BorderWidth="0px" 
                                                Font-Size="6pt" />
                                            <FooterStyle Width="150px" />
                                            <HeaderStyle Width="150px" />
                                            <ItemStyle Width="170px" HorizontalAlign="Left" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nivel6" HeaderText="Nivel6">
                                            <ControlStyle Width="30px" />
                                            <FooterStyle Width="30px" />
                                            <HeaderStyle Width="30px" />
                                            <ItemStyle Width="30px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nivel5" HeaderText="Nivel5">
                                            <ControlStyle Width="50px" />
                                            <FooterStyle Width="50px" />
                                            <HeaderStyle Width="50px" />
                                            <ItemStyle Width="50px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nivel4" HeaderText="Nivel4">
                                            <ControlStyle Width="50px" />
                                            <FooterStyle Width="50px" />
                                            <HeaderStyle Width="50px" />
                                            <ItemStyle Width="50px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nivel3" HeaderText="Nivel3">
                                            <ControlStyle Width="50px" />
                                            <FooterStyle Width="50px" />
                                            <HeaderStyle Width="50px" />
                                            <ItemStyle Width="50px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nivel2" HeaderText="Nivel2">
                                            <ControlStyle Width="50px" />
                                            <FooterStyle Width="50px" />
                                            <HeaderStyle Width="50px" />
                                            <ItemStyle Width="50px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nivel1" HeaderText="Nivel1">
                                            <ControlStyle Width="80px" />
                                            <FooterStyle Width="80px" />
                                            <HeaderStyle Width="80px" />
                                            <ItemStyle Width="80px" />
                                            </asp:BoundField>
                                        </Columns>
                                        <EditRowStyle Font-Size="4pt" />
                                        <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                        <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                                        <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                        <SortedAscendingCellStyle BackColor="#F7F7F7" />
                                        <SortedAscendingHeaderStyle BackColor="#4B4B4B" />
                                        <SortedDescendingCellStyle BackColor="#E5E5E5" />
                                        <SortedDescendingHeaderStyle BackColor="#242121" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="5">
                        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="5">
                        <table style="width: 100%;">
                            <tr>
                                <td style="text-align: center;" class="auto-style1"> ___________________<br />
                                    CONTADORA<br />
                                    CPA. Maria Eugenia Leon<br />
                                    
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>

                                <td style="width: auto; text-align: center;">&nbsp;</td>
                                
                                <td style="width: auto; text-align: center;">___________________<br />
                                    GERENTE<br />
                                    Ing. Patricio Barzallo M.<br />
                                    </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                                <td style="width: 20%; text-align: center;">&nbsp;</td>
                    <td>&nbsp;</td>
                                <td style="width: 20%; text-align: center;">&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
