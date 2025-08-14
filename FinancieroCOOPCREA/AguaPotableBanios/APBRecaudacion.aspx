<%@ Page Language="C#" Title="Agua Potable Baños" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="APBRecaudacion.aspx.cs" Inherits="AguaPotableBanios_APBRecaudacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="../jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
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
            document.getElementById('<%=TotalTotal.ClientID %>').value = Math.round(totalcol1 * 100) / 100;;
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
        }

        function botonok() {
            CalculoTotal()
        }

        function CargarDatosBeneficiario() {
            if (document.getElementById('<%=txtIdentificacion.ClientID %>') != null) {
                __doPostBack("<%= btnConsultarBeneficiario.UniqueID %>", "");
            }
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

                // alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                // $('#installedPrinterName').focus();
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosPagos();
        }
        //**********
        function saveScrollPosPagos() {
            try {
                document.getElementById("<%=scrollPosPagos.ClientID%>").value = document.getElementById("divScrollPagos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPagos() {
            try {
                document.getElementById("divScrollPagos").scrollTop = document.getElementById("<%=scrollPosPagos.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosPagos" name="scrollPosPagos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Recaudación agua potable de Baños" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="600px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRAR PAGOS">
                    <ContentTemplate>
                        <div style="display: none">
                            <asp:Label ID="lblURL" runat="server"></asp:Label>
                            <asp:Label ID="lblToken" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoProducto" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoTransaccion" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConcepto" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroCuenta" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroIDJunta" runat="server"></asp:Label>

                            <asp:Label ID="lblCodigoTransaOt" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoOt" runat="server"></asp:Label>

                            <asp:Label ID="lblCantidadBilletes" runat="server"></asp:Label>
                            <asp:Label ID="lblCantidadBilletes50" runat="server"></asp:Label>

                            <asp:Label ID="lblCodigoConsulta" runat="server"></asp:Label>

                            <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>

                            <asp:Label ID="lblCodigoResponse" runat="server"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <asp:Panel ID="pnlDatosTransa" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Información del Contribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label3" runat="server" Text="Contrato:"></asp:Label>
                                        </div>
                                        <div class="col-4">
                                            <asp:TextBox ID="txtContrato" CssClass="col-5" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnConsulta" runat="server" CssClass="col-10" Text="Consultar" OnClick="btnConsulta_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label13" runat="server" Text="Nombre: "></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:Label ID="lblNombreContribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                        <asp:Label ID="Label10" runat="server" Text="Beneficiario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label8" runat="server" Text="Tipo ID:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlTipoIdentificacion" Enabled="false" CssClass="col-9" runat="server">
                                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                                <asp:ListItem Value="C">Cédula</asp:ListItem>
                                                <asp:ListItem Value="R">RUC</asp:ListItem>
                                                <asp:ListItem Value="P">Pasaporte</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label5" runat="server" Text="Identificación:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtIdentificacion" CssClass="col-9" Enabled="false" runat="server" OnBlur="CargarDatosBeneficiario();"></asp:TextBox>
                                            <asp:Button ID="btnConsultarBeneficiario" OnClick="btnConsultarBeneficiario_Click" style="display:none" runat="server" Text="Button" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label12" runat="server" Text="Es Socio"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlSocio" CssClass="col-9" Enabled="false" runat="server">
                                                <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label11" runat="server" Text="Código"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtCodigoSocio" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label4" runat="server" Text="Nombre:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtNombreSocio" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label6" runat="server" Text="Dirección:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtDireccion" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label7" runat="server" Text="Email:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtEmail" CssClass="col-5" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label9" runat="server" Text="Teléfono:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtTelefono" CssClass="col-5" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                    <div class="col-2">
                                        <asp:Label ID="Label18" runat="server" Text="IVA:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlPorcentajeIVA" CssClass="col-4" Enabled="false" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                                </asp:Panel>
                                <div class="col-10 flex flex-wrap">
                                    <asp:Panel ID="pnlDatosTotales" CssClass="col-10 flex flex-wrap" runat="server">
                                        <div class="col-6 caja" style="margin-top: 10px">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label34" runat="server" Text="Persona que realiza la transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label32" runat="server" Text="Nombre"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombrePerRealTRX" CssClass="col-9" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label33" runat="server" Text="Cédula:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtIDPersonaRealiTRX" CssClass="col-5" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-4 caja" style="margin-top: 10px">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-10">
                                                    <asp:Label ID="Label14" runat="server" Text="Total Rubros"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtTotalRubros" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" >
                                                <div class="col-10">
                                                    <asp:Label ID="Label15" runat="server" Text="Comisión"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorComision" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:Label ID="lblAuxValorComision" runat="server" Visible="false"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-10">
                                                    <asp:Label ID="Label16" runat="server" Text="Total a Pagar"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtTotalPagar" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-10">
                                                    <asp:Label ID="Label17" runat="server" Text="Valor Recibido"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:Button ID="LinkButton1"
                                                        CssClass="botonesAbrePopUp"
                                                        Text="..."
                                                        runat="server"
                                                        OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1"
                                                        runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel"
                                                        OkControlID="btnOkay"
                                                        OnOkScript="botonok()"
                                                        PopupControlID="pnlEfectivo1"
                                                        TargetControlID="LinkButton1" Enabled="True" DynamicServicePath="">
                                                    </asp:ModalPopupExtender>
                                                    <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                                        ControlToValidate="txtValorRecibido" ErrorMessage="Only Decimal Value"
                                                        SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                        <div class="col-3 caja">
                                            <asp:Button ID="btNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btNuevo_Click" />
                                        </div>

                                        <div class="col-3 caja">
                                            <asp:Button ID="btnGuardarPago" runat="server" Text="Guardar Pago" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnGuardarPago_Click" />
                                        </div>

                                        <div class="col-3 caja">
                                            <asp:Button ID="btnRegBilletes" runat="server" CssClass="col-10" Text="Reg billetes serie" OnClick="btnRegBilletes_Click" />
                                            <asp:Button ID="btnImprimir" runat="server" CssClass="col-10" Text="Imprimir" OnClick="btnImprimir_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5">
                                            <label class="checkbox">
                                                <input type="checkbox" id="useDefaultPrinter" checked="checked" /><strong>Impresora por defecto</strong>
                                            </label>
                                            <div id="loadPrinters">
                                                <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />
                                            </div>
                                        </div>
                                        <div class="col-5">
                                            <div id="installedPrinters" style="visibility: hidden">
                                                <br />
                                                <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                                <select name="installedPrinterName" id="installedPrinterName"></select>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-6 caja">
                                <div class="col-10">
                                    <asp:CheckBox ID="chkSeleccionarTodo" Text="Seleccionar todo" AutoPostBack="true" TextAlign="Right" CssClass="txt-small" OnCheckedChanged="chkSeleccionarTodo_CheckedChanged" runat="server" />
                                </div>
                                <asp:GridView ID="grdRubros" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowDataBound="grdRubros_RowDataBound"
                                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Secuencia" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecuenciaGRDRUB" Text='<%# Bind ("SECUENCIA_CONSULTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Id">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIDGRDRUB" Text='<%# Bind ("ID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Identificación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdentificacionGRDRUB" Text='<%# Bind ("CODPROVCLI") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreGRDRUB" Text='<%# Bind ("NOMBRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dirección">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDireccionComercialGRDRUB" Text='<%# Bind ("DIRECCION_COMERCIAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Trans" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransGRDRUB" Text='<%# Bind ("TRANS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRDRUB" Text='<%# Bind ("SALDO1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CodCentro" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodCentroGRDRUB" Text='<%# Bind ("CODCENTRO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Email" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmailGRDRUB" Text='<%# Bind ("EMAIL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="PAGOS REALIZADOS">
                    <ContentTemplate>
                        <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdRegistroPagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                OnRowCommand="grdRegistroPagos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Secuencia Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaPagoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA_PAGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Secuencia Consulta" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaConsultaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA_CONSULTA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Identificación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdentificacionBeneGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("ID_BENEFICIARIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreBeneficiarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE_BENEFICIARIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Rubros">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalRubrosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("TOTAL_RUBROS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Comisión">
                                        <ItemTemplate>
                                            <asp:Label ID="lblComisionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("COMISION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Pagado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPagadoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("TOTAL_PAGADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Código Movi. Transa." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMovimientoTNGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Movi. Comisión" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMovimientoOTGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO_OT") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="verPago" Text="Ver Pago">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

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
                                <input id="btnOkay" value="Aceptar" style="display: none" type="button" class="botonesFormularios" />
                                <input id="btnCancel" value="Cancelar" type="button" class="botonesFormularios" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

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
                                    <asp:Label ID="Label21" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label22" runat="server" Text="Total : "></asp:Label>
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
                                    <asp:Label ID="Label23" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label24" runat="server" Text="Total : "></asp:Label>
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
                                <div class="col-2 caja">
                                    <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="col-10" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnCancelar" CssClass="col-10" runat="server" Text="Cancelar" />
                                </div>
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