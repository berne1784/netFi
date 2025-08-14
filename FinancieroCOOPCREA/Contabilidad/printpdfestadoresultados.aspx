<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfestadoresultados.aspx.cs" Inherits="Contabilidad_printpdfbalancegeneral"  UICulture="es" Culture="es-MX"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>

</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table style="width:100%;">
            <tr>
                <td style="font-size: 20px; text-align: center;">
                    <table style="width:100%;">
                        <tr>
                            <td>
                                <span 
                                    class="auto-style2">&nbsp;</span><asp:Label ID="Label1" runat="server" 
                                    Font-Size="10pt" Text="Cooperativa de Ahorro y Credito  "></asp:Label>
&nbsp;<asp:Label ID="lblEmpresa" runat="server" Font-Size="10pt"></asp:Label>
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
                                    OnRowDataBound="grdBalance_RowDataBound" style="font-size: small" 
                                    AutoGenerateColumns="False" GridLines="None">
                                <Columns>
                                    <asp:BoundField DataField="Cuenta" HeaderText="Cuenta">
                                    <ControlStyle Width="40px" />
                                    <FooterStyle Width="40px" />
                                    <HeaderStyle Width="40px" />
                                    <ItemStyle Width="50px" HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" >
                                    <ItemStyle HorizontalAlign="Left" Width="150px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="nivel5" HeaderText="Nivel 5">
                                    <ControlStyle Width="70px" />
                                    <FooterStyle Width="70px" />
                                    <HeaderStyle Width="70px" />
                                    <ItemStyle Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="nivel4" HeaderText="Nivel 4">
                                    <ControlStyle Width="70px" />
                                    <FooterStyle Width="70px" />
                                    <HeaderStyle Width="70px" />
                                    <ItemStyle Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="nivel3" HeaderText="Nivel 3">
                                    <ControlStyle Width="70px" />
                                    <FooterStyle Width="70px" />
                                    <HeaderStyle Width="70px" />
                                    <ItemStyle Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="nivel2" HeaderText="Nivel 2">
                                    <ControlStyle Width="70px" />
                                    <FooterStyle Width="70px" />
                                    <HeaderStyle Width="70px" />
                                    <ItemStyle Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="nivel1" HeaderText="Nivel 1">
                                    <ControlStyle Width="70px" />
                                    <FooterStyle Width="70px" />
                                    <HeaderStyle Width="70px" />
                                    <ItemStyle Width="70px" />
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
                                    </td>

                                <td style="width: auto; text-align: center;"><br />
                                    <br />
                                    </td>
                                
                                <td style="width: auto; text-align: center;">___________________<br />
                                    GERENTE<br />
                                    Ing. Patricio Barzallo M.<br />
                                    </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            <!--Comentario en HTML<tr>
                <td>&nbsp;</td>
                            <td style="width: 20%; text-align: center;">&nbsp;</td>
                <td>&nbsp;</td>
                            <td style="width: 20%; text-align: center;">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            -->
        </table>
    
    </div>
    </form>
</body>
</html>
