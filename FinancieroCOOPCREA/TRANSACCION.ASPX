<%@ Page Title="Transacciones" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TRANSACCION.ASPX.cs" Inherits="Default3" UICulture="es" Culture="es-MX" Async="true"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">


    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function abrirImp(snumC, sProd, sMod) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:700px;modal=yes"
            var WindowObject = window.showModalDialog("Impresiones/rptImprConcep.aspx?sNumC=" + snumC + "&sProd=" + sProd + "&sMod=" + sMod, window, WinSettings);
        }

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'OFI') {
                document.getElementById('<%=txtCuentaContable.ClientID %>').value = document.getElementById('hidCodOfi').value;
                document.getElementById('<%=txtNombreCuentaContable.ClientID %>').value = document.getElementById('hidNomOfi').value;
                __doPostBack("<%= txtNombreCuentaContable.UniqueID %>", "");
            }
        }

        function CargarDatosNombreCuenta() {
            if (document.getElementById('<%=txtCuentaContable.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtCuenta.ClientID %>').value != '')
                __doPostBack("<%= Button3.UniqueID %>", "");
            else {
                document.getElementById('<%=txtCuenta.ClientID %>').value = "";
                document.getElementById('<%=txtNombreCuenta.ClientID %>').value = "Cuenta no Existe";
                document.getElementById('<%=txtSaldoDisp.ClientID %>').value = "";
                document.getElementById('<%=txtSaldoTot.ClientID %>').value = "";
                document.getElementById('<%=txtCodigo_Socio.ClientID %>').value = "";
                document.getElementById('<%=txtNumID.ClientID %>').value = "";
                document.getElementById('<%=txtNumLibreta.ClientID %>').value = "";
                document.getElementById('<%=txtNombreSocio.ClientID %>').value = "";
                document.getElementById('<%=Panel4.ClientID %>').style.display = "none";
                document.getElementById('<%=Panel3.ClientID %>').style.display = "none";
            }
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button3.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtCuenta.ClientID %>').value = "";
            __doPostBack("<%= Button3.UniqueID %>", "");
        }
        function NewExpanseOkay1() {

        }
        function Cancelar1() {
            __doPostBack("<%= btnRegBilletes.UniqueID %>", "");
            ////////__doPostBack("<%= btnNuevo.UniqueID %>", "");
        }
        var styleToSelect;
        function PrepareNOpenDialogImprimir() {
            var moneda = "<%= txtMoneda.Text %>";
            var prod = "<%= txtProducto.Text %>";
            var tipopersona = "<%= txtTipoPersona.Text %>";
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:700px"
            // ALTER BELOW LINE - supply correct URL forlistado Child Form
            var MyArgs = window.showModalDialog("ListadoSocio.aspx?producto=" + prod + "&moneda=" + moneda + "&tipopersona=" + tipopersona, "", WinSettings);
            if (MyArgs == null) {
                window.alert("Nothing returned from child. No changes made to input boxes");
            }
            else {
                document.getElementById("<%= txtCuenta.ClientID %>").value = MyArgs;
                __doPostBack("<%= txtCuenta.UniqueID %>", "");
                //retvalA.value = MyArgs[0].toString();
                //retvalB.value = MyArgs[1].toString();
                //retvalC.value = MyArgs[2].toString();
            }
        }

        function PrepareNOpenDialogEfectivo() {
            var moneda = "<%= txtMoneda.Text %>";
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:700px"
            // ALTER BELOW LINE - supply correct URL forlistado Child Form
            var MyArgs = window.showModalDialog("ListadoEfectivo.aspx?moneda=" + moneda, "", WinSettings);
            alert(MyArgs)
            if (MyArgs == null) {
                window.alert("Nothing returned from child. No changes made to input boxes");
            }
            else {
                document.getElementById("<%= txtEfectivo.ClientID %>").value = MyArgs;
                //retvalA.value = MyArgs[0].toString();
                //retvalB.value = MyArgs[1].toString();
                //retvalC.value = MyArgs[2].toString();
            }
        }

        function Calculo(m1, m2, m3) {
            var valor = m1.value;
            m2.value = valor * m3;
            var cadena = "";
            var total = 0;
            var frm = document.getElementById("Form1");
            for (i = 0; i < frm.elements.length; i++) {
                cadena = frm.elements[i].id;
                if (cadena.indexOf('Val_') != -1) {
                    i++;
                    if (frm.elements[i].value != "")
                        total += Math.round(parseFloat(frm.elements[i].value) * 100) / 100;
                }
            }
            document.getElementById("TotalTotal").value = Math.round(total * 100) / 100;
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
                            totalcol1 += parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);
                            col3.childNodes[j].value = parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);

                            col3.childNodes[j].value = col3.childNodes[j].value * 100;
                            col3.childNodes[j].value = Math.floor(col3.childNodes[j].value);
                            col3.childNodes[j].value = col3.childNodes[j].value / 100;
                        }
                        else
                            col3.childNodes[j].value = "";
                    }
                }
            }
            //            totalcol1 = totalcol1 * 100;
            //            totalcol1 = Math.floor(totalcol1);
            //            totalcol1 = totalcol1 / 100;
            totalcol1 = totalcol1.toFixed(2);
            document.getElementById('<%=TotalTotal.ClientID %>').value = totalcol1;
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
                            totalcol1 += Math.round(parseFloat(col1.childNodes[j].value) * 100) / 100;
                        }
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            document.getElementById('<%=txtTotalCheques.ClientID %>').value = Math.round(totalcol1 * 100) / 100;
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevo.UniqueID %>", "");
        }

        function botonok() {
            document.getElementById('<%=txtEfectivo.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
            CalculoTotal()
        }

        function botonok1() {
            document.getElementById('<%=txtCheques.ClientID %>').value = document.getElementById('<%=txtTotalCheques.ClientID %>').value
            CalculoTotal()
        }

        function CalculoTotal() {
            //alert('hola')
            var a1 = 0;
            var a2 = 0;
            var result = 0;
            if (!isNaN(parseFloat(document.getElementById('<%=txtEfectivo.ClientID %>').value)))
                a1 = parseFloat(document.getElementById('<%=txtEfectivo.ClientID %>').value);
            if (!isNaN(parseFloat(document.getElementById('<%=txtTotalCheques.ClientID %>').value)))
                a2 = parseFloat(document.getElementById('<%=txtTotalCheques.ClientID %>').value);
            result = Math.round((a1 + a2) * 100) / 100;
            document.getElementById('<%=txtTotalEfectivoCheques.ClientID %>').value = result;//a1 + a2
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelB').click();
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }

        function cancelC() {
            window.parent.document.getElementById('btnCancelC').click();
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

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function cancelRC() {
            window.parent.document.getElementById('btnCancelREGCIVIL').click();
        }

        function cancelPC() {
            window.parent.document.getElementById('btnCancelPRECANCRED').click();
        }

        function DatosPersRealizaTransa() {
            __doPostBack("<%= btnDatosPersrealizaTrasa.UniqueID %>", "");
        }

        function NuevaPestana(codigoSocio, fechaLicitud) {
            if (codigoSocio.length != 0) {
                window.open('Caja/CajaImpresionLicitudes.aspx?modulo=TRANSA&codSocio=' + (codigoSocio) + '&fechaLicitud=' + (fechaLicitud), '_ blank');
            }
            else {
                alert("No se puede regularizar las licitudes la información esta incompleta, por favor verifique los datos del socio.");
            }
        }
    </script>

    <style type="text/css">
        .auto-style1 {
            width: 80%;
            left: 1px;
            top: 0px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <div id='Print' style="display: none;">
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </div>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox9" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox10" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox4" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox5" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox6" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox7" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCabecera" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCara1" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCara2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox5" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox6" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox7" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox8" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox11" runat="server" />
            <asp:Label ID="lblConcep" runat="server" Visible="False" CssClass="etiquetaFormulario"></asp:Label>
            <asp:Label ID="lblSecuenciaLicitud" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblMensaje" runat="server" Visible="False" CssClass="etiquetaFormulario"></asp:Label>
            <asp:Button ID="Button4" runat="server" Visible="False" OnClick="Button4_Click" Text="Button" Style="display: none" />
            <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="Button" Visible="False" Style="display: none" />
            <asp:Label ID="lblValidaRegBilletes" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblValidaSemillas" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblValorTransa" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblTipoRepres" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblFechaLicitud" runat="server" Visible="false"></asp:Label>

            <div class="col-10 flex flex-just-center">
                <h2>
                    <asp:Label ID="Label3Titulo" ForeColor="#000066" Font-Bold="true" runat="server" Text="TRANSACCIONES"></asp:Label></h2>
            </div>
            <div class="col-10 flex flex-just-s-between">

                <!--INFORMACION DEL PRODUCTO-->
                <div class="col-3" style="width: 25%">
                    <asp:Panel ID="pnlInfoProductos" CssClass="col-10" runat="server">
                        <div class="col-10 caja">
                            <div class="col-10 txt-align-left" style="margin-bottom: 5px">
                                <asp:Label ID="Label3EtINF" runat="server" Text="Información del Producto" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" CssClass="txt-small" Text="Moneda"></asp:Label>
                                </div>
                                <div class="col-7 flex">
                                    <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" TabIndex="1" CssClass="col-2" Style="margin-right: 3px;"></asp:TextBox>
                                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"
                                        CssClass="col-8">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblMenMoneda" runat="server" ForeColor="#FF6600"></asp:Label>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label2" CssClass="txt-small" runat="server" Text="Tipo Producto"></asp:Label>
                                </div>
                                <div class="col-7 flex">
                                    <asp:TextBox ID="txtTipoPersona" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtTipoPersona_TextChanged" TabIndex="2" Style="margin-right: 3px;"></asp:TextBox>

                                    <asp:DropDownList ID="cmbTipoPersona" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbTipoPersona_SelectedIndexChanged"
                                        CssClass="col-8">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblTipoPersona" runat="server" ForeColor="#FF6600"></asp:Label>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <span class="txt-small">Producto</span>
                                </div>
                                <div class="col-7 flex">
                                    <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtProducto_TextChanged" TabIndex="3" Style="margin-right: 3px;"></asp:TextBox>
                                    <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged"
                                        CssClass="col-8">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblProducto" runat="server" ForeColor="#FF6600"></asp:Label>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <span class="txt-small">Codigo Trx</span>
                                </div>
                                <div class="col-7 flex">
                                    <asp:TextBox ID="txtCodigoTRX" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCodigoTRX_TextChanged" TabIndex="4" Style="margin-right: 3px;"></asp:TextBox>
                                    <asp:DropDownList ID="cmbCodigoTRX" runat="server" AutoPostBack="True"
                                        CssClass="col-8" OnSelectedIndexChanged="cmbCodigoTRX_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblCodigoTRX" runat="server" ForeColor="#FF6600"></asp:Label>
                                </div>
                            </div>

                            <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                <div class="col-3">
                                    <span class="txt-small">Concepto Trx</span>
                                </div>

                                <div class="col-7 flex">
                                    <asp:TextBox ID="txtConceptoTRX" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtConceptoTRX_TextChanged" TabIndex="5" Style="margin-right: 3px;"></asp:TextBox>
                                    <asp:DropDownList ID="cmbConceptoTRX" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="cmbConceptoTRX_SelectedIndexChanged"
                                        CssClass="col-8">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblConceptoTRX" runat="server" ForeColor="#FF6600"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:Panel ID="pnlAutorizacion" CssClass="col-10" runat="server">
                            <div class="col-10 color-white bg-blue-horizon caja">
                                <div class="flex flex-align-items-center caja" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label3" CssClass="color-white" runat="server" Text="# Autorización:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtNumeroAutorizacion" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                                    <div class="col-10 caja">
                                        <asp:Button ID="btnCargarNumAutorizacion" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnCargarNumAutorizacion_Click" />
                                    </div>
                                </div>

                                <div style="display: none">
                                    <asp:Label ID="lblMensajeAperturaCaja" runat="server"></asp:Label>
                                    <asp:Label ID="lblValorTransaAuto" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoBloqueo" runat="server"></asp:Label>
                                    <asp:Label ID="lblObservacion" runat="server"></asp:Label>
                                </div>
                            </div>
                        </asp:Panel>

                        <div class="flex flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-3">
                                <span class="txt-small">Transacción:</span>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNumTransaccion" runat="server" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <div class="flex flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-3">
                                <span class="txt-small">Fecha:</span>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFecha" runat="server" ReadOnly="True" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 txt-align-center flex-just-s-between">
                            <asp:Label ID="Label3ImpDef" runat="server" Text="Impresora por defecto"></asp:Label>
                            <br />
                            <label class="checkbox">
                                <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                <strong></strong>
                            </label>
                        </div>

                        <div class="col-10 flex flex-just-center">
                            <div id="loadPrinters">
                                <input type="button" class="bg-high-blue col-10" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="installedPrinters" style="visibility: hidden">
                                <br />
                                <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                                <select name="installedPrinterName" id="installedPrinterName"></select>
                            </div>
                        </div>

                        <div class="col-10">
                            <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="false" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnImpDetalleBillCien" runat="server" Text="Imp. Detalle Billetes" CssClass="col-10 bg-bronze" OnClick="btnImpDetalleBillCien_Click" Visible="False" />
                        </div>
                    </div>
                </div>

                <!--DATOS DE LA CUENTA-->
                <div class="col-6 flex flex-wrap" style="width: 65%">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-6">
                            <asp:Panel ID="Panel2_1" runat="server" CssClass="col-10 flex flex-wrap">
                                <div id="fcuenta" runat="server" class="col-10 flex flex-wrap caja">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label3ETC" runat="server" Text="Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10 txt-align-left">
                                        <div class="col-3">
                                            <asp:Label ID="Label3Nro" runat="server" CssClass="txt-small" Text="Nro. Cuenta"></asp:Label>
                                        </div>
                                        <div class="col-7 txt-align-left">
                                            <asp:TextBox ID="txtCuenta" runat="server" OnBlur="CargarDatos()" TabIndex="6" CssClass="col-3" Style="margin-right: 6px;"></asp:TextBox>
                                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                                            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" CancelControlID="btnCancel"
                                                Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                                PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                                            </asp:ModalPopupExtender>
                                            <input id="Hidden1" type="hidden" />
                                            <asp:TextBox ID="txtNombreCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10 txt-align-left" style="margin-top: 10px">
                                        <div class="col-3">
                                            <asp:Label ID="Label3Socio" CssClass="txt-small" runat="server" Text="Socio"></asp:Label>
                                        </div>
                                        <div class="col-7 txt-align-left">
                                            <asp:TextBox ID="txtCodigo_Socio" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                            <asp:TextBox ID="txtNombreSocio" runat="server" ReadOnly="True" Width="78%"></asp:TextBox>
                                            <asp:Label ID="lblauxLicitud" Visible="false" runat="server" Text="Label"></asp:Label>
                                            <asp:Button ID="btnRegBilletes" runat="server" Text="Button" style="display:none" OnClick="btnRegBilletes_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 10px" id="divRepresentante" runat="server">
                                        <div class="flex flex-align-items-center flex-just-s-between col-10 txt-align-left" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label11" runat="server" Text="Representante: " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-7 txt-align-left">
                                                <asp:TextBox ID="txtNombreRepresentante" Enabled="false" ForeColor="#000066" runat="server" CssClass="col-10"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                                        <div class="col-3">
                                            <asp:Label ID="Label3Saldo" CssClass="txt-small" runat="server" Text="Saldo Disponible"></asp:Label>
                                        </div>
                                        <div class="col-3 txt-align-left">
                                            <asp:TextBox ID="txtSaldoDisp" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label7" CssClass="txt-small" runat="server" Text="Saldo Total"></asp:Label>
                                        </div>
                                        <div class="col-2 txt-align-left">
                                            <asp:TextBox ID="txtSaldoTot" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                                        <div class="col-3">
                                            <asp:Label ID="Label8" CssClass="txt-small" runat="server" Text="Num ID."></asp:Label>
                                        </div>
                                        <div class="col-3 txt-align-left">
                                            <asp:TextBox ID="txtNumID" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label9" CssClass="txt-small" runat="server" Text="Num Libreta"></asp:Label>
                                        </div>
                                        <div class="col-2 txt-align-left">
                                            <asp:TextBox ID="txtNumLibreta" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                                        <div class="col-3">
                                            <asp:Label ID="Label3Tipo" runat="server" Text="TipoFirmates" CssClass="txt-small"></asp:Label>
                                        </div>
                                        <div class="col-3 txt-align-left">
                                            <asp:TextBox ID="txtTipoFirmantes" runat="server" Enabled="False" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-3">
                                            <asp:Label ID="Label10" runat="server" Text="Imagenes Firmantes" CssClass="txt-small"></asp:Label>
                                            <asp:Label ID="lblTieneVulnerabilidad" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="txtEfectivoAux" runat="server" Style="display: none"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged" CssClass="etiquetaFormulario" />
                                        </div>
                                    </div>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                                        <div class="col-3">
                                            <asp:Label ID="Label16" runat="server" Text="Canal"></asp:Label>
                                        </div>
                                        <div class="col-7">
                                            <div id="divCanal" runat="server" class="col-4 caja">
                                                <asp:Label ID="lblCanal" CssClass="col-10 flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                                                <asp:Label ID="lblCodigoCanal" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblEmail" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblNumeroCelular" runat="server" Visible="false"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div id="divCuentaContable" runat="server" class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                                        <div class="col-3">
                                            <asp:Label ID="Label12" runat="server" Text="Cuenta Contable:"></asp:Label>
                                        </div>
                                        <div class="col-7">
                                            <asp:TextBox ID="txtCuentaContable" OnBlur="CargarDatosNombreCuenta()" CssClass="col-3" runat="server"></asp:TextBox>
                                            <asp:Button ID="btnBusaCuentaContable" runat="server" Text="..." OnClick="btnBusaCuentaContable_Click" />
                                            <br />
                                            <asp:Label ID="lblNombreCuentaContable" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtNombreCuentaContable" AutoPostBack="true" OnTextChanged="txtNombreCuentaContable_TextChanged" Style="display: none" runat="server"></asp:TextBox>
                                            <asp:Button ID="cmdCargarCuenta" runat="server" OnClick="cmdCargarCuenta_Click" Style="display: none;" Text="Cargar Cuenta" />
                                            <input id="hidCodOfi" type="hidden" />
                                            <input id="hidNomOfi" type="hidden" />
                                        </div>
                                    </div>
                                    <asp:Panel ID="PnOrdenanteSPI" runat="server">
                                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label25" runat="server" Text="Tipo Inst. Finan:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCodTipInsFinan" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipInsFinan" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlTipInsFinan_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label26" runat="server" Text="Inst. Finan:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCodInstitucion" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                                <asp:DropDownList ID="ddlInstitucion" runat="server" CssClass="col-6" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged" Enabled="False"></asp:DropDownList>
                                                <asp:Button ID="btnBuscaIns" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaIns_Click" />
                                                <asp:Label ID="lblEtiBanCentral" runat="server" Text="1820017"></asp:Label>
                                                <asp:Label ID="lblInstitucion" runat="server" Text="BANCO CENTRAL"></asp:Label>
                                               
                                            </div>
                                        </div>
                                        <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;" runat="server">
                                            <div class="col-3">                                                
                                                <asp:Label ID="lblNombreBeneficiarioOrdenante" runat="server" Text="Nombre Ordenante :"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtNombreBeneficiarioOrdenante" runat="server" CssClass="col-10"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                            <div class="col-3">                                                
                                                <asp:Label ID="lblCtaBeneficiarioOrdenante" runat="server" Text="Cta Ordenante :"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCuentaOrdenante" runat="server" CssClass="col-10"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtCuentaOrdenante_FilteredTextBoxExtender" TargetControlID="txtCuentaOrdenante"
                                                    FilterType="Numbers" runat="server">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:LinkButton ID="LinkButton8" Style="display: none" runat="server">......</asp:LinkButton>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender11" TargetControlID="LinkButton8"
                                        BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                                        PopupControlID="pnlBuscaInstituciones" runat="server">
                                    </asp:ModalPopupExtender>

                                    <asp:Panel ID="pnlBuscaInstituciones" CssClass="modal" runat="server">
                                        <div id="Div1" style="" class="modal-container">
                                            <div class="modal-header" id="Div2">
                                                <h3>Busqueda de Instituciones</h3>
                                            </div>
                                            <div class="modal-content">
                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 20px;">
                                                    <asp:Label ID="Label27" Style="margin-right: 10px;" CssClass="txt-medium" runat="server" Text="Nombre de la Institución: "></asp:Label>
                                                    <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" Width="300px" Style="margin-right: 10px;"></asp:TextBox>
                                                    <asp:Button ID="btnBuscarInstFinnaciera" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon" Height="30px" OnClick="btnBuscarInstFinnaciera_Click" Text="Buscar" Width="100px" />
                                                </div>
                                                <asp:Panel ID="Panel6" runat="server" CssClass="col-10" Style="max-height: 250px;" ScrollBars="Vertical">
                                                    <asp:GridView ID="grdBusquedaInsituciones"
                                                        runat="server"
                                                        Width="100%"
                                                        AutoGenerateColumns="False"
                                                        GridLines="None"
                                                        CssClass="table"
                                                        Style="border-collapse: inherit;"
                                                        HeaderStyle-CssClass="table-header color-white"
                                                        OnRowCommand="grdBusquedaInsituciones_RowCommand" EmptyDataText="No Hay Datos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Cuenta Corriente" HeaderStyle-CssClass="table-header color-white">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCtaCorrienteGRDINS" Text='<%# Eval("CTA_CORRIENTE") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Center" />
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nombre Ins.Financiera" HeaderStyle-CssClass="table-header color-white">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblMovNumComGRD" Text='<%#Eval("NOMBRE_FINANCIERA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                                                <ItemStyle HorizontalAlign="Center" />
                                                            </asp:ButtonField>

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header color-white" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>

                                            <div class="modal-footer">
                                                <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" />
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px; display: none">
                                        <div>
                                            <asp:Label ID="Label3IMG" runat="server" Text="Mostrar Imagenes" CssClass="txt-small"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:CheckBox ID="chkMostrarImagenes" runat="server" TextAlign="Left" CssClass="txt-small" />
                                        </div>
                                    </div>
                                </div>

                                <div class="flex flex-align-items-center flex-just-s-between flex-align-content-start" style="margin-top: 5px">
                                    <div class="col-9 caja txt-align-center">
                                        <asp:Image ID="ImgFirma" runat="server" Style="width: 100%" />
                                    </div>
                                    <div class="col-5 caja txt-align-center">
                                        <asp:Image ID="ImgFoto" runat="server" Style="width: 60%" />
                                    </div>
                                </div>
								<div class="flex flex-align-items-center flex-just-s-between flex-align-content-start" style="margin-top: 5px">
									<div class="col-9 caja txt-align-center">
										<asp:Image ID="ImgFirmaRep" runat="server" Style="width: 100%" />
									</div>
									<div class="col-5 caja txt-align-center">
										<asp:Image ID="ImgFotoRep" runat="server" Style="width: 60%" />
									</div>
								</div>
                            </asp:Panel>
                        </div>

                        <div class="col-4">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10">
                                    <div>
                                        <asp:Panel ID="Panel2_2" runat="server">
                                            <asp:Panel ID="Panel4" runat="server">
                                                <div class="col-10 flex flex-wrap caja">
                                                    <div class="col-10 txt-align-left">
                                                        <asp:Label ID="Label3dat" runat="server" Text="Datos Transacción" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <span class="txt-small">Num Papeleta</span>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtNumComprobante" runat="server" CssClass="col-10" TabIndex="7" OnTextChanged="txtNumComprobante_TextChanged"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <asp:Label ID="lblEfectivo" runat="server" CssClass="txt-small" Text="Efectivo"></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server" CssClass="txt-small"
                                                                ControlToValidate="txtEfectivo" ErrorMessage="Only Decimal Value"
                                                                SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                            <asp:TextBox ID="txtEfectivo" runat="server" CssClass="col-9" onblur="CalculoTotal()"></asp:TextBox>

                                                            <asp:FilteredTextBoxExtender ID="txtEfectivo_FilteredTextBoxExtender" runat="server" TargetControlID="txtEfectivo" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>


                                                            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." />
                                                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelB"
                                                                OkControlID="btnOkayB" OnOkScript="botonok()" PopupControlID="DivEfectivo"
                                                                TargetControlID="LinkButton1">
                                                            </asp:ModalPopupExtender>

                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <asp:Label ID="lblBanco" runat="server" CssClass="txt-small" Text="Banco"></asp:Label>
                                                        </div>
                                                        <div class="col-7" >
                                                            <asp:DropDownList ID="cmbBancos" runat="server" CssClass="col-10">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <asp:Label ID="lblCheque" runat="server" CssClass="txt-small" Text="Cheque"></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtCheques" runat="server" CssClass="col-9"></asp:TextBox>

                                                            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." />

                                                            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                                                CancelControlID="btnCancel1" OkControlID="btnOkay1" OnOkScript="botonok1()"
                                                                PopupControlID="DivCheques" TargetControlID="LinkButton2">
                                                            </asp:ModalPopupExtender>

                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <asp:Label ID="lblObservaciones" runat="server" CssClass="txt-small" Text="Observaciones"></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtObservacion" runat="server" CssClass="col-10"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <span class="txt-small">Total</span>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtTotalEfectivoCheques" runat="server" CssClass="col-10"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                  

                                                    <div class="col-10" style="margin: 10px 0;">
                                                        <h4 class="col-10 txt-align-center">Persona que Realiza la Transacción</h4>
                                                    </div>

                                                    <!--CONTROL BILLETES AD-->
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label21" runat="server" Text="Tipo Identificación:"></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:DropDownList ID="ddlTipoIdPersonaRealizaTransa" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoIdPersonaRealizaTransa_SelectedIndexChanged" CssClass="col-10" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <!--FIN CONTROL BILLETES AD-->

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label5" runat="server" CssClass="txt-small" Text="Cédula: "></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtCedulaPersonaRealzaTransa" CssClass="col-10" runat="server" OnBlur="DatosPersRealizaTransa();"></asp:TextBox> 
                                                            <asp:Button ID="btnDatosPersrealizaTrasa" runat="server" Text="Button" OnClick="btnDatosPersrealizaTrasa_Click" style="display:none" />
                                                            <asp:Label ID="lblRealizaLicitud" runat="server" Visible="false"></asp:Label>

                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label4" runat="server" CssClass="txt-small" Text="Nombre: "></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtNombreRealizaTransa" runat="server" Enabled="false" CssClass="col-10"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <span class="txt-small">Valor Recibido</span>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:TextBox ID="txtValorEntregado" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-bottom: 5px;">
                                                        <div class="col-3">
                                                            <span class="txt-small">Cambio</span>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:Label ID="lblCambio" runat="server" Style="font-weight: 700; color: #FF0000"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <div class="flex flex-align-items-center flex-just-s-around col-10">
                                                        <asp:Button ID="cmdCalculo" runat="server" OnClick="cmdCalculo_Click" Text="Calcular Cambio" />
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!--OPCIONES BOTONES-->
                <div class="col-1">
                    <div class="col-10 caja">
                        <asp:Panel ID="Panel4_1" CssClass="col-10" runat="server">
                            <div class="col-10 caja">
                                <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="Button5" runat="server" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" OnClick="Button5_Click" Text="Guardar" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                            </div>
                            <div class="col-10 caja" id="divImpLicitud" runat="server" visible="false">
                                <asp:Button ID="btnImpLicitud" runat="server" CssClass="botonesFormularios" Height="40px" OnClick="btnImpLicitud_Click" Text="Imp. Licitud" Visible="False" Width="110px" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="btnRegistrarBilletes" runat="server" Text="Reg.Billetes de 100" CssClass="col-10" OnClick="btnRegistrarBilletes_Click" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" />
                            </div>
                            <div class="col-10 caja" style="display:none">
                                <asp:Button ID="btnRegistroCivil" runat="server" Text="Registro Civil" CssClass="col-10" OnClick="btnRegistroCivil_Click" />
                            </div>

                            <div class="col-10" style="display: none">
                                <asp:TextBox ID="modo" runat="server" Visible="false"></asp:TextBox>
                            </div>
                            <div class="col-10" style="display: none">
                                <asp:TextBox ID="sUU" runat="server" Width="10px" Visible="false"></asp:TextBox>
                                <asp:Label ID="lblCodigoCampania" runat="server"></asp:Label>
                                <asp:Label ID="lblExisteBoletos" runat="server"></asp:Label>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
            <div class="col-10" style="display: none">
                <asp:Label ID="lblInforma" runat="server" Text=""></asp:Label>
                <asp:Label ID="lblFechaHora" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblSemillas" runat="server"></asp:Label>
                <asp:Label ID="lblBloqueoPagosCredito" runat="server"></asp:Label>
            </div>
            <table>
                <tr>
                    <td rowspan="11">

                        <asp:Panel ID="Panel3" runat="server">
                            <table>

                                <tr>
                                    <td colspan="2">
                                        <asp:GridView ID="grdFirmantes" runat="server" AutoGenerateColumns="False"
                                            Caption="Firmantes" CellPadding="4" ForeColor="#333333" GridLines="None"
                                            Width="100%">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="num_id" HeaderText="Identificación" />
                                                <asp:BoundField DataField="nombres_firmante" HeaderText="Nombres" />
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:GridView ID="grdImagenes" runat="server" AutoGenerateColumns="False"
                                            CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" OnSelectedIndexChanged="grdImagenes_SelectedIndexChanged">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="num_id" HeaderText="Identificacion"
                                                    Visible="False" />
                                                <asp:BoundField DataField="nombres_firmante" HeaderText="Nombres" />
                                                <asp:TemplateField HeaderText="Foto">
                                                    <ItemTemplate>
                                                        <asp:Image ID="imgFoto" runat="server" Height="100"
                                                            ImageUrl='<%#"imagenes.ashx?ID=" + Eval("num_id") + "&CAMPO=IMAGEN_FOTO" %>'
                                                            Width="100" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Firma">
                                                    <ItemTemplate>
                                                        <asp:Image ID="imgFirma" runat="server" Height="100"
                                                            ImageUrl='<%#"imagenes.ashx?ID=" + Eval("num_id") + "&CAMPO=IMAGEN_FIRMA" %>'
                                                            Width="100" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cedula">
                                                    <ItemTemplate>
                                                        <asp:Image ID="imgCedula" runat="server" Height="100"
                                                            ImageUrl='<%#"imagenes.ashx?ID=" + Eval("num_id") + "&CAMPO=IMAGEN_CEDULA" %>'
                                                            Width="100" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Ver Imagen" ShowSelectButton="True" />

                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>

                        </asp:Panel>
                    </td>
                </tr>
            </table>

            <div id="DivEfectivo" style="" class="modal">
                <div class="modal-container col-7">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>Desglose de Efectivo
                            </h2>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10">
                            <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 flex flex-wrap flex-align-items-center">
                                <div class="col-10">
                                    <div class="caja">
                                        <asp:TextBox ID="TotalTotal" runat="server" CssClass="col-10 txt-align-right txt-medium" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                                    </div>
                                    <div class="caja">
                                        <asp:Button ID="btnAceptar" runat="server" CssClass="col-10" Text="Aceptar" OnClick="btnAceptar_Click" />
                                    </div>
                                    <div class="caja">
                                        <input id="btnOkayB" value="Aceptar" style="display: none" type="button" class="botonesFormularios" />
                                        <input id="btnCancelB" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8">
                                <asp:GridView ID="grdBilletes" runat="server" AutoGenerateColumns="False" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table tablaFija">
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
                                                <asp:TextBox ID="TextBox1" Enabled="false" runat="server"
                                                    Text='<%# Eval("valor") %>' Width="87px" CssClass="configuracionControles"></asp:TextBox>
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
            </div>

            <div id="DivCheques" style="" class="modal">
                <div class="modal-container col-9">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Desglose de Cheques</h2>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="grdCheques" CssClass="table tablaFija"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        runat="server" AutoGenerateColumns="False"
                                        ShowFooter="True" OnRowCommand="grdCheques_RowCommand">
                                        <RowStyle CssClass="fila" />
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <Columns>
                                            <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                            <asp:TemplateField HeaderText="P. E.">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="cmbPE" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles"> 
                                                        <%--<asp:ListItem Value="-1">Select</asp:ListItem>--%>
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

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <asp:TextBox ID="txtTotalCheques" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium txt-align-right"></asp:TextBox>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <div class="caja">
                                <asp:Button ID="cmdNuevo" runat="server" OnClick="ButtonAdd_Click" Text="Nuevo Registro" CssClass="col-10" />
                            </div>
                            <div class="caja">
                                <input id="btnOkay1" value="Aceptar" type="button" class="bg-high-blue col-10" />
                            </div>
                            <div class="caja">
                                <input id="btnCancel1" value="Cancelar" type="button" class="bg-high-blue col-10" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-4">
                    <div class="modal-header" id="Div3">
                        <h2>Busqueda de Transacción</h2>
                        <div class="TitlebarRight" onclick="cancelB();">
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex">
                                <span>Fecha Inicio</span>
                                <asp:TextBox ID="txtFechaInicio" runat="server" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server"
                                    Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                    TargetControlID="txtFechaInicio">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                <asp:ImageButton ID="imgProcesar" runat="server" Height="27px" ImageUrl="~/Images/reload.jpg" OnClick="imgProcesar_Click" Width="26px" />
                            </div>

                            <div class="col-10 flex">
                                <span>Fecha Final</span>
                                <asp:TextBox ID="txtFechaFinal" runat="server" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server"
                                    Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4"
                                    TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image4" runat="server"
                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>
                        </div>

                        <div class="col-10 flex">
                            <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdBusqueda_RowCommand" Width="100%" CssClass="table col-10">
                                <RowStyle CssClass="txt-medium" />
                                <AlternatingRowStyle />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodigoMovimientoB" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="movi_numero_comprob" HeaderText="Num. Comp." Visible="False" />
                                    <asp:BoundField DataField="nombre_concepto" HeaderText="Nombre Concepto" />
                                    <asp:BoundField DataField="movi_total_transa" HeaderText="Valor Tran." />
                                    <asp:BoundField DataField="movi_fecha_sistema" HeaderText="Fecha" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                                <FooterStyle CssClass="table-header txt-medium" />
                                <HeaderStyle CssClass="table-header txt-medium" />
                                <PagerStyle CssClass="paginadorTabla" />
                                <SelectedRowStyle CssClass="filaSeleccionada" />
                                <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <input id="btnOkpnlBuscar" value="Cancelar" type="button" class="btn" />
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
                                <div class="col-4 caja">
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
                                <div class="col-4 caja">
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
                                <div class="col-2">
                                    <div id="divMensajeSesion" runat="server" class="col-10 caja flex flex-align-content-center flex-align-items-center flex-just-center">
                                        <asp:Label ID="lblMensajeSesion" runat="server" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="btnIniciarSesion" runat="server" Text="Crear Sesion" OnClick="btnIniciarSesion_Click" CssClass="col-10" />
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="btnObtenerSeries" runat="server" Text="Obtener Series" OnClick="btnObtenerSeries_Click" CssClass="col-10"/>
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="btnCerrarSesion" runat="server" Text="Cerrar Sesion" OnClick="btnCerrarSesion_Click" CssClass="col-10"/>
                                    </div>
                                </div>
                                <div style="display:none">
                                    <asp:Label ID="lblIpContadora" runat="server"></asp:Label>
                                    <asp:Label ID="lblSesion" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center">
                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="auto-style41" />
                            </div>
                            <div>
                                <asp:Label ID="lblCantidadBilletes" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblCantidadBilletes50" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblAUXBilletes" runat="server" Visible="false"></asp:Label>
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

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div id="pnlConcep" style="display: none;">
              <%--   <iframe id="Iframe1" frameborder="0" runat="server"
                    height="400px" width="1000px" scrolling="auto"></iframe> --%>
                <iframe id="Iframe1" runat="server" frameborder="0" class="col-10" scrolling="auto" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>

            <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none;" />


            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender7" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>

            <!--CARGA LA DOCUMENTOLOGIA-->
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
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Panel ID="pnlCargarRegistroCivil" runat="server" CssClass="modal">
                <div class="modal-container col-4">
                    <div class="modal-header">
                        <h2>DATOS REGISTRO CIVIL</h2>
                        <div class="TitlebarRight" onclick="cancelRC();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">

                        <div class="col-10 flex flex-wrap flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label83" runat="server" Text="Cédula/RUC:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCedualRucRC" runat="server" CssClass="col-5"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label84" runat="server" Text="Código Dactilar: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoDactilarRC" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultar_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <asp:Label ID="lblMensajeRC" runat="server"></asp:Label>
                        </div>


                        <div style="display: none">
                            <input id="btnCancelREGCIVIL" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="lnkBtnRegCivil" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender8"
                runat="server"
                BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelREGCIVIL"
                OkControlID="btnOkRC"
                OnCancelScript="CancelarLN();"
                PopupControlID="pnlCargarRegistroCivil"
                TargetControlID="lnkBtnRegCivil">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkRC" type="button" value="Done" />
                <input id="btnCancelRC" type="button" value="Cancel" />
            </div>

            <asp:LinkButton ID="LinkButton6" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender9" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelTRX" Drag="true"
                OkControlID="btnOkayTRX" PopupControlID="pnlBuscarTRX"
                TargetControlID="LinkButton6">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayTRX" value="Done" type="button" />
                <input id="btnCancelTRX" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarTRX" style="display: none;">
                <iframe id="Iframe3" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton7" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender10" TargetControlID="LinkButton7"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkSeries" CancelControlID="btnCancelPRECANCRED"
                PopupControlID="dvSeriesBilletes" runat="server">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkSeries" type="button" value="Done" />
                <input id="btnCancelPRECANCRED" type="button" value="Cancel" />
            </div>

            <div id="dvSeriesBilletes" class="modal" runat="server">
                <div class="modal-container col-5">
                    <div class="modal-header" id="Div4">
                        <div>
                            <h3>CONTROL DE BILLETES DE ALTA DENOMINACIÓN</h3>
                        </div>
                        <div class="TitlebarRight" onclick="cancelPC();" style="display:none">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                            <asp:Label ID="Label17" runat="server" Text="Persona que realiza la transación" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label24" runat="server" Text="Código registro"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblCodigoRegistroAD" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label18" runat="server" Text="Identificación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtIndetificacionAD" CssClass="col-4" Enabled="false" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label20" runat="server" Text="Nombre:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNombrePersonaRealizaTransa" Enabled="false" CssClass="col-4" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <asp:Panel ID="pnlRepreApo" CssClass="col-10" runat="server">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label22" runat="server" Text="Representante/Apoderado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <asp:GridView ID="grdRepreApoderado" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    AutoGenerateColumns="False" EmptyDataText="No hay registros...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoPersonaApoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_persona_repres")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombresApoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Indentificación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIndentificacionApoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "numero_identificacion")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label19" runat="server" Text="Origen de la denominación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtOrigenDenominacion" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label23" runat="server" Text="Destino de los Fondos:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlDestinoFondos" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlDestinoFondos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div id="divDescripDesFon" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDescripcionOtros" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top:5px">
                            <asp:Label ID="lblMensajeBilletesAD" runat="server"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardaAD" runat="server" Text="Guarda" CssClass="col-10" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" OnClick="btnGuardaAD_Click" />
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnImpSeries" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImpSeries_Click" />
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnCerrarAD" runat="server" Text="Cerrar" CssClass="col-10 bg-desire" OnClick="btnCerrarAD_Click" />
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImpSeries" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
