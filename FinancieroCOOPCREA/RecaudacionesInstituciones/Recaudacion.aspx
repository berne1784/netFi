<%@ Page Language="C#" Title="Recaudaciones" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Recaudacion.aspx.cs" Inherits="RecaudacionesInstituciones_Recaudacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="../jquery/jquery.min.js"></script>


    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodPersona.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            //document.getElementById('<=ddlInstitucion.ClientID %>').value = window.parent.document.getElementById('Hiddeni1').value;

            __doPostBack("<%= txtCodPersona.UniqueID %>", "");
        }


        function botonok() {
            CalculoTotal()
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
            //alert('hola')
            var a1 = 0;
            var a2 = 0;
            if (document.getElementById('<%=txtMontoPagar.ClientID %>') != null) {
                document.getElementById('<%=txtMontoPagar.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
            }

            if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagar.ClientID %>').value))) {
                a1 = parseFloat(document.getElementById('<%=txtMontoPagar.ClientID %>').value);

                /*if (document.getElementById('<=txtMontoAnular.ClientID %>').value == document.getElementById('<=txtMontoPagar.ClientID %>').value) {
                    document.getElementById('<=txtMontoAnular.ClientID %>').style.color = 'green';
                }
                else {
                    document.getElementById('<=txtMontoAnular.ClientID %>').style.color = 'red';
                }*/
            }
        }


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
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosTransa();
        }

        function saveScrollPosTransa() {
            try {
                document.getElementById("<%=scrollPosTransa.ClientID%>").value = document.getElementById("divScrollTransa").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTransa() {
            try {
                document.getElementById("divScrollTransa").scrollTop = document.getElementById("<%=scrollPosTransa.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosTransa" name="scrollPosTransa" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="RECAUDACIÓN" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="430px" Width="100%" CssClass="tabs col-10 flex flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="RECAUDACIÓN" CssClass="PanelEst" Height="300px">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center">
                                    <div class="col-1">
                                        <asp:Label ID="Label3" runat="server" Text="Institución:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCodigoInstitucion" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                        <asp:DropDownList ID="ddlInstitucion" CssClass="col-7" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-1" style="max-width: 5%">
                                        <asp:Label ID="Label6" runat="server" Text="Cuenta:"></asp:Label>
                                    </div>
                                    <div class="col-1">
                                        <asp:TextBox ID="txtCuentaInstitucion" CssClass="col-9" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-1" style="max-width: 5%">
                                        <asp:Label ID="Label11" runat="server" Text="RUC:"></asp:Label>
                                    </div>
                                    <div class="col-1">
                                        <asp:TextBox ID="txtRUCInstitucion" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-1" style="width: 5%">
                                        <asp:Label ID="Label4" runat="server" Text="Fecha:"></asp:Label>
                                    </div>
                                    <div class="col-1">
                                        <asp:TextBox ID="txtFechaRecuadacion" runat="server" AutoPostBack="True" CssClass="col-8"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtFechaRecuadacion_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image4" TargetControlID="txtFechaRecuadacion">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="Image4" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                        <asp:MaskedEditExtender ID="txtFechaRecuadacion_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaRecuadacion">
                                        </asp:MaskedEditExtender>
                                    </div>
                                    <div class="col-2 flex flex-just-center flex-align-items-center">
                                        <asp:Label ID="Label9" runat="server" Font-Size="12pt" Text="Nro. Comprobante: "></asp:Label>
                                        <br />
                                        <asp:Label ID="lblSecuencia" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div style="display: none">
                                        <asp:Label ID="lblCodProducto" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblCodigoTransaccion" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblCodigoConcepto" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-1" style="width: 5%">
                                        <asp:Label ID="Label2" runat="server" Text="Código Persona: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtCodPersona" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodPersona_TextChanged"></asp:TextBox>
                                        <asp:TextBox ID="txtNomPersona" runat="server" CssClass="col-6"></asp:TextBox>
                                        <asp:Button ID="btnListaNominas" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnListaNominas_Click" />
                                        <input id="Hiddeni" type="hidden" /><input id="Hiddeni1" type="hidden" />
                                    </div>
                                    <div class="col-1" style="width: 5%">
                                        <asp:Label ID="Label15" runat="server" Text="Cédula: "></asp:Label>
                                    </div>
                                    <div class="col-1">
                                        <asp:TextBox ID="txtNumeroIdPersona" runat="server" Enabled="False" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-1" style="max-width: 5%">
                                        <asp:Label ID="Label5" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtEmail" CssClass="col-9" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 10px">
                                    <asp:Panel ID="Panel1" CssClass="tablaFija" runat="server" Style="max-height: 150px" ScrollBars="Auto">
                                        <asp:GridView ID="grdRecaudacion" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                            EmptyDataText="No existen registro de rubros a cancelar..." Width="100%">
                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumCargaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("NUMERO_CARGA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Concepto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConceptoGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("CONCEPTO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorTotalGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_TOTAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Vigencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaVigenciaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Convert.ToDateTime(Eval("fecha_vigencia_fin")).ToString("dd/MM/yyyy")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Depositar" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkview" runat="server" AutoPostBack="true" OnCheckedChanged="chkview_CheckedChanged" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 flex flex-align-items-center flex-just-end" style="margin-top: 5px">
                                    <asp:Label ID="Label10" runat="server" Text="TOTAL: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                    <asp:Label ID="lblTotal" runat="server" Font-Bold="True" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-3 caja flex flex-wrap">
                                        <asp:Label ID="Label7" runat="server" Text="Observaciones:" CssClass="col-10"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                    </div>
                                    <div class="col-3 caja">
                                        <div class="col-10  flex flex-just-center">
                                            <asp:Label ID="Label17" runat="server" Text="Persona que Realiza la Transacción"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <asp:Label ID="Label18" runat="server" Text="Nombre: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreRealizaTransa" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <asp:Label ID="Label19" runat="server" Text="Cédula: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCedulaPersonaRealzaTransa" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Total Cobro: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtMontoPagar" runat="server" TabIndex="5" CssClass="col-2 txt-align-right" Enabled="False"></asp:TextBox><asp:Button ID="LinkButton1"
                                                    CssClass="botonesAbrePopUp"
                                                    Text="..."
                                                    runat="server"
                                                    OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" /><asp:ModalPopupExtender ID="ModalPopupExtender2"
                                                        runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel"
                                                        OkControlID="btnOkay"
                                                        OnOkScript="botonok()"
                                                        PopupControlID="pnlEfectivo1"
                                                        TargetControlID="LinkButton1" Enabled="True" DynamicServicePath="">
                                                    </asp:ModalPopupExtender>
                                                <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                                    ControlToValidate="txtMontoPagar" ErrorMessage="Only Decimal Value"
                                                    SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" CssClass="col-10" OnClick="btnNuevo_Click" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardar" runat="server" CssClass="col-10 bg-high-blue" OnClick="btnGuardar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" Text="GUARDAR" UseSubmitBehavior="false" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnImprimir" runat="server" Text="IMPRIMIR" CssClass="col-10" OnClick="btnImprimir_Click" />
                                                </div>
                                                <div class="col-3 caja">
                                                    <asp:Button ID="btnRegistrarBilletes" runat="server" Text="Reg.Billetes Denominacion" CssClass="col-10" OnClick="btnRegistrarBilletes_Click" />
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5 flex flex-wrap">
                                        <label class="checkbox col-3">
                                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                            <strong class="txt-small">Impresora por defecto</strong>
                                        </label>
                                        <div id="loadPrinters" class="col-3">
                                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="col-9 txt-small" />
                                        </div>
                                        <div class="col-4">
                                            <asp:CheckBox ID="chkImpD" runat="server" Checked="True" Enabled="False" Text="Impresión Directa" />
                                        </div>
                                    </div>

                                    <div class="col-5 flex flex-wrap">
                                        <div id="installedPrinters" style="visibility: hidden">
                                            <label for="installedPrinterName" class="txt-small">
                                                Seleccione una impresora instalada:</label>
                                            <select id="installedPrinterName" name="installedPrinterName">
                                            </select>
                                        </div>
                                        <div>
                                            <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                    <HeaderTemplate>
                        LISTA RECAUDACIONES
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                    <div class="col-4 flex flex-wrap">
                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label13" runat="server" Text="Fecha Inicial: "></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-6" Font-Bold="True"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                                </asp:MaskedEditExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label14" runat="server" Text="Fecha Final: "></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="True"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                                </asp:MaskedEditExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" CssClass="col-10" OnClick="btnBuscar_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divScrollTransa" onscroll="saveScrollPosTransa();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdListaRecaudaciones" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                            OnRowCommand="grdListaRecaudaciones_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                            EmptyDataText="No existen registros de recaudación...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="#Compro.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumComprobanteGRDLISTRECAU" runat="server" ReadOnly="true" Text='<%# Eval("numero_comprobante") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Recau.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaRecaudaGRLISTDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("fecha_recaudacion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombres">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoPersonaGRDLISTRECAU" runat="server" ReadOnly="true" Text='<%# Eval("codigo_persona") %>'></asp:Label>
                                                        <asp:Label ID="lblNombresGRDLISTRECAU" runat="server" ReadOnly="true" Text='<%# Eval("nombres") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroIDGRDLISTRECAU" runat="server" ReadOnly="true" Text='<%# Eval("numero_identificacion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="TOTAL">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorTotalGRDLISTRECAU" runat="server" ReadOnly="true" Text='<%# Eval("total_pago") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="imprimir" Text="IMPRIMIR" />

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:Panel ID="pnlEfectivo1" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="" class="modal-container col-6">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>Desgloce de Efectivo</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                        </div>
                        <div class="col-10">
                            <asp:GridView ID="grdBilletes" runat="server" AutoGenerateColumns="False"
                                CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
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
                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                            <div class="col-4 ">
                                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:TextBox ID="TotalTotal" runat="server" CssClass="col-10 txt-align-right txt-medium" Enabled="False" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" OnClick="btnAceptar_Click" class="col-10" />

                                    </div>
                                    <div class="col-4 caja">
                                        <input id="btnOkay" value="Aceptar" type="button" style="display: none" class="botonesFormularios" />
                                        <input id="btnCancel" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                </div>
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
                                    <asp:Label ID="Label12" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label16" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel2" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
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
                                    <asp:Label ID="Label20" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label21" runat="server" Text="Total : "></asp:Label>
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
                            <div>
                                <asp:Label ID="lblCantidadBilletes" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblCantidadBilletes50" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>


            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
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

            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
