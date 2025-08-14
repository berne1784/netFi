<%@ Page Title="Otras Transacciones" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="OTRATRANSACCION.ASPX.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <%--<script src="jquery/jquery-1.8.2.js"></script>
    <script src="jquery/jquery.min.js"></script>--%>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function printContent(div_id) {
            var DocumentContainer = document.getElementById(div_id);
            var html = '<html><head>' +
                '<link href="css/template.css" rel="stylesheet" type="text/css" />' +
                '</head><body style="background:#ffffff;">' +
                DocumentContainer.innerHTML +
                '</body></html>';
            var WindowObject = window.open("", "PrintWindow", "width=400,height=360,top=50,left=50,toolbars=no,scrollbars=yes,status=no,resizable=yes");
            WindowObject.document.writeln(html);
            WindowObject.document.close();
            WindowObject.focus();
            WindowObject.print();
            WindowObject.close();
            //            document.getElementById('print_link').style.display = 'block';
        }
        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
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
        function NewFila() {
            var col1;
            var totalBlanco = 0;
            var totalcol1 = 0;
            var grid = document.getElementById('<%=grdCheques.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[5];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value != "") {
                            totalcol1 += Math.round(parseFloat(col1.childNodes[j].value) * 100) / 100;;
                        }
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            document.getElementById('<%=txtTotalCheques.ClientID %>').value = Math.round(totalcol1 * 100) / 100;;
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevo.UniqueID %>", "");
        }
        function botonok() {
            CalculoTotal()
        }
        function botonok1() {

            CalculoTotal()
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }
        function CalculoTotal() {
            //alert('hola')
            var a1 = 0;
            var a2 = 0;
            if (document.getElementById('<%=txtEfectivo.ClientID %>') != null)
                document.getElementById('<%=txtEfectivo.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
            if (document.getElementById('<%=txtCheques.ClientID %>') != null)
                document.getElementById('<%=txtCheques.ClientID %>').value = document.getElementById('<%=txtTotalCheques.ClientID %>').value
            if (!isNaN(parseFloat(document.getElementById('<%=txtEfectivo.ClientID %>').value)))
                a1 = parseFloat(document.getElementById('<%=txtEfectivo.ClientID %>').value);
            if (!isNaN(parseFloat(document.getElementById('<%=txtTotalCheques.ClientID %>').value)))
                a2 = parseFloat(document.getElementById('<%=txtTotalCheques.ClientID %>').value);
            document.getElementById('<%=txtTotalEfectivoCheques.ClientID %>').value = a1 + a2
        }
        function NewExpanseOkay() {

        }
        function Cancelar() {

        }
        function cancelB() {
            window.parent.document.getElementById('btnOkpnlBuscar').click();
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

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <div id='Print' style="display: none;">
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </div>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap flex-just-center">
                <div class="col-4">
                    <fieldset class="fieldSetOtraTransaccion">
                        <legend class="txt-medium">Información Otra Transacción</legend>
                        <div class="col-10">
                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label1" CssClass="txt-small" runat="server" Text="Fecha"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtFecha" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" CssClass="txt-small" Text="Número Transacción"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumTransaccion" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label3" CssClass="txt-small" runat="server" Text="Nro. Comprobante"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumComprobante" runat="server" TabIndex="1" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label4" runat="server" Text="Moneda" CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoMoneda" runat="server" AutoPostBack="True"
                                        OnTextChanged="txtCodigoMoneda_TextChanged" TabIndex="2"
                                        CssClass="col-1"></asp:TextBox>
                                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"
                                        CssClass="col-8">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label5" runat="server" Text="Código TR." CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoTRX" runat="server" CssClass="col-1"
                                        OnTextChanged="txtCodigoTRX_TextChanged" AutoPostBack="True" TabIndex="3"></asp:TextBox>
                                    <asp:DropDownList ID="cmbCodigoTRX" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbCodigoTRX_SelectedIndexChanged" CssClass="col-8">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label7" runat="server" Text="Concepto" CssClass="col-1 txt-small"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtConceptoTRX" runat="server" AutoPostBack="True"
                                        OnTextChanged="txtConceptoTRX_TextChanged" TabIndex="4" CssClass="col-1"></asp:TextBox>
                                    <asp:DropDownList ID="cmbConceptoTRX" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbConceptoTRX_SelectedIndexChanged"
                                        CssClass="col-8">
                                    </asp:DropDownList>

                                    <asp:Label ID="lblValidaRegBilletes" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label29" runat="server" Text="Persona que Realiza la Transacción"></asp:Label>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label31" runat="server" Text="Nombre: " CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNombreRealizaTransa" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label33" runat="server" Text="Cédula: " CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCedulaPersonaRealzaTransa" runat="server" CssClass="col-4"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </fieldset>
                </div>
                <div class="col-5" style="margin-left: 10px">
                    <fieldset>
                        <legend class="txt-medium">Datos de la Trasacción</legend>
                        <asp:Panel ID="Panel1" runat="server" CssClass="col-10 flex flex-wrap">

                            <div class="col-7 caja">
                                <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="lblEfectivo" runat="server" Text="Efectivo" CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtEfectivo" runat="server" TabIndex="5" CssClass="col-5 txt-align-right"></asp:TextBox>
                                        <asp:Button ID="LinkButton1" CssClass="botonesAbrePopUp" Text="..." runat="server"
                                            OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel"
                                            OkControlID="btnOkay" OnOkScript="botonok()" PopupControlID="pnlEfectivo"
                                            TargetControlID="LinkButton1">
                                        </asp:ModalPopupExtender>
                                        <div style="display: none">
                                            <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                                ControlToValidate="txtEfectivo" ErrorMessage="Only Decimal Value"
                                                SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>

                                <div id="divNumTransa" runat="server" class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="lblEtiquetaNumTRX" runat="server" Text="Número Transacción:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumeroTransaccion" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="lblBanco" runat="server" Text="Banco" CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="cmbBancos" runat="server" CssClass="col-10"
                                            TabIndex="6">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="lblCheque" runat="server" Text="Cheque" CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCheques" runat="server" TabIndex="7" CssClass="col-6 txt-align-right"></asp:TextBox>
                                        <asp:Button ID="LinkButton2"
                                            CssClass="botonesAbrePopUp"
                                            Text="..."
                                            runat="server"
                                            OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1"
                                            OkControlID="btnOkay1" OnOkScript="botonok1()" PopupControlID="pnlCheques"
                                            TargetControlID="LinkButton2">
                                        </asp:ModalPopupExtender>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="lblObservaciones" runat="server" Text="Observaciones" CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtObservacion" TextMode="MultiLine" Height="60px" runat="server" TabIndex="8" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label8" runat="server" Text="Total" CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTotalEfectivoCheques" runat="server" CssClass="col-6 txt-align-right"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="lblOtrasSucursales" runat="server" CssClass="txt-small" Text="Sucursal Destino"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodigoSucursal" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoSucursal_TextChanged" TabIndex="9" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="cmbSucursal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbSucursal_SelectedIndexChanged" CssClass="col-7">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-3 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdNuevaTransaccion" runat="server" Text="Nueva Transaccion" OnClick="cmdNuevaTransaccion_Click" CssClass="col-10" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdAceptarTransaccion" runat="server" OnClick="cmdAceptarTransaccion_Click" Text="Aceptar Transacción" OnClientClick="this.disabled = true" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdBuscarTransaccion" runat="server" Text="Buscar Transacción" OnClick="cmdBuscarTransaccion_Click" CssClass="col-10" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="btnRegistrarBilletes" runat="server" Text="Reg.Billetes Serie" CssClass="col-10" OnClick="btnRegistrarBilletes_Click" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdImprimirTrans" runat="server" Text="Imprimir Transacción" OnClick="cmdImprimirTrans_Click" CssClass="col-10" />
                                </div>
                            </div>

                            <div class="col-10" style="display: none">
                                <asp:TextBox ID="tefec" runat="server" Visible="false" Width="1px"></asp:TextBox>
                                <asp:TextBox ID="tcheq" runat="server" Visible="false" Width="1px"></asp:TextBox>
                                <asp:TextBox ID="ttota" runat="server" Visible="false" Width="1px"></asp:TextBox>
                            </div>

                            <div class="col-10 caja" id="divReverso" runat="server">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label9SR" runat="server" Text="Solicitar reverso" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10 flex flex-wrap flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Estado:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label6OB" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtObservacionesRerverso" TextMode="MultiLine" Height="50px" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnSoliReverso" runat="server" Text="Solicitar" OnClick="btnSoliReverso_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </fieldset>

                </div>
            </div>
            <div class="col-10 flex flex-wrap">
                <div>
                    <label class="checkbox">
                        <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                        <strong>Impresora por defecto</strong>
                    </label>
                    <div id="loadPrinters">

                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />

                        <br />
                    </div>
                </div>

                <div>
                    <div id="installedPrinters" style="visibility: hidden">
                        <br />
                        <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                        <select name="installedPrinterName" id="installedPrinterName"></select>
                    </div>
                </div>

            </div>

            <br />
            <asp:Panel ID="pnlEfectivo" runat="server" CssClass="modal">
                <div id="DivEfectivo" class="modal-container col-7">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>Desgloce de Efectivo</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                            </div>
                            <div class="col-2 flex flex-wrap flex-align-items-center">
                                <div class="col-10">
                                    <div class="col-10 caja flex flex-just-center">
                                        <asp:TextBox ID="TotalTotal" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="col-6 txt-align-right txt-medium"></asp:TextBox>
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" class="col-10" OnClick="btnAceptar_Click" />
                                    </div>
                                    <div class="col-10 caja">
                                        <input id="btnOkay" value="Aceptar" type="button" style="display: none" class="botonesFormularios" />
                                        <input id="btnCancel" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8">
                                <asp:GridView ID="grdBilletes" runat="server" AutoGenerateColumns="False" GridLines="None" Width="100%"
                                    CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                    <RowStyle CssClass="fila" />
                                    <AlternatingRowStyle CssClass="filaAlterna" />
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
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <br />
            <asp:Panel ID="pnlCheques" runat="server" CssClass="modal">
                <div id="DivCheques" style="" class="modal-container col-9">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Desgloce de Cheques</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="vecheq" runat="server" CssClass="tablaFija" Height="150px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdCheques" runat="server" Width="100%" AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            ShowFooter="True" OnRowCommand="grdCheques_RowCommand" CssClass="table" GridLines="None">
                                            <RowStyle CssClass="fila" />
                                            <AlternatingRowStyle CssClass="filaAlterna" />
                                            <Columns>
                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                                <asp:TemplateField HeaderText="P. E.">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="cmbPE" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles">
                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Bancos">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="cmbBancos" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles">
                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Num Cheque">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtNumCheque" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Num Cuenta">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtNumCuenta" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtValor" runat="server" onblur="NewFila()" CssClass="configuracionControles"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValor"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                        </asp:FilteredTextBoxExtender>
                                                    </ItemTemplate>
                                                    <FooterStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                            </Columns>
                                            <FooterStyle CssClass="pieTabla" />
                                            <PagerStyle CssClass="paginadorTabla" />
                                            <SelectedRowStyle CssClass="filaSeleccionada" />
                                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <asp:TextBox ID="txtTotalCheques" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-right txt-medium"></asp:TextBox>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <div class="caja col-1">
                                <asp:Button ID="cmdNuevo" runat="server" OnClick="ButtonAdd_Click" Text="Nuevo Registro" CssClass="col-10" />
                            </div>
                            <div class="caja col-1">
                                <input id="btnOkay1" value="Aceptar" type="button" class="col-10 bg-high-blue" />
                            </div>
                            <div class="caja col-1">
                                <input id="btnCancel1" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-6">
                    <div class="modal-header" id="Div3">
                        <div class="TitlebarLeft">
                            <h2>Busqueda de Transacciones</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5">
                                <div>
                                    <asp:Label ID="Label9" runat="server" Text="Fecha Inicio: "></asp:Label>

                                    <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="col-3"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server"
                                        Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                        TargetControlID="txtFechaInicio">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server"
                                        ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                                <div>
                                    <asp:Label ID="Label10" runat="server" Text="Fecha Final: "></asp:Label>

                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-3"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server"
                                        Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4"
                                        TargetControlID="txtFechaFinal">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image4" runat="server"
                                        ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                            </div>
                            <div class="col-3">
                                <div>
                                    <asp:Button ID="btnBuscarTransacciones" runat="server" OnClick="btnBuscarTransacciones_Click" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" CssClass="bg-high-blue" />
                                </div>
                            </div>

                        </div>
                        <div class="col-10">
                            <div style="overflow: auto; top: 48px; height: 400px" class="tablaFija">
                                <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" GridLines="None"
                                    OnRowCommand="grdBusqueda_RowCommand" Width="100%" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                    <RowStyle CssClass="fila" />
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo" Visible="false">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCodigoMovimientoB" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento_ot") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="movi_numero_comprob" HeaderText="Num. Comp." Visible="False" />
                                        <asp:BoundField DataField="nombre_concepto" HeaderText="Nombre Concepto" />
                                        <asp:BoundField DataField="movi_total_transa" HeaderText="Valor Tran." />
                                        <asp:BoundField DataField="movi_fecha_sistema" HeaderText="Fecha" />
                                        <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-center">
                            <input id="btnOkpnlBuscar" value="Cancelar" style="display: none" type="button" class="bg-high-blue" />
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
                                    <asp:Label ID="Label6" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label14" runat="server" Text="Total : "></asp:Label>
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
                                    <asp:Label ID="Label13" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label15" runat="server" Text="Total : "></asp:Label>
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
                                <asp:TextBox ID="modo" runat="server" Visible="false"></asp:TextBox>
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
    <br />
</asp:Content>
