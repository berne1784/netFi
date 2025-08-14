<%@ Page Language="C#" Title="Lista de Permisos de Empleados" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ListaPermisosEmpleado.aspx.cs" Inherits="Nomina_ListaPermisosEmpleado" UICulture="es" Culture="es-MX" %>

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
                <asp:Label ID="Label1" runat="server" Text="Lista de Permisos de Empleados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap">
                    <div class="col-1">
                        <asp:Label ID="Label2" runat="server" Text="Empleado:" ForeColor="#000000" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-8">
                        <asp:Label ID="lblCodigoEmpleado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        <asp:Label ID="lblNombreEmpleado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblNumeroRegistrosGRD" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                    </div>
                </div>

                <div id="divScrollSolicitud" onscroll="saveScrollPosSolicitud();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top:5px">
                    <asp:GridView ID="grdListaPermisos" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                        EmptyDataText="No existen registros..." OnRowCommand="grdListaPermisos_RowCommand" runat="server" Width="100%">
                        <Columns>
                            <asp:TemplateField HeaderText="# Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroSolicitudGRDLSTPERMI" Text='<%# Bind ("codigo_solicitud") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo Permiso">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoPermisosGRDLSTPERMI" Text='<%# Bind ("TIPO_PERMISO") %>' runat="server"></asp:Label>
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

                            <asp:ButtonField CommandName="digitalizacion" Text="Subir Documentos" />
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
