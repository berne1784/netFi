<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfplancuentas.aspx.cs" Inherits="printpdfplancuentas"  UICulture="es" Culture="es-MX"%>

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
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="text-align: center; font-size: 20px; font-weight: bold;">
                                    <asp:Label ID="lblEmpresa" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center">PLAN DE CUENTAS</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" Width="100%" Style="font-size: small" BorderStyle="None" GridLines="None">
                                        <Columns>
                                            <asp:BoundField DataField="cue_codigo" HeaderStyle-Width="30px" ItemStyle-Width="30px" HeaderText="Num Cuenta">
                                                <HeaderStyle Width="30px"></HeaderStyle>
                                                <ItemStyle Width="30px"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="cue_descripcion" HeaderText="Descripcion" />
                                            <asp:BoundField DataField="cue_grup_mov" HeaderStyle-Width="20px" ItemStyle-Width="20px" HeaderText="Tipo">
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                                <ItemStyle Width="20px"></ItemStyle>
                                            </asp:BoundField>
                                        </Columns>
                                        <RowStyle BorderStyle="None" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
