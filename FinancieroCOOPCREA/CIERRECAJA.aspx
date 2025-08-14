<%@ Page Title="Cierre de Caja" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="cierreCaja.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>


    <script language="javascript" type="text/javascript">


        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumCierre.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNumCierre.ClientID %>').value = "";

        }


        var styleToSelect;

        function PrepareNOpenDialogEfectivo() {
            var moneda = "<%= txtMoneda0.Text %>";
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:700px"
            // ALTER BELOW LINE - supply correct URL forlistado Child Form
            var MyArgs = window.showModalDialog("ListadoEfectivo.aspx?moneda=" + moneda, "", WinSettings);
            alert(MyArgs)
            if (MyArgs == null) {
                window.alert("No ha cambiado ningún valor en la ventana de opción");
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
                        total += parseFloat(frm.elements[i].value);
                }
            }
            total = total * 100;
            total = Math.floor(total);
            total = total / 100;
            document.getElementById("TotalTotal").value = total;
        }

        function concatenar() {
            var col1;
            var col2;
            var col3;
            //var col4;
            var totalcol1 = 0;

            var grid = document.getElementById('<%=grdBilletes.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                col2 = grid.rows[i].cells[3];
                col3 = grid.rows[i].cells[4];
                //col4 = grid.rows[i].cells[5];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col2.childNodes[j].type == "text") {
                        if (!isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "") {
                            totalcol1 += parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);
                            col3.childNodes[j].value = parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);

                            //col4.childNodes[j].value = parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);

                            col3.childNodes[j].value = col3.childNodes[j].value * 100;
                            col3.childNodes[j].value = Math.round(col3.childNodes[j].value);
                            col3.childNodes[j].value = col3.childNodes[j].value / 100;

                            //col4.childNodes[j].value = col4.childNodes[j].value * 100;
                            //col4.childNodes[j].value = Math.floor(col4.childNodes[j].value);
                            //col4.childNodes[j].value = col4.childNodes[j].value / 100;
                        }
                        else {
                            col3.childNodes[j].value = "";
                            //col4.childNodes[j].value = "";
                        }
                    }
                }
            }
            //            totalcol1 = totalcol1 * 100;
            //            totalcol1 = Math.floor(totalcol1);
            //            totalcol1 = totalcol1 / 100;
            totalcol1 = totalcol1.toFixed(2);
            document.getElementById('<%=TotalTotal.ClientID %>').value = totalcol1;
        }


        function botonok() {
            document.getElementById('<%=txtArqueoEfectivo.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
            CalculoTotal()
        }

        function botonok1() {

            CalculoTotal()
        }

        function CalculoTotal() {
            //calcula del efectivo
            var a1 = 0;
            var a2 = 0;
            if (!isNaN(parseFloat(document.getElementById('<%=txtSaldoEfectivo.ClientID %>').value)))
                a1 = parseFloat(document.getElementById('<%=txtSaldoEfectivo.ClientID %>').value);
            if (!isNaN(parseFloat(document.getElementById('<%=txtArqueoEfectivo.ClientID %>').value)))
                a2 = parseFloat(document.getElementById('<%=txtArqueoEfectivo.ClientID %>').value);

            if (a1 < 0) {

                a1 = a1 - (a2 * (-1));
                a1 = a1 * 100;
                a1 = Math.floor(a1);
                a1 = a1 / 100;

                //alert('Diferencia Negativo: ' + a1);

                document.getElementById('<%=txtDiferenciaEfectivo.ClientID %>').value = a1;
            }
            else {

                a1 = a2 - a1;
                a1 = a1 * 100;
                a1 = Math.round(a1);
                a1 = a1 / 100;
                //alert('Diferencia Positivo:' + a2 + " " + a1);
                document.getElementById('<%=txtDiferenciaEfectivo.ClientID %>').value = a1;
            }

            //document.getElementById('<%=txtDiferenciaEfectivo.ClientID %>').value = a1 - a2
        }

        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }

        function cancel2() {
            window.parent.document.getElementById('btnCancel2').click();
        }

        function cancel3() {
            window.parent.document.getElementById('btnCancel3').click();
        }

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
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

                alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("Ninguna impresora instalada en su sistema.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("Ninguna impresora instalada en su sistema.");
        }


    </script>

    <style type="text/css">
        .configuracionControles {
        }

        .style10 {
            width: 145px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <div id="dvcierra">
        <asp:ScriptManager ID="ScriptManager1" runat="server" ScriptMode="Release">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>

                <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
                <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
                <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
                <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
                <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label19" runat="server" Text="Cierre de Caja" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-2 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label4" runat="server" Text="Información Apertura de Caja" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10">
                            <asp:Label ID="Label5" runat="server" Text="Fecha y hora"></asp:Label>
                        </div>

                        <div class="col-10">
                            <asp:TextBox ID="txtFechHora" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>

                        <div class="col-10">
                            <asp:Label ID="Label6" runat="server" Text="Número de Apertura"></asp:Label>
                        </div>

                        <div class="col-10">
                            <asp:TextBox ID="txtNumApertura" runat="server" AutoPostBack="True" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNumApertura_FilteredTextBoxExtender" runat="server" TargetControlID="txtNumApertura" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" Style="display: none" />
                            <input id="Hidden1" type="hidden" />

                            <asp:TextBox ID="txtNumAperturah" runat="server" AutoPostBack="True">0</asp:TextBox>
                        </div>

                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 20px">
                            <asp:Label ID="Label1" runat="server" Text="Información del Cierre de Caja" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-just-start" style="display: none">
                            <asp:Label ID="lblMenMoneda" CssClass="col-10 txt-small" runat="server"></asp:Label>
                            <label class="txt-small" style="margin-right: 5px;">Moneda:</label>
                            <div style="padding: 0;">
                                <asp:TextBox ID="txtMoneda0"
                                    runat="server"
                                    Style="margin-right: 0;"
                                    Width="40px"
                                    AutoPostBack="True"
                                    OnTextChanged="txtMoneda0_TextChanged"></asp:TextBox>

                                <asp:DropDownList ID="cmbMoneda" runat="server"
                                    AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10">
                            <asp:Label ID="Label2" runat="server" Text="Fecha y hora"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-just-start" style="margin-top: 5px">
                            <asp:TextBox ID="txtFechaFix" runat="server" OnTextChanged="txtFechaFix_TextChanged" CssClass="col-10" AutoPostBack="True"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaFix_CalendarExtender"
                                runat="server"
                                Enabled="true"
                                Format="dd/MM/yyyy hh:mm:ss"
                                PopupButtonID="Image4"
                                TargetControlID="txtFechaFix">
                            </asp:CalendarExtender>
                            <asp:MaskedEditExtender ID="txtFechaFix_MaskedEditExtender"
                                runat="server"
                                Mask="99/99/9999 99:99:99"
                                MaskType="DateTime"
                                TargetControlID="txtFechaFix">
                            </asp:MaskedEditExtender>
                            <asp:Image ID="Image4" runat="server"
                                ImageUrl="~/Images/Calendar_scheduleHS.png" />

                            <asp:TextBox ID="aux" runat="server" Style="display: none;"></asp:TextBox>
                        </div>

                        <div class="col-10">
                            <asp:Label ID="Label3" runat="server" Text="Número de Cierre"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-just-start">
                            <asp:TextBox ID="txtNumCierre" runat="server" AutoPostBack="True" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10">0</asp:TextBox>
                        </div>

                    </div>
                    <div class="col-6">
                        <div class="col-10 flex flex-wrap">
                            <!--EFECTVO-->
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label7" runat="server" Text="Efectivo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px; margin-top: 5px">
                                    <div class="col-5">
                                        <asp:Label ID="Label9" runat="server" Text="Apertura:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtAperEfectivo" runat="server" CssClass="col-10">0.00</asp:TextBox>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlsaldoEfectivo" runat="server">
                                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px;">
                                        <div class="col-5">
                                            <asp:Label ID="Label10" runat="server" Text="Saldo:"></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtSaldoEfectivo" runat="server" CssClass="col-10">0.00</asp:TextBox>
                                        </div>
                                    </div>
                                </asp:Panel>

                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px;">
                                    <div class="col-5">
                                        <asp:Label ID="Label11" runat="server" Text="Aqueo:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtArqueoEfectivo" runat="server" CssClass="col-8">0.00</asp:TextBox>
                                        <asp:Button ID="lkarqueo1" CssClass="botonesAbrePopUp" Text="..." runat="server" OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="lkarqueo1_ModalPopupExtender" runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel"
                                            OkControlID="btnOkay"
                                            PopupControlID="DivEfectivo"
                                            TargetControlID="lkarqueo1"
                                            OnOkScript="botonok()">
                                        </asp:ModalPopupExtender>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlDiferenciaEfectivo" runat="server">
                                    <div class="col-10 flex flex-just-s-between">
                                        <div class="col-5">
                                            <asp:Label ID="Label12" runat="server" Text="Diferencia:"></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtDiferenciaEfectivo" runat="server" CssClass="col-10">0.00</asp:TextBox>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>

                            <!--CHEQUES-->
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label8" runat="server" Text="Cheques" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px; margin-top: 5px">
                                    <div class="col-5">
                                        <asp:Label ID="Label13" runat="server" Text="Apertura:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtAperCheque" runat="server" CssClass="col-10">0.00</asp:TextBox>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlSaldoCheques" runat="server">
                                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px;">
                                        <div class="col-5">
                                            <asp:Label ID="Label14" runat="server" Text="Saldo:"></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtSaldoCheques" runat="server" CssClass="col-10">0.00</asp:TextBox>
                                        </div>
                                    </div>
                                </asp:Panel>

                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px;">
                                    <div class="col-5">
                                        <asp:Label ID="Label15" runat="server" Text="Arqueo:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtArqueCheques" runat="server" CssClass="col-8">0.00</asp:TextBox>
                                        <asp:Button ID="lkarqueo2" CssClass="botonesAbrePopUp" Text="..." runat="server" OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1"
                                            PopupControlID="DivCheques" TargetControlID="lkarqueo2">
                                        </asp:ModalPopupExtender>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlDiferenciaCheques" runat="server">
                                    <div class="col-10 flex flex-just-s-between">
                                        <div class="col-5">
                                            <asp:Label ID="Label16" runat="server" Text="Diferencia:"></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtDiferenciaCheques" runat="server" CssClass="col-10">0.00</asp:TextBox>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="col-10 caja">
                            <%--Observaciones --%>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label17" runat="server" Text="Observaciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:TextBox ID="txtObserva" CssClass="col-10" Style="max-width: 100%; max-height: 200px; min-width: 100%;" runat="server" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <asp:Panel ID="pnlSaldoTotal" runat="server">
                            <div class="col-10 caja">
                                <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label18" runat="server" Text="Saldo Total Caja Efectivo + Cheque" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:TextBox ID="txtTotalTotal" runat="server" CssClass="col-10" Font-Size="Large" Style="margin-right: 5px !important;" ForeColor="Red" Font-Bold="true">0.00</asp:TextBox>
                                    </div>
                                </div>

                                <div class="caja col-10 flex flex-just-start" style="display: none">
                                    <asp:Label ID="lblMensaje" runat="server" Style="margin-right: 5px; font-weight: bold;">Nueva Transacción</asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>

                    <div class="col-2 caja">
                        <div class="col-10 caja">
                            <asp:Button ID="cmdBuscarCierre" runat="server" Text="Buscar" CssClass="col-10" />
                            <asp:ModalPopupExtender ID="cmdBuscarCierre_ModalPopupExtender"
                                runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel9"
                                OkControlID="btnOkay9"
                                PopupControlID="Panel1"
                                TargetControlID="cmdBuscarCierre"
                                OnOkScript="NewExpanseOkay();">
                            </asp:ModalPopupExtender>
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="cmdAceptarCierre" runat="server" Text="Cerrar Caja" OnClientClick="this.disabled = true" UseSubmitBehavior="false" OnClick="cmdAceptarCierre_Click" CssClass="col-10 bg-high-blue" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnImpCierre" runat="server" CssClass="col-10" OnClick="btnImpCierre_Click" Text="Imp.Cierre Caja" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnImpTransacUsr" runat="server" CssClass="col-10" Text="Imp.Transac Usuario" OnClick="btnImpTransacUsr_Click" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="cmdReimprimir" runat="server" Text="Reimprimir" CssClass="col-10" OnClick="cmdReimprimir_Click" />
                        </div>

                        <div class="col-10 caja">
                            <asp:CheckBox ID="CheckImpDir" CssClass="txt-small" runat="server" Text="Impresión Directa" />
                        </div>

                        <div class="col-10 caja">
                            <label class="checkbox">
                                <input type="checkbox" id="useDefaultPrinter" checked="checked" class="txt-small" />
                                <strong class="txt-small">Impresora por defecto</strong>
                            </label>
                        </div>
                        <div id="loadPrinters" class="col-10 caja">
                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="col-10" />
                        </div>

                        <div id="installedPrinters" class="col-10" style="visibility: hidden">
                            <label for="installedPrinterName" class="txt-small col-10">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" class="col-10 txt-small" id="installedPrinterName"></select>
                        </div>

                        <div class="col-10 caja flex flex-just-center">
                            <asp:LinkButton ID="lnkbaja" runat="server" CssClass="txt-small" Text="bajar cliente de impresión..." OnClick="lnkbaja_Click"></asp:LinkButton>
                        </div>
                    </div>
                </div>

                <div id="DivCheques" style="" class="modal">
                    <div class="modal-container col-5">
                        <div class="modal-header" id="Div2">
                            <div>
                                <h2>Arqueo de Cheques</h2>
                            </div>
                            <div class="TitlebarRight" onclick="cancel1();">
                                <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                            </div>
                        </div>
                        <div class="modal-content">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-10" style="max-height: 150px; overflow: auto;">
                                                    <asp:GridView ID="grdChequesD"
                                                        runat="server"
                                                        AutoGenerateColumns="False"
                                                        CssClass="table col-10"
                                                        GridLines="None"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                        Width="100%">
                                                        <Columns>
                                                            <asp:BoundField HeaderText="Cod" DataField="CODIGO_BANCO" />
                                                            <asp:BoundField HeaderText="Nombre del Banco" DataField="BANCO" />
                                                            <asp:BoundField HeaderText="Nro. Cheque" DataField="NUMERO_CHEQUE" />
                                                            <asp:BoundField HeaderText="Nro. Cuenta" DataField="NUMERO_CUENTA" />
                                                            <asp:BoundField HeaderText="Tipo" DataField="DEBCRE" />
                                                            <asp:BoundField HeaderText="Valor" DataField="VALOR" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>

                                                <table class="col-10">
                                                    <tr>
                                                        <td class="negrita">Total Ingresos (Créditos):</td>
                                                        <td class="negrita">Total Egresos (Débitos):</td>
                                                        <td class="negrita">
                                                            <asp:Label ID="lblMensajeCheques" runat="server" Text="Total Cheques:"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style25">
                                                            <asp:TextBox ID="txtTotalIngresos" runat="server" Height="18px" Width="154px">0.00</asp:TextBox>
                                                        </td>
                                                        <td class="auto-style11">
                                                            <asp:TextBox ID="txtTotalEgresos" runat="server" Height="18px" Width="131px">0.00</asp:TextBox>
                                                        </td>
                                                        <td class="auto-style12">
                                                            <asp:TextBox ID="txtTotalCheques" runat="server" Height="18px" Width="161px">0.00</asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style25" colspan="3">
                                                            <input id="btnCancel1" value="Regresar" type="button" class="botonesFormularios" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>

                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="btnImpTransacUsr" />
                                        </Triggers>

                                    </asp:UpdatePanel>
                                </div>
                                <div class="popup_Buttons" style="display: none">
                                    <input id="btnOkay9" value="Done" type="button" />
                                    <input id="btnCancel9" value="Cancel" type="button" />
                                </div>
                            </div>
                            <table style="width: 58%; top: 115px; left: 23px;">
                                <tr>
                                    <td valign="top"></td>
                                    <td></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>

                <div id="DivEfectivo" class="modal">
                    <div class="modal-container col-5">
                        <div class="modal-header" id="PopupHeader">
                            <div>
                                <h2>Desgloce de Efectivo</h2>
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                                <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                            </div>
                        </div>
                        <div class="modal-content">
                            <div class="flex flex-wrap">
                                <div class="col-10">
                                    <asp:GridView ID="grdBilletes"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        CssClass="table col-10"
                                        GridLines="None"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCodigo" Enabled="false" runat="server"
                                                        Text='<%# Eval("codigo_desglose") %>' Width="53px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' Height="22px" Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cantidad">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCantidad_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidad" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTotal0" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:TemplateField HeaderText="Total2" Visible="false">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTotal2" runat="server"></asp:TextBox>                                                                                                                                             
                                                </ItemTemplate>
                                            </asp:TemplateField>    --%>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="col-10" style="margin: 5px;">
                                    <asp:TextBox ID="TotalTotal" runat="server" AutoPostBack="True">0.00</asp:TextBox>
                                </div>
                                <div class="col-10 flex flex-just-start">
                                    <input id="btnOkay" value="Aceptar" style="margin: 5px;" type="button" />
                                    <input id="btnCancel" value="Cancelar" style="margin: 5px;" type="button" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div id="Panel1" style="display: none;">

                    <iframe id="Iframe1"
                        frameborder="0"
                        src="BuscaCierres.aspx?moneda=<%= txtMoneda0.Text %>"
                        height="400px"
                        width="700px"
                        scrolling="auto"></iframe>

                </div>
                <asp:LinkButton ID="LinkButton3" runat="server" Text="..." Style="display: none"></asp:LinkButton>
                <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server"
                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelP" Drag="true"
                    OkControlID="btnOkayP" PopupControlID="pnlImpComprobantes"
                    TargetControlID="LinkButton3">
                </asp:ModalPopupExtender>

                <div class="popup_Buttons" style="display: none">
                    <input id="btnOkayP" value="Done" type="button" />
                    <input id="btnCancelP" value="Cancel" type="button" />
                </div>
                <div id="pnlImpComprobantes" style="display: none;">
                    <iframe id="Iframe3" frameborder="0" runat="server"
                        scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

