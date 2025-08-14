<%@ Page Language="C#" Title="Recaudación Facilito" AutoEventWireup="true" MasterPageFile="~/principal.master" EnableEventValidation="false" CodeFile="FACILITO.aspx.cs" Inherits="FACILITO_FACILITO" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function botonok(sServicio) {
            CalculoTotal(sServicio)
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

        function CalculoTotal(sServiciosServicio) {
            var a1 = 0;
            var a2 = 0;

            if (sServiciosServicio == '1') {
                if (document.getElementById('<%=txtMotoPagarRecargas.ClientID %>') != null) {
                    document.getElementById('<%=txtMotoPagarRecargas.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMotoPagarRecargas.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMotoPagarRecargas.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '2') {
                if (document.getElementById('<%=txtMontoPagarETAPA.ClientID %>') != null) {
                    document.getElementById('<%=txtMontoPagarETAPA.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarETAPA.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMontoPagarETAPA.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '3') {
                if (document.getElementById('<%=txtMontoPagarCS.ClientID %>') != null) {
                    document.getElementById('<%=txtMontoPagarCS.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarCS.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMontoPagarCS.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '7') {
                if (document.getElementById('<%=txtMontoPagarAzo.ClientID %>') != null) {
                    document.getElementById('<%=txtMontoPagarAzo.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarAzo.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMontoPagarAzo.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '8') {
                if (document.getElementById('<%=txtMontoPagarEtafashion.ClientID %>') != null) {
                    document.getElementById('<%=txtMontoPagarEtafashion.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarEtafashion.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMontoPagarEtafashion.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '9') {
                if (document.getElementById('<%=txtMontoPagarCNEL.ClientID %>') != null) {
                     document.getElementById('<%=txtMontoPagarCNEL.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarCNEL.ClientID %>').value))) {
                     a1 = parseFloat(document.getElementById('<%=txtMontoPagarCNEL.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '10') {
                if (document.getElementById('<%=txtMontoPagarPenAli.ClientID %>') != null) {
                    document.getElementById('<%=txtMontoPagarPenAli.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarPenAli.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMontoPagarPenAli.ClientID %>').value);
                }
            }

            if (sServiciosServicio == '11') {
                if (document.getElementById('<%=txtMontoPagarVarios.ClientID %>') != null) {
                    document.getElementById('<%=txtMontoPagarVarios.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
                }

                if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagarVarios.ClientID %>').value))) {
                    a1 = parseFloat(document.getElementById('<%=txtMontoPagarVarios.ClientID %>').value);
                }
            }
        }

        function sMontoPagarServicio(sServicio) {
            document.getElementById('DivEfectivo').style.visibility = 'visible';
            document.getElementById('<%=txtaux1.ClientID %>').value = sServicio;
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
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosPagos();
            setScrollPosDetalleRub();
            setScrollPosDetalleRubAzo();
            setScrollPosDetalleRubMorona();
        }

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
        //******************

        //******************
        function saveScrollPosDetalleRub() {
            try {
                document.getElementById("<%=scrollPosDetalleRub.ClientID%>").value = document.getElementById("divDetalleRub").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleRub() {
            try {
                document.getElementById("divDetalleRub").scrollTop = document.getElementById("<%=scrollPosDetalleRub.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //******************

        //******************
        function saveScrollPosDetalleRubAzo() {
            try {
                document.getElementById("<%=scrollPosDetalleRubAzo.ClientID%>").value = document.getElementById("divDetalleRubAzo").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleRubAzo() {
            try {
                document.getElementById("divDetalleRubAzo").scrollTop = document.getElementById("<%=scrollPosDetalleRubAzo.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //******************

        //******************
        function saveScrollPosDetalleRubMorona() {
            try {
                document.getElementById("<%=scrollPosDetalleRubMorona.ClientID%>").value = document.getElementById("divDetalleRubMorona").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleRubMorona() {
            try {
                document.getElementById("divDetalleRubMorona").scrollTop = document.getElementById("<%=scrollPosDetalleRubMorona.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosPagos" name="scrollPosPagos" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalleRub" name="scrollPosDetalleRub" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalleRubAzo" name="scrollPosDetalleRubAzo" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalleRubMorona" name="scrollPosDetalleRubMorona" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="2" Height="420px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="RECARGAS Y PLANES">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-just-center">
                                    <div class="col-6 caja">

                                        <div class="col-10 flex flex-wrap flex-just-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Tipo Servicio:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtCodTipoServicio" runat="server" CssClass="col-3" Enabled="false"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoServicio" runat="server" CssClass="col-6" OnSelectedIndexChanged="ddlTipoServicio_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="Operadora:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtCodigoProducto" runat="server" CssClass="col-3" Enabled="false"></asp:TextBox>
                                                <asp:DropDownList ID="ddlProductosRecarga" runat="server" CssClass="col-6" OnSelectedIndexChanged="ddlProductosRecarga_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Número:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtNumeroCelular" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>
                                                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" />
                                            </div>
                                        </div>

                                        <div id="divNombreRecargas" runat="server" class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Nombre:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:Label ID="lblNombreRecargas" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div id="divCedulaRuc" runat="server" class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Cédula/RUC:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:Label ID="lblCedulaRucRecargas" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div id="divValorPagado" runat="server" class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Valor a Pagar:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtValorPagado" Enabled="false" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="divComision" runat="server" class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Comisión:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtComisionRecargas" CssClass="col-2 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="Valor:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtValorTotalPagoRecarga" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                <asp:DropDownList ID="ddlValoresRecargas" CssClass="col-2 txt-align-right" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlValoresRecargas_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label29" runat="server" Text="Valor Recibido:"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:TextBox ID="txtMotoPagarRecargas" CssClass="col-2 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:Button ID="LinkButton1" Text="..." runat="server" OnClientClick="sMontoPagarServicio('1')" />
                                                <asp:TextBox ID="txtaux1" runat="server" Style="display: none"></asp:TextBox>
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
                                                    ControlToValidate="txtMotoPagarRecargas" ErrorMessage="Only Decimal Value"
                                                    SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevoRecargas" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevoRecargas_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnRegistrarRecarga" runat="server" Text="Guardar Pago" OnClick="btnRegistrarRecarga_Click" CssClass="col-10" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnRegistrarBilletes" CssClass="col-10" runat="server" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPagoETAPA" runat="server" HeaderText="ETAPA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex flex-just-center">
                            <div class="col-6 caja">
                                <div class="col-10 caja">
                                    <div class="col-10 flex flex-wrap flex-align-content-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label10" runat="server" Text="Tipo de Servicio:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodProductoEtapa" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlServiciosEtapa" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlServiciosEtapa_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label1" runat="server" Text="Código de Referencia: "></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodigoReferenciaEtapa" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:Button ID="btnConsultarEtapa" runat="server" Text="Consultar" CssClass="col-5" OnClick="btnConsultarEtapa_Click" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label11" runat="server" Text="Nombre:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblNombreBeneEtapa" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label12" runat="server" Text="Cédula/RUC:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblCedulaRucBeneEtapa" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label13" runat="server" Text="Valor a Pagar:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtValorPagadoBeneEtapa" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label14" runat="server" Text="Comisión:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtComisionBeneEtapa" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label15" runat="server" Text="Valor Total:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtValorTotoBeneEtapa" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label31" runat="server" Text="Valor Recibido"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtMontoPagarETAPA" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:Button ID="btnMontoPagarETAPA" runat="server" Text="..." OnClientClick="sMontoPagarServicio('2')" />
                                                <asp:ModalPopupExtender ID="ModalPopupExtender2"
                                                    runat="server"
                                                    BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel"
                                                    OkControlID="btnOkay"
                                                    OnOkScript="botonok()"
                                                    PopupControlID="pnlEfectivo1"
                                                    TargetControlID="btnMontoPagarETAPA" Enabled="True" DynamicServicePath="">
                                                </asp:ModalPopupExtender>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                                    ControlToValidate="txtMontoPagarETAPA" ErrorMessage="Only Decimal Value"
                                                    SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-6 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label34" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label32" runat="server" Text="Nombre"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombrePerRealTRXETAPA" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label33" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIDPersonaRealiTRXETAPA" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px; display: none">
                                            <div class="col-2">
                                                <asp:Label ID="Label35" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservacionesETAPA" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevoPagoEtapa" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoPagoEtapa_Click" />
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardarPago" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarPago_Click" />
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnRegBilletesETAPA" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabCentroSur" runat="server" HeaderText="CENTRO SUR">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-align-content-center flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label19" runat="server" Text="Servicio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodServicioCentroSur" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlServicioCentroSur" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlServicioCentroSur_SelectedIndexChanged" Enabled="false" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label20" runat="server" Text="Código de Referencia:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtReferenciaCentroSur" CssClass="col-2" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnConsutarCentroSur" CssClass="col-5" runat="server" Text="Consultar" OnClick="btnConsutarCentroSur_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-4 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label21" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblNombreBeneCentroSur" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label22" runat="server" Text="Cédula/RUC:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblCedRucBeneCentroSur" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label23" runat="server" Text="Valor a Pagar:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorPagadoCentroSur" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label24" runat="server" Text="Comisión:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtComisionCentroSur" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label25" runat="server" Text="Valor Total:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorTotalCentroSur" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label40" runat="server" Text="Valor Recibido"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtMontoPagarCS" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                        <asp:Button ID="btnMontoPagarCS" runat="server" Text="..." OnClientClick="sMontoPagarServicio('3')" />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender3"
                                                            runat="server"
                                                            BackgroundCssClass="ModalPopupBG"
                                                            CancelControlID="btnCancel"
                                                            OkControlID="btnOkay"
                                                            OnOkScript="botonok()"
                                                            PopupControlID="pnlEfectivo1"
                                                            TargetControlID="btnMontoPagarCS" Enabled="True" DynamicServicePath="">
                                                        </asp:ModalPopupExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                                                            ControlToValidate="txtMontoPagarCS" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-6 caja">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                    <asp:Label ID="Label36" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label37" runat="server" Text="Nombre"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNombrePerRealizaTRXCS" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label38" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaPerRealizaTRXCS" CssClass="col-5" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label39" runat="server" Text="Observaciones:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtObservacionesTRXCS" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevoCentroSur" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoCentroSur_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardarPagoCenSur" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarPagoCenSur_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnRegBilletesCS" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="PAGO DE LUZ Y AGUA AZOGUES">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-align-content-center flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label44" runat="server" Text="Tipo de Servicio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodServicioAzogues" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlServicioAzogues" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlServicioAzogues_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label45" runat="server" Text="Código de Referencia:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtReferenciaAzogues" CssClass="col-2" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnConsultarAzogues" CssClass="col-5" runat="server" Text="Consultar" OnClick="btnConsultarAzogues_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-4 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label46" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblNombreBeneAzogues" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label48" runat="server" Text="Cédula/RUC:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblCedulaRucBeneAzogues" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label50" runat="server" Text="Valor a Pagar:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorPagadoAzogues" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label51" runat="server" Text="Comisión:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtComisionAzogues" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label52" runat="server" Text="Valor Total:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorTotalAzogues" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label53" runat="server" Text="Valor Recibido"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtMontoPagarAzo" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                        <asp:Button ID="btnMontoPagarAzo" runat="server" Text="..." OnClientClick="sMontoPagarServicio('7')" />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender4"
                                                            runat="server"
                                                            BackgroundCssClass="ModalPopupBG"
                                                            CancelControlID="btnCancel"
                                                            OkControlID="btnOkay"
                                                            OnOkScript="botonok()"
                                                            PopupControlID="pnlEfectivo1"
                                                            TargetControlID="btnMontoPagarAzo" Enabled="True" DynamicServicePath="">
                                                        </asp:ModalPopupExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server"
                                                            ControlToValidate="txtMontoPagarAZO" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-6 caja">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                    <asp:Label ID="Label71" runat="server" Text="Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10" style="margin-top: 5px">
                                                    <div id="divDetalleRubAzo" onscroll="saveScrollPosDetalleRubAzo();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                                        <asp:GridView ID="grdRubrosAzogues" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existen rubros..."
                                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdRubrosAzogues_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Prioridad" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPrioridadGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Periodo">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPeriodoGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Medidor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMedidorGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MEDIDOR")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tipo" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor Pagado">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorPagadoGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PAGADO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="ID Pago">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIDPagoGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_PAGO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Pago Parcial" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPagoParcialGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PAGOPARCIAL")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Acciones" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAccionesGRDRUBAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ACCIONES")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="XML" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblXMLGRDRUAZO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "XML")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionarRUBAZO" Text="Selec." />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                    <asp:Label ID="Label47" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label49" runat="server" Text="Nombre"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNombrePerRealizaTRXAzo" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label54" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaPerRealizaTRXAzo" CssClass="col-5" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px; display: none">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label55" runat="server" Text="Observaciones:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtObservacionesTRXAzo" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevoAzogues" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoAzogues_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarAzogues" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarAzogues_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnRegBilletesAzo" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="ETAFASHION PLANETA">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-align-content-center flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label57" runat="server" Text="Tipo de Servicio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodServicioEtafashion" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlEtafashion" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlEtafashion_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label58" runat="server" Text="Código de Referencia:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtReferenciaEtafashion" CssClass="col-2" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnConsultaEtafashion" CssClass="col-5" runat="server" Text="Consultar" OnClick="btnConsultaEtafashion_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-4 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label59" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblNombreBeneEtafashion" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label60" runat="server" Text="Cédula/RUC:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblCedulaRUCBeneEtafashion" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label61" runat="server" Text="Valor a Pagar:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorPagadoEtafashion" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label62" runat="server" Text="Comisión:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtComisionEtafashion" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label63" runat="server" Text="Valor Total:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorTotalEtafashion" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label65" runat="server" Text="Valor Recibido"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtMontoPagarEtafashion" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                        <asp:Button ID="btnMontoPagarEtafashion" runat="server" Text="..." OnClientClick="sMontoPagarServicio('8')" />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender5"
                                                            runat="server"
                                                            BackgroundCssClass="ModalPopupBG"
                                                            CancelControlID="btnCancel"
                                                            OkControlID="btnOkay"
                                                            OnOkScript="botonok()"
                                                            PopupControlID="pnlEfectivo1"
                                                            TargetControlID="btnMontoPagarEtafashion" Enabled="True" DynamicServicePath="">
                                                        </asp:ModalPopupExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server"
                                                            ControlToValidate="txtMontoPagarEtafashion" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-6 caja">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                    <asp:Label ID="Label64" runat="server" Text="Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10" style="margin-top: 5px">
                                                    <div id="divDetalleRub" onscroll="saveScrollPosDetalleRub();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                                        <asp:GridView ID="grdRubrosEtafashion" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existen rubros..."
                                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdRubrosEtafashion_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Prioridad" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPrioridadGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Periodo">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPeriodoGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Medidor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMedidorGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MEDIDOR")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tipo" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor Pagado">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorPagadoGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PAGADO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="ID Pago">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIDPagoGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_PAGO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Pago Parcial" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPagoParcialGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PAGOPARCIAL")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="XML" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblXMLGRDRUBETA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "XML")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionarRUBETA" Text="Selec." />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                    <asp:Label ID="Label66" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label67" runat="server" Text="Nombre"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNombrePerRealizaTRXEtafashion" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label68" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaPerRealizaTRXEtafashion" CssClass="col-5" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px; display: none">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label69" runat="server" Text="Observaciones:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtObservacionesTRXETA" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevoETA" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoETA_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarETA" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarETA_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnRegBilletesETA" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="CNEL">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-align-content-center flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label72" runat="server" Text="Tipo de Servicio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodServicioCNEL" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlCNEL" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCNEL_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label73" runat="server" Text="Código de Referencia:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtReferenciaCNEL" CssClass="col-2" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnConsultaCNEL" CssClass="col-5" runat="server" Text="Consultar" OnClick="btnConsultaCNEL_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-4 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label74" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblNombreBeneCNEL" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label75" runat="server" Text="Cédula/RUC:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblCedulaRUCBeneCNEL" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label76" runat="server" Text="Valor a Pagar:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorPagadoCNEL" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label77" runat="server" Text="Comisión:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtComisionCNEL" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label78" runat="server" Text="Valor Total:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorTotalCNEL" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label79" runat="server" Text="Valor Recibido"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtMontoPagarCNEL" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                        <asp:Button ID="btnMontoPagarCNEL" runat="server" Text="..." OnClientClick="sMontoPagarServicio('9')" />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender7"
                                                            runat="server"
                                                            BackgroundCssClass="ModalPopupBG"
                                                            CancelControlID="btnCancel"
                                                            OkControlID="btnOkay"
                                                            OnOkScript="botonok()"
                                                            PopupControlID="pnlEfectivo1"
                                                            TargetControlID="btnMontoPagarCNEL" Enabled="True" DynamicServicePath="">
                                                        </asp:ModalPopupExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server"
                                                            ControlToValidate="txtMontoPagarCNEL" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-6 caja">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                    <asp:Label ID="Label80" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label81" runat="server" Text="Nombre"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNombrePerRealizaTRXCNEL" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label82" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaPerRealizaTRXCNEL" CssClass="col-5" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px; display: none">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label83" runat="server" Text="Observaciones:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtObservacionesTRXCNEL" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevoCNEL" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoCNEL_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarCNEL" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarCNEL_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnRegistrarBileetesCNEL" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="PENSIONES ALIMENTICIAS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-align-content-center flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label84" runat="server" Text="Tipo de Servicio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblCodigoServicioPenAli" runat="server"></asp:Label>
                                                    <asp:TextBox ID="txtCodServicioPenAli" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlPensionesAli" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlPensionesAli_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <br />
                                                    <asp:Label ID="Label85" runat="server" Text="Código de Referencia:"></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <br />
                                                    <asp:TextBox ID="txtReferenciaPenAli" CssClass="col-9" runat="server"></asp:TextBox>

                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label96" runat="server" Text="Número de Cuotas:"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtNumeroCuotasPenAli" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label97" runat="server" Text="Id Oden:"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtIDOrdenPenAli" ToolTip="Solo se utiliza para Pension Alimenticia de Empresas, es número de orden de planilla a realizar el pago" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnConsultaPenAli" CssClass="col-10" runat="server" Text="Consultar" OnClick="btnConsultaPenAli_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-4 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label86" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblNombreBenePenAli" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label87" runat="server" Text="Cédula/RUC:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="lblCedulaRUCBenePenAli" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label88" runat="server" Text="Valor a Pagar:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorPagadoPenAli" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label89" runat="server" Text="Comisión:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtComisionPenAli" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label90" runat="server" Text="Valor Total:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtValorTotalPenAli" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label91" runat="server" Text="Valor Recibido"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtMontoPagarPenAli" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                        <asp:Button ID="btnMontoPagarPenAli" runat="server" Text="..." OnClientClick="sMontoPagarServicio('10')" />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender8"
                                                            runat="server"
                                                            BackgroundCssClass="ModalPopupBG"
                                                            CancelControlID="btnCancel"
                                                            OkControlID="btnOkay"
                                                            OnOkScript="botonok()"
                                                            PopupControlID="pnlEfectivo1"
                                                            TargetControlID="btnMontoPagarPenAli" Enabled="True" DynamicServicePath="">
                                                        </asp:ModalPopupExtender>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server"
                                                            ControlToValidate="txtMontoPagarPenAli" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-6 caja">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                    <asp:Label ID="Label92" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label93" runat="server" Text="Nombre"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNombrePerRealizaTRXPenAli" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label94" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaPerRealizaTRXPenAli" CssClass="col-5" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px; display: none">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label95" runat="server" Text="Observaciones:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtObservacionesTRXPenAli" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevoPenAli" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoPenAli_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardarPenAli" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarPenAli_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnRegistroBillPenAli" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel8" runat="server" HeaderText="PAGOS VARIOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex flex-just-center">
                            <div class="col-6 caja">
                                <div class="col-10 caja">
                                    <div class="col-10 flex flex-wrap flex-align-content-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label105" runat="server" Text="Tipo de Servicio:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodProductoVarios" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlServiciosVarios" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlServiciosVarios_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label106" runat="server" Text="Código de Referencia: "></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodigoReferenciaVarios" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:Button ID="btnConsultarVarios" runat="server" Text="Consultar" CssClass="col-5" OnClick="btnConsultarVarios_Click" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label107" runat="server" Text="Nombre:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblNombreBeneVarios" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label109" runat="server" Text="Cédula/RUC:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblCedulaRucBeneVarios" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label111" runat="server" Text="Valor a Pagar:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtValorPagadoBeneVarios" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label112" runat="server" Text="Comisión:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtComisionBeneVarios" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label113" runat="server" Text="Valor Total:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtValorTotoBeneVarios" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label114" runat="server" Text="Valor Recibido"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtMontoPagarVarios" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:Button ID="btnMontoPagarVarios" runat="server" Text="..." OnClientClick="sMontoPagarServicio('11')" />
                                                <asp:ModalPopupExtender ID="ModalPopupExtender9"
                                                    runat="server"
                                                    BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel"
                                                    OkControlID="btnOkay"
                                                    OnOkScript="botonok()"
                                                    PopupControlID="pnlEfectivo1"
                                                    TargetControlID="btnMontoPagarVarios" Enabled="True" DynamicServicePath="">
                                                </asp:ModalPopupExtender>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server"
                                                    ControlToValidate="txtMontoPagarVarios" ErrorMessage="Only Decimal Value"
                                                    SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-6 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                    <asp:Label ID="Label118" runat="server" Text="Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10" style="margin-top: 5px">
                                                    <div id="divDetalleRubMorona" onscroll="saveScrollPosDetalleRubMorona();" class="tablaFija" style="height: 120px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                                        <asp:GridView ID="grdDetalleRubVarios" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existen rubros..."
                                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDetalleRubVarios_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Prioridad" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPrioridadGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Periodo">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPeriodoGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDecripcionGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Medidor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMedidorGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MEDIDOR")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor Pagado">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorPagadoGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PAGADO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="ID Pago" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIDPagoGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_PAGO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Mes Pago">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMesPagoGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MES_PAGO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Info Trama" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInfoTramaGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INFO_TRAMA")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Info.Trama Salt." Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInfoTramaSaltGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INFO_TRAMA_SALT")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Info.Trama Firma" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInfoTramaFirmaGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INFO_TRAMA_FIRMA")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="XML" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblXMLGRDRUBVAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "XML")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionarRUBVAR" Text="Selec." />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label108" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label110" runat="server" Text="Nombre"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombrePerRealTRXVarios" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label115" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIDPersonaRealiTRXVarios" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px; display: none">
                                            <div class="col-2">
                                                <asp:Label ID="Label116" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservacionesVarios" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevoPagoVarios" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoPagoVarios_Click" />
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardarPagoVarios" runat="server" Text="Guardar Pago" CssClass="col-10" OnClick="btnGuardarPagoVarios_Click" />
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnRegistraBilletesVarios" runat="server" CssClass="col-10" Text="Reg.Billetes Serie" OnClick="btnRegistrarBilletes_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="PAGOS REALIZADOS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label18" runat="server" Text="Tipo de busqueda"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                                    <asp:ListItem Selected="True" Value="TS">Por Tipo Servicio</asp:ListItem>
                                                    <asp:ListItem Value="S">Por Servicio</asp:ListItem>
                                                    <asp:ListItem Value="F">Por Fechas</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-10">
                                                <asp:Label ID="Label16" runat="server" Text="Tipo de Servicios:"></asp:Label>
                                            </div>
                                            <div class="col-10">
                                                <asp:DropDownList ID="ddlTipoServiciosBusca" CssClass="col-10" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoServiciosBusca_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                            </div>

                                            <div class="col-10 flex flex-align-items-end flex-align-content-end">
                                                <asp:Label ID="Label17" runat="server" Text="Servicios:"></asp:Label>
                                            </div>

                                            <div class="col-10">
                                                <asp:DropDownList ID="ddlServiciosBusca" CssClass="col-10" runat="server"></asp:DropDownList>
                                            </div>

                                            <div class="col-10">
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

                                            <div class="col-10 flex" style="margin-top: 5px">
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnBuscarTransacciones" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscarTransacciones_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-8 caja">
                                        <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdRegistroPagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción con el tipo de busqueda seleccionado..."
                                                OnRowCommand="grdRegistroPagos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="XML_DATA" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblXmlDataGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("XML_DATA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Secuencia">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSecuenciaAdquirenteGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA_ADQUIRENTE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Producto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProductoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_PRODUCTO") %>'></asp:Label>
                                                            <asp:Label ID="lblProductoNombreGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE_PRODUCTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombre">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRES") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="ID/RUC">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCedulaRucGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CEDULARUC") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Referencia">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReferenciaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("REFERENCIA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor Pagado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorPagadoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_PAGADO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Comisión">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorComisionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_SUBTOTAL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="VALOR TOTAL">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorTotalGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_TOTAL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Movi.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoMovimientoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Ingreso">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaIngresoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("FECHA_INGRESO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Id.Tramas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIdTramasGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("ID_TRAMAS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="imprimir" Text="Imprimir">
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        <ItemStyle ForeColor="#33cc33" />
                                                    </asp:ButtonField>

                                                    <asp:ButtonField CommandName="reverso" Text="Reverso" Visible="false">
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        <ItemStyle ForeColor="#cc0000" />
                                                    </asp:ButtonField>

                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TOTALES">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center">
                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label26" runat="server" Text="RECARGAS Y PLANES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 10px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="Label41" runat="server" Text="RECARGAS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalRecargas" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 10px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="Label42" runat="server" Text="PLANES" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalPlanes" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label27" runat="server" Text="ETAPA" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalETAPA" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label56" runat="server" Text="LUZ Y AGUA DE AZOGUES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalLuzAguaAzogues" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-2 caja" style="display: none">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label28" runat="server" Text="CENTRO SUR" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalCENTROSUR" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center">
                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label70" runat="server" Text="ETAFASHION PLANETA" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalEtafashion" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label98" runat="server" Text="CNEL" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalCNEL" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label100" runat="server" Text="PENSIONES ALIMENTICIAS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalPensionesAli" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center">
                                    <div class="col-2 caja">
                                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label117" runat="server" Text="VARIOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 flex flex-just-center">
                                                <asp:Label ID="lblTotalVarios" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 flex flex-just-center">
                                            <asp:Label ID="Label43" runat="server" Text="TOTAL RECAUDACIÓN" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center">
                                            <asp:Label ID="lblTotalRecaudacion" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            <asp:Button ID="btnConfirmar" Visible="false" runat="server" Text="Confirmar" CssClass="col-10" OnClick="btnConfirmar_Click" />
                                        </div>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
            <div class="col-10 flex flex-wrap">
                <div class="col-2">
                    <label class="checkbox">
                        <input type="checkbox" class="txt-small" id="useDefaultPrinter" checked="checked" /><strong>Impresora por defecto</strong>
                    </label>
                </div>
                <div id="loadPrinters" class="col-2">
                    <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />
                </div>
                <div class="col-4">
                    <div id="installedPrinters" style="visibility: hidden">
                        <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                        <select name="installedPrinterName" id="installedPrinterName"></select>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap flex-just-s-between" style="display: none">
                <asp:Label ID="lblTraceSW" runat="server"></asp:Label>
                <asp:Label ID="lblTokenData" runat="server"></asp:Label>
                <asp:Label ID="lblAbaAdquiriente" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTerminalEmp" runat="server"></asp:Label>
                <asp:Label ID="lblOperador" runat="server"></asp:Label>
                <asp:Label ID="lblSbdPassword" runat="server"></asp:Label>
                <asp:Label ID="lblSbdUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTransaccionProd" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTransaReverso" runat="server" Text="Label"></asp:Label>
                <asp:Label ID="lblDatoFactura" runat="server"></asp:Label>
                <asp:Label ID="lblXMLDATAOUT" runat="server"></asp:Label>
                <asp:Label ID="lblSecuenciaPagoOUT" runat="server"></asp:Label>
                <asp:Label ID="lblNumRegREGPAG" runat="server" Text="0"></asp:Label>
                <%-- <asp:Label ID="lblCantidadBilletes" CssClass="txt-small bold" runat="server" Visible="false"></asp:Label>--%>
                <asp:Label ID="lblCodigoProductoTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTrasaccionTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoConceptoTN" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroCuentaDeposito" runat="server"></asp:Label>
                <asp:Label ID="lblCedulaRUCEMP" runat="server"></asp:Label>
                <asp:Label ID="lblTipoRecaudacion" runat="server"></asp:Label>
                <asp:Label ID="lblTipoServicioBancario" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoProductoReversoTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTransaReversoTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoConceptoReversoTN" runat="server"></asp:Label>
                <asp:Label ID="lblTimeOUT" runat="server"></asp:Label>
            </div>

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
                                <asp:GridView ID="grdBilletes" runat="server" AutoGenerateColumns="False" CssClass="table col-10" GridLines="None"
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
                                    <asp:Label ID="Label99" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label101" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="Label102" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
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
                                    <asp:Label ID="Label103" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label104" runat="server" Text="Total : "></asp:Label>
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

                            <div class="col-10 flex flex-just-center">
                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <input id="btnCancelIB" type="button" style="display: none;" />
                                <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="auto-style41" />
                            </div>

                            <div class="col-10 flex flex-just-end">
                                <asp:Label ID="lblValorDesgloseSeries" CssClass="txt-small bold" Style="margin-right: 5px;" Visible="true" runat="server"></asp:Label>
                                <asp:Label ID="Label30" CssClass="txt-small bold" runat="server" Visible="false"></asp:Label>
                            </div>
                            <div>
                                <asp:Label ID="lblCantidadBilletes" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblCantidadBilletes50" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie" CancelControlID="btnCancelIB"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
