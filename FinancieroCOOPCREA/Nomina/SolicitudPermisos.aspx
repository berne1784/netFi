<%@ Page Language="C#" Title="Solicitud de Permisos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SolicitudPermisos.aspx.cs" Inherits="Nomina_SolicitudPermisos" UICulture="es" Culture="es-MX" %>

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Solicitud de Permisos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10 caja" style="display:none">
                        <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" />
                    </div>
                </div>
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" Text="Datos de la Solicitud" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Nro.Solicitud:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Empleado:"></asp:Label>
                        </div>

                        <div class="col-6">
                            <asp:TextBox ID="txtFiltroBusquedaEmpleado" runat="server" CssClass="txt-align-right col-4"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoBusquedaEmpleado" CssClass="col-5" runat="server">
                                <asp:ListItem Text="Por Apellido" Value="APE"></asp:ListItem>
                                <asp:ListItem Text="Por Codigo" Value="COD"></asp:ListItem>
                                <asp:ListItem Text="Por Identificacion" Value="CED"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscarEmpleado" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarEmpleado_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div style="height: 100px;" class="caja scroll-y">
                            <asp:GridView ID="grdEmpleados" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" OnRowCommand="grdEmpleados_RowCommand" EmptyDataText="No existe registro de Empleados...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Empleado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblApePatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_PAT") %>'></asp:Label>
                                            <asp:Label ID="lblApeMatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_MAT") %>'></asp:Label>
                                            <asp:Label ID="lblNombreGRD" runat="server" Text='<%# Eval("MCLI_NOMBRES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Identificación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdGRD" runat="server" Text='<%# Eval("NUMERO_IDENTIFICACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Empleado:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoEmpleado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:Label ID="lblNombreEmpleado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Tipos de Permisos:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoTipoPermoisos" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlTiposPermisos" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTiposPermisos_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Adjuntar Documento S/N:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:RadioButtonList ID="rblAdjuntarDocumento"  CssClass="txt-small" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Selected="True" Value="S">S</asp:ListItem>
                                <asp:ListItem Value="N">N</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Fecha Incial:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="true" OnTextChanged="txtFechaFinal_TextChanged" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Hora Incial:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtHoraInicial" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Hora Final:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtHoraFinal" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" TextMode="MultiLine" Height="60px" CssClass="col-10" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Nombre Empleado:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtNombreEmpleadoFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div style="display:none">
                        <asp:Label ID="lblNumRegGRD" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollContratosPend" onscroll="saveScrollPosContratosPend();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdSolicitudPermisos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowCommand="grdSolicitudPermisos_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSolicitudGRDPERMI" Text='<%# Eval("CODIGO_SOLICITUD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Empleado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpleadodGRDPERMI" Text='<%# Eval("CODIGO_EMPLEADO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblApellidoPatEmpleadoGRDPERMI" Text='<%# Eval("MCLI_APELLIDO_PAT") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblApellidoMatEmpleadoGRDPERMI" Text='<%# Eval("MCLI_APELLIDO_MAT") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombresEmpleadoGRDPERMI" Text='<%# Eval("MCLI_NOMBRES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Permiso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPermisoGRDPERMI" Text='<%# Eval("CODIGO_PERMISO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripcionPermisoGRDPERMI" Text='<%# Eval("NOM_PERMISO_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Incial" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaIncialGRDPERMI" Text='<%# Convert.ToDateTime(Eval("FECHA_INICIAL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Final" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaFinalGRDPERMI" Text='<%# Convert.ToDateTime(Eval("FECHA_FINAL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Hora Incial" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblHoraIncialGRDPERMI" Text='<%# Eval("HORA_INICIAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Hora Final" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblHoraFinalGRDPERMI" Text='<%# Eval("HORA_FINAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDPERMI" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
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
