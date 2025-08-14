<%@ Page Title="Cambio de Oficina" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CambioSucursal.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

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

            document.getElementById('<%=divCuenAho.ClientID%>').style.display = 'none';
            document.getElementById('<%=divCredConSocio.ClientID %>').style.display = 'none';
            document.getElementById('<%=divInversiones.ClientID%>').style.display = 'none';
            document.getElementById('<%=divGarantiasSocio.ClientID%>').style.display = 'none';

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

        function NuevaPestanaSoliCredito(sCU,sCodigoSocio,sCP , sNumeroCredito) {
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

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label7" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" AutoPostBack="True" onClick="limpiar();" OnTextChanged="txtCodigoSocio_TextChanged" OnBlur="CargarDatos()"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodigoSocio_FilteredTextBoxExtender" FilterType="Numbers" runat="server" TargetControlID="txtCodigoSocio"></asp:FilteredTextBoxExtender>

                            <asp:TextBox ID="txtNombreCuenta" runat="server" CssClass="col-6" ReadOnly="True"></asp:TextBox>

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
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Cedula:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-2" style="display: none">
                        <asp:Label ID="Label2" runat="server" Text="Moneda"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoneda0" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                        <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="col-7"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label6SO" runat="server" Text="Sucursal Origen" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Sucursal"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodSucursal" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                            <asp:TextBox ID="txtNomSucursal" runat="server" CssClass="col-4" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Agencia"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodAgencia" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                            <input id="Hidden1" type="hidden" />
                            <asp:TextBox ID="txtNomAgencia" runat="server" CssClass="col-4" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 txt-align-left">
                        <asp:Label ID="LabelSD" runat="server" Text="Sucursal Destino" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Sucursal Destino: "></asp:Label>
                        </div>

                        <div class="col-8">
                            <asp:TextBox ID="txtCodCamSurculsa" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" runat="server" AutoPostBack="True" CssClass="col-4" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="col-10" OnClick="btnGrabar_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!--CUENTAS DE HORROS DEL SOCIO-->
            <div class="col-10 caja txt-align-left" id="divCuenAho" runat="server">
                <asp:Label ID="Label8" runat="server" Text="Cuentas de Ahorros del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                <asp:Panel ID="Panel5" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija">
                    <asp:GridView ID="gbPrueba" CssClass="table" Width="100%"
                        runat="server" AutoGenerateColumns="False" EmptyDataText="No hay Datos que mostrar..."
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                        OnSelectedIndexChanged="gbPrueba_SelectedIndexChanged">
                        <Columns>
                            <asp:TemplateField HeaderText="Producto" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Moneda" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_MONEDA")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cuenta" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Saldo Total" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblCuenSalTotGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_TOTAL")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Saldo Disp" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblCuenSalDispGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_DISP")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Saldo Bloq" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblCuenSalBloqGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_BLOQUEADO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Pro Codigo" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblProCodigopGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar">
                                <ControlStyle ForeColor="#000099" />
                            </asp:CommandField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
                
                <asp:LinkButton ID="lnkCuentaCu" runat="server" CssClass="botonesAbrePopUp" Text="Ver Cuenta" Visible="False"></asp:LinkButton>
                <asp:ModalPopupExtender ID="lnkCuentaCu_ModalPopupExtender" runat="server"
                    Drag="true" CancelControlID="btnCancel1"
                    OnOkScript="NewExpanseOkay1();" PopupControlID="vPanel2"
                    TargetControlID="lnkCuentaCu">
                </asp:ModalPopupExtender>

                <div style="display: none">
                    <asp:Label ID="lblCuentaSo" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblProductoCod" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodEnviSocio" runat="server" Visible="False"></asp:Label>
                </div>
            </div>

            <!--CREDITOS CONCEDIDOS AL SOCIO-->
            <div class="col-10 caja txt-align-left" id="divCredConSocio" runat="server">
                <asp:Label ID="Label9" runat="server" Text="Créditos Concedidos al Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                <asp:Panel ID="Panel1" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija">
                    <asp:GridView ID="gvCreConSocio" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                        CssClass="table" runat="server" AutoGenerateColumns="False" OnRowCommand="gvCreConSocio_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="DESCRIPCION" HeaderText="Producto"></asp:BoundField>
                            <asp:BoundField DataField="CODIGO_MONEDA" HeaderText="Moneda"></asp:BoundField>
                            <asp:BoundField DataField="NUMERO_CREDITO" HeaderText="# Cred"></asp:BoundField>
                            <asp:BoundField DataField="FECHA_CREDITO" HeaderText="Fec. Cred."></asp:BoundField>
                            <asp:BoundField DataField="MONTO_REAL" HeaderText="Valor Cred."></asp:BoundField>
                            <asp:BoundField DataField="CAPITAL_PORPAG" HeaderText="Saldo Cred."></asp:BoundField>
                            <asp:BoundField DataField="TOT_DIAS_MORA" HeaderText="Dias Mora"></asp:BoundField>
                            <asp:BoundField DataField="ESTADO_CRED" HeaderText="Estado Cred."></asp:BoundField>
                            <asp:BoundField DataField="NUM_CUOTAS" HeaderText="# Cuot"></asp:BoundField>
                            <asp:BoundField DataField="TASA_INTERES" HeaderText="T.I."></asp:BoundField>
                            <asp:BoundField DataField="JUDICIAL" HeaderText="Jud." />
                            <asp:BoundField DataField="COSTO_JUDICIAL" HeaderText="Cos. Jud"></asp:BoundField>
                            <asp:BoundField DataField="NOTIFICACIONES" HeaderText="Notif."></asp:BoundField>
                            <asp:BoundField DataField="GESTION_COBRO" HeaderText="Gest. Co"></asp:BoundField>
                            <asp:TemplateField HeaderText="Datos" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumCre1" Text='<%# Eval("NUMERO_CREDITO") %>' Visible="false" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodPro" Text='<%# Eval("CODIGO_PRODUCTO") %>' Visible="false" runat="server"></asp:Label>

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

                <div style="display: none">
                    <asp:Label ID="lblNumCre" runat="server"></asp:Label>
                    <asp:Label ID="lblCP" runat="server"></asp:Label>
                    <asp:Label ID="lblPC" runat="server"></asp:Label>
                </div>
            </div>

            <!--INVERSIONES-->
            <div class="col-10 caja txt-align-left" id="divInversiones" runat="server">
                <asp:Label ID="Label10" runat="server" Text="Inversiones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                <asp:Panel ID="Panel3" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija">
                    <asp:GridView ID="grdInversiones" AutoGenerateColumns="False"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                        CssClass="table" Width="100%" runat="server" OnSelectedIndexChanged="grdInversiones_SelectedIndexChanged">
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
                <div style="display: none">
                    <asp:Label ID="lblCodcer" runat="server"></asp:Label>
                </div>
            </div>

            <!--GARANTIAS DEL SOCIO-->
            <div class="col-10 caja txt-align-left" id="divGarantiasSocio" runat="server">
                <asp:Label ID="Label11" runat="server" Text="Garantias del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                <asp:Panel ID="Panel4" runat="server" Height="100px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija">
                    <asp:GridView ID="grdGarantias" AutoGenerateColumns="False" CssClass="table" Width="100%" runat="server"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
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

            <div class="col-10" style="display: none">
                <asp:Label ID="lblCodigoSocio" runat="server" Visible="False"></asp:Label>
                <asp:TextBox ID="oculto" runat="server" Visible="false" Text="1"></asp:TextBox>
                <asp:Label ID="lblCamSucur" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblMenCamSucur" runat="server" Visible="False"></asp:Label>
            </div>

            <div id="vPanel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%=1 %>&moneda=<%= txtMoneda0.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <div id="vPanel2" style="display: none;">

                <div class="popup_Titlebar" id="PopupHeader">
                    <div class="TitlebarLeft">
                        Estado de la Cuenta
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                    </div>
                </div>
                <iframe id="Iframe1" frameborder="3" src="~/estadocuentapopup.aspx?tipo=0&producto=<%=oculto.Text %>&moneda=<%= txtMoneda0.Text %>&tipopersona=1&cuenta=<%=txtCodigoSocio.Text%>" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none; height: 26px" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

