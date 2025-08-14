<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupSumBuscaSolicitudCompras.aspx.cs" Inherits="Suministros_PopupSumBuscaSolicitudCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me, sCodigoProveedor) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('HiddenCodProv').value = sCodigoProveedor;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        $(document).ready(function () {
            tablaFija();
        });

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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-7">
                <div class="modal-header">
                    <div>
                        <h2>Busqueda Solicitud de Compras Suministros</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="FEC">Por Fechas</asp:ListItem>
                                <asp:ListItem Value="COD">Por Código</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-4">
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

                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaCodDescrip" Text="Código:" runat="server"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodigo" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div id="divSuministros" onscroll="saveScrollPosSuministros();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdTramiteComprasSum" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                            EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdTramiteComprasSum_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Tramite">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTramiteGRDCOMSUM" Text='<%# Bind ("sum_cod_tramite_comp") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Soli.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSolicitudGRDCOMSUM" Text='<%# Bind ("sum_codigo_solicitud") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProvCodigoGRDCOMSUM" Text='<%# Bind ("prov_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Proveedor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProvNombreGRDCOMSUM" Text='<%# Bind ("prov_nombres_razon_soc") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSolicitanteGRDCOMSUM" Text='<%# Bind ("codigo_usu_solicitante") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Solicitante">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSolicitanteNombreGRDCOMSUM" Text='<%# Bind ("nombres_usuairo_soli") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                <asp:ButtonField CommandName="DetalleSuministros" Text="Detalle"></asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblNumRegGRD" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

             <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlDetalle" CancelControlID="btnCancelDetalle"
                OnCancelScript="Cancelar1();"
                PopupControlID="pnlDetalleSuministros" runat="server">
            </asp:ModalPopupExtender>

            <div style="display: none">
                <input id="btnOkpnlDetalle" value="Done" type="button" />
                <input id="btnCancelDetalle" value="cancel" type="button" />
            </div>

            <asp:Panel ID="pnlDetalleSuministros" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-2">
                    <div class="modal-header" id="Div3" style="text-align: center">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h2>Detalle</h2>
                        </div>
                        <span class="modal-close fa fa-times-circle color-desire" onclick="cancelB();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:GridView ID="grdSuministros" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                    Width="100%" EmptyDataText="No hay datos..." runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo Trami.Comp.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoTramiteCompraSumiGRDSUM" Text='<%# Eval("sum_cod_tramite_comp") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDSUM" Text='<%# Eval("prod_codigo") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Suministro">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDSUM" Text='<%# Eval("prod_descripcion") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadProductoGRDSUM" Text='<%# Eval("cantidad") %>' runat="server"></asp:Label>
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
