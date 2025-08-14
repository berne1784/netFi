<%@ Page Language="C#" AutoEventWireup="true" CodeFile="listadoPlanCuentas.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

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
                                Plan Cuentas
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
                                                <asp:TemplateField HeaderText="Num Cuenta" ItemStyle-Width="100px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="txtNumCuenta" runat="server" ReadOnly="true"
                                                            Text='<%# Eval("cue_codigo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="txtNomCuenta" runat="server" ReadOnly="true"
                                                            Text='<%# Eval("cue_descripcion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="cue_grup_mov" HeaderText="Tipo"  ItemStyle-Width="100px" />
                                                <asp:ButtonField CommandName="salir" Text="Seleccionar"  ItemStyle-Width="100px"/>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 150px">Numero Cuenta</td>
                                            <td style="width: 200px">
                                                <asp:TextBox ID="txtNumCuentaBus" runat="server" Width="150px"></asp:TextBox>
                                            </td>
                                            <td rowspan="2" style="width: 230px">
                                                <asp:RadioButtonList ID="optOpciones" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="M" Selected="True">Movimiento</asp:ListItem>
                                                    <asp:ListItem Value="G">Grupo</asp:ListItem>
                                                    <asp:ListItem Value="T">Todos</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                            <td rowspan="2">
                                                <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" style="height: 26px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 150px">Nombre Cuenta</td>
                                            <td style="width: 200px">
                                                <asp:TextBox ID="txtNombreCuentaBus" runat="server" Width="150px"></asp:TextBox>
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
