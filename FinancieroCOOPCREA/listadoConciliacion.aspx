<%@ Page Language="C#" AutoEventWireup="true" CodeFile="listadoConciliacion.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <style type="text/css">
        .modalPopup
        {
            border: 3px solid Gray;
            background-color: #ffffdd;
            padding: 3px;
        }

        .modalPopup
        {
            background-color: #ffffdd;
            border-width: 3px;
            border-style: solid;
            border-color: Gray;
            padding: 3px;
            width: 250px;
        }

            .modalPopup p
            {
                padding: 5px;
            }

            .modalPopup p
            {
                padding: 5px;
            }

        p
        {
            margin-bottom: 10px;
            line-height: 1.6em;
        }

        .popup_Container
        {
            background-color: #fffeb2;
            border: 2px solid #000000;
            padding: 0px 0px 0px 0px;
        }

        .popup_Titlebar
        {
            background: url(Images/titlebar_bg.jpg);
            height: 29px;
        }

        .ModalPopupBG
        {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .TitlebarLeft
        {
            float: left;
            padding-left: 5px;
            padding-top: 5px;
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: 12px;
            color: #FFFFFF;
        }

        .TitlebarRight
        {
            background: url(Images/cross_icon_normal.png);
            background-position: right;
            background-repeat: no-repeat;
            height: 15px;
            width: 16px;
            float: right;
            cursor: pointer;
            margin-right: 5px;
            margin-top: 5px;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo, textoretorno) {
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
                                Conciliaciones
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <div style="width: 100%; height: 300px; overflow: scroll;">
                                        <asp:GridView ID="grdPlanCuentas" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPlanCuentas_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Num COnciliacion" ItemStyle-Width="100px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="txtNumCuenta" runat="server" ReadOnly="true"
                                                            Text='<%# Eval("numero_conciliacion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="100px" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="fecha_hora_sistema" HeaderText="F H Sistema" />
                                                <asp:BoundField DataField="fecha_inicial" HeaderText="Fecha Inicial" />
                                                <asp:BoundField DataField="fecha_final" HeaderText="Fecha Final" />
                                                <asp:BoundField DataField="usuario_elabora" HeaderText="Elaborado" />
                                                <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-Width="100px">
                                                    <ItemStyle Width="100px" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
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
