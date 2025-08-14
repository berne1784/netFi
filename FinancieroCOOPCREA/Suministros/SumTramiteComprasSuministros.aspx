<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" Title="Tramite de Compra de Suministros " CodeFile="SumTramiteComprasSuministros.aspx.cs" Inherits="Suministros_SumTramiteComprasSuministros" UICulture="es" Culture="es-MX" %>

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

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoTramiteComp.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodigoTramiteComp.UniqueID %>", "");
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
            setScrollPosDetalleCompraSum();
        }

        function saveScrollPosDetalleCompraSum() {
            try {
                document.getElementById("<%=scrollPosDetalleCompraSum.ClientID%>").value = document.getElementById("divDetalleCompraSum").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleCompraSum() {
            try {
                document.getElementById("divDetalleCompraSum").scrollTop = document.getElementById("<%=scrollPosDetalleCompraSum.ClientID%>").value;
            }
            catch (ex1) { };
        }
        
    </script>
    <input type="hidden" id="scrollPosDetalleCompraSum" name="scrollPosDetalleCompraSum" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Trámite de Compra de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top:5px">
                <div class="col-5 caja">
                    <div id="divDetalleCompraSum" onscroll="saveScrollPosDetalleCompraSum();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdCompraSuministros" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdCompraSuministros_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="# Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSolcitudGRDCOMSUM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "sum_codigo_solicitud")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuSolcitanteGRDCOMSUM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usu_solicitante")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Solicitante">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuSolcitanteGRDCOMSUM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres_usuairo_soli")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="selecionar" Text="Seleccionar" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#990033" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-s-between">
                        <div class="col-3">
                             <asp:Label ID="Label2" runat="server" Text="# Solicitud"></asp:Label>
                            <br />
                            <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Estado"></asp:Label>
                            <br />
                            <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:Label ID="lblEstadoAUX" runat="server" Visible="false"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Tramite Nro"></asp:Label>
                            <br />
                            <asp:Label ID="lblCodigoTramiteComp" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Solicitante:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoSolicitante" runat="server"></asp:Label>
                            <asp:Label ID="lblNombreSolicitante" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label5" runat="server" Text="Proveedor:"></asp:Label>
                        <br />
                            <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                            <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" ForeColor="#000066" CssClass="txt-small"></asp:Label>
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoProv" type="hidden" />
                        </div>
                    
                        <div class="col-1">
                            <asp:Label ID="Label9" runat="server" Text="Comp.Tar.<br>Deb."></asp:Label>
                            <br />
                            <asp:CheckBox ID="chkCompTarDeb" runat="server" />
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label6" runat="server" Text="Valor"></asp:Label>
                        <br />
                            <asp:TextBox ID="txtValorCompraProv" onkeypress="ValidaDosDecimales(this.id)"  CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValorCompraProv"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorCompraProv">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Observaciones"></asp:Label>
                        <br />
                            <asp:TextBox ID="txtObservaiconesComp" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel2" CssClass="tablaFija" ScrollBars="Vertical" Height="200px" runat="server">
                            <asp:GridView ID="grdDetalle" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                EmptyDataText="No existen registros..." Width="100%" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProdCodigoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "prod_codigo")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProdDescripcionGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "prod_descripcion")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProdCantidadGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cantidad_compra")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja" style="display:none">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnDocumentologia" runat="server" Text="Proforma" OnClick="btnDocumentologia_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                            <input id="Hiddeni" type="hidden" />
                            <asp:TextBox ID="txtCodigoTramiteComp" OnTextChanged="txtCodigoTramiteComp_TextChanged" AutoPostBack="true" runat="server" Style="display: none"></asp:TextBox>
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

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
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