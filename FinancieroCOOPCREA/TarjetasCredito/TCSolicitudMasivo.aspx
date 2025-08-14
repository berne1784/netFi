<%@ Page Language="C#" AutoEventWireup="true" Title="Solicitud Masivo" MasterPageFile="~/principal.master" CodeFile="TCSolicitudMasivo.aspx.cs" Inherits="TarjetasCredito_TCSolicitudMasivo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setscrollPosCab();
            setscrollPosDet();
        }

        function saveScrollPostCab() {
            try {
                document.getElementById("<%=scrollPosCab.ClientID%>").value = document.getElementById("divGrdCabecera").scrollTop;
            }
            catch (ex) { };
        }
        function setscrollPosCab() {
            try {
                document.getElementById("divGrdCabecera").scrollTop = document.getElementById("<%=scrollPosCab.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************

        //*************
        function saveScrollPostDet() {
            try {
                document.getElementById("<%=scrollPosDet.ClientID%>").value = document.getElementById("divGrdDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setscrollPosDet() {
            try {
                document.getElementById("divGrdDetalle").scrollTop = document.getElementById("<%=scrollPosDet.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosCab" name="scrollPosCab" value="0" runat="server" />
    <input type="hidden" id="scrollPosDet" name="scrollPosDet" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Carga masiva de solicitudes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Archivo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:FileUpload ID="fUploadArchivo" runat="server" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2"></div>
                        <div class="col-8">
                            <asp:LinkButton ID="lnkDescargarformato" OnClick="lnkDescargarformato_Click" CssClass="txt-small" runat="server">Descargar Formato</asp:LinkButton>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>

                        <div class="col-3 caja">
                            <asp:Button ID="btnGenerar" runat="server" Text="Generar" CssClass="col-10" OnClick="btnGenerar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblNumeroCarga" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                        <asp:Label ID="lblNumeroCargaDet" runat="server"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-1">
                            <asp:Label ID="Label5" runat="server" Text="Busqueda:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:DropDownList ID="ddlEstadosBusca" CssClass="col-9" runat="server">
                                <asp:ListItem Selected="True" Value="P">Pendiente</asp:ListItem>
                                <asp:ListItem Value="T">Tramitado</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-2">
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
                        <div class="col-2">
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
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divGrdCabecera" onscroll="saveScrollPostCab();" class="col-10 tablaFija" style="overflow-y: scroll; height: 150px">
                            <asp:GridView ID="grdCabecera" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe información"
                                AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCabecera_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Carga">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCargaGRDCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_carga") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioGRDCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_usuario") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreUsuarioGRDCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCargaGRDCAB" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_carga")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar"></asp:ButtonField>

                                    <asp:ButtonField CommandName="eliminar_carga" Text="Eliminar" ItemStyle-ForeColor="#cc3300"></asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-10 caja">
                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                    <asp:Label ID="Label4" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-10" style="margin-top: 5px">
                    <div id="divGrdDetalle" onscroll="saveScrollPostDet();" class="col-10 tablaFija" style="overflow-y: scroll; height: 400px">
                        <asp:GridView ID="grdDetalle" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe información."
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdDetalle_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="# Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCargaGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_carga") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuEjecutivoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_usuario_ejecutivo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Ejecutivo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreEjecutivoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_ejecutivo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCuentaGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Tipo Cobro" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTipoCobroGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tipo_cobro") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Cobro">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionTipoCobroGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_cobro") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cupo Solicituda">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCupoSolicitadoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cupo_solicitado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Bin">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBinGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"bin") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Tipo Pago" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTipoPagoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tipo_pago") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Pago">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionTipoPagoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_pago") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Plastico">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombrePlasticoPagoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_plastico") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Lugar Dirección">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLugarDireccionGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"lugar_direccion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dirección">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDireccionGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"direccion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"observacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="E-mail">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmailGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"email") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Vinculado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVinculadoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"vinculado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaSistemaGRDDET" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_sistema")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Reg." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroRegistroGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_registro") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolicitudGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_solicitud") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                <asp:ButtonField CommandName="eliminar_carga" Text="Eliminar" ItemStyle-ForeColor="#cc3300"></asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
