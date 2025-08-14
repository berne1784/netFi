<%@ Page Title="Estado Económico" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="estadoEconomico.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = "";

        }
         <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///////CODIGO AGREGADO ME PERMITE LIMPIAR LAS CAJAS DE TEXTO Y GRILLAS/////////
        ///////////////////////////////////////////////////////////////////////////////--%>
        function limpiar() {
            document.getElementById('<%=txtNombreCuenta.ClientID%>').value = '';

            document.getElementById('<%=divCuentaAhoSocio.ClientID%>').style.display = 'none';
            document.getElementById('<%=divCredConceSocio.ClientID %>').style.display = 'none';
            document.getElementById('<%=divInversiones.ClientID%>').style.display = 'none';
            document.getElementById('<%=divGarantiasSocio.ClientID%>').style.display = 'none';
            document.getElementById('<%=divAhorroSmart.ClientID%>').style.display = 'none';

        }
        <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////--%>

        function CargarDatos() {
            if (document.getElementById('<%=txtCodigoSocio.ClientID %>').value != '')
                __doPostBack("<%= Button1.UniqueID %>", "");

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

        function NuevaPestanaEstadoCuenta(sProducto, sCuentaSocio, sCU, sCodigoSocio) {
            if (sProducto.length != 0 && sCuentaSocio.length != 0 && sCU.length != 0 && sCodigoSocio.length != 0) {
                window.open('ESTADOCUENTA.aspx?valor1=' + (sProducto) + '&valor2=' + (sCuentaSocio) + '&valor3=' + (sCU) + '&valor4=' + (sCodigoSocio), '_ blank');
            }
            else {
                alert("No se puede cargar es estado de cuenta del socio...")
            }
        }

        function NuevaPestanaPagosCredito(sCodigoSocio, sCU, sNumeroCredito) {
            if (sCodigoSocio.length != 0 && sCU.length != 0 && sNumeroCredito.length != 0) {
                window.open('PAGOSCREDITO.aspx?valor1=' + (sCodigoSocio) + '&valor2=' + (sCU) + '&valor3=' + (sNumeroCredito), '_ blank');
            }
            else {
                alert("No se puede cargar la forma de Pagos de Credito... ")
            }
        }

        function NuevaPestanaSoliCredito(sCU, sCodigoSocio, sCP, sNumeroCredito) {
            if (sCU.length != 0 && sCodigoSocio.length != 0 && sCP.length != 0 && sNumeroCredito.length != 0) {
                window.open('Credito/SolicitudCredito.aspx?valor1=' + (sCU) + '&valor2=' + (sCodigoSocio) + '&valor3=' + (sCP) + '&valor4=' + (sNumeroCredito), '_ blank');
            }
            else {
                alert("No se puede cargar la Solicitud de Crédito del Socio... ")
            }
        }

        function NuevaPestanaInversiones(sCU, sCodigoSocio, sCodigoCertificado) {
            if (sCU.length != 0 && sCodigoSocio.length != 0 && sCodigoCertificado.length != 0) {
                window.open('CERTIFICADOSPLAZOFIJO.aspx?valor1=' + (sCU) + '&valor2=' + (sCodigoSocio) + '&valor3=' + (sCodigoCertificado), '_ blank');
            }
            else {
                alert("No se puede cargar las Inversiones del Socio... ")
            }
        }

        function ImprimePDF() {
            __doPostBack("<%= btnImpPDFTab.UniqueID %>", "");
        }

        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <!--DATOS DEL SOCIO-->
            <div class="col-10 caja flex flex-wrap">
                <div class="col-10 txt-align-left">
                    <asp:Label ID="Label6" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-4">
                    <asp:Label ID="Label1" runat="server" Text="Socio"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" onClick="limpiar();" OnBlur="CargarDatos()"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="txtCodigoSocio_FilteredTextBoxExtender" FilterType="Numbers"
                        runat="server" TargetControlID="txtCodigoSocio">
                    </asp:FilteredTextBoxExtender>

                    <asp:TextBox ID="txtNombreCuenta" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>

                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />

                    <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCanceli" OkControlID="btnOkayi"
                        PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                        TargetControlID="btnBuscaSocio">
                    </asp:ModalPopupExtender>

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay_1" value="Done" type="button" />
                        <input id="btnCancel_1" value="Cancel" type="button" />
                        <input id="btnCanceli" value="Cancel" type="button" />
                        <input id="btnOkayi" value="Cancel" type="button" />
                    </div>

                    <div id="Div1" style="display: none;">
                        <iframe id="Iframe4" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>
                    <input id="Hiddeni" type="hidden" />
                    <input id="Nombre" type="hidden" />
                </div>

                <div class="col-1">
                    <asp:Label ID="Label3" runat="server" Text="Cédula"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                </div>

                <div class="col-1" style="display: none">
                    <asp:Label ID="Label2" runat="server" Text="Moneda"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoneda0" FilterType="Numbers">
                    </asp:FilteredTextBoxExtender>

                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="col-7"></asp:DropDownList>
                </div>

                <div class="col-2">
                    <asp:Label ID="Label4" runat="server" Text="Sucursal"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtCodSucursal" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                    <asp:TextBox ID="txtNomSucursal" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                </div>

                <div class="col-2">
                    <asp:Label ID="Label5" runat="server" Text="Agencia"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtCodAgencia" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>

                    <asp:TextBox ID="txtNomAgencia" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                    <input id="Hidden1" type="hidden" />
                </div>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="900px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="ESTADO ECONOMICO DEL SOCIO">
                    <ContentTemplate>
                        <!-- CUENTAS DE AHORROS DEL SOCIO-->
                        <div class="col-10 caja" id="divCuentaAhoSocio" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label7" runat="server" Text="Cuentas de Ahorros del Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel5" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="col-10 tablaFija">
                                <asp:GridView ID="gbPrueba" CssClass="table" Width="100%" runat="server"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    AutoGenerateColumns="False" EmptyDataText="No hay Datos que Mostrar..." 
                                    OnRowCommand ="gbPrueba_RowCommand">
                                    <Columns>
										<asp:TemplateField HeaderText="Producto">
											<ItemTemplate>
												<asp:Label ID="lblDesProdgbPrueba" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Moneda">
											<ItemTemplate>
												<asp:Label ID="lblMonedagbPrueba" Text='<%# Eval("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Cuenta">
											<ItemTemplate>
												<asp:Label ID="lblCtagbPrueba" Text='<%# Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Saldo Total">
											<ItemTemplate>
												<asp:Label ID="lblSaldoCtagbPrueba" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_TOTAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Saldo Disp">
											<ItemTemplate>
												<asp:Label ID="lblSaldoDispgbPrueba" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_DISP")).ToString("#####0.00") %>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Saldo Bloq">
											<ItemTemplate>
												<asp:Label ID="lblSaldoBloqgbPrueba" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_BLOQUEADO")).ToString("#####0.00") %>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Pro Codigo">
											<ItemTemplate>
												<asp:Label ID="lblCodProdgbPrueba" Text='<%# Eval("CODIGO_PRODUCTO")%>' runat="server"></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>

                                    <%--<asp:BoundField DataField="DESCRIPCION" HeaderText="Producto"></asp:BoundField>
                                        <asp:BoundField DataField="DESCRIPCION_MONEDA" HeaderText="Moneda"></asp:BoundField>
                                        <asp:BoundField DataField="CUEN_NUMERO_CUENTA" HeaderText="Cuenta"></asp:BoundField>
                                        <asp:BoundField DataField="CUEN_SALDO_TOTAL" HeaderText="Saldo Total"></asp:BoundField>
                                        <asp:BoundField DataField="CUEN_SALDO_DISP" HeaderText="Saldo Disp"></asp:BoundField>
                                        <asp:BoundField DataField="CUEN_SALDO_BLOQUEADO" HeaderText="Saldo Bloq"></asp:BoundField>
                                        <asp:BoundField DataField="CODIGO_PRODUCTO" HeaderText="Pro Codigo" />--%>
                                        <%--<asp:CommandField ShowSelectButton="True" SelectText="Seleccionar">
                                            <ControlStyle ForeColor="#000099" />
                                        </asp:CommandField>--%>
										<asp:ButtonField CommandName="Seleccionar" Text="Seleccionar">
											<ItemStyle ForeColor="#000099" />
										</asp:ButtonField>

									</Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <!--CREDITOS CONCEDIDOS LA SOCIO-->
                        <div class="col-10 caja" id="divCredConceSocio" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label8" runat="server" Text="Créditos Concedidos al Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="Panel1" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija col-10">
                                        <asp:GridView ID="gvCreConSocio" Width="100%" OnRowDataBound="gvCreConSocio_RowDataBound"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            CssClass="table" runat="server" AutoGenerateColumns="False" OnRowCommand="gvCreConSocio_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoProductoGRDCRED" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Producto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProductosDesGRDCRED" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Moneda" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoMonedaGRDCRED" Text='<%# Eval("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Cred">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCreditoGRDCRED" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec. Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaCreditoGRDCRED" Text='<%# Convert.ToDateTime(Eval("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorCreditoGRDCRED" Text='<%# Convert.ToDecimal(Eval("MONTO_REAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoCreditoGRDCRED" Text='<%# Convert.ToDecimal(Eval("CAPITAL_PORPAG")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Mora">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasMoraGRDCRED" Text='<%# Eval("TOT_DIAS_MORA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoCreditoGRDCRED" Text='<%# Eval("ESTADO_CRED") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Cuot">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCuotasGRDCRED" Text='<%# Eval("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tasa Interes">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTasaInteresGRDCRED" Text='<%# Convert.ToDecimal(Eval("TASA_INTERES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Jud.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJudicialGRDCRED" Text='<%# Eval("JUDICIAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Costo Jud.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCostoJudicialGRDCRED" Text='<%# Convert.ToDecimal(Eval("COSTO_JUDICIAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Notif.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNotificacionesGRDCRED" Text='<%# Convert.ToDecimal(Eval("NOTIFICACIONES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Gest. Cob.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGestionCobrosGRDCRED" Text='<%# Convert.ToDecimal(Eval("GESTION_COBRO")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="PC" Text="PagCred.">
                                                    <ItemStyle ForeColor="#000099" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="SC" Text="SoliCred.">
                                                    <ItemStyle ForeColor="#000099" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <!--INVERSIONES-->
                        <div class="col-10 caja" id="divInversiones" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label9" runat="server" Text="Inversiones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel3" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdInversiones" AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                    CssClass="table" Width="100%" runat="server" OnSelectedIndexChanged="grdInversiones_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Cerdept.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoPlazoGRDINVS" Text='<%# Eval("CODIGO_PLAZO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Capital">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCapitaGRDINVS" Text='<%# Eval("CAPITAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Interés">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteresGRDINVS" Text='<%# Eval("INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Plazo Días">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPlazoDiasGRDINVS" Text='<%# Eval("DIASPLAZO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalGRDINVS" Text='<%# Eval("TOTAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Captación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCaptacionGRDINVS" Text='<%# Eval("FECHA_CAPTACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Vecimiento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaVencimientoGRDINVS" Text='<%# Convert.ToDateTime(Eval("FECHA_VENCIMIENTO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True">
                                            <ControlStyle ForeColor="#000099" />
                                        </asp:CommandField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <!--GARANTIAS DEL SOCIO-->
                        <div class="col-10 caja" id="divGarantiasSocio" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label10" runat="server" Text="Garantias del Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel4" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdGarantias" AutoGenerateColumns="False"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" Width="100%" runat="server">
                                    <Columns>
                                        <asp:BoundField HeaderText="# Crédito" DataField="NUMERO_CREDITO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Fecha Cred." DataField="FECHA_CREDITO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Deudor" DataField="CODIGO_SOCIO_DEUDOR"></asp:BoundField>
                                        <asp:BoundField HeaderText="Monto Cred." DataField="MONTO_REAL"></asp:BoundField>
                                        <asp:BoundField HeaderText="Capital Pag." DataField="CAPITAL_PAGADO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Capital Pend." DataField="SALDO_CAPITAL"></asp:BoundField>
                                        <asp:BoundField HeaderText="Fec. Prim. Cuota" DataField="FECHA_PRIMERA_CUOTA"></asp:BoundField>
                                        <asp:BoundField HeaderText="Dias Mora" DataField="DIAS_MORA"></asp:BoundField>
                                        <asp:BoundField HeaderText="Mora" DataField="MORA"></asp:BoundField>

                                        <asp:BoundField HeaderText="Estado Cred." DataField="ESTADO_CRED"></asp:BoundField>

                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <div class="col-10 caja" id="divAhorroSmart" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label11" runat="server" Text="Ahorro Smart" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <asp:Panel ID="Panel2" runat="server" CssClass="tablaFija" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdAhorroMovil" CssClass="table" runat="server" Width="100%" AutoGenerateColumns="False"
                                    EmptyDataText="No hay Datos..." HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProdDesdGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_AHORRO_MOVIL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Capital">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCapitalGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CAPITAL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tasa Interés" ItemStyle-CssClass="text-center color-celeste">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuentaGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA_INTERES")%>'></asp:Label>
                                                <asp:Label ID="Label1" runat="server" Text="%"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Interés al Día" HeaderStyle-CssClass="text-right"
                                            ItemStyle-CssClass="text-right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteresGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INTERES")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Interés Por Ganar" HeaderStyle-CssClass="text-right"
                                            ItemStyle-CssClass="text-right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteresPorGanarGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "interes_por_ganar")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Plazo" HeaderStyle-CssClass="text-right"
                                            ItemStyle-CssClass="text-right color-red">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSalBloqGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_PLAZO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total" HeaderStyle-CssClass="text-right"
                                            ItemStyle-CssClass="text-right color-green">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TOTAL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Vencimiento" HeaderStyle-CssClass="text-right"
                                            ItemStyle-CssClass="text-right color-red">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaVencimientoGRDAH" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VENCIMIENTO")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INFORMACIÓN GENERAL DEL SOCIO">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-just-center">
                                    <div class="col-4 caja flex flex-wrap">
                                        <div class="col-10">
                                            <asp:Label ID="Label12" runat="server" Text="Fecha de Fallecimiento" CssClass="col-10 flex flex-just-center"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-just-center">
                                            <asp:TextBox ID="txtFechaFallecimiento" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaFallecimiento" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="txtFechaFallecimiento_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFallecimiento" />

                                        </div>
                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnProcesar" runat="server" Text="Procesar" CssClass="col-10" OnClick="btnProcesar_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnImpEstadoEco" runat="server" CssClass="col-10 bg-high-blue" OnClick="btnImpEstadoEco_Click" Text="Imprimir Información" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-4 caja flex flex-wrap">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label131" runat="server" Text="Aviso de Siniestros" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center flex flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnImprimirDOC" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimirDOC_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 10px">
                                    <div class="col-1">
                                        <asp:Label ID="Label18" runat="server" Text="Edad del Socio:"></asp:Label>
                                    </div>
                                    <div class="col-9">
                                        <asp:Label ID="lblEdadSocio" runat="server" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>

                                <!-- CUENTAS DE AHORROS DEL SOCIO-->
                                <div class="col-10 caja" id="div2" runat="server">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label13" runat="server" Text="Cuentas de Ahorros del Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <asp:Panel ID="Panel6" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="col-10 tablaFija">
                                        <asp:GridView ID="grdCtaAhorros" CssClass="table" Width="100%" runat="server"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            AutoGenerateColumns="False" EmptyDataText="No hay datos" OnRowCommand="grdCtaAhorros_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoProductoGRDCTASOCIO" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Producto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionProductoGRDCTASOCIO" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Moneda" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionMonedaGRDCTASOCIO" Text='<%# Eval("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaGRDCTASOCIO" Text='<%# Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoTotalGRDCTASOCIO" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_TOTAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Disponible">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoDisponibleGRDCTASOCIO" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_DISP")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Promedio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoPromedioGRDCTASOCIO" Text='<%# Eval("SALDOPROM90")%>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Apertura">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaAperturaGRDCTASOCIO" Text='<%# Convert.ToDateTime(Eval("FECHA_APERTURA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Edad" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEdadGRDCTASOCIO" Text='<%# Eval("EDAD") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="movimientos" Text="Movimientos">
                                                    <ItemStyle ForeColor="#000099" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <!--CREDITOS CONCEDIDOS LA SOCIO-->
                                <div class="col-10 caja" id="div3" runat="server">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label14" runat="server" Text="Créditos Concedidos al Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:Panel ID="Panel7" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija col-10">
                                                <asp:GridView ID="grdCreditoSocio" Width="100%" OnRowDataBound="grdCreditoSocio_RowDataBound"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                    CssClass="table" runat="server" AutoGenerateColumns="False" OnRowCommand="grdCreditoSocio_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoProductoGRDSC" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Producto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProductosDesGRDSC" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Moneda" >
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoMonedaGRDSC" Text='<%# Eval("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="# Cred">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumeroCreditoGRDSC" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fec. Cred.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaCreditoGRDSC" Text='<%# Convert.ToDateTime(Eval("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor Cred.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorCreditoGRDSC" Text='<%# Convert.ToDecimal(Eval("MONTO_REAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Días Mora">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiasMoraGRDSC" Text='<%# Eval("TOT_DIAS_MORA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Estado Cred.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEstadoCreditoGRDSC" Text='<%# Eval("ESTADO_CRED") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="# Cuot">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumeroCuotasGRDSC" Text='<%# Eval("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tasa Interes">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTasaInteresGRDSC" Text='<%# Convert.ToDecimal(Eval("TASA_INTERES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Jud.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblJudicialGRDSC" Text='<%# Eval("JUDICIAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Costo Jud.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCostoJudicialGRDSC" Text='<%# Convert.ToDecimal(Eval("COSTO_JUDICIAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Notif.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNotificacionesGRDSC" Text='<%# Convert.ToDecimal(Eval("NOTIFICACIONES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Gest. Cob.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblGestionCobrosGRDSC" Text='<%# Convert.ToDecimal(Eval("GESTION_COBRO")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Capital x Pagar">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCapitalPagarGRDSC" Text='<%# Convert.ToDecimal(Eval("CAPITAL_PORPAG")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:ButtonField CommandName="PC" Text="PagCred.">
                                                            <ItemStyle ForeColor="#000099" />
                                                        </asp:ButtonField>

                                                        <asp:ButtonField CommandName="documentologia" Text="Documentologia">
                                                            <ItemStyle ForeColor="#000099" />
                                                        </asp:ButtonField>

                                                        <asp:ButtonField CommandName="impPDF" Text="Imprimir Tab. Amortizacion">
                                                            <ItemStyle ForeColor="#000099" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                            <div style="display: none">
                                                <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                                <input id="sNumeroRegistro" type="hidden" />
                                                <asp:Button ID="btnImpPDFTab" OnClick="btnImpPDFTab_Click" Style="display: none" runat="server" Text="Button" />
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="btnImpPDFTab" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>

                                <!--INVERSIONES-->
                                <div class="col-10 caja" id="div4" runat="server">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label15" runat="server" Text="Inversiones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <asp:Panel ID="Panel8" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                        <asp:GridView ID="grdInversionesSocio" AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                            CssClass="table" Width="100%" runat="server" OnSelectedIndexChanged="grdInversionesSocio_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField HeaderText="Cod. Cerdept." DataField="CODIGO_PLAZO"></asp:BoundField>
                                                <asp:BoundField HeaderText="Capital" DataField="CAPITAL"></asp:BoundField>
                                                <asp:BoundField HeaderText="Interés" DataField="INTERES"></asp:BoundField>
                                                <asp:BoundField HeaderText="Plazo Días" DataField="DIASPLAZO"></asp:BoundField>
                                                <asp:BoundField HeaderText="Total" DataField="TOTAL"></asp:BoundField>
                                                <asp:BoundField HeaderText="Fec. Capta." DataField="FECHA_CAPTACION"></asp:BoundField>
                                                <asp:BoundField HeaderText="Fec. Venc." DataField="FECHA_VENCIMIENTO"></asp:BoundField>
                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True">
                                                    <ControlStyle ForeColor="#000099" />
                                                </asp:CommandField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <!--GARANTIAS DEL SOCIO-->
                                <div class="col-10 caja" id="div5" runat="server">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label16" runat="server" Text="Garantias del Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <asp:Panel ID="Panel9" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                        <asp:GridView ID="grdGarantiasSocio" AutoGenerateColumns="False"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            CssClass="table" Width="100%" runat="server">
                                            <Columns>
                                                <asp:BoundField HeaderText="# Crédito" DataField="NUMERO_CREDITO"></asp:BoundField>
                                                <asp:BoundField HeaderText="Fecha Cred." DataField="FECHA_CREDITO"></asp:BoundField>
                                                <asp:BoundField HeaderText="Deudor" DataField="CODIGO_SOCIO_DEUDOR"></asp:BoundField>
                                                <asp:BoundField HeaderText="Monto Cred." DataField="MONTO_REAL"></asp:BoundField>
                                                <asp:BoundField HeaderText="Capital Pag." DataField="CAPITAL_PAGADO"></asp:BoundField>
                                                <asp:BoundField HeaderText="Capital Pend." DataField="SALDO_CAPITAL"></asp:BoundField>
                                                <asp:BoundField HeaderText="Fec. Prim. Cuota" DataField="FECHA_PRIMERA_CUOTA"></asp:BoundField>
                                                <asp:BoundField HeaderText="Dias Mora" DataField="DIAS_MORA"></asp:BoundField>
                                                <asp:BoundField HeaderText="Mora" DataField="MORA"></asp:BoundField>

                                                <asp:BoundField HeaderText="Estado Cred." DataField="ESTADO_CRED"></asp:BoundField>

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 caja" id="div6" runat="server">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label17" runat="server" Text="Ahorro Smart" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <asp:Panel ID="Panel10" runat="server" CssClass="tablaFija" Height="100px" Width="100%" ScrollBars="Vertical">
                                        <asp:GridView ID="grdAhorroSmart" CssClass="table" runat="server" Width="100%" AutoGenerateColumns="False"
                                            EmptyDataText="No hay Datos..." HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProdDesdGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_AHORRO_MOVIL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Capital">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCapitalGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CAPITAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tasa Interés" ItemStyle-CssClass="text-center color-celeste">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA_INTERES")%>'></asp:Label>
                                                        <asp:Label ID="Label1" runat="server" Text="%"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Interés al Día" HeaderStyle-CssClass="text-right"
                                                    ItemStyle-CssClass="text-right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INTERES")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Interés Por Ganar" HeaderStyle-CssClass="text-right"
                                                    ItemStyle-CssClass="text-right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresPorGanarGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "interes_por_ganar")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Plazo" HeaderStyle-CssClass="text-right"
                                                    ItemStyle-CssClass="text-right color-red">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSalBloqGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_PLAZO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Total" HeaderStyle-CssClass="text-right"
                                                    ItemStyle-CssClass="text-right color-green">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TOTAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Vencimiento" HeaderStyle-CssClass="text-right"
                                                    ItemStyle-CssClass="text-right color-red">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaVencimientoGRDAH" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VENCIMIENTO")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImpEstadoEco" />
                                <asp:PostBackTrigger ControlID="btnImprimirDOC" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="INFORMACIÓN GENERAL DEL CONYUGE">
                    <ContentTemplate>
                        <!-- CUENTAS DE AHORROS DEL CONYUGE-->
                        <div class="col-10 caja" id="div7" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label22" runat="server" Text="Cuentas de Ahorros" CssClass="txt-medium" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            </div>
                            <div>
                                <asp:Label ID="lblCodigoSocioConyuge" runat="server"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel11" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="col-10 tablaFija">
                                <asp:GridView ID="grdCuentasConyuge" CssClass="table" Width="100%" runat="server"
                                    AutoGenerateColumns="False" EmptyDataText="No hay datos.">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCTASCONY" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Producto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCTACONY" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Moneda" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCTACONY" Text='<%# Eval("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuentaGRDCTACONY" Text='<%# Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Saldo Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaldoTotalGRDCTACONY" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_TOTAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Saldo Disponible">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaldoDisponibleGRDCTACONY" Text='<%# Convert.ToDecimal(Eval("CUEN_SALDO_DISP")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Saldo Promedio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaldoPromedioGRDCTACONY" Text='<%# Eval("SALDOPROM90") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Apertura">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaAperturaGRDCTACONY" Text='<%# Convert.ToDateTime(Eval("FECHA_APERTURA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edad" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEdadGRDCTACONY" Text='<%# Eval("EDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                	<HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" />
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <!--CREDITOS CONCEDIDOS LA CONYUGE-->
                        <div class="col-10 caja" id="div8" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label23" runat="server" Text="Créditos Concedidos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="Panel12" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija col-10">
                                        <asp:GridView ID="grdCreditosConyuge" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            CssClass="table" runat="server" AutoGenerateColumns="False" EmptyDataText="No hay datos.">
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoProductoGRDCREDCONY" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Producto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProductosDesGRDCREDCONY" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Moneda">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoMonedaGRDCREDCONY" Text='<%# Eval("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Cred">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCreditoGRDCREDCONY" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec. Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaCreditoGRDCREDCONY" Text='<%# Convert.ToDateTime(Eval("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorCreditoGRDCREDCONY" Text='<%# Convert.ToDecimal(Eval("MONTO_REAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Mora">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasMoraGRDCREDCONY" Text='<%# Eval("TOT_DIAS_MORA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado Cred.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoCreditoGRDCREDCONY" Text='<%# Eval("ESTADO_CRED") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Cuot">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCuotasGRDCREDCONY" Text='<%# Eval("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tasa Interes">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTasaInteresGRDCREDCONY" Text='<%# Convert.ToDecimal(Eval("TASA_INTERES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Jud.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJudicialGRDCREDCONY" Text='<%# Eval("JUDICIAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Costo Jud.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCostoJudicialGRDCREDCONY" Text='<%# Convert.ToDecimal(Eval("COSTO_JUDICIAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Notif.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNotificacionesGRDCREDCONY" Text='<%# Convert.ToDecimal(Eval("NOTIFICACIONES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Gest. Cob.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGestionCobrosGRDCREDCONY" Text='<%# Convert.ToDecimal(Eval("GESTION_COBRO")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Capital x Pagar">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCapitalPagarGRDCREDCONY" Text='<%# Convert.ToDecimal(Eval("CAPITAL_PORPAG")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <!--INVERSIONES-->
                        <div class="col-10 caja" id="div9" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label24" runat="server" Text="Inversiones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel13" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdInversionesConyuge" AutoGenerateColumns="False"
                                    CssClass="table" Width="100%" runat="server" EmptyDataText="No hay datos.">
                                    <Columns>
                                        <asp:BoundField HeaderText="Cod. Cerdept." DataField="CODIGO_PLAZO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Capital" DataField="CAPITAL"></asp:BoundField>
                                        <asp:BoundField HeaderText="Interés" DataField="INTERES"></asp:BoundField>
                                        <asp:BoundField HeaderText="Plazo Días" DataField="DIASPLAZO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Total" DataField="TOTAL"></asp:BoundField>
                                        <asp:BoundField HeaderText="Fec. Capta." DataField="FECHA_CAPTACION"></asp:BoundField>
                                        <asp:BoundField HeaderText="Fec. Venc." DataField="FECHA_VENCIMIENTO"></asp:BoundField>
                                    </Columns>
                                	<HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <!--GARANTIAS DEL SOCIO-->
                        <div class="col-10 caja" id="div10" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label25" runat="server" Text="Garantias" CssClass="txt-medium" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel14" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdGarantiasConyuge" AutoGenerateColumns="False"
                                    CssClass="table" Width="100%" runat="server" EmptyDataText="No hay datos.">
                                    <Columns>
                                        <asp:BoundField HeaderText="# Crédito" DataField="NUMERO_CREDITO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Fecha Cred." DataField="FECHA_CREDITO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Deudor" DataField="CODIGO_SOCIO_DEUDOR"></asp:BoundField>
                                        <asp:BoundField HeaderText="Monto Cred." DataField="MONTO_REAL"></asp:BoundField>
                                        <asp:BoundField HeaderText="Capital Pag." DataField="CAPITAL_PAGADO"></asp:BoundField>
                                        <asp:BoundField HeaderText="Capital Pend." DataField="SALDO_CAPITAL"></asp:BoundField>
                                        <asp:BoundField HeaderText="Fec. Prim. Cuota" DataField="FECHA_PRIMERA_CUOTA"></asp:BoundField>
                                        <asp:BoundField HeaderText="Dias Mora" DataField="DIAS_MORA"></asp:BoundField>
                                        <asp:BoundField HeaderText="Mora" DataField="MORA"></asp:BoundField>

                                        <asp:BoundField HeaderText="Estado Cred." DataField="ESTADO_CRED"></asp:BoundField>

                                    </Columns>
                                	<HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" />
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <div class="col-10 caja" id="div11" runat="server">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label26" runat="server" Text="Ahorro Smart" CssClass="txt-medium" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            </div>
                            <asp:Panel ID="Panel15" runat="server" CssClass="tablaFija" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdAhorroSmartConyuge" CssClass="table" runat="server" Width="100%" AutoGenerateColumns="False"
                                    EmptyDataText="No hay Datos.">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProdDesdGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_AHORRO_MOVIL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Capital">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCapitalGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CAPITAL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tasa Interés">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuentaGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA_INTERES")%>'></asp:Label>
                                                <asp:Label ID="Label1" runat="server" Text="%"></asp:Label>
                                            </ItemTemplate>
                                        	<ItemStyle CssClass="text-center color-celeste" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Interés al Día">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteresGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INTERES")%> '></asp:Label>
                                            </ItemTemplate>
                                        	<HeaderStyle CssClass="text-right" />
											<ItemStyle CssClass="text-right" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Interés Por Ganar">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteresPorGanarGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "interes_por_ganar")%> '></asp:Label>
                                            </ItemTemplate>
                                        	<HeaderStyle CssClass="text-right" />
											<ItemStyle CssClass="text-right" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Plazo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSalBloqGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_PLAZO")%> '></asp:Label>
                                            </ItemTemplate>
                                        	<HeaderStyle CssClass="text-right" />
											<ItemStyle CssClass="text-right color-red" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalGRDAH" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TOTAL")%> '></asp:Label>
                                            </ItemTemplate>
                                        	<HeaderStyle CssClass="text-right" />
											<ItemStyle CssClass="text-right color-green" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Vencimiento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaVencimientoGRDAH" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VENCIMIENTO")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                            </ItemTemplate>
                                        	<HeaderStyle CssClass="text-right" />
											<ItemStyle CssClass="text-right color-red" />
                                        </asp:TemplateField>
                                    </Columns>
                                	<HeaderStyle CssClass="tableHeader table-header color-white bg-high-blue" />
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div style="display: none">
                <asp:Label ID="lblCodigoSocio" runat="server" Visible="False"></asp:Label>
                <asp:TextBox ID="oculto" runat="server" Visible="false" Text="1"></asp:TextBox>
                <asp:Label ID="lblCuentaSo" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblProductoCod" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodEnviSocio" runat="server" Visible="False"></asp:Label>

                <asp:Label ID="lblNumCre" runat="server"></asp:Label>
                <asp:Label ID="lblCP" runat="server"></asp:Label>
                <asp:Label ID="lblPC" runat="server"></asp:Label>

                <asp:Label ID="lblCodcer" runat="server"></asp:Label>
            </div>


            <div id="vPanel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%=1 %>&moneda=<%= txtMoneda0.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none; height: 26px" />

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

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>

            <!--ESTADO ECONOMICO-->
            <asp:LinkButton ID="lnkBtnESTECO" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderESTECO" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelESTECO" Drag="true"
                OkControlID="btnOkayESTECO" PopupControlID="PanelESTECO"
                TargetControlID="lnkBtnESTECO">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayESTECO" value="Done" type="button" />
                <input id="btnCancelESTECO" value="Cancel" type="button" />
            </div>

            <input id="hddCodESTECO" type="hidden" />
            <div id="PanelESTECO" style="display: none">
                <iframe id="IframeESTECO" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

