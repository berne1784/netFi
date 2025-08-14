<%@ Page Language="C#" AutoEventWireup="true" CodeFile="lstProductos.aspx.cs" Inherits="listados_listadoProductos" UICulture="es" Culture="es-MX"  %>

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
            background-color: #fffeb2;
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
    
.grids {
    background-color:#012840;
    border-color:Black;
    border:1px;
    padding:2px;
    color:black;
    width:600px;
    margin-bottom:10px;
}

.cabeceraTabla {
    color:white;
    background-color:#012840;
    font-weight:bold;
}

.fila {
    background-color:white;
}

        .auto-style1 {
            width: 140px;
        }

    </style>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo,textoretorno) {
            window.parent.document.getElementById(textoretorno).value = codigo;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
    </script>

</head>
<body style="height: 425px">
    <form id="form1" runat="server">
        <div style="height: 420px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="popup_Container">
                        <div class="popup_Titlebar" id="PopupHeader">
                            <div class="TitlebarLeft">
                                Productos
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <div style="width: 100%; height: 300px; overflow: scroll;">
                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="grids" GridLines="None" onrowcommand="GridView1_RowCommand" Width="100%">
                                            <RowStyle CssClass="fila" />
                                            <Columns>
                                                <asp:BoundField DataField="PROD_CODIGO" FooterStyle-Width="5%" HeaderStyle-Width="5%" HeaderText="Código" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="5%" />
                                                <asp:BoundField DataField="PROD_DESCRIPCION" HeaderText="Descripción" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="CUE_CODIGO" HeaderText="Cuenta Contable" ItemStyle-HorizontalAlign="Center" />
                                                <asp:ButtonField CommandName="salir" ItemStyle-HorizontalAlign="Center" Text="Seleccionar" />
                                            </Columns>
                                            <FooterStyle CssClass="pieTabla" />
                                            <HeaderStyle CssClass="cabeceraTabla" />
                                            <PagerStyle CssClass="paginadorTabla" />
                                            <SelectedRowStyle CssClass="filaSeleccionada" />
                                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td rowspan="2" style="width: 50%">
                                                <table style="width:100%;">
                                                    <tr>
                                                        <td class="auto-style1">Nombre Producto</td>
                                                        <td>
                                                            <asp:TextBox ID="txtFiltro" runat="server" Width="150px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style1">Codigo Producto</td>
                                                        <td>
                                                            <asp:TextBox ID="txtCodigoProducto" runat="server" Width="150px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style1">&nbsp;</td>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 150px">
                                                <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" style="height: 26px" Text="Buscar" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
