<%@ Page Language="C#" AutoEventWireup="true" CodeFile="lstOtros.aspx.cs" Inherits="Compras_lstCompras" UICulture="es" Culture="es-MX"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <style type="text/css">
        .modalPopup {
            border: 3px solid Gray;
            background-color: #ffffdd;
            padding: 3px;
        }

        .modalPopup {
            background-color: #ffffdd;
            border-width: 3px;
            border-style: solid;
            border-color: Gray;
            padding: 3px;
            width: 250px;
        }

            .modalPopup p {
                padding: 5px;
            }

            .modalPopup p {
                padding: 5px;
            }

        p {
            margin-bottom: 10px;
            line-height: 1.6em;
        }

        .popup_Container {
            background-color: #99A9B3;
            border: 2px solid #000000;
            padding: 0px 0px 0px 0px;
        }

        .popup_Titlebar {
            background: url(../Images/titlebar_bg.jpg);
            height: 29px;
        }

        .ModalPopupBG {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .TitlebarLeft {
            float: left;
            padding-left: 5px;
            padding-top: 5px;
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: 12px;
            color: #FFFFFF;
        }

        .TitlebarRight {
            background: url(../Images/cross_icon_normal.png);
            background-position: right;
            background-repeat: no-repeat;
            height: 15px;
            width: 16px;
            float: right;
            cursor: pointer;
            margin-right: 5px;
            margin-top: 5px;
        }

        .configuracionControles {
            font-size: 10px;
            font-family: Verdana;
            height: 18px;
        }
    </style>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
        }
        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                        __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
    </script>


</head>
<body style="height: 419px">
    <form id="form1" runat="server">
        <div style="height: 415px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="popup_Container">
                        <div class="popup_Titlebar" id="PopupHeader">
                            <div class="TitlebarLeft">
                                Otros
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>
                        <div id="cho" class="container">
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCodigoDoc" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodProv" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodigoBod" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblNumFac" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblNumLinea" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblIva" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>&nbsp;</td>
                                                <td>&nbsp;</td>
                                                <td>&nbsp;</td>
                                                <td>&nbsp;</td>
                                                <td rowspan="4" style="width: 100px">
                                                    <asp:Button ID="cmdAgregar" runat="server" Text="Agregar" OnClick="cmdAgregar_Click" />
                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>Sucursal</td>
                                                <td>Numero Cuenta</td>
                                                <td>Descripcion</td>
                                                <td>Valor</td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:DropDownList ID="cmbSucursales" runat="server" Width="200px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" Width="100px"></asp:TextBox>
                                                    <asp:LinkButton ID="lnkSocio" runat="server" Text="..."></asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                        OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                        OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                                        TargetControlID="lnkSocio">
                                                    </asp:ModalPopupExtender>
                                                    <input id="Hidden1" type="hidden" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
                                                    <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>

                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtValor" runat="server" Width="80px"></asp:TextBox>
                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" style="font-size: x-large; font-weight: bold; text-align: center">
                                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: right">
                                        <table style="width:100%;">
                                            <tr>
                                                <td style="text-align: left">
                                                    <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" Text="Grabar" />
                                                </td>
                                                <td>&nbsp;</td>
                                                <td>Valor Total de Gastos&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblValorGasto" runat="server"></asp:Label>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView ID="grdGastos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" style="font-size: small" Width="100%" OnRowCommand="grdGastos_RowCommand">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="CODIGOSUCURSAL" HeaderText="Cod Suc." />
                                                <asp:BoundField DataField="SUCURSAL" HeaderText="Sucursal" />
                                                <asp:BoundField DataField="CODIGOCUENTA" HeaderText="Num Cuenta" />
                                                <asp:BoundField DataField="CUENTA" HeaderText="Cuenta" />
                                                <asp:BoundField DataField="VALOR" HeaderText="Valor" />
                                                <asp:BoundField DataField="LINEA" HeaderText="Linea" />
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
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: right">Total&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblTotal" runat="server"></asp:Label>
                                        &nbsp;&nbsp;&nbsp;&nbsp; </td>
                                </tr>
                            </table>

                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkay" value="Done" type="button" />
                                <input id="btnCancel" value="Cancel" type="button" />
                            </div>
                            <div id="pnlListado" style="display: none;">
                                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=1&codigocuenta=&textoretorno=Hidden1"
                                    style="height: 500px; width: 900px;"></iframe>
                            </div>

                            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                                Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                        </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
