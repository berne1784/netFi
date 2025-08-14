<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupBuscaComprasAutorizadas.aspx.cs" Inherits="Compras_PopupBuscaComprasAutorizadas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me,id,sCodigoProveedor) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('Hiddenid').value = id;
            window.parent.document.getElementById('HiddenCodProv').value = sCodigoProveedor;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function Cancelar1() { }

        function cancelB() {
            __doPostBack("<%= btnsalirParametros.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox" runat="server" />

            <div class="modal-container col-7">
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>BUSQUEDA DE COMPRAS AUTORIZADAS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-5 flex flex-just-center">
                            <asp:RadioButtonList ID="rblTipoBusquedaCompras" CssClass="txt-medium col-7" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Selected="True" Value="30">Compras Activos Fijos</asp:ListItem>
                                <asp:ListItem Value="31">Compras Software</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                <asp:ListItem Value="FEC" Selected="True">Por Fecha</asp:ListItem>
                                <asp:ListItem Value="PROV">Por Proveedor</asp:ListItem>
                                <asp:ListItem Value="COD">Por Trami.Comp.</asp:ListItem>
                            </asp:RadioButtonList>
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

                        <div class="col-1">
                            <asp:Panel ID="pnlProveedor" runat="server">
                                <asp:Label ID="Label2" runat="server" Text="Proveedor: "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-6"></asp:TextBox>
                                <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="PanelProv" TargetControlID="btnBuscarProveedor">
                                </asp:ModalPopupExtender>
                                <input id="hidCodigoProv" type="hidden" />
                            </asp:Panel>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Size="8pt" ForeColor="#000066"></asp:Label>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Código Compra"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNumeroTramitaComp" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" Text="Buscar" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" Height="300px" CssClass="tablaFija" ScrollBars="Vertical">
                            <asp:GridView ID="grdComprasAutorizadas" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existen registros..." OnRowCommand="grdComprasAutorizadas_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Trami.Comp.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroTramiteCompraGRDCOMPAUTO" Text='<%# Eval("act_codigo_tramite_comp") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorGRDCOMPAUTO" Text='<%# Eval("prov_codigo") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorGRDCOMPAUTO" Text='<%# Eval("prov_nombres_razon_soc") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDCOMPAUTO" Text='<%# Eval("valor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario Autoriza">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioAutorizaGRDCOMPAUTO" Text='<%# Eval("codigo_usu_autoriza") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreUsuarioAutorizaGRDCOMPAUTO" Text='<%# Eval("nombres_usuario_autoriza") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Autorización">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaAutorizaGRDCOMPAUTO" Text='<%# Eval("fecha_autoriza") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDCOMPAUTO" Text='<%# Eval("observaciones_autoriza") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    <asp:ButtonField CommandName="DetalleActivos" Text="Detalle"></asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="PanelProv" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlDetalle" CancelControlID="btnCancelDetalle"
                OnCancelScript="Cancelar1();"
                PopupControlID="pnlDetalleActivos" runat="server">
            </asp:ModalPopupExtender>

            <div style="display: none">
                <input id="btnOkpnlDetalle" value="Done" type="button" />
                <input id="btnCancelDetalle" value="cancel" type="button" />
            </div>

            <asp:Panel ID="pnlDetalleActivos" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-2">
                    <div class="modal-header" id="Div3" style="text-align: center">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h2>Detalle</h2>
                        </div>
                        <span class="modal-close fa fa-times-circle color-desire" onclick="cancelB();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:GridView ID="grdDetalleActivos" AutoGenerateColumns="false" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No se existen parametros..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código Trami.Comp.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoTramiteCompraGRDACT" Text='<%# Eval("act_codigo_tramite_comp") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta Contable">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGrupoGRDACT" Text='<%# Eval("gb_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRDSUM" Text='<%# Eval("gb_descripcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadProductoGRDSUM" Text='<%# Eval("cantidad_realiza_compra") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div style="display: none">
                            <asp:Button ID="btnsalirParametros" runat="server" Text="Button" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
