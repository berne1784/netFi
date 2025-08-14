<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="BusquedaConciliacion.aspx.cs" Inherits="Contabilidad_BusquedaConciliacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function mostrarMensaje(me) {
            window.parent.document.getElementById('HiddenBP1').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodCuenta.ClientID %>').value = document.getElementById('hdI').value;
            __doPostBack("<%= txtCodCuenta.UniqueID %>", "");
        }
        function Cancelar() {
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-7">
                <div class="modal-header">
                    <div>
                        <h2>BUSQUEDA CONCILIACIÓN BANCARIA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <table width="100%">
                        <tr>
                            <td>
                                <table border="1px" width="100%">
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label3" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                            <br />
                                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="True">
                                                <asp:ListItem Selected="True" Value="C">Número de Conciliación</asp:ListItem>
                                                <asp:ListItem Value="CC">Cuenta</asp:ListItem>
                                                <asp:ListItem Value="CDES">Descripción Cuenta</asp:ListItem>
                                                <asp:ListItem Value="F">Fecha</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label1" runat="server" Text="# de Conciliación"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodConciliacion" runat="server" Width="60px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label4" runat="server" Text="Cuenta"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodCuenta" runat="server" Width="77px" AutoPostBack="True"></asp:TextBox>
                                            <asp:Button ID="btnBusCuenta" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBusCuenta_Click" />
                                            <asp:TextBox ID="txtDescripcionCuenta" runat="server" Width="200px"></asp:TextBox>
                                            <input id="hdI" type="hidden" />

                                        </td>
                                        <td>
                                            <asp:Panel ID="pnlFechaIni" runat="server">
                                                <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="TxtFechaInicial" runat="server" Width="75px" Font-Bold="False"></asp:TextBox>
                                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                            </asp:Panel>
                                        </td>
                                        <td>
                                            <asp:Panel ID="pnlFechaFin" runat="server">
                                                <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaFinal" runat="server" Width="75px" Font-Bold="False"></asp:TextBox>
                                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                            </asp:Panel>
                                        </td>
                                        <td align="center">
                                            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/icon/BuscarPopup.png" Width="40px" OnClick="ImageButton2_Click" />
                                            <br />
                                            <asp:Label ID="Label2" runat="server" Text="Buscar"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Panel ID="Panel1" runat="server" Height="300px">
                                    <asp:GridView ID="grdConciliacion" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdConciliacion_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#Conciliación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroConciliacionGRDCON" Text='<%# Eval("numero_conciliacion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaCodGRDCON" Text='<%# Eval("cue_codigo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaDescripcionGRDCON" Text='<%# Eval("cue_descripcion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="VALOR CONCILIADO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorConciliadoGRDCON" Text='<%# Eval("valor_conciliado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDCON" Text='<%# Eval("fecha_hora") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>

            <%--<asp:Button ID="cmdCTAI" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAI_Click" />--%>
            <%--<asp:Button ID="cmdCTAF" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAF_Click" />--%>
            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlPlanCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlPlanCuentas" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="height: 650px; width: 1000px;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
