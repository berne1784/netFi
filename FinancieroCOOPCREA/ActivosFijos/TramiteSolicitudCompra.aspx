<%@ Page Language="C#" Title="Trámite Solicitud de Compra" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TramiteSolicitudCompra.aspx.cs" Inherits="ActivosFijos_TramiteSolicitudCompra" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            document.getElementById('<%=txtID.ClientID %>').value = window.parent.document.getElementById('Hiddenid').value;
            __doPostBack("<%= txtNumeroSolicitud.UniqueID %>", "");
        }


        function ValidaDosDecimales(id) {
            $('#' + id).on('keypress', function (e) {
                // Backspace = 8, Enter = 13, ’0′ = 48, ’9′ = 57, ‘.’ = 46
                var field = $(this);
                key = e.keyCode ? e.keyCode : e.which;

                if (key == 8) return true;

                if (key > 47 && key < 58) {
                    if (field.val() === "") return true;
                    var existePto = (/[.]/).test(field.val());
                    if (existePto === false) {
                        regexp = /.[0-9]{10}$/; //PARTE ENTERA 10
                    }
                    else {
                        regexp = /.[0-9]{2}$/; //PARTE DECIMAL2
                    }

                    return !(regexp.test(field.val()));
                }

                if (key == 46) {
                    if (field.val() === "") return false;
                    regexp = /^[0-9]+$/;
                    return regexp.test(field.val());
                }

                return false;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalleSoliCompra();
            setScrollPosSolicitudCompraDet();
        }

        function saveScrollPosDetalleSoliCompra() {
            try {
                document.getElementById("<%=scrollPosDetalleSoliCompra.ClientID%>").value = document.getElementById("divDetalleSoliCompra").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleSoliCompra() {
            try {
                document.getElementById("divDetalleSoliCompra").scrollTop = document.getElementById("<%=scrollPosDetalleSoliCompra.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosSolicitudCompraDet() {
            try {
                document.getElementById("<%=scrollPosSolicitudCompraDet.ClientID%>").value = document.getElementById("divSolicitudCompraDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSolicitudCompraDet() {
            try {
                document.getElementById("divSolicitudCompraDet").scrollTop = document.getElementById("<%=scrollPosSolicitudCompraDet.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosDetalleSoliCompra" name="scrollPosDetalleSoliCompra" value="0" runat="server" />
    <input type="hidden" id="scrollPosSolicitudCompraDet" name="scrollPosSolicitudCompraDet" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Trámite para Compra de Activos Fijos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap" style="margin-top:5px">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-just-center">
                        <div class="col-5">
                            <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small col-10" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Selected="True" Value="30">Activos Fijos</asp:ListItem>
                                <asp:ListItem Value="31">Software</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div id="divDetalleSoliCompra" onscroll="saveScrollPosDetalleSoliCompra();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdDetalleSoliCompra" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDetalleSoliCompra_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="# Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroSolicitudGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Id" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Departamento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoDepartamentoGRDDEPCOM" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                        <asp:Label ID="lblDescripcionDepartamentoGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRDDEPCOM" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_DESTINO")%> '></asp:Label>
                                        <asp:Label ID="lblDescripcionUsuarioGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Bienes">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoBienServicioGRDDEPCOM" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_CODIGO")%> '></asp:Label>
                                        <asp:Label ID="lblDescripcionBienServicioGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cantidad">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCantidadGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD_REALIZA_COMPRA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Prioridad">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrioridadGRDDEPCOM" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                        <asp:Label ID="lblDescripcionPrioridadGRDDEPCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_PRIORIDAD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="selecionar" Text="Agregar" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#990000" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-just-s-between" style="border-bottom: 1px solid #c2c2c2">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="# Trámite"></asp:Label>
                            <br />
                            <asp:Label ID="lblNumeroTramiteCompra" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Estado"></asp:Label>
                            <br />
                            <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:Label ID="lblEstadoAUX" runat="server" Visible="false"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px; margin-bottom:5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Descripción:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDescripcionCompra" CssClass="col-10" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label9" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10">
                        <div id="divSolicitudCompraDet" onscroll="saveScrollPosSolicitudCompraDet();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdDetalleSolicitudCompra" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" 
                                Width="100%" AutoGenerateColumns="false" EmptyDataText="No se ha agregado ninguna solicitud..." OnRowCommand="grdDetalleSolicitudCompra_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolicitudGRDDETCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdGRDDETCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proceso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionDepartamentoGRDDETCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionUsuarioGRDDETCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Bienes">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoBienServicioGRDDETCOM" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_CODIGO")%> '></asp:Label>
                                            <asp:Label ID="lblDescripcionBienServicioGRDDETCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadGRDDETCOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD_REALIZA_COMPRA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#990000" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Proveedor:"></asp:Label>

                            <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-5"></asp:TextBox>
                            <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoProv" type="hidden" />
                        </div>

                        <div class="col-3">
                            <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" ForeColor="#000066" CssClass="txt-small"></asp:Label>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label6" runat="server" Text="Valor"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtValorCompraProv" onkeypress="ValidaDosDecimales(this.id)"  CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValorCompraProv"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorCompraProv">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Observaciones"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtObservaiconesComp" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnAgregar" runat="server" CssClass="col-10" Text="Agregar" OnClick="btnAgregar_Click" />
                        </div>
                    </div>

                    <div id="divSolicitudCompraProf" onscroll="saveScrollPosSolicitudCompraProf();" class="tablaFija" style="height: 245px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdDetalleProformas" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            Width="100%" EmptyDataText="No existen registros..." runat="server" OnRowCommand="grdDetalleProformas_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Proveedor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProveedorGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROV_CODIGO")%> '></asp:Label>
                                        <asp:Label ID="lblNombreProveedorGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROV_NOMBRES_RAZON_SOC")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="proforma" Text="Proforma" />
                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                    <ItemStyle ForeColor="Red" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10 flex flex-just-center caja">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                            <input id="Hiddeni" type="hidden" />
                            <input id="Hiddenid" type="hidden" />
                            <asp:TextBox ID="txtNumeroSolicitud" OnTextChanged="txtNumeroSolicitud_TextChanged" AutoPostBack="true" runat="server" Style="display: none"></asp:TextBox>
                            <asp:TextBox ID="txtID" runat="server" Style="display: none"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblNumeroRegistroComp" runat="server"></asp:Label>
                <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
            </div>

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../Compras/ListadoProveedorPopup.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--CARGA LA DOCUMENTOLOGIA-->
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
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
