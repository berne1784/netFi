<%@ Page Language="C#" Title="Avances de tarjetas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCAvancesTarjetas.aspx.cs" Inherits="TarjetasCredito_TCAvancesTarjetas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtValorAvance.ClientID %>').value != '')
                __doPostBack("<%= btnDiferidoValor.UniqueID %>", "");
        }

        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }

        function imprimirPDF() {
            __doPostBack("<%= btnImprimirPDF.UniqueID %>", "");
        }

        function imprimirMatri() {
            __doPostBack("<%= btnImprimirMatri.UniqueID %>", "");
        }

        ///////////IMPRESIONES NEO

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                //alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                //$('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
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

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Avances de tarjetas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Consultas">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                                                <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                                <input id="Hiddeni" type="hidden" />

                                                <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click" />
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblURL" runat="server"></asp:Label>
                                                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="Nombre: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Identificación: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblIdentificacion" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label3" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                        <asp:Panel ID="pnlListaTarjetas" ScrollBars="Vertical" Height="150px" runat="server">
                                            <asp:GridView ID="grdListaTarjetas" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaTarjetas_RowCommand"
                                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Id Tarjeta" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIDTarjetaGRDLSTTAR" Text='<%# Bind ("ID_TARJETA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Numero tarjeta real enmascaradas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumTarRealEnmaGRDLSTTAR" Text='<%# Bind ("NUM_TARJETA_REAL_ENMASCARADA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado Plastico">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Número de Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuentaGRDLSTTAR" Text='<%# Bind ("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="ConsultaSaldos" Text="Consulta Saldos">
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label4" runat="server" Text="Información de la tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Número ID de la tarjeta:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblIDTarjeta" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label23" runat="server" Text="Cupo Asignado:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblCupoAsignado" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Valor disponible avance:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblValorDispoAvance" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Valor avance:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtValorAvance" OnBlur="CargarDatos();" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:Button ID="btnDiferidoValor" Style="display: none" OnClick="btnDiferidoValor_Click" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label13" runat="server" Text="Valor comisión:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtComision" CssClass="col-3 txt-align-right" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="divPeriodo" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">

                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Periodo:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:DropDownList
                                                    ID="ddlPeriodo" AutoPostBack="true" OnSelectedIndexChanged="ddlPeriodo_SelectedIndexChanged" CssClass="col-9" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:LinkButton ID="lnkGenerarTabla" runat="server" CssClass="txt-small" OnClick="lnkGenerarTabla_Click">Generar Tabla</asp:LinkButton>
                                            </div>
                                            <div class="col-2">
                                                <asp:LinkButton ID="lnkVerCostosAvances" runat="server" CssClass="col-10 txt-small txt-align-center" OnClick="lnkVerCostosAvances_Click">Ver costos de avances</asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnNuevoAvance" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoAvance_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Label ID="lblNumeroAutorizacion" Visible="false" runat="server"></asp:Label>
                                                <asp:Button ID="btnRegistrarAvance" CssClass="col-10" runat="server" Text="Generar Autorización" OnClick="btnRegistrarAvance_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnImpDocumentpPdf" CssClass="col-10" runat="server" Text="Documento PDF" OnClick="btnImpDocumentpPdf_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div style="display: none">
                                        <asp:Label ID="lblNumeroTarjetaAuto" runat="server"></asp:Label>
                                        <asp:Label ID="lblNumeroAutorizacionAuto" runat="server"></asp:Label>
                                        <asp:Label ID="lblObservacionesAuto" runat="server"></asp:Label>
                                        <asp:Label ID="lblID" runat="server"></asp:Label>
                                        <asp:Label ID="lblAUXNumTarjeta" runat="server"></asp:Label>
                                        <asp:Label ID="lblValorAvance" runat="server"></asp:Label>
                                        <asp:Label ID="lblValorAvanceOld" runat="server"></asp:Label>
                                        <asp:Label ID="lblNumeroCuotasAux" runat="server"></asp:Label>
                                        <%--Total del Avance con Diferidos--%>
                                        <asp:Label ID="lblTotalInteres" runat="server"></asp:Label>
                                        <asp:Label ID="lblTasaNominal" runat="server"></asp:Label>
                                        <asp:Label ID="lblValorSolca" runat="server"></asp:Label>
                                        <asp:Label ID="lblMontoMinimo" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-6 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label11" runat="server" Text="Tabla de Amortización" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" ScrollBars="Vertical" Height="200px">
                                                <asp:GridView ID="grdTablaAmortizacion" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaTarjetas_RowCommand"
                                                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Nro">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumeroCuotaGRDTABAMOR" Text='<%# Bind ("NUM_CUOTA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor Cuota">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorCuotaGRDTABAMOR" Text='<%# Bind ("VALOR_CUOTA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interes">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresGRDTABAMOR" Text='<%# Bind ("INTERES") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Capital">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCapitalGRDTABAMOR" Text='<%# Bind ("CAPITAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Saldo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoGRDTABAMOR" Text='<%# Bind ("SALDO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha de Pago">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFPagoGRDTABAMOR" Text='<%# Bind ("FPAGO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-end" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label12" runat="server" Text="TOTAL: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="lblValorTotal" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 10px">
                                            <asp:Label ID="Label8" runat="server" Text="Registro de Autorizaciones" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                        <asp:Panel ID="Panel1" ScrollBars="Vertical" Height="400px" runat="server">
                                            <asp:GridView ID="grdAutorizaciones" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdAutorizaciones_RowCommand"
                                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Numero tarjeta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroTarjetaGRDAUTO" Text='<%# Bind ("NUMERO_TARJETA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDAUTO" Text='<%# Bind ("VALOR") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Número Autorización">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNuemroAutorizacionGRDAUTO" Text='<%# Bind ("NUMERO_AUTORIZACION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionesGRDAUTO" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIDGRDAUTO" Text='<%# Bind ("ID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="registrar" Text="Registrar Avance">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>

                                                    <asp:ButtonField CommandName="reversar" Text="Reverso">
                                                        <ItemStyle ForeColor="#800000" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImpDocumentpPdf" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Avances Realizados">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Tipo Busqueda"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                            <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                            <%-- <asp:ListItem Value="SO">Por Socio</asp:ListItem>
                                            <asp:ListItem Value="NT">Por Nro. Tarjeta</asp:ListItem>--%>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div id="divReferencia" runat="server" class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Referencia"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtReferencia" runat="server"></asp:TextBox>
                                    </div>

                                    <div id="divFechas" runat="server" class="col-3">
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
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                    </div>
                                </div>
                                <div style="display: none">
                                    <asp:Button ID="btnImprimirPDF" runat="server" Text="Button" OnClick="btnImprimirPDF_Click" />
                                    <asp:Button ID="btnImprimirMatri" runat="server" Text="Button" OnClick="btnImprimirMatri_Click" />
                                    <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtIdTarjeta" Text="0" runat="server"></asp:TextBox>
                                    <input id="sNumeroRegistro" type="hidden" />
                                </div>
                                <div class="col-10 flex flex-just-end">
                                    <asp:CheckBox ID="chkSeleccionarTodo" Style="margin-right: 25px" Text="Seleccionar Todo" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkSeleccionarTodo_CheckedChanged" TextAlign="Left" runat="server" />
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel2" ScrollBars="Vertical" Height="300px" runat="server">
                                        <asp:GridView ID="grdAvancesRealizados" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                            OnRowCommand="grdAvancesRealizados_RowCommand" OnRowDataBound="grdAvancesRealizados_RowDataBound"
                                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Nro. Autorizacion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroPagoGRDAVAREA" Text='<%# Bind ("numero_autorizacion") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaPagoGRDAVAREA" Text='<%# Bind ("fecha_registro") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID Tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdTarjetaGRDAVAREA" Text='<%# Bind ("id_numero_tarjeta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Forma Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFormaPagoGRDAVAREA" Text='<%# Eval ("forma_pago") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Plazo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPlazoGRDAVAREA" Text='<%# Eval ("plazo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDAVAREA" Text='<%# Convert.ToDecimal( Eval ("Valor")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Canal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCanalGRDAVAREA" Text='<%# Eval ("descripcion_canal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- <asp:ButtonField CommandName="imprimir" Text="Imprimir">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>--%>

                                                <asp:ButtonField CommandName="imprimirPDF" Text="Imprimir PDF">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="verTabla" Text="Ver Tabla">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSeleccionaImp" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaImp_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnImprimirMatriTodos" runat="server" Text="Imprimir Todo" CssClass="col-10" OnClick="btnImprimirMatriTodos_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnImprimirPDFTodos" runat="server" Text="Imprimir Todo PDF" CssClass="col-10" OnClick="btnImprimirPDFTodos_Click" />
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimirPDF" />
                                <asp:PostBackTrigger ControlID="btnImprimirPDFTodos" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
            <div class="col-10 flex flex-just-center">
                <div id="divImpresora" runat="server">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-10 caja">
                            <label class="checkbox">
                                <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                Impresora por defecto
                            </label>
                        </div>
                        <div id="loadPrinters" class="col-10  caja">
                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="bg-high-blue col-10" />
                        </div>
                        <div id="installedPrinters" style="visibility: hidden" class="col-10 caja">
                            <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" id="installedPrinterName"></select>
                        </div>
                        <input id="Button2" type="button" class="naranja" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                    </div>
                </div>
            </div>
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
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

            <asp:LinkButton ID="LinkButton10" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender12"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkExc"
                PopupControlID="pnlExcepcionesCredito"
                TargetControlID="LinkButton10">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkExc" value="Done" type="button" />
            </div>

            <asp:Panel ID="pnlExcepcionesCredito" runat="server" CssClass="modal">
                <div id="Div5" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>Avances de efectivo con tarjeta de crédito</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap" style="margin-bottom: 5px">
                            <div class="col-3">
                            </div>
                            <div class="col-7">
                                <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                            </div>
                        </div>
                        <asp:GridView ID="grdCostosAvances" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                            EmptyDataText="No existen registro..." runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoCostoGRDAVCOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_costo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Desde">
                                    <ItemTemplate>
                                        $<asp:Label ID="lblDesdeGRDAVCOS" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"valor_minimo")).ToString("###,##0.00") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Hasta">
                                    <ItemTemplate>
                                        $<asp:Label ID="lblHastaGRDAVCOS" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"valor_maximo")).ToString("###,##0.00") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Costo">
                                    <ItemTemplate>
                                        $<asp:Label ID="lblCostoGRDAVCOS" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"costo")).ToString("###,##0.00") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
