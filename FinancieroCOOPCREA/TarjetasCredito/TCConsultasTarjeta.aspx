<%@ Page Language="C#" Title="Tarjetas de crédito" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCConsultasTarjeta.aspx.cs" Inherits="TarjetasCredito_TCConsultasTarjeta" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="../jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        <%-- function CargarDatos() {
            if (document.getElementById('<%=txtNumeroCuenta.ClientID %>').value != '')
                __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }--%>
        function decimal(e) {
            tecla = (document.all) ? e.keyCode : e.which;
            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }
            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[0-9.]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
        }

        function NewExpanseOkayiE() {
            document.getElementById('<%=txtCodigoSocioE.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultasE.UniqueID %>", "");
        }

        function CalculoTotal() {
            var a1 = 0;
            var a2 = 0;

            if (document.getElementById('<%=txtValorRecibido.ClientID %>') != null) {
                document.getElementById('<%=txtValorRecibido.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value;
            }

            if (!isNaN(parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value))) {
                a1 = parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value);
            }

            if (document.getElementById('<%=txtValorRecibido.ClientID %>') != null) {
                var valor1 = parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value);
                var valor2 = parseFloat(document.getElementById('<%=txtValorCancelar.ClientID %>').value);

                var cambio = valor1 - valor2;

                document.getElementById('<%=txtCambio.ClientID %>').value = cambio.toFixed(2);;

                if (cambio < 0)
                {
                    alert("Valor a cancelar mayor al valor recibido");
                }
            }

        }

        function botonok() {
            CalculoTotal()
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelE').click();
        }

        function concatenar() {
            var col1;
            var col2;
            var col3;
            var totalcol1 = 0;

            var grid = document.getElementById('<%=grdBilletes.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                col2 = grid.rows[i].cells[3];
                col3 = grid.rows[i].cells[4];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col2.childNodes[j].type == "text") {
                        if (!isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "") {
                            totalcol1 += Math.round(parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value) * 100) / 100;;
                            col3.childNodes[j].value = Math.round((parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;;
                        }
                        else
                            col3.childNodes[j].value = "";
                    }
                }
            }
            document.getElementById('<%=TotalTotal.ClientID %>').value = Math.round(totalcol1 * 100) / 100;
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

        function disableButton(button) {
            button.disabled = true;
            button.value = 'Procesando...';
            setTimeout(function () {
                __doPostBack(button.name, '');
            }, 100)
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
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox4" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Tarjetas de crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Pago TC con Débito a la Cuenta">
                    <ContentTemplate>
                        <div class="col-10 flex">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                                    </div>

                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                                        <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                        <input id="Hiddeni" type="hidden" />
                                        <asp:Label ID="Label2" runat="server"></asp:Label>
                                        <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click" />
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Nombre:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div style="display: none">
                                    <asp:Label ID="lblURL" runat="server"></asp:Label>
                                    <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                    <asp:Label ID="lblContrasena" runat="server"></asp:Label>

                                    <asp:Label ID="lblIDTarjPago" runat="server"></asp:Label>
                                    <asp:Label ID="lblNombTarjPago" runat="server"></asp:Label>
                                    <asp:Label ID="lblValorTarjPago" runat="server"></asp:Label>
                                    <asp:Label ID="lblRespuestaTarjPago" runat="server"></asp:Label>
                                    <asp:Label ID="lblAuxNumeroTarjeta" runat="server"></asp:Label>
                                    <asp:Label ID="lblNumeroComprobante" runat="server"></asp:Label>
                                    <asp:Label ID="lblTipoPago" runat="server"></asp:Label>
                                    <asp:Label ID="lblFechaPago" runat="server"></asp:Label>
                                    <asp:Label ID="lblSaldoDiferidoE" runat="server"></asp:Label>
                                    <asp:Label ID="lblCedulaE" runat="server"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-5">
                                                <asp:Label ID="Label3" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-5 flex flex-just-end">
                                                <asp:CheckBox ID="chkHistorialTarjetas" AutoPostBack="true" OnCheckedChanged="chkHistorialTarjetas_CheckedChanged" Text="Histórico de tarjetas" TextAlign="Left" CssClass="txt-small" runat="server" />
                                            </div>
                                        </div>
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

                                                <asp:TemplateField HeaderText="Estado Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoCuentaGRDLSTTAR" Text='<%# Bind ("ESTADO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado Plastico">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaGRDLSTTAR" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Disponible">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoDisponibleGRDLSTTAR" Text='<%# Bind ("CUEN_SALDO_DISP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="ConsultaSaldos" Text="Consulta Saldos">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="Label37" runat="server" Text="Historial de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                    </div>

                                    <asp:Panel ID="Panel6" ScrollBars="Vertical" Height="150px" runat="server">
                                        <asp:GridView ID="grdHistorial" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaTarjetas_RowCommand"
                                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Numero tarjeta real enmascarada">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroTarjetaEnmascaradaGRDHIST" Text='<%# Bind ("tarjetareal_mask") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Id Tarjeta" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIDTarjetaGRDHIST" Text='<%# Bind ("ta_tarjeta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Numero tarjeta real enmascaradas" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumTarRealEnmaGRDHIST" Text='<%# Bind ("ta_tarjeta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoCuentaGRDHIST" Text='<%# Bind ("estadoscta_desc") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado Plastico">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoPlasticoGRDHIST" Text='<%# Bind ("estadostar_desc") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaGRDHIST" Text='<%# Bind ("cuentabancaria") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label25" runat="server" Text="Cupo Tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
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
                                        <asp:Label ID="Label26" runat="server" Text="Diferido:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoDiferido" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label27" runat="server" Text="Autorizaciones:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblAutorizaciones" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label28" runat="server" Text="Disponible:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblCupoDisponible" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label40" runat="server" Text="Tipo de Pago:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblTipoPagoCaptec" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px; margin-top: 10px">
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

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Deuda Total:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoPagar" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label31" runat="server" Text="Valor a Pagar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblCuotaCancelar" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label32" runat="server" Text="Valor Vencido:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblPagosPendientes" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label34" runat="server" Text="Días de Mora:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblDiasMora" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label8" runat="server" Text="Pago Mínimo:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoMinimo" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label21" runat="server" Text="DEUDA TOTAL:" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoTotal" runat="server" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label24" runat="server" Text="Fecha Tope Pago:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblFechaTopePago" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Estado del plástico:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblEstadoPlastico" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Valor a Cancelar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtValorPagar" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValorPagar"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorPagar" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnResgistrarPago" CssClass="col-10" runat="server" Text="Realizar Pago" OnClick="btnResgistrarPago_Click" OnClientClick="disableButton(this); return false;" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Pago TC en Efectivo">
                    <%-- <ContentTemplate>
                        
                        <div class="col-10 flex flex-just-center">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label13" runat="server" Text="Consultar tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Número de tarjeta:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtTerNumeroTarjeta" CssClass="col-6" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnTerConsulTarjeta" CssClass="col-10" runat="server" Text="Consultar" OnClick="btnTerConsulTarjeta_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label19" runat="server" Text="Num. Cuenta: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNumeroCuenta" runat="server" OnBlur="CargarDatos()" CssClass="col-3"></asp:TextBox>
                                        <asp:TextBox ID="txtNombreCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                        <asp:Button ID="btnBuscaCuenta" runat="server" Text="..." />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                            CancelControlID="btnCancel" Drag="true"
                                            OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                            OnOkScript="NewExpanseOkay();" PopupControlID="Panel1"
                                            TargetControlID="btnBuscaCuenta">
                                        </asp:ModalPopupExtender>
                                        <input id="Hidden1" type="hidden" />
                                        <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none;" />
                                    </div>
                                </div>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label15" runat="server" Text="Información de la tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label12" runat="server" Text="Número ID de la tarjeta:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblTerNumeroIdTarjeta" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label14" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblTerNombreSocio" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label16" runat="server" Text="Saldo a total a pagar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblTerSaldoTotPagar" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label18" runat="server" Text="Pago Mínimo:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblTerSaldoMinPagar" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label20" runat="server" Text="Estado del plástico:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblTerEstPlastico" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px; margin-top:10px">
                                    <asp:Label ID="Label17" runat="server" Text="Registrar pago" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label22" runat="server" Text="Valor a Cancelar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtTerValorPagar" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtTerValorPagar"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTerValorPagar" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevoPagTerceros" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnTerRegistroPago" runat="server" Text="Realizar pago" OnClick="btnTerRegistroPago_Click" CssClass="col-10" />
                                    </div>
                                </div>


                            </div>
                        </div>

                    </ContentTemplate>--%>



                    <ContentTemplate>
                        <div class="col-10 flex">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSocioE" runat="server" CssClass="col-2"></asp:TextBox>
                                        <asp:Button ID="btnBuscarSocioE" runat="server" Text="..." OnClick="btnBuscarSocioE_Click" />
                                       <%-- <input id="Hiddeni" type="hidden" />--%>
                                        <asp:Label ID="Label12" runat="server"></asp:Label>
                                        <asp:Button ID="btnConsultasE" runat="server" Text="Consultar" OnClick="btnConsultasE_Click" />
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label13" runat="server" Text="Nombre:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNombreSocioE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div style="display: none">
                                    <asp:Label ID="Label15" runat="server"></asp:Label>
                                    <asp:Label ID="Label16" runat="server"></asp:Label>
                                    <asp:Label ID="Label17" runat="server"></asp:Label>

                                    <asp:Label ID="Label18" runat="server"></asp:Label>
                                    <asp:Label ID="Label19" runat="server"></asp:Label>
                                    <asp:Label ID="Label20" runat="server"></asp:Label>
                                    <asp:Label ID="Label22" runat="server"></asp:Label>
                                    <asp:Label ID="Label33" runat="server"></asp:Label>
                                    <asp:Label ID="lblCantidadBilletes" runat="server"></asp:Label>
                                    <asp:Label ID="lblCantidadBilletes50" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoTRXComisionOT" runat="server"></asp:Label>
                                     <asp:Label ID="lblNumeroMovimiento" runat="server"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label35" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                    </div>
                                    <asp:Panel ID="Panel3" ScrollBars="Vertical" Height="150px" runat="server">
                                        <asp:GridView ID="grdListaTarjetasE" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaTarjetasE_RowCommand"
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

                                                <asp:TemplateField HeaderText="Estado Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoCuentaGRDLSTTAR" Text='<%# Bind ("ESTADO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado Plastico">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaGRDLSTTAR" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Disponible">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoDisponibleGRDLSTTAR" Text='<%# Bind ("CUEN_SALDO_DISP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="ConsultaSaldos" Text="Consulta Saldos">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>

                            <div class="col-5 caja">                              

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px; margin-top: 10px">
                                    <asp:Label ID="Label46" runat="server" Text="Información de la tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                    <div class="col-2">
                                        <asp:Label ID="Label47" runat="server" Text="Número ID de la tarjeta:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblIDTarjetaE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                    <div class="col-2">
                                        <asp:Label ID="Label49" runat="server" Text="Deuda Total:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoPagarE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                  <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label36" runat="server" Text="Valor a Pagar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblValorPagar" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label53" runat="server" Text="Valor Vencido:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblPagosPendientesE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label55" runat="server" Text="Días de Mora:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblDiasMoraE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label57" runat="server" Text="Pago Mínimo:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoMinimoE" runat="server"></asp:Label>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label61" runat="server" Text="Fecha Máxima de Pago:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblFechaTopePagoE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label63" runat="server" Text="Estado del plástico:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblEstadoPlasticoE" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <%--  <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label65" runat="server" Text="Valor a Cancelar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtValorPagarE" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValorPagarE"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorPagarE" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>--%>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label59" runat="server" Text="DEUDA TOTAL:" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSaldoTotalE" runat="server" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label51" runat="server" Text="Valor a Cancelar:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                         <asp:TextBox ID="txtValorCancelar" CssClass="col-7 txt-align-right" runat="server" OnTextChanged="txtValorCancelar_TextChanged" onkeypress="return decimal(event)" Style="width: 50%;" AutoPostBack="True"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">

                                    <div class="col-2">
                                        <asp:Label ID="Label48" runat="server" Text="Valor Recibido:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server" Style="width: 50%;"></asp:TextBox>
                                        <asp:Button ID="LinkButton1"
                                            CssClass="botonesAbrePopUp"
                                            Text="..."
                                            runat="server"
                                            OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender1"
                                            runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancelE"
                                            OkControlID="btnOkayE"
                                            OnOkScript="botonok()"
                                            PopupControlID="pnlEfectivo1"
                                            TargetControlID="LinkButton1" Enabled="True" DynamicServicePath="">
                                        </asp:ModalPopupExtender>
                                        <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                            ControlToValidate="txtValorRecibido" ErrorMessage="Only Decimal Value"
                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                    </div>
                                    <%--<div class="col-2">--%>
                                            <%-- <asp:Button ID="btnRegBilletes" runat="server" CssClass="col-10" Text="Reg billetes serie" OnClick="btnRegBilletes_Click" />
                                        </div>--%>

                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                    <div class="col-2">
                                        <asp:Label ID="Label41" runat="server" Text="Cambio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                         <asp:TextBox ID="txtCambio" CssClass="col-7 txt-align-right" Enabled="false" runat="server" Style="width: 50%;"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="Button4" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoE_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnResgistrarPagoE" CssClass="col-10" runat="server" Text="Realizar Pago" OnClick="btnResgistrarPagoE_Click" OnClientClick="disableButton(this); return false;" />
                                    </div>
                                    <div class="col-2 caja">
                                         <asp:Button ID="btnRegBilletes" runat="server" CssClass="col-10" Text="Reg billetes serie" OnClick="btnRegBilletes_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>

                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Pagos Realizados">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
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
                                    <input id="sNumeroRegistro" type="hidden" />
                                </div>
                                <div class="col-10 flex flex-just-end">
                                    <asp:CheckBox ID="chkSeleccionarTodo" Style="margin-right: 25px" Text="Seleccionar Todo" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkSeleccionarTodo_CheckedChanged" TextAlign="Left" runat="server" />
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel2" ScrollBars="Vertical" Height="300px" runat="server">
                                        <asp:GridView ID="grdPagosRealizados" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                            OnRowCommand="grdPagosRealizados_RowCommand" OnRowDataBound="grdPagosRealizados_RowDataBound"
                                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Nro. Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroPagoGRDPAG" Text='<%# Bind ("numero_pago") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSocioGRDPAG" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreSocioGRDPAG" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaCoopGRDPAG" Text='<%# Bind ("cuen_numero_cuenta_debita") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaPagoGRDPAG" Text='<%# Bind ("fecha_pago") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDPAG" Text='<%# Convert.ToDecimal( Eval ("Valor")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="imprimir" Text="Imprimir">
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="imprimirPDF" Text="Imprimir PDF">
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
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../ListadoSocioPopup.aspx?tipo=0&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <%--PANEL PARA REGISTRAR EL VALOR DE PAGO DE UN SERVICIO--%>

              <asp:Panel ID="pnlEfectivo1" CssClass="modal" runat="server">
                  <div id="DivEfectivo" class="modal-container col-5">
                      <div class="modal-header" id="PopupHeader">
                          <div>
                              <h2>DESGLOSE DE EFECTIVO</h2>
                          </div>
                          <div class="TitlebarRight" onclick="cancel();">
                              <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                          </div>
                      </div>
                      <div class="modal-content">
                          <div class="col-10 flex flex-wrap">
                              <div class="col-10">
                                  <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                              </div>

                              <div class="col-10">
                                  <asp:GridView ID="grdBilletes"
                                      runat="server"
                                      AutoGenerateColumns="False"
                                      CssClass="table col-10"
                                      GridLines="None"
                                      HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                      <Columns>
                                          <asp:TemplateField HeaderText="Codigo">
                                              <ItemTemplate>
                                                  <asp:TextBox ID="txtCodigo" Enabled="false" runat="server"
                                                      Text='<%# Eval("codigo_desglose") %>' Width="53px" CssClass="configuracionControles"></asp:TextBox>
                                              </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                                          <asp:TemplateField HeaderText="Valor">
                                              <ItemTemplate>
                                                  <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' Width="87px" CssClass="configuracionControles"></asp:TextBox>
                                              </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:TemplateField HeaderText="Cantidad">
                                              <ItemTemplate>
                                                  <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                                  <asp:FilteredTextBoxExtender ID="txtCantidad_FilteredTextBoxExtender" TargetControlID="txtCantidad"
                                                      FilterType="Numbers" runat="server">
                                                  </asp:FilteredTextBoxExtender>
                                              </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:TemplateField HeaderText="Total">
                                              <ItemTemplate>
                                                  <asp:TextBox ID="txtTotal" Enabled="false" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                              </ItemTemplate>
                                          </asp:TemplateField>
                                      </Columns>
                                  </asp:GridView>
                              </div>

                              <div class="col-10 flex flex-just-center" style="margin-top: 15px;">
                                  <asp:TextBox ID="TotalTotal" runat="server" CssClass="EstiloCajaTextos" Enabled="False"></asp:TextBox>
                              </div>

                              <div class="col-10 flex flex-wrap">
                                  <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" Style="margin-right: 5px;" class="botonesFormularios" OnClick="btnAceptar_Click" />
                                  <input id="btnOkayE" value="Aceptar" style="display: none" type="button" class="botonesFormularios" />
                                  <input id="btnCancelE" value="Cancelar" type="button" class="botonesFormularios" />
                              </div>
                          </div>
                      </div>
                  </div>
              </asp:Panel>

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


            <%--PANEL PARA REGSTRAR BILLETES--%>

            <div id="divSerie" class="modal">
                <div id="Div1Serie" class="modal-container col-7">
                    <div class="modal-header" id="Div3Serie">
                        <div class="TitlebarLeft">
                            <h2>Ingreso de Serie de Billetes</h2>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10">
                            <asp:Label ID="lblMensajeDesglose" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <asp:Label ID="Label14" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label39" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel4" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                            <asp:GridView ID="grdSeries" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Denominación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDenominacionGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Serie">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtSerieGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%>'></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="eliminar100" Text="X" ItemStyle-Width="100px">
                                                        <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <asp:Label ID="Label45" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label50" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries50" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>
                                    <div>
                                        <asp:Button ID="btnGenerarFilas" runat="server" Text="Generar" CssClass="botonesFormularios" OnClick="btnGenerarFilas_Click" Visible="False" />
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel5" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                            <asp:GridView ID="grdSeries50" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries50_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Denominación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDenominacionGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Serie">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtSerieGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%> '></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="eliminar50" Text="X" ItemStyle-Width="100px">
                                                        <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center">
                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="auto-style41" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>



        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
