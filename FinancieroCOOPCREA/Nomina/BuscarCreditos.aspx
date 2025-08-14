<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPopup.master" CodeFile="BuscarCreditos.aspx.cs" Inherits="Nomina_BuscarCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('HiddenTD').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodEmpleado.ClientID %>').value = document.getElementById('Hiddeni').value;
             __doPostBack("<%= txtCodEmpleado.UniqueID %>", "");
         }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td>
                        <div class="anchoPopup">
                            <div id="PopupHeader">
                                <div class="TitlebarLeft">BUSQUEDA DE CRÉDITOS</div>
                                <div class="TitlebarRight" onclick="cancel();">
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td align="center">
                                    <asp:Label ID="Label1" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="True">
                                        <asp:ListItem Value="CE" Selected="True">Por Empleado: </asp:ListItem>
                                        <asp:ListItem Value="NC">Por Numero Credito: </asp:ListItem>
                                        <asp:ListItem Value="FE">Por Fechas: </asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlEmpleado" runat="server">
                                        <asp:Label ID="Label2" runat="server" Text="Empleado: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodEmpleado" runat="server" AutoPostBack="True" Width="50px" OnTextChanged="txtCodEmpleado_TextChanged"></asp:TextBox>
                                        <asp:TextBox ID="txtNombreEmpleado" runat="server" Width="250px" Enabled="False"></asp:TextBox>
                                        <asp:Button ID="btnBuscaClientes" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaClientes_Click" />
                                        <input id="Hiddeni" type="hidden" />
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlNroCredito" runat="server">
                                        <asp:Label ID="Label3" runat="server" Text="Nro. Credito: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtNumeroCredito" runat="server" Width="70px"></asp:TextBox>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlFechaIni" runat="server">
                                        <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" Width="85px" Font-Bold="True"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlFechaFin" runat="server">
                                        <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtFechaFinal" runat="server" Width="85px" Font-Bold="True"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </asp:Panel>
                                </td>
                                <td align="center">
                                    <asp:ImageButton ID="imgBtnBuscar" runat="server" ImageUrl="~/icon/BuscarPopup.png" Width="40px" OnClick="imgBtnBuscar_Click" />
                                    <br />
                                    <asp:Label ID="Label4" runat="server" Text="Buscar"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                            <asp:GridView ID="grdDatos" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdDatos_RowCommand" EmptyDataText="No existen resgistros de créditos con el tipo de busqueda seleccionado..">
                                <Columns>
                                    <asp:TemplateField HeaderText="#Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDDATOS" Text='<%# Eval("codigo_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Emp.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpleadoGRDDATOS" Text='<%# Eval("codigo_empleado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Emp.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreEmpleadoGRDDATOS" Text='<%# Eval("nombre_empleado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCreditoGRDDATOS" Text='<%# Convert.ToDateTime(Eval("fecha_credito")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto Solicitado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoSoliGRDDATOS" Text='<%# Eval("monto_solicitado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPalzoGRDDATOS" Text='<%# Eval("Plazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Periodicidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodicidadGRDDATOS" Text='<%# Eval("periodicidad") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoCreditoGRDDATOS" Text='<%# Eval("estado_credito")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
