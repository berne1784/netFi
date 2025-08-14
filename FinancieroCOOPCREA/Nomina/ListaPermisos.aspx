<%@ Page Language="C#" Title="Lista de Permisos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ListaPermisos.aspx.cs" Inherits="Nomina_ListaPermisos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server"></asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosSolicitud();
        }

        function saveScrollPosSolicitud() {
            try {
                document.getElementById("<%=scrollPosSolicitud.ClientID%>").value = document.getElementById("divScrollSolicitud").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSolicitud() {
            try {
                document.getElementById("divScrollSolicitud").scrollTop = document.getElementById("<%=scrollPosSolicitud.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosSolicitud" name="scrollPosSolicitud" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Lista de Permisos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                    <div class="col-2">
                        <asp:Label ID="Label2" runat="server" Text="Tipo Busqueda"></asp:Label>
                        <br />
                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                            <asp:ListItem Selected="True" Value="F">Por Fechas</asp:ListItem>
                            <asp:ListItem Value="D">Por Documentos</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div class="col-2">
                        <asp:Label ID="Label3" runat="server" Text="Documentos"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlDocumentos" runat="server">
                            <asp:ListItem Value="S">Con Documentos</asp:ListItem>
                            <asp:ListItem Value="N">Sin Documentos</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-3">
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
                        <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscar_Click" />
                    </div>

                    <div class="col-10 flex flex-wrap" style="display: none">
                        <div style="display: none">
                            <asp:Label ID="lblNumeroRegistrosGRD" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div id="divScrollSolicitud" onscroll="saveScrollPosSolicitud();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                    <asp:GridView ID="grdListaPermisos" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                        EmptyDataText="No existen registros..." OnRowCommand="grdListaPermisos_RowCommand" runat="server" Width="100%">
                        <Columns>
                            <asp:TemplateField HeaderText="Cod.Soli.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSolicitudGRDLSTPERMI" Text='<%# Bind ("codigo_solicitud") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Emp.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoEmpleadoGRDLSTPERMI" Text='<%# Bind ("codigo_empleado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRDLSTPERMI" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Empleado">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombresEmpleadoGRDLSTPERMI" Text='<%# Bind ("nombres_empleado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cargo">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripcionCargoGRDLSTPERMI" Text='<%# Bind ("desc_Cargo") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Suc.Labora">
                                <ItemTemplate>
                                    <asp:Label ID="lblSucursalLaboraGRDLSTPERMI" Text='<%# Eval ("sucursal_labora") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo Permiso">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoPermisoGRDLSTPERMI" Text='<%# Eval("TIPO_PERMISO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Soli.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaSolicitusGRDLSTPERMI" Text='<%# Bind ("Fecha_Solicitud") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Soli.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaSolicitudGRDLSTPERMI" Text='<%# Eval ("Fecha_Solicitud") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Ini.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaInicialGRDLSTPERMI" Text='<%#Convert.ToDateTime(Eval("Fecha_Inicial")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Hora Ini.">
                                <ItemTemplate>
                                    <asp:Label ID="lblHoraInicialGRDLSTPERMI" Text='<%# Bind ("Hora_Inicial") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Final">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaFinalGRDLSTPERMI" Text='<%# Convert.ToDateTime(Eval ("Fecha_Final")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Hora Final">
                                <ItemTemplate>
                                    <asp:Label ID="lblHoraFinalGRDLSTPERMI" Text='<%# Bind ("Hora_Final") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Documento">
                                <ItemTemplate>
                                    <asp:Label ID="lblRequiereDocumentoGRDLSTPERMI" Text='<%# Bind ("Requiere_Documento") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="descargar" Text="Descargar Documentos" />
                            <asp:ButtonField CommandName="mail" Text="Enviar Mail" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
