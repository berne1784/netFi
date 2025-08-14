<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPageProgress.master" CodeFile="NominaEstadoCuenta.aspx.cs" Inherits="Nomina_NominaEstadoCuenta" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoEmpleado.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodigoEmpleado.UniqueID %>", "");
        }

        function PostBack()
        {
            alert("MENSAJE...");
            __doPostBack("<%= txtCodigoEmpleado.UniqueID %>", "");
        }

    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="ESTADO DE CUENTA" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text="Empleado: "></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodigoEmpleado" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtCodigoEmpleado_TextChanged"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreEmpleado" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
                                    <asp:Button ID="btnBuscaEmpleado" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaEmpleado_Click" />
                                    <input id="Hiddeni" type="hidden" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Fecha Incial: "></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFechaInicial" runat="server" Width="85px" Font-Bold="True"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFechaI" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicial" />
                                </td>
                                <td rowspan="2" style="width: 50px"></td>
                                <td>
                                    <asp:Button ID="btnGenera" runat="server" OnClientClick="this.disabled = true; this.value='Generando...'" UseSubmitBehavior="false" Text="GENERAR" CssClass="botonesFormularios" Height="30px" Width="100px" OnClick="btnGenera_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="Fecha Final: "></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFechaFinal" runat="server" Width="85px" Font-Bold="True"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </td>
                                <td>
                                    <asp:Button ID="btnImprimir" runat="server" Text="IMPRIMIR" Height="30px" Width="100px" OnClick="btnImprimir_Click" CssClass="botonesFormularios" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel1" runat="server" Height="300px">
                            <asp:GridView ID="grdEstadoCuenta" Width="100%" runat="server" CssClass="mGrid" EmptyDataText="No hay Datos..." AutoGenerateColumns="False">
                                <Columns>
                                    <asp:TemplateField HeaderText="Nro.Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCreditoGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaPagoGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Débito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDebitoGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDebitoGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Saldo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoGRDESTCUE" Text='<%# Eval("") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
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
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
