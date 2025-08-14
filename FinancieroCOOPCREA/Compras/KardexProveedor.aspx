<%@ Page Language="C#" Title="Kardex del Proveedor" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="KardexProveedor.aspx.cs" Inherits="Compras_KardexProveedor" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }
        function Cancelar() {
            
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

        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob.length != 0) {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('../Contabilidad/Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
                }
                else {
                    alert("No se puede recuperar el comprobante contable: " + sNumComprob + "de la Sucursal: " + sCodigoSucursal);
                }
            }
            else {
                alert("No se puede cargar el comprobante contable de la susursal seleccionada por que no se encuentra contabilizada.");
            }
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
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="KARDEX DEL PROVEEDOR" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-align-items-center">

                <!--DATOS DEL PROVEEDOR-->
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Proveedor: "></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-6"></asp:TextBox>
                            <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoProv" type="hidden" />
                        </div>
                        <div class="col-6">
                            <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="C.I./RUC.: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCedulaRuc" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Dirección: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblDireccion" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Teléfono: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblTelefono" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                </div>


                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Incial: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicial" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Fecha Final: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:Image ID="imgPopUp2" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" Height="16px" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" PopupButtonID="imgPopUp2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Pendiente: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:CheckBox ID="chkPendientes" runat="server" AutoPostBack="True" TextAlign="Left" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGenerar" runat="server" OnClientClick="this.disabled = true ; this.value='Generando...';" UseSubmitBehavior="false" Text="Generar" CssClass="col-10 bg-high-blue" OnClick="btnGenerar_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-3 caja">
                    <div class="col-10 txt-align-center caja">
                        <asp:Label ID="Label8" runat="server" Text="SALDO ANTERIOR" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        <br />
                        <asp:Label ID="lblSaldoAnterior" runat="server" Font-Names="Adobe Fan Heiti Std B" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066"></asp:Label>
                    </div>

                    <div class="col-10 txt-align-center caja">
                        <asp:Label ID="Label9" runat="server" Text="NÚMERO DE FACTURAS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        <br />
                        <asp:Label ID="lblNumeroFacturas" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="14pt" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="col-10">
                <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 300px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                    <asp:GridView ID="grdkardexProveedor" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdkardexProveedor_RowCommand" EmptyDataText="No existen Datos...">
                        <Columns>
                            <asp:TemplateField HeaderText="Cod.Sucur." ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursalGRDDETKARDEX" Text='<%# Eval("CODIGO_SUCURSAL")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Factura" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblFacturaGRDDETKARDEX" Text='<%# Eval("FACTURA")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="# Comprobante" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkBtnComprobante" CommandName="comprobante" runat="server" Text='<%# Eval("COMP_CONTABLE") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRDDETKARDEX" Text='<%# Convert.ToDateTime(Eval("FECHA")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Motivo">
                                <ItemTemplate>
                                    <asp:Label ID="lblMotivoGRDDETKARDEX" Text='<%# Eval("MOTIVO")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoGRDDETKARDEX" Text='<%# Eval("TIPO_DOC_TIPO")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Documento" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblDocumentoGRDDETKARDEX" Text='<%# Eval("DOC_INTERNO")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Débito" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblDebitoGRDDETKARDEX" Text='<%# Eval("DEBITO")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Crédito" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblCreditoGRDDETKARDEX" Text='<%# Eval("CREDITO")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Saldo" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblSaldoGRDDETKARDEX" Text='<%# Eval("SALDO")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10 txt-align-right">
                <asp:Label ID="Label11" runat="server" Text="SALDO TOTAL: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                <asp:Label ID="lblSaldoTotal" runat="server" Font-Bold="True" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
            </div>

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenCDOC" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelCDOC" Drag="true" OkControlID="btnOkayCDOC" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelDOC" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCDOC" value="Done" type="button" />
                <input id="btnCancelCDOC" value="Cancel" type="button" />
            </div>
            <input id="hddCodCDOC1" type="hidden" />
            <div id="PanelDOC" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
