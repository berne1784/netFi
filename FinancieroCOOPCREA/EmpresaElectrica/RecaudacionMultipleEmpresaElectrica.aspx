<%@ Page Language="C#" Title="Recaudacion Multiple Empresa Electrica" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="RecaudacionMultipleEmpresaElectrica.aspx.cs" Inherits="EmpresaElectrica_CobroMultipleEmpresaElectrica" UICulture="es" Culture="es-MX" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function cancelIB() {
            window.parent.document.getElementById('btnCancelIB').click();
        }

        function cancelD() {
            window.parent.document.getElementById('btnCancelDESGLOSE').click();
        }

        function cancelPB() {
            window.parent.document.getElementById('btnOkpnlBuscar').click();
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
            var MontoPagar = 0;
            var ValRecibido = 0;
            var sCambio = 0;
            if (document.getElementById('<%=txtMontoPagar.ClientID %>') != null) {
                document.getElementById('<%=txtMontoPagar.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value;

                if (document.getElementById('<%=txtValorRecibido.ClientID %>').value != '') {
                    MontoPagar = document.getElementById('<%=TotalTotal.ClientID %>').value;
                    ValRecibido = document.getElementById('<%=txtValorRecibido.ClientID %>').value
                    sCambio = parseFloat(ValRecibido) - parseFloat(MontoPagar);

                    document.getElementById('<%=txtCambio.ClientID %>').value = roundToTwo(sCambio);
                }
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

        function roundToTwo(num) {
            return +(Math.round(num + "e+2") + "e-2");
        }


        function CalcularCambio() {
            __doPostBack("<%= btnValorCambio.UniqueID %>", "");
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

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }


    </script>

    <style type="text/css">
        .EstiloCajaTextos {
            font-weight: bold;
            Font-Size: 12pt;
            color: #000066;
            background: #FFFF66;
        }

        .EstiloLabel1 {
            Font-Size: 13pt;
            color: #000066;
            font-weight: bold;
        }

        .EstiloLabel2 {
            Font-Size: 15pt;
            color: green;
            font-weight: bold;
        }

        .EstiloLabelDet1 {
            Font-Size: 10pt;
            color: #000066;
            font-weight: bold;
        }

        .EstiloLabel2Det2 {
            Font-Size: 11pt;
            color: green;
            font-weight: bold;
        }

        .EstiloLabelDet3 {
            color: #000066;
            font-weight: bold;
        }

        .EstiloLabel2Det3 {
            color: green;
            font-weight: bold;
        }

        .auto-style40 {
            width: 258px;
        }

        .auto-style41 {
            height: 25px;
        }

        .EstiloCajaTxtNumeros {
            text-align: right;
            font-weight: bold;
            Font-Size: 12pt;
            color: #000066;
            background: #FFFF66;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop =
                    document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" AsyncPostBackTimeout="36000">
        <ContentTemplate>

            <div id='Print' style="display: none;">
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </div>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            
            <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox5" runat="server" />

            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox4" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox5" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox6" runat="server" />

            <uc2:SINOMessageBox ID="SINOMessageBox7" runat="server" />

            <uc2:SINOMessageBox ID="SINOMessageBox8" runat="server" />

            <%--Contenedor principal --%>
            <div class="col-10 flex flex-wrap">
                <%--Cabecera--%>
                <div class="caja col-10 flex flex-just-s-between">
                    <div class="flex flex-just-start">
                        <asp:Label ID="Label1" CssClass="txt-medium bold" runat="server" Text="Fecha: "></asp:Label>
                        <asp:Label ID="lblFechaActual" runat="server" Style="margin-left: 5px; color: #000066;" CssClass="txt-medium bold"></asp:Label>
                    </div>
                    <div class="flex flex-just-start">
                        <asp:Label ID="Label2" CssClass="txt-medium bold" runat="server" Text="Codigo de Caja: "></asp:Label>
                        <asp:Label ID="lblCodCaja" runat="server" Style="margin-left: 5px; color: #000066;" CssClass="txt-medium bold"></asp:Label>
                    </div>
                    <div class="flex flex-just-start">
                        <asp:Label ID="Label3" runat="server" CssClass="txt-medium bold" Text="Código de la Empresa Eléctrica: "></asp:Label>
                        <asp:Label ID="lblCodEmpresa" runat="server" Style="margin-left: 5px; color: #000066;" CssClass="txt-medium bold"></asp:Label>
                    </div>
                </div>

                <%--Busqueda--%>
                <div class="col-10 flex flex-wrap">
                    <div class="caja col-5 flex flex-wrap" style="padding-top: 10px;">
                        <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                            <h3 class="bold" style="color: #000066;">Tipo de Recaudación</h3>
                        </div>
                        <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                            <asp:RadioButtonList ID="rblTipoRecaudacion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblTipoRecaudacion_SelectedIndexChanged" RepeatDirection="Horizontal" Width="400px">
                                <asp:ListItem Selected="True" Value="RN">Recaudación Normal</asp:ListItem>
                                <asp:ListItem Value="RM">Recaudación Multiple</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-10 flex flex-just-start">
                            <div class="col-3">
                                <asp:Label ID="Label4" CssClass="txt-small bold" Style="margin-right: 5px;" runat="server" Text="Cod. Cli./Cuenta Contrato"></asp:Label>
                            </div>
                            <div class="col-3 flex flex-wrap" style="margin-right: 5px; max-height: 40px;">
                                <div class="col-10">
                                    <asp:TextBox ID="txtCuentaContrato" runat="server" Font-Bold="True" Width="130px" AutoPostBack="True" OnTextChanged="txtCuentaContrato_TextChanged" CssClass="EstiloCajaTextos"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtCuentaContrato_FilteredTextBoxExtender" runat="server" TargetControlID="txtCuentaContrato" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                                <div class="col-10">
                                    <asp:Label ID="lblSMSNumContrato" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-3">
                                <asp:Button ID="btnRecuperarDatos" runat="server" Text="BUSCAR" OnClick="btnRecuperarDatos_Click" Style="max-height: 27px; width: 150px; margin-right: 5px;" />
                            </div>
                        </div>
                    </div>
                    <div class="caja col-5 flex flex-wrap" style="padding-top: 10px;">
                        <div id="pnldatosIndividual" runat="server" class="col-10 flex flex-wrap">
                            <div id="tabDatos" class="col-10 flex flex-wrap">
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-4 flex flex-just-start" style="margin-left: 10%;">
                                        <asp:Label ID="Label25" runat="server" CssClass="txt-medium bold" Text="Nombre: "></asp:Label>
                                    </div>
                                    <div class="col-5 flex flex-just-start">
                                        <asp:Label ID="lblNombre" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-4 flex flex-just-start" style="margin-left: 10%;">
                                        <asp:Label ID="Label26" runat="server" CssClass="txt-medium bold" Text="Cuenta Contrato: "></asp:Label>
                                    </div>
                                    <div class="col-5 flex flex-just-start">
                                        <asp:Label ID="lblNumContrato" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-4 flex flex-just-start" style="margin-left: 10%;">
                                        <asp:Label ID="Label5" runat="server" Text="Monto Total de Partidas Abiertas" CssClass="txt-small bold"></asp:Label>
                                    </div>
                                    <div class="col-5 flex flex-just-start">
                                        <asp:Label ID="lblMonTotPartAbiertas" runat="server" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-4 flex flex-just-start" style="margin-left: 10%;">
                                        <asp:Label ID="Label6" runat="server" Text="Monto Total de Partidas Abiertas Vencidas" CssClass="txt-small bold" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-5 flex flex-just-start">
                                        <asp:Label ID="lblMonTotPartAbierVen" runat="server" Font-Size="12pt" ForeColor="#000066" Visible="False"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-4 flex flex-just-start" style="margin-left: 10%;">
                                        <asp:Label ID="lblEtiComiCoop" runat="server" Text="COMISION" CssClass="txt-medium bold"></asp:Label>
                                    </div>
                                    <div class="col-5 flex flex-just-start">
                                        <asp:Label ID="lblValorPor" runat="server" CssClass="txt-medium bold" ForeColor="#000066"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-4 flex flex-just-start" style="margin-left: 10%;">
                                        <asp:Label ID="lblTotPagarComi" runat="server" Text="TOTAL A PAGAR: " CssClass="txt-medium bold"></asp:Label>
                                    </div>
                                    <div class="col-5 flex flex-just-start">
                                        <asp:Label ID="lblTotPagar" runat="server" ForeColor="Green" CssClass="txt-medium bold"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <asp:Button ID="btnDesgloseEmpElec" runat="server" Text="DETALLE ULTIMA FACTURA" Height="35px" Width="190px" OnClick="btnDesgloseEmpElec_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <%--Panel de Datos Multiple--%>
                <asp:Panel ID="pnlDatosMultiple" runat="server" Style="max-height: 250px;" class="caja col-10 flex flex-wrap">
                    <div class="col-10 tablaFija" style="max-height: 200px; overflow: auto;">
                        <asp:GridView ID="grdInfoSocio" runat="server" AutoGenerateColumns="False" OnRowCommand="grdInfoSocio_RowCommand"
                            CssClass="table col-10"
                            GridLines="None"
                            Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Nombre">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta.<br>Contrato">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaContratoGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONTRATO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.I./RUC Bene.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaBeneficiarioGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CEDULA_BENEFICIARIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom.Beneficiario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreBeneficiarioGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_BENEFICIARIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Soc.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEsSocioGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOCIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Telefono">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTelefonoGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TELEFONO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="E-mail">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmailGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"E_MAIL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom.Reali.<br>Tran.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreRealizaTransaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_REALIZA_TRANSA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ced.Reali.<br>Tran.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaRealizaTransaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CEDULA_REALIZA_TRANSA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot.Planilla">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoTotalPartidaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_TOT_PART_ABIERTAS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Comi.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblComisionGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COMISION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TOTAL">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalPagarGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="MONTO A PAGAR">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMontoPagarGRDINFOSO" Width="60px" AutoPostBack="true" OnTextChanged="txtMontoPagarGRDINFOSO_TextChanged" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_PAGAR") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtObservacionesGRDINFOSO" Width="100px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PartyRef" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPartyRefGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CLIENTE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta Activa" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaActivaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUENTA_ACTIVA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Medidor" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroMedidorGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_MEDIDOR") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dir.Servicio" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDireccionServicioGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIRECCION_SERVICIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dir.Distri.Caton" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDireccionDistriCantonGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIR_DISTRITO_CANTON") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Val.Consumo KWH" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValConsumoKWHGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VAL_CONSUMO_KWH") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Lectura Actual" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLecturaActualGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"LECTURA_ACTUAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cliente Horario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblClienteHorarioGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CLIENTE_HORARIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Meses Pedientes" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMesesPedientesGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MESES_PENDIENTES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Energia" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoEnergiaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_ENERGIA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Subsidios" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoSubsidiosGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_SUBSIDIOS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Comercializacion" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoComercializacionGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_COMERCIALIZACION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Alumbrado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoAlumbradoGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_ALUMBRADO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot.Ser.Elec.Alum.Pub" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotSerElectAlumPubGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOT_SER_ELEC_ALUM_PUB") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot.Pendientes" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotPedientesGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_PENDIENTES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Bomberos" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoBomberosGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_BOMBEROS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Basura" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoBasuraGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_BASURA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot.Terceros" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalTercerosGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_TERCEROS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot.Electricidad" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalElectricidadGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_ELECTRICIDAD") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot.Pagar" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalPagarDetGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_PAGAR") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto.Conccion.Elec." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoCoccionElectricaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_COCCION_ELECTRICA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto.Calenta.Agua." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoCalentamientoAguaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_CALENTAMIENTO_AGUA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Tarifa Elec." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoTarifaElectricaGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_TARIFA_ELECTRICA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto Tarifa Dignidad" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoTarifaDignidadGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_TARIFA_DIGNIDAD") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Movi." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lbCodigoMovimientoGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOVIMIENTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="V.D.P" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbValorDespuesPagoGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_DESPUES_PAGO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Mes.Pend." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbMesesPendientesGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MES_PENDIENTE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ESTADO" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lbEstadoTransaccionGRDINFOSO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_TRANSACCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Identificacion" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoIdentificacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_IDENTIFICACION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ex.Comi." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExclusionComisionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"EXCLUSION_COMISION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Edit" />
                                <asp:ButtonField CommandName="eliminar" Text="Delete">
                                    <ItemStyle ForeColor="Red" />
                                </asp:ButtonField>

                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="col-10 flex flex-just-center">
                        <asp:Button ID="btnImprimirMultiple" OnClientClick="this.disabled = true" UseSubmitBehavior="False" runat="server" Text="IMPRIMIR" OnClick="btnImprimirMultiple_Click" />
                    </div>
                </asp:Panel>

                <%--Labels--%>
                <div class="caja col-10 flex flex-just-s-between" style="display: none;">
                    <asp:Label ID="lblCodProIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodTransaIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConceptoIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodProRevIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodTransaRevIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConcepRevIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblNumCuentaIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblID" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblTipValPor" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblPartyRef" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblTipoProceso" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblErrorWS" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblMontoPagaIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConcepIngreIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblMensajeAC" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodOifIntCodCajaInt" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblNumGruSec" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblPid" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodPais" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblItemText" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblMesPagoDet" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodTransaOTComi" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodOTTransaComi" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodOtConcepComi" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblAuxValorComision" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblTotalComisiones" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblMensajeEM" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblMontoaPagar" runat="server" Visible="false"></asp:Label>

                    <asp:Label ID="lblPorcetejePago" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblTipoPago" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblExclusionComision" runat="server" Visible="false"></asp:Label>
                </div>

                <%--Tab Panels--%>
                <div class="caja col-10">
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0"
                        Style="min-height: 350px; height: auto; overflow: hidden;"
                        CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                            <HeaderTemplate>PAGOS</HeaderTemplate>
                            <ContentTemplate>

                                <div class="col-10 flex flex-wrap">
                                    <div class="caja col-5 flex flex-wrap">
                                        <div id="PnlEfectivo" class="col-10 flex flex-wrap" runat="server">
                                            <div class="col-10 flex flex-just-center">
                                                <h3 style="color: #000066;">Tipo de Pago</h3>
                                            </div>
                                            <div class="col-10 flex flex-just-s-around">
                                                <div>
                                                    <asp:RadioButton ID="rblPagoEfectivo" runat="server" AutoPostBack="True" Text="Pago en Efectivo" Checked="True" OnCheckedChanged="rblPagoEfectivo_CheckedChanged" /></td>
                                                </div>
                                                <div>
                                                    <asp:RadioButton ID="rblPagoCheque" runat="server" Text="Pago en Cheque" AutoPostBack="True" OnCheckedChanged="rblPagoCheque_CheckedChanged" /></td>
                                                </div>
                                            </div>
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; padding-bottom: 5px; margin-bottom: 15px;"></div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label8" runat="server" CssClass="col-2" Text="ID GRUPO: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtGrupOffiInternaCajaInt" runat="server" CssClass="EstiloCajaTextos" Width="65px" Enabled="False"></asp:TextBox>
                                                        <asp:Label ID="Label15" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                                        <asp:TextBox ID="txtFecAgruPagos" runat="server" CssClass="EstiloCajaTextos" Width="85px" Enabled="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtNumGrup" runat="server" CssClass="EstiloCajaTextos" Width="35px" Enabled="False"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label9" runat="server" CssClass="col-2" Text="ID TRANSACCIÓN: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtPid" runat="server" CssClass="EstiloCajaTextos" Width="45px" Enabled="False"></asp:TextBox>
                                                        <asp:Label ID="Label16" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                                        <asp:TextBox ID="txtOffiIntTransaCajInt" runat="server" CssClass="EstiloCajaTextos" Width="65px" Enabled="False"></asp:TextBox>
                                                        <asp:Label ID="Label17" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                                        <asp:TextBox ID="txtIDFechaTransa" runat="server" CssClass="EstiloCajaTextos" Width="95px" Enabled="False"></asp:TextBox>
                                                        <asp:Label ID="Label18" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                                        <asp:TextBox ID="txtNumPagoTransa" runat="server" CssClass="EstiloCajaTextos" Width="130px" AutoPostBack="True" OnTextChanged="txtNumPagoTransa_TextChanged"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label10" CssClass="col-2" runat="server" Text="MONTO A PAGAR: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtMontoPagar" runat="server" TabIndex="5" CssClass="EstiloCajaTxtNumeros" Width="90px" Enabled="False"></asp:TextBox><asp:Button ID="LinkButton1"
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
                                                            ControlToValidate="txtMontoPagar" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label83" runat="server" CssClass="col-2" Text="VALOR RECIBIDO: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtValorRecibido" runat="server" OnBlur="CalcularCambio();" CssClass="EstiloCajaTxtNumeros" Width="90px"></asp:TextBox>
                                                        <asp:Button ID="btnValorCambio" runat="server" Text="Button" OnClick="btnValorCambio_Click" style="display:none" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label29" runat="server" CssClass="col-2" Text="CAMBIO: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCambio" runat="server" CssClass="EstiloCajaTxtNumeros" Width="90px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label27" runat="server" CssClass="col-2" Text="OBSERVACIONES:"></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtObsPagoEfec" runat="server" CssClass="EstiloCajaTextos" Style="max-height: 90px; max-width: 320px;" Height="90px" TextMode="MultiLine" Width="320px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center">
                                                <asp:Button ID="BtnNuevo" runat="server" Text="NUEVO" CssClass="botonesFormularios" Height="35px" OnClick="BtnNuevo_Click" Width="150px" />
                                                <asp:Button ID="btnSavePagoEfectivo" runat="server" Text="REALIZAR PAGO" Style="margin-right: 20px; margin-left: 20px;" Height="35px" Width="150px" OnClick="btnSavePagoEfectivo_Click" OnClientClick="this.disabled = true" UseSubmitBehavior="False" />
                                                <asp:Button ID="btnRegistrarBilletes" runat="server" Text="Reg.Billetes Denominacion" Height="35px" Width="140px" OnClick="btnRegistrarBilletes_Click" />
                                                <asp:Button ID="btnAnulaPago" runat="server" Text="ANULAR PAGO" CssClass="botonesFormularios" OnClick="btnAnulaPago_Click" Height="35px" Width="150px" OnClientClick="this.disabled = true" UseSubmitBehavior="False" />
                                            </div>

                                            <%--Labels mensajes --%>
                                            <div class="col-10">
                                                <asp:Label ID="lblTipoPagoImp" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblSecuencia" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumTransaInt" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumTransa" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblMSGErrorCoop" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblCodSMS" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblMensajeCoop" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblFechaPago" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblCodBancoCOOP" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblSaldoPenImprime" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div id="PnlCheque" class="col-10 flex flex-wrap" style="margin: 5px 0;" runat="server">
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label11" CssClass="col-2" runat="server" Text="NUM. CHEQUE: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtIdCheque" runat="server" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label12" CssClass="col-2" runat="server" Text="NOMBRE  BANCO: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCodBanco" runat="server" CssClass="EstiloCajaTextos" Width="75px"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlBancos" runat="server" AutoPostBack="True" Font-Bold="True" Font-Size="12pt" OnSelectedIndexChanged="ddlBancos_SelectedIndexChanged" BackColor="#FFFF66" ForeColor="#000066" Width="250px"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label13" CssClass="col-2" runat="server" Text="CUENTA BANCO: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtIdInterBanco" runat="server" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label14" runat="server" CssClass="col-2" Text="COD. PAIS BANCO: "></asp:Label>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCodigoPais" runat="server" CssClass="EstiloCajaTextos" Enabled="False" Width="35px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-center">
                                                <asp:Button ID="btnNuevoCheque" runat="server" Text="NUEVO" Style="margin-right: 10px;" CssClass="botonesFormularios" Height="35px" OnClick="BtnNuevo_Click" Width="150px" />
                                                <asp:Button ID="btnSavePagoCheque" runat="server" Style="margin-left: 10px;" Text="REALIZAR PAGO" CssClass="botonesFormularios" Height="35px" OnClick="btnSavePagoCheque_Click" Width="150px" OnClientClick="this.disabled = true" UseSubmitBehavior="False" />
                                                <asp:Button ID="btnAnulaPagoCheque" runat="server" CssClass="botonesFormularios" Height="35px" OnClick="btnAnulaPagoCheque_Click" Text="ANULAR PAGO" Width="150px" OnClientClick="this.disabled = true" UseSubmitBehavior="False" />
                                            </div>
                                        </div>
                                        <div id="Panel2" class="col-10 flex flex-wrap" style="margin-top: 5px;" runat="server">
                                            <div class="col-10 flex flex-just-center">
                                                <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" CssClass="botonesFormularios" Height="35px" OnClick="btnBuscar_Click" Width="150px" />
                                            </div>
                                            <div class="col-10 flex flex-just-start">
                                                <asp:Button ID="btnImprimir" runat="server" Text="IMPRIMIR" CssClass="botonesFormularios" Height="35px" OnClick="btnImprimir_Click" Width="150px" />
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
                                    <div class="caja col-5 flex flex-wrap">
                                        <h3 style="color: #000066;">Datos del Beneficiario del Servicio</h3>
                                        <div class="col-10">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">TIPO IDENTIFICACIóN</label>
                                                <div class="col-7">
                                                    <asp:DropDownList ID="ddlTipoIdentificacion" runat="server" AutoPostBack="True"  OnSelectedIndexChanged="ddlTipoIdentificacion_SelectedIndexChanged" BackColor="#FFFF66" Font-Bold="True" Font-Size="12pt" ForeColor="#000066" Style="margin-left: 1px">
                                                        <asp:ListItem Value="05">CEDULA</asp:ListItem>
                                                        <asp:ListItem Value="04">RUC</asp:ListItem>
                                                        <asp:ListItem Value="06">PASAPORTE</asp:ListItem>
                                                        <asp:ListItem Value="07">CONSUMIDOR FINAL</asp:ListItem>
                                                        <asp:ListItem Value="08">ID EXTERIOR</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap" style="margin-top:10px">
                                                <label class="col-3">CÉDULA/RUC</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtcedulaSocio" runat="server" CssClass="EstiloCajaTextos" AutoPostBack="True" OnTextChanged="txtcedulaSocio_TextChanged" Width="145px"></asp:TextBox>
                                                    <asp:CheckBox ID="chkConsumidorFinal" runat="server" AutoPostBack="True" Text="Consumidor Final: " TextAlign="Left" Visible="false"/>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">NOMBRES:</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtNomBeneficiario" runat="server" CssClass="EstiloCajaTextos" Width="330px"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">CÓDIGO SOCIO:</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodSocioBene" runat="server" CssClass="EstiloCajaTextos" placeholder="0" Width="100px"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCodSocioBene_FilteredTextBoxExtender1" runat="server" TargetControlID="txtCodSocioBene" FilterType="Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">SOCIO:</label>
                                                <div class="col-7">
                                                    <asp:DropDownList ID="ddlSocio" runat="server" AutoPostBack="True" BackColor="#FFFF66" Font-Bold="True" Font-Size="12pt" ForeColor="#000066" Style="margin-left: 1px" OnSelectedIndexChanged="ddlSocio_SelectedIndexChanged">
                                                        <asp:ListItem Value="0">Seleccionar</asp:ListItem>
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>

                                                    <asp:DropDownList ID="ddlPorcentajeIVA" runat="server" AutoPostBack="True" BackColor="#FFFF66" Enabled="False" Font-Bold="True" Font-Size="12pt" ForeColor="#000066">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">TELÉFONO:</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtTelefonoSocio" runat="server" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">E-MAIL</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtEmailBeneficiario" runat="server" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10 flex flex-just-center">
                                                <asp:Label ID="lblMenCoop" runat="server" Visible="False"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-just-center">
                                                <asp:Label ID="lblNewReg" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10" style="border-bottom: solid 1px #c2c2c2; padding-bottom: 5px;"></div>
                                        <div class="col-10 flex flex-just-center">
                                            <h4 style="color: #000066;">Persona que Realiza la Transacción</h4>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">Nombre:</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtNombreRealizaTransa" runat="server" Width="215px" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-10 flex flex-wrap">
                                                <label class="col-3">Cédula:</label>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCedulaPersonaRealzaTransa" runat="server" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-center">
                                            <asp:Button ID="btnAgregar" runat="server" Text="AGREGAR" CssClass="botonesFormularios" Height="30px" OnClick="btnAgregar_Click" Width="100px" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                            <HeaderTemplate>ANULACIÓN DEL PAGO</HeaderTemplate>
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <h3 class="col-10 bold" style="color: #000066; border-bottom: 1px solid #c2c2c2; margin-bottom: 10px;">LISTA DE TRANSACCIONES REALIZADAS</h3>
                                    <div id="Panel1" runat="server" class="col-10 tablaFija" style="max-height: 300px; overflow: auto;">
                                        <asp:GridView ID="grdTransaccionesAnula" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha Realizado Ninguna Transaccion en el día... " OnRowCommand="grdTransaccionesAnula_RowCommand"
                                            CssClass="table col-10"
                                            GridLines="None"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod.Contrato">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodContratoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONTRATO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cod.IP" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodIPGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_IP") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorRealGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_REAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Pagado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Valor Comision">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorComisionGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_COMISION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cod.Usu.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodUsuarioGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cod.Suc.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodSucursalGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cod.Agen.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodAgenciaGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Forma Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFormaPagoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FORMA_PAGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="ID.Transa.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodTransaIPGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION_IP") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cod.Movi.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodMoviTransaGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOVIMIENTO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Cheque">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumChequeGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CHEQUE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Banco">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodBancoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_BANCO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Cta.Banco">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumCtaBancoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUM_CTA_BANCO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Pais.Banco" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodPaisBancoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COD_PAIS_BANCO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="OBS" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID Bene." Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdBeneficiarioGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ID_BENEFICIARIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Bene.Nom" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomBeneficiarioGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES_BENEFICIARIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Socio" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodSocioBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Socio" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSocioBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOCIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Telef.Bene." Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTelefonoBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TELEFONO_BENEFICIARIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Email Bene." Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEmailBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"EMAIL_BENEFICIARIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Transa.Comi">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodTransaOTComiGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COD_TRANSA_OT_COMISION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar"></asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <asp:Label ID="lblBanAnula" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodMovimiento" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodProdRevComi" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodTransaReverComi" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodConcepReverComi" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel2">
                            <HeaderTemplate>CIERRE DE CAJA</HeaderTemplate>
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 flex flex-just-center">
                                        <div class="caja col-6 flex flex-wrap">
                                            <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label28" CssClass="col-2 txt-small bold" runat="server" Text="TOTAL RECAUDADO:"></asp:Label>
                                                    <asp:Label ID="lblTotRecauda" runat="server" CssClass="txt-small bold col-7" Style="color: #000066;"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label24" CssClass="col-2 txt-small bold" runat="server" Text="MONTO: "></asp:Label>
                                                    <asp:TextBox ID="txtMontoCierre" runat="server" CssClass="EstiloCajaTextos col-7" Width="90px"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                                <asp:Button ID="btnCerrarCaja" runat="server" Text="CERRAR CAJA" CssClass="botonesGrandesFormularios" Height="35px" OnClick="btnCerrarCaja_Click" />
                                            </div>
                                            <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                                <asp:Button ID="btnGenerarTransacciones" runat="server" CssClass="botonesGrandesFormularios" Height="35px" Text="GENERAR TRANSACCIONES" OnClick="btnGenerarTransacciones_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel2">
                            <HeaderTemplate>ANULACIÓN DEL CIERRE DE CAJA</HeaderTemplate>
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 flex flex-just-center">
                                        <div class="caja col-6 flex flex-wrap">
                                            <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label19" CssClass="col-2 txt-small bold" runat="server" Text="MONTO: "></asp:Label>
                                                    <asp:TextBox ID="txtMontoAnulaCierreCaja" runat="server" CssClass="EstiloCajaTextos col-7" Width="90px"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                                <asp:Button ID="btnMonAnuCierreCaja" runat="server" Text="ANULAR CIERRE CAJA" CssClass="botonesGrandesFormularios" OnClick="btnMonAnuCierreCaja_Click" Height="35px" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel5">
                            <HeaderTemplate>AJUSTES</HeaderTemplate>
                            <ContentTemplate>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="caja col-6 flex flex-just-center">
                                                <div class="flex flex-wrap">
                                                    <div class="col-10 flex flex-just-start" style="margin-bottom: 5px;">
                                                        <div class="col-10 flex flex-wrap">
                                                            <asp:Label ID="Label20" CssClass="col-2 txt-small bold" runat="server" Text="Seleccionar Archivo: "></asp:Label>
                                                            <asp:FileUpload ID="fupArchivo" runat="server" />
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-just-center">
                                                        <asp:Button ID="btnGenArchivo" runat="server" Text="Generar Archivo" CssClass="botonesFormularios" Style="max-height: 35px;" Height="35px" OnClick="btnGenArchivo_Click" Width="150px" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnGenArchivo" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>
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


            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" class="modal-container col-5">
                    <div class="modal-header" id="Div3">
                        <div>
                            <h2>BUSQUEDA DE CESIÓN</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelPB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content" style="min-height: 300px;">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <label class="txt-small bold" style="margin-right: 7px;">Fecha Inicio: </label>
                                <asp:TextBox ID="txtFechaInicio" runat="server" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server"
                                    Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3"
                                    TargetControlID="txtFechaInicio">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />

                                <asp:ImageButton ID="imgProcesar" runat="server" style="margin-left: 10px;" Height="27px" ImageUrl="~/Images/reload.jpg" OnClick="imgProcesar_Click" Width="26px" />
                            </div>
                            <div class="col-10 flex flex-wrap">
                                <label class="txt-small bold" style="margin-right: 10px;">Fecha Final: </label>
                                <asp:TextBox ID="txtFechaFinal" runat="server" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server"
                                    Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image4"
                                    TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image4" runat="server"
                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>

                            <div class="col-10" style="margin-top: 10px;">
                                <div style="overflow: auto; max-height: 130px" class="tablaFija">
                                    <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" OnRowCommand="grdBusqueda_RowCommand" Width="100%" EmptyDataText="No hay Datos..."
                                        CssClass="table col-10"
                                        GridLines="None"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Contrato">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodContratoBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONTRATO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Usu." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodUsuarioBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Forma Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFormaPagoBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FORMA_PAGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ID.Transa.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodTransaBUSIPGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION_IP") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Movi.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodMoviTransaBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOVIMIENTO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="OBS" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Cheque">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumChequeBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CHEQUE") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Banco">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodBancoBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_BANCO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Cta.Banco">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumCtaBancoBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUM_CTA_BANCO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Pais.Banco" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodPaisBancoBUSGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COD_PAIS_BANCO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                        </Columns>                                        
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-end">
                                <input id="btnOkpnlBuscar" value="Cancelar" type="button" style="display: none;" class="botonesFormularios" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlDesgloseEmpresaElectrica" CssClass="modal" runat="server">
                <div id="DivEmpElec" class="modal-container col-7">
                    <div class="modal-header" id="Div2EmpElec">
                        <div>
                            <h2>DESGLOSE</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelD();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10">
                                <input id="btnCancelDESGLOSE" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                            </div>

                            <h3 class="col-10 flex flex-just-center bold" style="color: #000066; margin-bottom: 10px;">SUMINISTRO DEL SERVICIO ELÉCTRICO</h3>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-10 flex flex-just-start">
                                    <div class="col-6 flex flex-wrap">
                                        <asp:Label ID="Label70" CssClass="col-3 txt-medium bold" runat="server" Text="Cuenta Activa: "></asp:Label>
                                        <asp:Label ID="lblCuentaActivaEmpElec" CssClass="txt-medium bold" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-start">
                                    <div class="col-6 flex flex-wrap">
                                        <asp:Label ID="Label23" CssClass="col-3 txt-medium bold" runat="server" Text="Direccion Servicio: "></asp:Label>
                                        <asp:Label ID="lblDirServicio" CssClass="txt-medium bold" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-start">
                                    <div class="col-6 flex flex-wrap">
                                        <asp:Label ID="Label30" CssClass="col-3 txt-medium bold" runat="server" Text="Dir. Distrito Cantón: "></asp:Label>
                                        <asp:Label ID="lblDirDistritoCanton" CssClass="txt-medium bold" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-start">
                                    <div class="col-6 flex flex-wrap">
                                        <asp:Label ID="Label36" CssClass="col-3 txt-medium bold" runat="server" Text="Cli. Horario: "></asp:Label>
                                        <asp:Label ID="lblCliHorario" CssClass="txt-medium bold" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                                    <h4 class="bold" style="color: #000066;">LECTURAS</h4>
                                </div>

                                <table class="table col-10" style="margin-bottom: 15px;">
                                    <tr class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <td>

                                            <asp:Label ID="Label21" runat="server" Text="Número de Medidor: "></asp:Label>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label34" runat="server" Text="Lectura Actual: "></asp:Label>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label32" runat="server" Text="Val. Consumo KWH: "></asp:Label>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="lblNumMedidor" runat="server"></asp:Label>

                                        </td>
                                        <td>

                                            <asp:Label ID="lblLecturaActual" runat="server"></asp:Label>

                                        </td>
                                        <td>

                                            <asp:Label ID="lblValConsumoKWH" runat="server"></asp:Label>

                                        </td>
                                    </tr>
                                </table>

                                <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                                    <h4 class="bold" style="color: #000066;">DETALLE DE PAGO</h4>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="caja col-4 flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <h5 class="bold">SERVICIO ELÉCTRICO Y ALUMBRADO</h5>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Meses Pendiente:</label>
                                            <asp:Label ID="lblMesesPendientes" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Monto Energía:</label>
                                            <asp:Label ID="lblMontEnergia" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Monto de Subsidios:</label>
                                            <asp:Label ID="lblMontoSubsidios" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Monto de Comercialización</label>
                                            <asp:Label ID="lblMontoComercializacion" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Monto Alumbrado Público:</label>
                                            <asp:Label ID="lblMontoAlumPub" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label48" runat="server" CssClass="txt-small EstiloLabelDet3 col-8" Text="Tot.  Ser. Elec. y Alum.:"></asp:Label>
                                            <asp:Label ID="lblTotServiElecAlumPub" runat="server" CssClass="EstiloLabel2Det3"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label50" runat="server" CssClass="txt-small EstiloLabelDet3 col-8" Text="Tot. Valores Pendientes: "></asp:Label>
                                            <asp:Label ID="lblTotValPendientes" runat="server" CssClass="EstiloLabel2Det3"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label58" runat="server" CssClass="EstiloLabelDet1 col-8" Text="TOTAL DE LOS RUBROS ELÉCTRICOS:"></asp:Label>
                                            <asp:Label ID="lblTotRubElectricos" runat="server" CssClass="EstiloLabel2Det2"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="caja col-3 flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <h5 class="bold">VALOR DE RECAUDACIÓN POR TERCEROS</h5>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Monto Contri. Bomberos:</label>
                                            <asp:Label ID="lblMontoContriBomberos" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-8">Monto tasa Recolección de Basura:</label>
                                            <asp:Label ID="lblMontoTasaRecoBasura" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-4 EstiloLabelDet1">TOTAL</label>
                                            <asp:Label ID="lblTotValRecuaTerceros" runat="server" CssClass="EstiloLabel2Det2"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="caja col-3 flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <h5 class="bold">SUBSIDIOS DEL ESTADO</h5>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-9">Monto Subsidio Cocción Eléctrica:</label>
                                            <asp:Label ID="lblMontoSubsidiosCocELectrica" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-9">Monto Subsidio Calentamiento de Agua:</label>
                                            <asp:Label ID="lblMontoSubCalenAgua" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-9">Monto Subsidio Tarifa Eléctrica:</label>
                                            <asp:Label ID="lblMontoSubTariElec" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <label class="txt-small col-9">Monto Subsidio Tarifa Dignidad:</label>
                                            <asp:Label ID="lblMontoSubTarifaDignidad" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center">
                                    <div class="flex flex-wrap" style="margin-top: 10px">
                                        <asp:Label ID="Label60" runat="server" CssClass="EstiloLabelDet1 txt-medium" Style="margin-right: 5px;" Text="Total (Rubros Electricos + Terceros + Comision): "></asp:Label>
                                        <asp:Label ID="lblTotPagarRubElecTerceros" runat="server" CssClass="EstiloLabel2"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-end">
                                <input id="btnDesglose" value="Cancelar" type="button" class="btn" />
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
                                    <asp:Label ID="Label7" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label22" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="Label31" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel3" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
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
                                    <asp:Label ID="Label33" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label35" runat="server" Text="Total : "></asp:Label>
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
                                <asp:Label ID="lblCantidadBilletes" CssClass="txt-small bold" runat="server" Visible="false"></asp:Label>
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

            <asp:LinkButton ID="LinkButton3" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton3"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnDesglose" CancelControlID="btnCancelDESGLOSE"
                PopupControlID="pnlDesgloseEmpresaElectrica" runat="server">
            </asp:ModalPopupExtender>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
