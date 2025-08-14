<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="CCPopupNotificaciones.aspx.cs" Inherits="ContactCenter_CCPopupNotificaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelNoti').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>Notificaciones</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div>
                        <div style="display: none">
                            <asp:Label ID="lblA" runat="server" Text="Label"></asp:Label>
                        </div>
                        <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="0" Style="height: auto;"
                            Width="100%" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS">
                                <ContentTemplate>
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label1" runat="server" Text="Notificaciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-3">
                                                        <asp:Label ID="Label3" runat="server" Text="Crédito:"></asp:Label>
                                                    </div>
                                                    <div class="col-7">
                                                        <asp:TextBox ID="txtNumeroCredito" runat="server" CssClass="col-7" OnBlur="CargarDatos()" Width="60px"></asp:TextBox>
                                                        <%--<asp:Button ID="btnBuscaCredito" runat="server" Text="..." />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                            CancelControlID="btnCancel" Drag="True" OkControlID="btnOkay"
                                                            OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                                            PopupControlID="Panel1" TargetControlID="btnBuscaCredito" DynamicServicePath="" Enabled="True">
                                                        </asp:ModalPopupExtender>
                                                        <input id="hidCodigoCredito" type="hidden" />--%>
                                                    </div>
                                                </div>
                                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-3">
                                                        <asp:Label ID="Label4" runat="server" Text="Valor:"></asp:Label>
                                                    </div>
                                                    <div class="col-7">
                                                        <asp:TextBox ID="txtValor" runat="server" AutoPostBack="True" CssClass="col-9 txt-align-right" OnTextChanged="txtValor_TextChanged"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-4 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label5" runat="server" Text="No. Notificación:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtNotificacion" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label6" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label7" runat="server" Text="Socio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label8" runat="server" Text="# Archivo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNumArchivo" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label9" runat="server" Text="Dirección:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label10" runat="server" Text="Celular:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtCelular" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label11" runat="server" Text="Cédula:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label12" runat="server" Text="Información de Notificaciones y Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label13" runat="server" Text="Tipo:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtCodTipoNotifica" runat="server" AutoPostBack="True" OnTextChanged="txtCodTipoNotifica_TextChanged" ReadOnly="True" CssClass="col-1"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbTiposNotificaciones" runat="server" CssClass="col-8" AutoPostBack="True" OnSelectedIndexChanged="cmbTiposNotificaciones_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div class="col-1">
                                                    <asp:Label ID="Label14" runat="server" Text="Fecha:"></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:TextBox ID="txtFecha" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label15" runat="server" Text="Producto:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreProducto" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label16" runat="server" Text="Moneda:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                    <asp:TextBox ID="txtNomMoneda" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label17" runat="server" Text="Capital Mora"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCapitaMora" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label18" runat="server" Text="Saldo Capital"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtSaldoCapital" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label19" runat="server" Text="Valor Capital"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorCapital" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label20" runat="server" Text="Dias Mora"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtDiasMora" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label21" runat="server" Text="Costos Judiciales"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCostosJudiciales" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label22" runat="server" Text="Valor Mora"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorMora" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label25" runat="server" Text="Estado:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:DropDownList ID="cmbEstado" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Value="P">Pendiente</asp:ListItem>
                                                        <asp:ListItem Value="R">Entregado</asp:ListItem>
                                                        <asp:ListItem Value="A">Anulado</asp:ListItem>
                                                        <asp:ListItem>No Definido</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div style="display: none">
                                                    <asp:Label ID="lblTipoNotifi" runat="server" Visible="False"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label33" runat="server" Text="Total Vencido: " ForeColor="#990033" Font-Bold="true" CssClass="txt-big"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="lblTotalVencido" runat="server" ForeColor="#990033" Font-Bold="true" CssClass="txt-big"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-5 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label26" runat="server" Text="Garantias" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:Panel ID="Panel2" runat="server" CssClass="scroll-y scroll-x col-10" Style="max-height: 250px;">
                                                    <asp:GridView ID="grdGarantes" runat="server" AutoGenerateColumns="false"
                                                        CssClass="table col-10" EmptyDataText="No Hay Datos...">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Cedu" HeaderText="Cedula" />
                                                            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                                                            <asp:BoundField DataField="direccion_gar" HeaderText="Direccion" />
                                                            <asp:BoundField DataField="gara_telefonos" HeaderText="Telefono" />
                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        <SelectedRowStyle CssClass="bg-nyc-taxi color-blue-horizon" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>

                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label27" runat="server" Text="Números Telefónicos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:Panel ID="Panel4" runat="server" Style="max-height: 400px;" CssClass="scroll-y">
                                                    <asp:GridView ID="grdNumTelSocioGaran" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnSelectedIndexChanged="grdNumTelSocioGaran_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Codigo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Numero">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumeroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Compania">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCompaniaGGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COMPANIA")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:CommandField ShowSelectButton="True">

                                                                <ItemStyle CssClass="sizeMod" />
                                                            </asp:CommandField>

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header col-10 bg-high-blue color-white" />
                                                    </asp:GridView>

                                                </asp:Panel>

                                                <div style="margin-top: 15px;" class="flex flex-wrap">
                                                    <asp:Label ID="lblIP" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:Label ID="lblNumTel" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:Label ID="lblExtension" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:Label ID="lblDireccion" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:LinkButton ID="lnkDireccion" runat="server" OnClick="lnkDireccion_Click" CssClass="col-10"></asp:LinkButton>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label28" runat="server" Text="Usuario Entrega:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label23" runat="server" Text="Fecha Compromiso Pago:" Font-Bold="true" ForeColor="#000066"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechComproPago" runat="server" CssClass="col-2" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskFechaI" runat="server" TargetControlID="txtFechComproPago" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="txtFechComproPago_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechComproPago" />
                                                    <asp:Label ID="Label24" runat="server" Text="dd/MM/yyyy" CssClass="txt-x-small"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label29" runat="server" Text="Observaciones:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtObservaciones" runat="server" CssClass="col-10" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="cmdNueva" runat="server" CssClass="col-10" OnClick="cmdNueva_Click" Text="Nueva" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="cmdGrabar" runat="server" CssClass="col-10" OnClick="cmdGrabar_Click" Text="Grabar" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="cmdImprimir" runat="server" CssClass="col-10" OnClick="cmdImprimir_Click" Text="Imprimir" />
                                                </div>
                                            </div>

                                            <div class="col-10 caja flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div>
                                                    <strong class="txt-small">En caso de NO seleccionar esta opción, el documento irá directamente a la impresora:
                                                    <br />
                                                        <asp:CheckBox ID="chkWord" runat="server" Checked="True" Text="Imprimir a Word" />
                                                    </strong>
                                                </div>

                                                <div>
                                                    <label class="checkbox txt-small">
                                                        <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                                        <strong class="txt-small">Impresora por defecto</strong>
                                                    </label>
                                                    <br />
                                                    <div id="loadPrinters">
                                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                                        <br />
                                                    </div>
                                                </div>
                                                <div>
                                                    <div id="installedPrinters" style="visibility: hidden">
                                                        <br />
                                                        <label for="installedPrinterName">
                                                            Seleccione una impresora instalada:</label>
                                                        <select id="installedPrinterName" name="installedPrinterName">
                                                        </select>
                                                    </div>
                                                    <br />
                                                    <br />
                                                    <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="    javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="False" />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</input></input>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BUSQUEDA">
                                <ContentTemplate>
                                    <div class="col-10">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label30" runat="server" Text="NÚMERO DE NOTIFICACIONES:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNumNot" runat="server" Font-Bold="True" BackColor="#eff4f9" CssClass="color-turquoise-topaz txt-big col-1" ReadOnly="True"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-10">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label31" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label32" runat="server" Text="Seleccionar:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="cmdBusEstado" runat="server" AutoPostBack="True" CssClass="col-3" OnSelectedIndexChanged="cmdBusEstado_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" Value="R">Recibidos</asp:ListItem>
                                                    <asp:ListItem Value="P">Pendientes</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Style="max-height: 300px;" CssClass="tablaFija col-10">
                                            <asp:GridView ID="grdNotificaciones" runat="server"
                                                OnRowCommand="grdNotificaciones_RowCommand" CssClass="table col-10 tablaOculta" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <%--<asp:TemplateField HeaderText="#Credito" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroCreditoGRD" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderText="#Not" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNot" Text='<%# Eval("NUMERO_NOTIFICACION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Fecha" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFecha" Text='<%# Eval("FECHA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Valor" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValor" Text='<%# Eval("VALOR") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Obser Recibidas" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObserR" Text='<%# Eval("OBSERVACIONES_E") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="OBSERVACIONES_R" HeaderText="Obser Realizadas" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla" />
                                                    <asp:BoundField DataField="USUARIO_E" HeaderText="Realizado Por" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla" />
                                                    <asp:BoundField DataField="USUARIO_R" HeaderText="Aprobado Por" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla" />

                                                    <asp:TemplateField HeaderText="Estado" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoGRD" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipo" Text='<%# Eval("TIPO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Fecha Comp Pago" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaCompPago" Text='<%# Eval("FECHA_COMP_PAGO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Notif." HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodNotifGRD" Text='<%# Eval("CODIGO_NOTIFICACION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--                    <asp:BoundField DataField="FECHA_COMP_PAGO" HeaderText="Compromiso Pago" />--%>
                                                    <%--<asp:ButtonField CommandName="digitalizacion" Text="Digitalizacion" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla sizeMod" />--%>
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla sizeMod" />
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" HeaderStyle-CssClass="mostrarTabla" ItemStyle-CssClass="mostrarTabla sizeMod" />
                                                </Columns>
                                                <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                                <SelectedRowStyle CssClass="bg-nyc-taxi color-blue-horizon" />
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DATOS" Visible="false">

                                <HeaderTemplate>
                                    Cuadre Diario
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="updateCuadre" runat="server">
                                        <ContentTemplate>
                                            <div class="col-3 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label2" runat="server" Text="Fecha Cuadre:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtFechaI" CssClass="col-4" runat="server"></asp:TextBox>
                                                        <asp:CalendarExtender
                                                            ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                                                            PopupButtonID="Image3" TargetControlID="txtFechaI">
                                                        </asp:CalendarExtender>
                                                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="col-10 flex flex-just-center">
                                                <asp:Button ID="cmdImprimirCuadre" runat="server" CssClass="botonesFormularios" Height="30px" Text="GENERAR PDF" Width="90px" OnClick="cmdImprimirCuadre_Click" />
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="cmdImprimirCuadre" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
