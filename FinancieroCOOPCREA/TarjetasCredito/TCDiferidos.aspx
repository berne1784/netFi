<%@ Page Language="C#" Title="Diferidos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCDiferidos.aspx.cs" Inherits="TarjetasCredito_TCDiferidos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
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

        function CargarDatos() {
            if (document.getElementById('<%=txtValorDiferido.ClientID %>').value != '')
                __doPostBack("<%= btnDiferidoValor.UniqueID %>", "");
        }

        ////////////IMPRESIONES NEO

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
    </script>
    <style>
        .my-footer-style {
            background-color: #e4e6e9; /* Color de fondo del footer */
            color: #343a40; /* Color del texto en el footer */
            font-weight: bold; /* Negrita en el texto del footer */
            text-align: right; /* Alineación del texto en el footer */
        }
    </style>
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
                <asp:Label ID="Label1" runat="server" Text="Diferidos de tarjetas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="600px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Diferidos">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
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
                                        <asp:Panel ID="pnlListaTarjetas" ScrollBars="Vertical" Height="100px" runat="server">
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
                                                <asp:Label ID="Label13" runat="server" Text="Tipo de diferido:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlTipoDiferido" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoDiferido_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div runat="server" id="divConsumoTotal">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label7" runat="server" Text="Valor Minimo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblValorMinimo" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label6" runat="server" Text="Valor Total:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblValorTotal" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div runat="server" id="divConsumoCiclo">
                                            <asp:Panel ID="pnlListaMovimientosCiclo" ScrollBars="Vertical" runat="server" Height="120px" Style="overflow: auto; margin-top: 2%">
                                                <asp:GridView ID="grdMovimientosCiclo" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="False"
                                                    OnRowDataBound="grdMovimientosCiclo_RowDataBound" ShowFooter="true"
                                                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No hay Datos..."
                                                    FooterStyle-CssClass="my-footer-style">

                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaGRD" runat="server"
                                                                    Text='<%# Bind ("FECHA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoGRD" runat="server"
                                                                    Text='<%# Bind ( "CodigoTipoTrx")%> '>
                                                                </asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Comercio">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblComercioGRD" runat="server"
                                                                    Text='<%# Bind ("Comercio")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorNoPagadoGRD" runat="server"
                                                                    Text='<%# Convert.ToDecimal(Eval ( "ValorNoPagado")).ToString("##,##0.00")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:Label ID="lblTotalValorNoPagado" runat="server" Text="0.00"></asp:Label>
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor Total" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorTotalGRD" runat="server"
                                                                    Text='<%# Convert.ToDecimal(Eval ( "ValorTotal")).ToString("##,##0.00")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Act Movimiento" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chbxActMovimientoGRD" runat="server"
                                                                    Checked='<%# Bind ("ActualizoMovimiento")%> '></asp:CheckBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Lote" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblLoteGRD" runat="server"
                                                                    Text='<%# Bind ("Lote")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Secuencia" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSecuenciaGRD" runat="server"
                                                                    Text='<%# Bind( "Secuencia")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Seleccionar" Visible="true">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chbxSelectedGRD" runat="server"
                                                                    Checked='<%# Bind ("isSelected")%> '
                                                                    AutoPostBack="true"
                                                                    OnCheckedChanged="chbxSelectedGRD_CheckedChanged"></asp:CheckBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div runat="server" id="divErrorDiferidoConsumos" style="border: 1px solid #45AAF2; border-radius: 5px; margin-top: 1%; margin-bottom: 1%;">
                                            <div style="text-align: center; padding: 2%;">
                                                <asp:Label ID="lblErrorDifConsumos" runat="server" ForeColor="Red" Font-Size="15px"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Monto a diferir:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtValorDiferido" CssClass="col-3 txt-align-right" OnBlur="CargarDatos();" runat="server"></asp:TextBox>
                                                <asp:Button ID="btnDiferidoValor" Style="display: none" OnClick="btnDiferidoValor_Click" runat="server" />
                                            </div>
                                        </div>

                                        <div runat="server" id="divPeriodo" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Periodo:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:DropDownList ID="ddlPeriodo" runat="server"></asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:LinkButton ID="lnkGenerarTabla" runat="server" CssClass="txt-small" OnClick="lnkGenerarTabla_Click">Generar Tabla</asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnNuevoAvance" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoAvance_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Label ID="lblSecuenciaDiferido" Visible="false" runat="server"></asp:Label>
                                                <asp:Button ID="btnRegistrarDiferido" CssClass="col-10" runat="server" Text="Registrar" OnClick="btnRegistrarDiferido_Click" OnClientClick="this.disabled = true ; this.value='Procesando...';" UseSubmitBehavior="false" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnImprimirPDFDif" Visible="false" runat="server" CssClass="col-10" Text="Imprimir PDF" OnClick="btnImprimirPDFDif_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-6 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label11" runat="server" Text="Tabla de Amortización" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" ScrollBars="Vertical" Height="400px">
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

                                        <div style="display: none">
                                            <%--Total del Avance con Diferidos--%>
                                            <asp:Label ID="lblTotalInteres" runat="server"></asp:Label>
                                            <asp:Label ID="lblTasaNominal" runat="server"></asp:Label>
                                            <asp:Label ID="lblValorSolca" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-end" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label12" runat="server" Text="TOTAL: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="lblTotalTabla" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimirPDFDif" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Diferidos Realizados">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Tipo Busqueda"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                            <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                            <%--<asp:ListItem Value="SO">Por Socio</asp:ListItem>
                                            <asp:ListItem Value="NT">Por Nro. Tarjeta</asp:ListItem>--%>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div id="divReferencia" runat="server" class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Referencia"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtReferencia" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>

                                    <div id="divFechas" runat="server" class="col-3">
                                        <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                            <div class="col-5">
                                                <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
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
                                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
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
                                    <input id="sNumeroRegistro" type="hidden" />
                                </div>
                                <div class="col-10 flex flex-just-end">
                                    <asp:CheckBox ID="chkSeleccionarTodo" Style="margin-right: 25px" Text="Seleccionar Todo" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkSeleccionarTodo_CheckedChanged" TextAlign="Left" runat="server" />
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel2" ScrollBars="Vertical" Height="300px" runat="server">
                                        <asp:GridView ID="grdDiferidosRealizados" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                            OnRowCommand="grdDiferidosRealizados_RowCommand" OnRowDataBound="grdDiferidosRealizados_RowDataBound"
                                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Nro. Diferido">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroDiferidoGRDDIF" Text='<%# Bind ("secuencia_diferido") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID Tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdTarjetaGRDDIF" Text='<%# Bind ("id_numero_tarjeta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSocioGRDDIF" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreSocioGRDDIF" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Diferido">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorDiferidoGRDDIF" Text='<%# Convert.ToDecimal(Eval ("valor_diferido")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Forma Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFormaPagoGRDDIF" Text='<%# Eval ("forma_pago") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Plazo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPlazoGRDDIF" Text='<%# Eval ("plazo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaPagoGRDDIF" Text='<%# Bind ("fecha_registro") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Canal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCanalGRDDIF" Text='<%# Bind ("descripcion_canal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDDIF" Text='<%# Bind ("estado") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="imprimir" Text="Imprimir" Visible="false">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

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
        </ContentTemplate>
    </asp:UpdatePanel>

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
</asp:Content>
