<%@ Page Language="C#" Title="Cambio de Pin" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCCambioPin.aspx.cs" Inherits="TarjetasCredito_TCCambioPin" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
        }

        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }

        function imprimirPDF() {
            __doPostBack("<%= btnImprimirPDF.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div style="display: none">
                <asp:Label ID="lblURL" runat="server"></asp:Label>
                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblContrasena" runat="server"></asp:Label>

                <asp:Label ID="lbllink" runat="server"></asp:Label>
                <asp:Label ID="lblUser" runat="server"></asp:Label>
                <asp:Label ID="lblPassowrd" runat="server"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="500px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Resetear Pin">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                                                <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                                <input id="Hiddeni" type="hidden" />
                                                <asp:Label ID="Label7" runat="server"></asp:Label>
                                                <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Nombre:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Identificación: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblIdentificacion" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <asp:Panel ID="pnlListaTarjetas" ScrollBars="Vertical" Height="100px" runat="server">
                                            <asp:GridView ID="grdListaTarjetas" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaTarjetas_RowCommand"
                                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Id Tarjeta" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIDTarjetaGRDLSTTAR" Text='<%# Bind ("ID_TARJETA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Número tarjeta real enmascaradas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumTarRealEnmaGRDLSTTAR" Text='<%# Bind ("NUM_TARJETA_REAL_ENMASCARADA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado Plástico">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Número de Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuentaGRDLSTTAR" Text='<%# Bind ("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="display: none">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="Número de Tarjeta: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNumeroTarjeta" CssClass="col-4 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:TextBox ID="txtIDNumeroTarjeta" CssClass="col-4 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="Identificación"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIdentificacion" CssClass="col-4 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtIdentificacion"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtIdentificacion">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label8" runat="server" Text="Pin Generado"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtPinGenerado" CssClass="col-2 txt-align-right" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3 caja">
                                                    <asp:Button ID="btnNuevoRP" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoRP_Click" />
                                                </div>
                                                <div class="col-3 caja">
                                                    <asp:Button ID="btnResetear" runat="server" Text="Resetear Pin" CssClass="col-10" OnClick="btnResetear_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Cambio de Pin">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Pin Actual"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtpinActual" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtpinActual"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtpinActuals">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Pin Nuevo"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtPinNuevo" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtPinNuevo"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtPinNuevo">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label11" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnCabiarPin" runat="server" Text="Cambiar Pin" CssClass="col-10" OnClick="btnCabiarPin_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnImprimr" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimr_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimr" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Cambios Realizados">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Tipo Busqueda"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                            <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                            <%--<asp:ListItem Value="SO">Por Codigo de Socio</asp:ListItem>
                                            <asp:ListItem Value="NT">Por Nro. Tarjeta</asp:ListItem>--%>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div id="divReferencia" runat="server" class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Referencia"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtReferencia" runat="server"></asp:TextBox>
                                    </div>

                                    <div id="divFechas" runat="server" class="col-3">
                                        <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                            <div class="col-5">
                                                <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <div class="col-1 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                    </div>
                                </div>
                                <div style="display: none">
                                    <asp:Button ID="btnImprimirPDF" runat="server" Text="Button" OnClick="btnImprimirPDF_Click" />
                                    <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                    <input id="sNumeroRegistro" type="hidden" />
                                    <asp:Label ID="lblNumeroSecuencia" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel2" ScrollBars="Vertical" Height="300px" runat="server">
                                        <asp:GridView ID="grdCambiosRealizados" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                            OnRowCommand="grdCambiosRealizados_RowCommand" OnRowDataBound="grdCambiosRealizados_RowDataBound"
                                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Secuencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSecuenciaGRDCAM" Text='<%# Bind ("secuencia_pin") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID Tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdTarjetaGRDCAM" Text='<%# Bind ("id_numero_tarjeta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Pin Actual">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPinActualGRDCAM" Text='<%# Bind ("pin_actual") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Pin Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPinNuevoGRDCAM" Text='<%# Bind ("pin_nuevo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSocioGRDCAM" Text='<%# Eval ("codigo_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreSocioGRDCAM" Text='<%# Eval ("nombre_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Proceso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProcesoGRDCAM" Text='<%# Eval ("proceso") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDCAM" Text='<%# Eval ("observaciones") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSucursalGRDCAM" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionSucursalGRDCAM" Text='<%# Eval ("descripcion_sucursal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoUsuarioGRDCAM" Text='<%# Eval ("codigo_usuario") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Usuario">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreUsuarioGRDCAM" Text='<%# Eval ("nombre_usuario") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaSistemaGRDCAM" Text='<%# Bind ("fecha_sistema") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="imprimirPDF" Text="Imprimir PDF">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimirPDF" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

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
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
