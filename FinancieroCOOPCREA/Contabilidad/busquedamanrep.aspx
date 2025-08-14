<%@ Page Language="C#" AutoEventWireup="true" CodeFile="busquedamanrep.aspx.cs" Inherits="Contabilidad_busquedamanrep" %>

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

        .auto-style1 {
            width: 100px;
        }

        .auto-style2 {
            width: 75px;
        }

        .auto-style4 {
            width: 204px;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddBusMat').value = codigo;
            window.parent.document.getElementById('btnOkay2').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel2').click();
        }
    </script>

</head>
<body style="height: 550px">
    <form id="form1" runat="server">
        <div style="height: 555px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="popup_Container">
                        <div class="popup_Titlebar" id="PopupHeader">
                            <div class="TitlebarLeft">
                                Retencion
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>
                        <table style="width: 100%;">
                            <tr>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="grdReporte" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdReporte_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigo" Text='<%# Eval("REP_CODIGO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <ControlStyle Width="100px" />
                                                <FooterStyle Width="100px" />
                                                <HeaderStyle Width="100px" />
                                                <ItemStyle Width="100px" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="REP_DESCRIPCION" HeaderText="Descripcion" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" >
                                                <ControlStyle Width="100px" />
                                                <HeaderStyle Width="100px" />
                                                <ItemStyle Width="100px" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </form>
</body>
</html>
