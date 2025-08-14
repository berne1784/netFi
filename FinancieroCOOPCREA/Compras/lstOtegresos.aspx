<%@ Page Language="C#" AutoEventWireup="true" CodeFile="lstOtegresos.aspx.cs" Inherits="Compras_lstOtegresos" %>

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
    
.configuracionControles{
    font-size:10px;
    font-family:Verdana;
    height: 18px;
}

    </style>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me, tipodoc, descdoc) {
            window.parent.document.getElementById('hddCodigo').value = me;
            window.parent.document.getElementById('hddTipoDoc').value = tipodoc;
            window.parent.document.getElementById('hddDescDoc').value = descdoc;
            window.parent.document.getElementById('btnOkay1').click();
        }
        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }
    </script>


</head>
<body>
    <form id="form1" runat="server">
        <div style="height: 415px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="popup_Container">
                        <div class="popup_Titlebar" id="PopupHeader">
                            <div class="TitlebarLeft">
                                Busca de Documentos&nbsp;
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>
                        <div id="cho" class="container">
                            <table style="width: 100%;">
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView ID="grdDatosDocs" runat="server" Width="100%" 
                                            AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" 
                                            GridLines="None" OnRowCommand="grdDatosDocs_RowCommand" 
                                            OnSelectedIndexChanged="grdDatosDocs_SelectedIndexChanged" 
                                            style="margin-top: 0px">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Codigo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--<asp:BoundField DataField="CODIGO_DOCUMENTO" HeaderText="Codigo" />--%>

                                                <asp:TemplateField HeaderText="Tipo Documento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoDoc" Text='<%# Eval("TIPO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--<asp:BoundField DataField="TIPO_DOCUMENTO" HeaderText="Tipo Documento" />--%>
                                                
                                                <asp:TemplateField HeaderText="DESCRIPCION">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescDoc" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>                                                
                                                <%-- <asp:BoundField DataField="DESCRIPCION" HeaderText="Descripcion" />--%>
                                                <asp:BoundField DataField="FECHA" HeaderText="Fecha" />
                                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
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
                                    <td>
                                        <table style="width:100%;">
                                            <tr>
                                                <td style="width: 150px"><strong>#</strong> Documento:</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodDoc" runat="server" Width="150px"></asp:TextBox>
                                                </td>
                                                <td rowspan="3">
                                                    &nbsp;</td>
                                                <td rowspan="3">
                                                    &nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">&nbsp;</td>
                                                <td>
                                                    &nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">&nbsp;</td>
                                                <td>
                                                    <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" 
                                                        Text="Buscar" />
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
