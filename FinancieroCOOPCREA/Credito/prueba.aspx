<%@ Page Language="C#" AutoEventWireup="true" CodeFile="prueba.aspx.cs" Inherits="Credito_prueba" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
                                <td>Fec. Ingreso</td>
                                <td>Direccion</td>
                                <td>Calle Principal</td>
                                <td>Numero</td>
                                <td>Calle Segundaria</td>
                                <td rowspan="4" style="width: 50px">
                                    <asp:Button ID="cmdAgregarConyuge" OnClick="cmdAgregarConyuge_Click" runat="server" Text="Agregar" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtFechaIngresoConyuge" runat="server"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtDireccionConyuge" runat="server"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCallePrincipalConyuge" runat="server"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtNumeroConyuge" runat="server" Width="50px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCalleSegundariaConyuge" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>Sector</td>
                                <td>Telefonos</td>
                                <td>Residencia</td>
                                <td>Tiempo</td>
                                <td>Tipo_tiempo</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtSectorConyuge" runat="server"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtTelefonosConyuge" runat="server" Width="70px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:DropDownList ID="cmbResidenciaConyuge" runat="server">
                                        <asp:ListItem Value="P">Propia</asp:ListItem>
                                        <asp:ListItem Value="A">Alquilada</asp:ListItem>
                                        <asp:ListItem Value="O">Otros</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtTiempoConyuge" runat="server" Width="50px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:DropDownList ID="cmbTipoTiempoConyuge" runat="server">
                                        <asp:ListItem Value="D">Dias</asp:ListItem>
                                        <asp:ListItem Value="M">Meses</asp:ListItem>
                                        <asp:ListItem Value="A">Años</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>

                        <div style="width: 100%; height: 150px; overflow: scroll;">
                            <asp:GridView ID="grdDireccionesConyuge" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Style="font-size: x-small" OnRowCommand="grdDireccionesConyuge_RowCommand">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:BoundField DataField="fechaingreso" HeaderText="F. Ingreso" />
                                    <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                    <asp:BoundField DataField="calleprincipal" HeaderText="Calle Principal" />
                                    <asp:BoundField DataField="numero" HeaderText="Numero" />
                                    <asp:BoundField DataField="callesegundaria" HeaderText="Calle Segundaria" />
                                    <asp:BoundField DataField="sector" HeaderText="Sector" />
                                    <asp:BoundField DataField="telefonos" HeaderText="Telefonos" />
                                    <asp:BoundField DataField="residencia" HeaderText="Residencia" />
                                    <asp:BoundField DataField="nomresidencia" HeaderText="Nom Residencia" />
                                    <asp:BoundField DataField="tipotiempo" HeaderText="T Tiempo" />
                                    <asp:BoundField DataField="nomtipotiempo" HeaderText="Nom. Tiempo" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
            </table>


        </div>
    </form>
</body>
</html>
