<%@ Page Title="Solicitud de Crédito" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="TCSolicitudTarjetaCred.aspx.cs" Inherits="TCSolicitudTarjetaCred" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery-1.8.2.js"></script>

    <script language="javascript" type="text/javascript">
        //document.onkeypress = KeyPressed;

        //function KeyPressed(e) {
        //    var tecla = ((window.event) ? event.keyCode : e.keyCode);
        //    if (tecla == 9) {
        //        NewFila();
        //    }
        //}

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function SeleccionarCuenta() {
            var id = document.querySelector("#MainContent_txtIDCuenta").value;
            var element = document.querySelector(`#${id}`);
            element.checked = true;

            CheckOtherIsCheckedByGVID(element);
        }

        function CheckOtherIsCheckedByGVID(spanChk) {
            document.querySelector("#MainContent_txtIDCuenta").value = spanChk.id;
            console.log(spanChk.id);
            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdDetalleCuentas.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNroSocio.ClientID %>').value != '')
                __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
            else {
                document.getElementById('<%=txtNroSocio.ClientID %>').value = "";
                document.getElementById('<%=txtNorIdentificacion.ClientID %>').value = "Cuenta no Existe";
                document.getElementById('<%=txtNombreSocio.ClientID %>').value = "";
                document.getElementById('<%=Panel4.ClientID %>').style.display = "none";
            }
        }

        function CargarDatosCatSolSocio() {
            if (document.getElementById('<%=txtCantSolSocio.ClientID %>').value != '') {
                __doPostBack("<%=cmbCantSolicitadaSocio.UniqueID %>", "");
                //CargarDatosConfParametros();
            }
            else {
                document.getElementById('<%=txtCantSolSocio.ClientID %>').value = "";
                document.getElementById('<%=Panel2.ClientID %>').style.display = "none";
                document.getElementById('<%=Panel3.ClientID %>').style.display = "none";
            }
        }

        function CargarDatosConfParametros() {
            if (document.getElementById('<%=txtPlazoMeses.ClientID %>').value != '')
                __doPostBack("<%=cmbSacaConfiguracion.UniqueID %>", "");
            else {
                document.getElementById('<%=txtPlazoMeses.ClientID %>').value = "";
                document.getElementById('<%=Panel3.ClientID %>').style.display = "none";
            }
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = "";
            __doPostBack("<%=cmdBuscarSocio.UniqueID %>", "");
        }

        function NewFila() {
            SeleccionarCuenta();
            __doPostBack("<%= cmdNewNegociacion.UniqueID %>", "");
        }

        function SumaVentasMensuales() {
            __doPostBack("<%= btnCalculaVentas.UniqueID %>", "");
        }

        function NewExpanseOkay1() {
            __doPostBack("<%= cmdRefrescar.UniqueID %>", "");
        }

        function Cancelar1() {
        }

        function NewExpanseOkay2() {
            __doPostBack("<%= cmdRefrescarInfFinanciera.UniqueID %>", "");
        }

        function Cancelar2() {
        }

        function NewExpanseOkay3() {
            document.getElementById('<%=txtNumCreditoAux.ClientID %>').value = window.parent.document.getElementById('txtNumCreditoOculto').value;
            document.getElementById('<%=txtCodigoProdAux.ClientID %>').value = window.parent.document.getElementById('txtCodigoProdOculto').value;
            document.getElementById('<%=txtCodigoSocioAux.ClientID %>').value = window.parent.document.getElementById('txtCodigoSocioOculto').value;
            __doPostBack("<%= cmdBuscarCredito.UniqueID %>", "");
        }

        function Cancelar3() {
        }

        function NewExpanseOkay4() {
        }

        function Cancelar4() {
            // para cargar la grilla de table amortizacion
            __doPostBack("<%= cmdRefrescaTablaAmortizacion.UniqueID %>", "");
        }

        function concatenar() {
            var col1;
            var col2;
            var col3;
            var totalcol1 = 0;

            var grid = document.getElementById('<%=grdIngresosProduccionEditable.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                col2 = grid.rows[i].cells[4];
                col3 = grid.rows[i].cells[5];
                col4 = grid.rows[i].cells[6];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text" && col2.childNodes[j].type == "text" && col3.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value != "" &&
                            !isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "" &&
                            !isNaN(col3.childNodes[j].value) && col3.childNodes[j].value != "") {
                            col4.childNodes[j].value = Math.round((parseFloat(col3.childNodes[j].value) * parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;
                        }
                        else
                            col4.childNodes[j].value = "";
                    }
                }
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

                alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function cancelBI() {
            window.parent.document.getElementById('btnCancelBI').click();
        }

        function cancelcv() {
            window.parent.document.getElementById('btnCancelCN').click();
        }

        function NewExpanseOkayLN() {

            document.getElementById('<%=txtCodDesGeografico.ClientID %>').value = window.parent.document.getElementById('Hidden11').value;
            __doPostBack("<%= Button11.UniqueID %>", "");
        }

        function CancelarLN() {
        }

        function NuevaPestana() {
            var sNumeroCredito = document.getElementById('<%=txtNumCreditos.ClientID %>').value
            if (sNumeroCredito.length != 0) {
                window.open('InformeVerificacionInSitu.aspx?sNumeroCredito=' + (sNumeroCredito), '_ blank');
            }
            else {
                alert("No se puede verificar la información In Situ debido a que no existe el número de crédito")
            }
        }

        function NuevaPestanaInfoSocio() {
            var sCodigoSocio = document.getElementById('<%=txtNroSocio.ClientID %>').value
            if (sCodigoSocio.length != 0) {
                window.open('../InformacioSocio.aspx?sCodSocio=' + (sCodigoSocio), '_ blank');
            }
            else {
                alert("No se puede verificar la información del socio debido a que no existe el código.")
            }
        }

        function ActualizarEstado() {
            __doPostBack("<%= Button4.UniqueID %>", "");
        }

        function MensajesBandeja() {
            var sObservacionesBandeja = document.getElementById('<%=txtObsBandejaCredito.ClientID %>').value;
            modalBoton('MENSAJE BANDEJA DE CREDITOS', sObservacionesBandeja, 900, 'Aceptar', 'Button4', 'royal-blue');
        }

        function accionarBotones() {
            try {
                ActualizarEstado();
            }
            catch (exB1) { alert(exB1.message); }
            // $('#Button4').click(function () {
            //     ActualizarEstado();
            //});
        }
        function CargarAcordeon() {
            acordeon();
            var acordeonId = getCookie('IdAcordeon');
            $('#' + acordeonId).next('.acordeon-content').show();
        }

        function getCookie(cname) {
            var name = cname + "=";
            var decodedCookie = decodeURIComponent(document.cookie);
            var ca = decodedCookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) == ' ') {
                    c = c.substring(1);
                }
                if (c.indexOf(name) == 0) {
                    return c.substring(name.length, c.length);
                }
            }
            return "";
        }

        $(document).ready(function () {
            var acordeonId = getCookie('IdAcordeon');
            $('#' + acordeonId).next('.acordeon-content').show();
        });


        function activaPasos(sEstadoCredito) {
            if (sEstadoCredito == 'P') {
                $('#P').addClass('activo');
            }

            if (sEstadoCredito == 'T' || sEstadoCredito == 'X') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');

                if (sEstadoCredito == 'X') {
                    $('#T').text("Excepción");
                }
            }

            if (sEstadoCredito == 'R') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
            }

            if (sEstadoCredito == 'A' || sEstadoCredito == 'N') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
                $('#A').addClass('activo');

                if (sEstadoCredito == 'N') {
                    $('#A').text("Negado");
                }
            }

            if (sEstadoCredito == 'L') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
                $('#A').addClass('activo');
                $('#L').addClass('activo');
            }
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function EliminarCookie() {
            document.cookie = 'IdAcordeon=0';
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxLC" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxLCIMP" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxSMS" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxMensajeria" runat="server" />

            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox4" runat="server" />

            <asp:Label ID="lblError" runat="server"></asp:Label>
            <asp:Button ID="Button4" runat="server" Text="Cerrar Mensaje" Style="display: none" OnClick="Button4_Click" />
            <div style="display: none;">
                Observaciones bandeja de credito
            <tr>
                <td></td>
                <td>
                    <asp:TextBox ID="txtObsBandejaCredito" runat="server"></asp:TextBox>
                    <asp:Label ID="Label5" runat="server" Text="Observaciones Bandeja de Credito: " Font-Bold="True" Font-Size="10pt" ForeColor="#000066"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblObsBandejaCredito" runat="server"></asp:Label>
                </td>
            </tr>
            </div>
            <div class="col-10" style="display: none">
                <div>
                    <asp:Label ID="Label1" runat="server" Text="Moneda" Visible="false"></asp:Label><br />
                    <asp:TextBox ID="txtMoneda" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px"></asp:TextBox>
                    <asp:DropDownList ID="cmbMoneda" Visible="false" runat="server" Width="89px" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"
                        AutoPostBack="True" CssClass="configuracionControles">
                    </asp:DropDownList>
                </div>
                <div style="margin-left: 10px">
                    <asp:Label ID="Label2" runat="server" Visible="false" Text="Tipo Cliente"></asp:Label><br />
                    <asp:TextBox ID="txtTipoPersona" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnTextChanged="txtTipoPersona_TextChanged" Width="20px"></asp:TextBox>
                    <asp:DropDownList ID="cmbTipoPersona" Visible="false" runat="server" Width="79px" OnSelectedIndexChanged="cmbTipoPersona_SelectedIndexChanged"
                        AutoPostBack="True" CssClass="configuracionControles">
                    </asp:DropDownList>
                </div>
                <div style="margin-left: 10px">
                    <asp:Label ID="lblMenMoneda" runat="server"></asp:Label>
                    <asp:Label ID="lblMenTipoPersona" runat="server"></asp:Label>
                    <asp:Label ID="lblMenProducto" runat="server"></asp:Label>
                    <asp:Label ID="lblMenTipoCredito" runat="server"></asp:Label>

                    <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblEstCred" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblIS" runat="server" Visible="False"></asp:Label>
                </div>
                <div>
                    <asp:Label ID="Label10" runat="server" Text="Auxiliares" Visible="False"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtNumCreditoAux" runat="server" Width="50px"></asp:TextBox>
                    <asp:TextBox ID="txtCodigoProdAux" runat="server" Width="50px"></asp:TextBox>
                    <asp:TextBox ID="txtCodigoSocioAux" runat="server" Width="50px"></asp:TextBox>
                    <asp:Label ID="lblTieneLicitud" runat="server"></asp:Label>
                    <asp:Label ID="lblSecuenciaLicitud" runat="server"></asp:Label>
                </div>

            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <asp:Label ID="Label23" runat="server" Text="Crédito No:"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNumCreditos" runat="server" ForeColor="#000066" Font-Bold="true" Font-Size="17px" CssClass="col-10 txt-align-center"></asp:TextBox></td>
                        </div>
                    </div>
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <asp:Label ID="Label26" runat="server" Text="No. Carpeta Socio: "></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNumCarpetaDoc" runat="server" CssClass="col-10 txt-align-center"></asp:TextBox></td>
                        </div>
                    </div>
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <asp:Label ID="Label25" runat="server" Text="Estado: "></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:DropDownList ID="cmbEstado" runat="server" BackColor="#FFFF66" Font-Bold="True" Font-Size="12pt" ForeColor="#000066" Style="margin-left: 1px" CssClass="col-10" Enabled="False" EnableTheming="True">
                                <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                <asp:ListItem Value="C">Cancelado</asp:ListItem>
                                <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                <asp:ListItem Value="T">Aprobación Técnica</asp:ListItem>
                                <asp:ListItem Value="R">Revisión</asp:ListItem>
                                <asp:ListItem Value="N">Negado</asp:ListItem>
                                <asp:ListItem Value="E">Eliminado</asp:ListItem>
                                <asp:ListItem Value="X">Excepción</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="col-7 caja flex flex-align-items-center">
                    <div class="progreso col-10">
                        <div class="barra col-10">
                            <ul class="col-10">
                                <li id="P">Pendiente</li>
                                <li id="T">Aprobación Técnica</li>
                                <li id="R">Revisión</li>
                                <li id="A">Aprobado</li>
                                <li id="L">Liquidado</li>
                            </ul>
                        </div>
                    </div>
                </div>

            </div>

            <div class="col-10 flex flex-wrap caja">
                <div class="col-2 caja" style="width: 15%">
                    <div class="caja">
                        <asp:Label ID="Label27" runat="server" Text="Fecha"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="col-10"></asp:TextBox></td>
                    </div>

                    <div class=" caja txt-align-center">
                        <asp:Label ID="Label68" runat="server" CssClass="col-10" Font-Bold="true" ForeColor="#000066" Text="OPCIONES"></asp:Label>

                        <div class="caja">
                            <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" CssClass="col-10" />
                            <input id="txtNumCreditoOculto" type="hidden" />
                            <input id="txtCodigoProdOculto" type="hidden" />
                            <input id="txtCodigoSocioOculto" type="hidden" />
                        </div>

                        <asp:Panel ID="Panel4" runat="server">
                            <div>
                                <div class="caja">
                                    <asp:Button ID="cmdNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="cmdNuevo_Click" />
                                </div>
                                <div class="caja">
                                    <asp:Button ID="cmdGrabar" runat="server" CssClass="col-10 bg-high-blue" ForeColor="White" Text="Grabar" OnClick="cmdGrabar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="cmdLiquidarCredito" runat="server" CssClass="col-10" OnClick="cmdLiquidarCredito_Click" Text="Liquidar Credito" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="cmdEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="cmdEliminar_Click" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="cmdInformacionSolicitante" CssClass="col-10" runat="server" Text="Información Solicitante" OnClientClick="NuevaPestanaInfoSocio();" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="cmdGarantiasPropuestas" CssClass="col-10" runat="server" Text="Garantias" OnClick="cmdGarantiasPropuestas_Click" />
                                </div>
                                <div class="caja">
                                    <asp:Button ID="btnAutorizarDesembolso" runat="server" Text="Aut.Desembolso" CssClass="col-10" OnClick="btnAutorizarDesembolso_Click" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="btnVerMensajesCredito" runat="server" Text="Ver Mensajes" OnClick="btnVerMensajesCredito_Click" CssClass="col-10 bg-bronze" />
                                </div>
                                <div class="caja">
                                    <asp:Button ID="btnVerExcepciones" runat="server" Text="Ver Excepciones" CssClass="col-10 bg-blue-horizon" OnClick="btnVerExcepciones_Click" />
                                </div>

                                <div class="caja">
                                    <asp:Button ID="btnRegresar" runat="server" CssClass="col-10" OnClick="btnRegresar_Click" Visible="False" BorderColor="#000066" BorderStyle="Double" />
                                </div>
                            </div>
                        </asp:Panel>

                    </div>

                    <div class="caja txt-align-center">
                        <asp:Label ID="Label69" runat="server" Font-Bold="true" ForeColor="#000066" Text="IMPRESIONES" CssClass="col-10"></asp:Label>

                        <div class="caja">
                            <asp:Button ID="cmdImprimeSol" runat="server" CssClass="col-10" Text="Solicitud(PDF)" OnClick="cmdImprimeSol_Click" />
                        </div>
                        <div class="caja">
                            <asp:Button ID="cmdReimInfTecnico" runat="server" Text="Info. Técnico(PDF)" CssClass="col-10" OnClick="cmdReimInfTecnico_Click" />
                        </div>
                        <div id="divbtnFirmaDigital" runat="server" class="caja">
                            <asp:Button ID="btnFirmaDigital" CssClass="col-10 bg-blue-grey" OnClick="btnFirmaDigital_Click" runat="server" Text="Firma Info.Técnico" />
                        </div>
                        <div class="caja" id="divbtnPagare" runat="server">
                            <asp:Button ID="cmdImpPagare" runat="server" Text="Pagaré(PDF)" CssClass="col-10" OnClick="cmdImpPagare_Click" />
                            <asp:Label ID="lblMensajeErrorGuardar" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblAuxImpPagares" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblRutasArchivos" runat="server" Visible="true"></asp:Label>
                        </div>
                        <div class="caja">
                            <asp:Button ID="cmdImpContrato" runat="server" Text="Contrato(DOC)" CssClass="col-10" OnClick="cmdImpContrato_Click" />
                        </div>
                        <div class="caja">
                            <asp:Button ID="cmdImpAutorizacion" runat="server" CssClass="col-10" OnClick="cmdImpAutorizacion_Click" Text="Autorización(PDF)" />
                        </div>
                        <div class="caja">
                            <asp:Button ID="btnInfoInSitu" CssClass="col-10" runat="server" Text="Info. In Situ" OnClientClick="NuevaPestana();" />
                        </div>
                        <div class="caja">
                            <asp:Button ID="cmdReImpActa" runat="server" Text="Acta(DOC)" CssClass="col-10" OnClick="cmdReImpActa_Click" />
                        </div>
                        <div class="caja">
                            <asp:Button ID="cmdReImpLiquidacion" runat="server" Text="Liquidación(PDF)" CssClass="col-10" OnClick="cmdReImpLiquidacion_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-8 caja" style="width: 85%">
                    <div class="col-10 flex caja">
                        <div>
                            <asp:Label ID="Label6" runat="server" Text="Nro.Socio"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNroSocio" runat="server" OnBlur="CargarDatos()" Width="90px" CssClass="configuracionControles" OnTextChanged="txtNroSocio_TextChanged" AutoPostBack="True"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Numbers"
                                runat="server" TargetControlID="txtNroSocio">
                            </asp:FilteredTextBoxExtender>

                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoSocio" type="hidden" />
                        </div>
                        <div style="margin-left: 10px">
                            <asp:Label ID="Label7" runat="server" Text="Socio"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNombreSocio" runat="server" Width="300px" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Button" Visible="False" />
                        </div>
                        <div style="margin-left: 10px">
                            <asp:Label ID="Label8" runat="server" Text="C.I."></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNorIdentificacion" runat="server" Width="100px" Enabled="False"></asp:TextBox>
                            <asp:Label ID="lblTipoPersona" runat="server" Visible="false"></asp:Label>
                        </div>
                        <div style="margin-left: 10px">
                            <asp:Label ID="Label14" runat="server" Text="Causal Vinculacion"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCauVin" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlCauVin" runat="server" AutoPostBack="True" Width="320px" OnSelectedIndexChanged="ddlCauVin_SelectedIndexChanged" Enabled="False">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="acordeon col-10">

                        <!--DATOS DE LA TARJETA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="datos_tarjeta">DATOS DE LA TARJETA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap"></div>
                            </div>
                        </div>

                        <!--FLUJO DE CAJA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="flujo_caja">FLUJO DE CAJA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap"></div>
                            </div>
                        </div>

                        <!--INFORMACIÓN FINANCIERA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="info_financiera">INFORMACIÓN FINANCIERA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap"></div>
                            </div>
                        </div>

                        <!--NEGOCIACIÓN-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="negociacion">NEGOCIACIÓN</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap"></div>
                            </div>
                        </div>

                        <!--INFORME TÉCNICO-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="informe_tecnico">INFORME TÉCNICO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap"></div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvCentas_Socio">CUENTAS DEL SOCIO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10">
                                        <div class="col-10 flex flex-just-center">
                                            <div style="max-height: 200px;" class="tablaFija col-10 scroll">
                                                <asp:GridView ID="grdDetalleCuentas" runat="server" AutoGenerateColumns="False"
                                                    GridLines="None"
                                                    CssClass="table col-10" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                                    <RowStyle CssClass="fila" />
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCodigoProducto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '
                                                                    Visible="False"></asp:TextBox><asp:TextBox ID="txtNumCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '
                                                                        Visible="False"></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="DESCRIPCION" HeaderText="Producto" ItemStyle-HorizontalAlign="Center">
                                                            <HeaderStyle Height="10px" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="No. Cuen" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCUEN_NUMERO_CUENTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Saldo Total" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCUEN_SALDO_TOTAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_TOTAL")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Saldo Disponible" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCUEN_SALDO_DISP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_DISP")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkCalculaSaldo" runat="server" AutoPostBack="True" Checked='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO").ToString()!="0"   ? true : false %> ' OnCheckedChanged="chkCalculaSaldo_CheckedChanged" /><asp:TextBox ID="txtSaldo" runat="server"
                                                                    Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO")%> ' Visible="False"></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Saldo Promedio" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoPromedio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Orden" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtOrden" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN_PIGNORA")%> ' Width="40px"></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Valor a Pignorar" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVALOR_PIGNORA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PIGNORA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="A" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:RadioButton ID="opSelecciona" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem, "ACREDITA").Equals("S") ? true : false %> '
                                                                    onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <FooterStyle CssClass="pieTabla" />
                                                    <HeaderStyle CssClass="table-header bg-high-blue" />
                                                    <PagerStyle CssClass="paginadorTabla" />
                                                    <SelectedRowStyle BackColor="Yellow" />
                                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblCodigoProdAH" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblNumCuentaAH" runat="server" Visible="false"></asp:Label>
                                        <asp:TextBox ID="txtIDCuenta" runat="server" Style="display: none"></asp:TextBox>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-10">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="flex col-10">
                                                <asp:Label ID="Label28" runat="server" Text="Cálculo de Saldos Promedio" CssClass="col-10" Style="font-size: 18px; font-weight: 600; color: #2d2d2d; border-bottom: 1px solid #c3c3c3; padding-bottom: 5px; margin: 10px 0; margin-top: 25px;"></asp:Label>
                                            </div>
                                            <div style="margin-right: 8px;">
                                                <asp:Label ID="Label29" runat="server" Text="Dias:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtDias" runat="server" CssClass="configuracionControles" Width="60px" AutoPostBack="True" OnTextChanged="txtDias_TextChanged"></asp:TextBox>
                                            </div>

                                            <div style="margin-right: 8px;">
                                                <asp:Label ID="Label31" runat="server" Text="F. Inicial:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="configuracionControles" Width="80px" OnClick="limpiar()" AutoPostBack="true"></asp:TextBox>
                                            </div>
                                            <div style="margin-right: 8px;">
                                                <asp:Label ID="Label32" runat="server" Text="F. Final:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="configuracionControles" Width="80px" OnClick="limpiar()" AutoPostBack="true"></asp:TextBox>
                                            </div>
                                            <div style="margin-right: 8px;">
                                                <asp:Label ID="Label30" runat="server" Text="Base Crét."></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtBaseCredito" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                            </div>
                                            <br />
                                            <br />
                                            <div class="col-10 flex flex-just-center">
                                                <div>
                                                    <asp:Button ID="cmdSaldosPromedios" runat="server" Text="Saldos Promedios" OnClick="cmdSaldosPromedios_Click" CssClass="botonesFormularios" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvFlujoCaja">FLUJO DE CAJA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 flex flex-just-center">
                                        <div id="divMontoAprox" runat="server" class="col-10 flex flex-just-center">
                                            <fieldset class="flex">
                                                <legend>Montos aproximados de endeudamiento y cuotas a pagar</legend>
                                                <div style="margin-right: 10px">
                                                    <asp:Label ID="Label20" runat="server" Text="Monto Total de Endeudamiento:"></asp:Label>
                                                    <asp:TextBox ID="txtTotalEndeudamiento" runat="server"></asp:TextBox>
                                                </div>
                                                <div style="margin-right: 10px">
                                                    <asp:Label ID="Label21" runat="server" Text="Cuota Mensual: "></asp:Label>
                                                    <asp:TextBox ID="txtCuotaMensual" runat="server"></asp:TextBox>
                                                </div>
                                                <div>
                                                    <asp:Label ID="Label22" runat="server" Text="Tiene Negocio: "></asp:Label>
                                                    <asp:CheckBox ID="chkTieneNegocio" runat="server" AutoPostBack="True" Text="SI/NO" OnCheckedChanged="chkTieneNegocio_CheckedChanged" />
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div style="display: none">
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <asp:Panel ID="Panel5" CssClass="col-10 caja" runat="server">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label89" runat="server" Text="Negocios del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div style="height: 130px; overflow-y: scroll; overflow-x: scroll" class="tablaFija col-10">
                                                <asp:GridView ID="grdNegocio" runat="server" AutoGenerateColumns="False"
                                                    CellPadding="4" ForeColor="#333333" GridLines="None"
                                                    OnRowCommand="grdNegocio_RowCommand" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Num">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSec" runat="server"
                                                                    Text='<%# DataBinder.Eval(Container.DataItem, "RowNumber")%>'>
                                                                </asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Actividad">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="cmbActividad" Width="150px" runat="server"></asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Tamaño">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="cmbTamano" Width="100px" runat="server">
                                                                    <asp:ListItem Value="G">Grande</asp:ListItem>
                                                                    <asp:ListItem Value="M">Mediano</asp:ListItem>
                                                                    <asp:ListItem Value="P">Pequeño</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Tipo">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="cmbTipo" Width="100px" runat="server"></asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Ventas Mensuales">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtVentas" Width="70px" onblur="NewFila()" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtVentas"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Ctas x Cobrar">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCtasxCobrar" Width="70px" onblur="NewFila()" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtCtasxCobrar"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Compr/Cost.V">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtComprasCost" Width="70px" onblur="NewFila()" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtComprasCost"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="ManoOb. Directa">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtManoObraDirecta" Width="70px" onblur="NewFila()" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtManoObraDirecta"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Gast. Empresa">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtGastosEmpresa" Width="70px" onblur="NewFila()" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtGastosEmpresa"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Deudas Empresa">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtDeudaEmpresa" onblur="NewFila()" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtDeudaEmpresa"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Actividad">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="cmbActividad1" Width="150px" runat="server">
                                                                    <asp:ListItem Value="P">Primario</asp:ListItem>
                                                                    <asp:ListItem Value="S">Segundario</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-ForeColor="#cc0000" />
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
                                            </div>

                                        </asp:Panel>
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <asp:Panel ID="Panel6" runat="server">
                                            <div class="col-10 flex flex-just-center">
                                                <fieldset class="col-10 flex flex-wrap">
                                                    <legend>Totales</legend>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label54" runat="server" Text="Ventas Mensuales"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalVentas" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label84" runat="server" Text="Ventas Anuales"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblVentasAnuales" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label55" runat="server" Text="Ctas X Cobrar"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalCtasCobrar" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label56" runat="server" Text="Compra/Costos"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalComprarCosto" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label57" runat="server" Text="Valor Mano Directo"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalManoDirecto" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label58" runat="server" Text="Gasto Empresa"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalGastoEmpresa" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label59" runat="server" Text="Deuda Empresa"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalDeudaEmpresa" runat="server"></asp:Label>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <br />
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <asp:Button ID="cmdIngresosEgresos" runat="server" OnClick="cmdIngresosEgresos_Click" Text="INGRESOS - EGRESOS" />
                                        </div>
                                        <div class="col-5">
                                            <div>
                                                <fieldset>
                                                    <legend>Ingresos</legend>
                                                    <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                        <asp:GridView ID="grdIngresos" runat="server" AutoGenerateColumns="False"
                                                            CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdIngresos_RowCommand"
                                                            CssClass="table" Width="100%" EmptyDataText="No hay Datos..."
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Ingreso" />
                                                                <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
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
                                                    </div>
                                                </fieldset>
                                            </div>
                                            <div>
                                                <asp:Label ID="Label60" runat="server" Text="Total Ingresos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalIngresos" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-5">
                                            <div>
                                                <fieldset>
                                                    <legend>Gastos</legend>
                                                    <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                        <asp:GridView ID="grdEgresos" runat="server" AutoGenerateColumns="False"
                                                            CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdEgresos_RowCommand"
                                                            CssClass="table" Width="100%"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                            EmptyDataText="No hay Datos...">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Egreso" />
                                                                <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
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
                                                    </div>
                                                </fieldset>
                                            </div>
                                            <div>
                                                <asp:Label ID="Label61" runat="server" Text="Total Gastos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalGastos" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-center">
                                            <fieldset class="col-8 flex flex-just-center">
                                                <legend>Indicadores</legend>
                                                <div style="margin-right: 30px">
                                                    <asp:Label ID="lblEtiquetaTotGenInd" runat="server" Text="Total General"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblTotalIngresosGeneral" runat="server"></asp:Label>
                                                </div>
                                                <div style="margin-right: 30px">
                                                    <asp:Label ID="Label62" runat="server" Text="Saldo Neto"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblSaldoNeto" runat="server"></asp:Label>
                                                </div>
                                                <div style="margin-right: 30px">
                                                    <asp:Label ID="Label63" runat="server" Text="Utilidad Neta"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblUtilidadNeta" runat="server"></asp:Label>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvInfoFinan">INFORMACIÓN FINANCIERA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Button ID="cmdGenerarInformacion" runat="server" Text="GENERAR INFORMACIÓN" OnClick="cmdGenerarInformacion_Click" />
                                    </div>
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Activos(Bienes que Posee)</legend>
                                                <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdActivos" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdActivos_RowCommand" CssClass="table"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Activo" />
                                                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                            <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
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
                                                </div>
                                            </fieldset>
                                        </div>
                                        <div>
                                        </div>
                                    </div>
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Pasivos(Deudas que Posee)</legend>
                                                <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdPasivos" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdPasivos_RowCommand" CssClass="table"
                                                        HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue"
                                                        EmptyDataText="No hay Datos...">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Pasivo" />
                                                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                            <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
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
                                                </div>
                                            </fieldset>
                                        </div>
                                        <div>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-just-center">
                                        <fieldset class="col-8 flex flex-just-center">
                                            <legend>Totales</legend>
                                            <div style="margin-right: 30px">
                                                <asp:Label ID="Label65" runat="server" Text="Total Activos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalActivos" runat="server"></asp:Label>
                                            </div>
                                            <div style="margin-right: 30px">
                                                <asp:Label ID="Label64" runat="server" Text="Total Pasivos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalPasivos" runat="server"></asp:Label>
                                            </div>
                                            <div style="margin-right: 30px">
                                                <asp:Label ID="lblEtiquetaPatriINFFINAN" runat="server" Text="Patrimonio"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalPatrimonio" runat="server" Text=""></asp:Label>
                                            </div>
                                        </fieldset>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvNegocio">NEGOCIACIÓN</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2">
                                    </div>
                                    <div class="col-6">
                                        <div>
                                            <fieldset>
                                                <legend>Cantidad Solicitada, Periodicidad y Forma de Pago</legend>
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label38" runat="server" Text="Cant. Solicitada Socio:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCantSolSocio" OnBlur="CargarDatosCatSolSocio()" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div>
                                                    <asp:Panel ID="Panel2" runat="server">
                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label39" runat="server" Text="Segmento SB:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCodigoSegmentoSB" runat="server" CssClass="col-2"></asp:TextBox>
                                                                <asp:TextBox ID="txtSegmentoSB" runat="server" CssClass="col-7"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label40" runat="server" Text="Cant. Solicitada Real:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCantidadSolicitadaReal" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label41" runat="server" Text="Total Inversión:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtTotalInversion" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label42" runat="server" Text="Plazo en Meses:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtPlazoMeses" OnBlur="CargarDatosConfParametros()" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label43" runat="server" Text="Periodicidad:"></asp:Label>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:TextBox ID="txtPeriocidad" runat="server" AutoPostBack="True" OnTextChanged="txtPeriocidad_TextChanged" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:DropDownList ID="cmbMeses" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMeses_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                                            </div>

                                                            <div class="col-2">
                                                                <asp:TextBox ID="txtNumDias" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label44" runat="server" Text="No. Cuotas"></asp:Label>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:TextBox ID="txtNumCuotas" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:Label ID="Label45" runat="server" Text="Tasa de Interés"></asp:Label>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:TextBox ID="txtTasaInteres" runat="server" Enabled="False" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label46" runat="server" Text="No. Días Primer Pago:"></asp:Label>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:TextBox ID="txtNumDiasPrimerPago" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:CheckBox ID="chkDiaFijo" runat="server" Text="Día Fijo:" CssClass="txt-small" TextAlign="Left" Checked="True" />
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:CheckBox ID="chkIntFijo" runat="server" Text="Int. Fijo" TextAlign="Left" CssClass="txt-small" Checked="True" Enabled="False" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label47" runat="server" Text="% Pignoración:"></asp:Label>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:TextBox ID="txtPorPignoracion" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:CheckBox ID="chkPermanente" runat="server" Text="Permanente:" TextAlign="Left" />
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:CheckBox ID="chkDesemPac" runat="server" Text="Desem Pac:" TextAlign="Left" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label48" runat="server" Text="Periodos Gracia:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtPeriodosGracia" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div id="divAportePatrimonial" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label85" runat="server" Text="Aporte Patrimonial:" Font-Bold="true"></asp:Label>
                                                            </div>

                                                            <div class="col-8">
                                                                <asp:DropDownList ID="ddlAportePatrimonial" CssClass="col-2" runat="server">
                                                                    <asp:ListItem Selected="True" Value="1">1</asp:ListItem>
                                                                    <asp:ListItem Value="2">2</asp:ListItem>
                                                                    <asp:ListItem Value="2.5">2.5</asp:ListItem>
                                                                    <asp:ListItem Value="3">3</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label49" runat="server" Text="Tabla Amortizada"></asp:Label>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:DropDownList ID="cmbTablaArmotizada" runat="server" CssClass="col-9"></asp:DropDownList>
                                                            </div>

                                                            <div class="col-2">
                                                                <asp:Button ID="cmdTablaAmortizacion" runat="server" Text="Tabla de Amortización" OnClick="cmdTablaAmortizacion_Click" CssClass="col-9" Width="200px" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label50" runat="server" Text="S. Acreditado:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtSAcreditado" runat="server" CssClass="col-2"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                            </fieldset>
                                        </div>
                                        <div>
                                            <asp:Panel ID="Panel3" runat="server">
                                                <fieldset>
                                                    <legend>Tasas de Interes y Mora del Credito Otorgado</legend>
                                                    <div class="col-10 flex flex-wrap">
                                                        <div>
                                                            <asp:Label ID="Label51" runat="server" Text="Tasa Efectiva Anual:"></asp:Label>
                                                            <asp:TextBox ID="txtTasaEfectivaAnual" runat="server" CssClass="configuracionControles" Width="60px"></asp:TextBox>
                                                        </div>
                                                        <div>
                                                            <asp:Label ID="Label52" runat="server" Text="Tasa de Interes Real:"></asp:Label>
                                                            <asp:TextBox ID="txtTasaInteresReal" runat="server" CssClass="configuracionControles" Width="60px"></asp:TextBox>
                                                        </div>
                                                        <div>
                                                            <asp:Label ID="Label53" runat="server" Text="Mora"></asp:Label>
                                                            <asp:TextBox ID="txtMora" runat="server" CssClass="configuracionControles" Width="60px"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div>
                                                        <div style="width: 100%; height: 100px; overflow: scroll;" class="tablaFija">
                                                            <asp:GridView ID="grdImpuestos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                ForeColor="#333333" GridLines="None" CssClass="table" Width="100%"
                                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Cod">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCODIGO_TIPO_IMPUESTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_TIPO_IMPUESTO")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Height="5px" />
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="DESCRIPCION" HeaderText="Descripción" />
                                                                    <asp:TemplateField HeaderText="P/V">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR_PORC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PORC")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Valor">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Valor Total">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR_TOTAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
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
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                    <div class="col-2">
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvTabAmortizacion">TABLA DE AMORTIZACIÓN</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-6">
                                        <div>
                                            <fieldset>
                                                <legend>Tabla Generada</legend>
                                                <div>
                                                    <div style="width: 100%; height: 400px; overflow: scroll;" class="tablaFija">
                                                        <asp:GridView ID="grdTablaAmortizacion" runat="server"
                                                            AutoGenerateColumns="False" CellPadding="4" Width="100%" ForeColor="#333333" GridLines="None" CssClass="table txt-small"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="orden_cuota" HeaderText="No">
                                                                    <ItemStyle Width="50px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="fecha_vence" HeaderText="Fecha">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="saldo" HeaderText="Saldo">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="capital" HeaderText="Capital">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="interes" HeaderText="Interes">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="pago" HeaderText="Pago">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="rubros" HeaderText="Rubros">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="total" HeaderText="Total">
                                                                    <ItemStyle Width="100px" />
                                                                </asp:BoundField>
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
                                                    </div>
                                                </div>
                                            </fieldset>
                                        </div>
                                        <div>
                                            <fieldset>
                                                <legend>Totales</legend>
                                                <div class="col-10 flex flex-wrap">
                                                    <div style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaCapitalTAB" runat="server" Text="Capital"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtCapitalAmortizacion" runat="server" ReadOnly="True" CssClass="EstiloValores" Width="100px"></asp:TextBox>
                                                    </div>
                                                    <div style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaIneteresTAB" runat="server" Text="Interes"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtInteresAmortizacion" runat="server" ReadOnly="True" CssClass="EstiloValores" Width="100px"></asp:TextBox>
                                                    </div>
                                                    <div style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaPagoTAB" runat="server" Text="Pago"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txPagoAmortizacion" runat="server" ReadOnly="True" CssClass="EstiloValores" Width="100px"></asp:TextBox>
                                                    </div>
                                                    <div style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaRubrosTAB" runat="server" Text="Rubros"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtRubrosAmortizacion" runat="server" ReadOnly="True" CssClass="EstiloValores" Width="100px"></asp:TextBox>
                                                    </div>
                                                    <div style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaTotalTAB" runat="server" Text="Total"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTotalAmortizacion" runat="server" ReadOnly="True" CssClass="EstiloValores" Width="100px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </fieldset>
                                        </div>

                                    </div>
                                    <div class="col-4">
                                        <div>
                                            <fieldset>
                                                <legend>Tasas</legend>
                                                <div class="col-10 flex flex-just-center">
                                                    <div class="txt-align-center" style="margin-right: 10px">
                                                        <asp:Label ID="Label17" runat="server" Text="Tasa Nominal"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTasaNominalTab" runat="server" Width="50px" CssClass="EstiloValores" ReadOnly="True"></asp:TextBox>
                                                    </div>
                                                    <div class="txt-align-center" style="margin-right: 10px">
                                                        <asp:Label ID="Label18" runat="server" Text="TEA"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTasaEfectiva" runat="server" Width="50px" CssClass="EstiloValores"></asp:TextBox>
                                                    </div>
                                                    <div class="txt-align-center" style="margin-right: 10px">
                                                        <asp:Label ID="Label19" runat="server" Text="TIR"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTasaIntREal" runat="server" Width="50px" CssClass="EstiloValores"></asp:TextBox>
                                                    </div>

                                                </div>
                                            </fieldset>
                                        </div>
                                        <div>
                                            <fieldset class="col-10 flex">
                                                <legend>Detalle de Rubros</legend>
                                                <div class="col-10 flex flex-wrap">
                                                    <div>
                                                        <div style="width: 95%; height: 200px; overflow: scroll;" class="tablaFija">
                                                            <asp:GridView ID="grdRubrosAdicionales" runat="server" CellPadding="4" ForeColor="#333333"
                                                                GridLines="None" AutoGenerateColumns="False" Width="100%" Font-Size="10px" CssClass="table txt-small"
                                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Cod">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCODIGO_OT_RUB_AD" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_OT_RUB_AD")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Descripcion">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDESCRIPCION" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Prod Capta">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCODIGO_PRODUCTO_CAPTA" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO_CAPTA") %>'
                                                                                runat="server"></asp:Label><asp:DropDownList ID="cmbCODIGO_PRODUCTO_CAPTA" Visible='<%# DataBinder.Eval(Container.DataItem, "TIPO_CTA").Equals("S") ? 
                                                                                                                   Convert.ToDouble(DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_DIST_CANSOL")) > 0 ? true : false : false%> '
                                                                                    runat="server" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="cmbCODIGO_PRODUCTO_CAPTA_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="#Cuenta">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCUEN_NUMERO_CUENTA" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%>'
                                                                                runat="server"></asp:Label><asp:DropDownList ID="cmbCUEN_NUMERO_CUENTA" Visible="false"
                                                                                    runat="server" Width="100px">
                                                                                </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Tipo">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPORC_VALOR" Text='<%# DataBinder.Eval(Container.DataItem, "PORC_VALOR")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Valor">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Total Flat">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR_TOTAL_FLAT" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_FLAT")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="T.DT Cansol">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR_TOTAL_DIST_CANSOL" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_DIST_CANSOL")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="T.DT Sal Cap">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVALOR_TOTAL_DIST_SALCAP" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_DIST_SALCAP")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Tipo Cta">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTIPO_CTA" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CTA")%>'
                                                                                runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFORMA_APLICA" Text='<%# DataBinder.Eval(Container.DataItem, "FORMA_APLICA")%>'
                                                                                runat="server"></asp:Label><asp:Label ID="lblTABLA" Text='<%# DataBinder.Eval(Container.DataItem, "TABLA")%>'
                                                                                    runat="server"></asp:Label><asp:Label ID="lblCAMPO" Text='<%# DataBinder.Eval(Container.DataItem, "CAMPO")%>'
                                                                                        runat="server"></asp:Label><asp:Label ID="lblTIPO_CALCULO" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CALCULO")%>'
                                                                                            runat="server"></asp:Label><asp:Label ID="lblCUE_CODIGO" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%>'
                                                                                                runat="server"></asp:Label><asp:Label ID="lblMODIFICA_VALOR" Text='<%# DataBinder.Eval(Container.DataItem, "MODIFICA_VALOR")%>'
                                                                                                    runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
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
                                                        </div>
                                                    </div>
                                                </div>
                                            </fieldset>
                                        </div>
                                        <br />
                                        <div>
                                            <fieldset>
                                                <div class="col-10 flex flex-just-center">
                                                    <div class="txt-align-center" style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaTotFlat" runat="server" Text="Total de Flat"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTotFalt" runat="server" ReadOnly="True" Width="70px" CssClass="EstiloValores"></asp:TextBox>
                                                    </div>
                                                    <div class="txt-align-center" style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaTotCansol" runat="server" Text="Total de Cansol"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTotCansol" runat="server" ReadOnly="True" Width="70px" CssClass="EstiloValores"></asp:TextBox>
                                                    </div>
                                                    <div class="txt-align-center" style="margin-right: 10px">
                                                        <asp:Label ID="lblEtiquetaTotSalCapital" runat="server" Text="Total de Saldo Capital"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtTotSalCap" runat="server" ReadOnly="True" Width="70px" CssClass="EstiloValores"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </fieldset>

                                        </div>
                                        <br />
                                        <div>
                                            <fieldset>
                                                <div class="col-10 flex flex-just-center">
                                                    <div>
                                                        <asp:Button ID="cmdImprimir" runat="server" Text="IMPRIMIR (PDF)" Width="150px" CssClass="botonesFormularios" OnClick="cmdImprimir_Click" />
                                                    </div>
                                                </div>
                                                <div class="col-10 flex">
                                                    <div>
                                                        <asp:Label ID="lblMensajeImpTab" runat="server" Text="Recuerde que la impresión de esta tabla es únicamente una simulación para verificar las condiciones de fecha de pagos y la amortización correspondiente para cada cuota.<br>Para Aceptar que ésta tabla sea anexada a la operación actual debe liquidar el Crédito." Visible="False" Font-Bold="True" ForeColor="#ED9F47" Font-Size="12pt"></asp:Label>
                                                    </div>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvFlujoProd">FLUJO DE PRODUCCIÓN</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Tipo de Producción</legend>
                                                <div style="height: 135px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdTipoProduccion" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" Width="100%"
                                                        GridLines="None" OnRowCommand="grdTipoProduccion_RowCommand" CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Codigo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoProduccion" Text='<%# Eval("codigo_tipo_produccion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="descripcion">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNombreProduccion" Text='<%# Eval("descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-Width="100px" />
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
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Ingresos de Producción</legend>
                                                <div style="height: 135px; width: 70%  overflow: scroll; overflow-x: scroll" class="tablaFija">
                                                    <asp:GridView ID="grdIngresosProduccionEditable" runat="server" AutoGenerateColumns="False"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="table" Width="100%"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Ord.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblOrderProd" Text='<%# Eval("ORDEN_CUOTA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Fecha">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFechaProd" Text='<%# Eval("fecha_pago") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Cant.">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCantProd" Text='<%# Eval("CANTIDAD") %>' onblur="concatenar()" runat="server" Width="50px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="U.M.">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtUMProd" Text='<%# Eval("UNIDAD_MEDIDA") %>' runat="server" Width="50px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Per. M.">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtPerMesProd" Text='<%# Eval("CANTIDAD_PERIODO_MES") %>' onblur="concatenar()" runat="server" Width="70px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Precio">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtPreProd" Text='<%# Eval("PRECIO") %>' runat="server" onblur="concatenar()" Width="70px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Ing. Ventas">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="lblIngVentasProd" Text='<%# Eval("TOTAL") %>' ReadOnly="true" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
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
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-just-center">
                                        <div class="col-2 caja">
                                            <asp:Button ID="cmdIngProd" runat="server" CssClass="col-10" Text="Grabar Ingresos de Producción" OnClick="cmdIngProd_Click" />
                                        </div>
                                    </div>
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Clasificación Costos</legend>
                                                <div class="col-10 flex flex-wrap" style="display: none">
                                                    <div>
                                                        <asp:Label ID="lblCodigoProduccion" runat="server"></asp:Label>
                                                        <asp:Label ID="lblNombreProduccion" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                                <div style="height: 135px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdClasificacionCostos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                        ForeColor="#333333" Width="100%" GridLines="None" OnRowCommand="grdClasificacionCostos_RowCommand"
                                                        CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Codigo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoClasificacionCostos" runat="server" Text='<%# Eval("codigo_clasificacion_costos") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                                                            <asp:ButtonField CommandName="salir" ItemStyle-Width="100px" Text="Seleccionar" />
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
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <div style="display: none">
                                            <asp:Label ID="lblCodigoCostProduccion" runat="server"></asp:Label>
                                        </div>
                                        <div>
                                            <fieldset>
                                                <legend>Costos de Producción</legend>
                                                <div style="height: 135px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdCostosProducionEditable" runat="server" AutoGenerateColumns="False"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="table" Width="100%"
                                                        HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Ord">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblOrdCostProd" runat="server" Text='<%# Eval("ORDEN_CUOTA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Fecha">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFechaCostProd" runat="server" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Costos">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCostosCostosProd" runat="server" Text='<%# Eval("costos_produccion") %>' Width="70px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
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
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-just-center">
                                        <div class="caja col-2">
                                            <asp:Button ID="cmCostdIngProd" runat="server" CssClass="col-10" Text="Grabar Costos de Producción" OnClick="cmCostdIngProd_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-just-center">
                                        <div class="caja col-2">
                                            <asp:Button ID="cmdResumen" runat="server" CssClass="col-10" Text="Resumen Flujo" OnClick="cmdResumen_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvInfoTecnico">INFORME TÉCNICO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <div>
                                            <fieldset class="col-10 flex flex-wrap">
                                                <legend>Oficial de Crédito y Obs.</legend>
                                                <div class="col-10">
                                                    <asp:Label ID="lblEtiquetaOfiCred" runat="server" Text="Oficial de Crédito"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCodigoOficialCredito" runat="server" OnTextChanged="txtCodigoOficialCredito_TextChanged" AutoPostBack="True" Width="40px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbOficialCredito" runat="server"
                                                        OnSelectedIndexChanged="cmbOficialCredito_SelectedIndexChanged"
                                                        CssClass="col-9" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Label ID="lblMenOficialCredito" runat="server" ForeColor="#FF6600"></asp:Label>
                                                    <asp:Label ID="lblCargoOficial" runat="server" Style="display: none;"></asp:Label>
                                                </div>
                                                <div class="col-10">
                                                    <asp:Label ID="Label66" runat="server" Text="Observaciones"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtObservaciones1" runat="server" CssClass="col-10" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                    <asp:TextBox ID="txtObservaciones2" runat="server" CssClass="col-10" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                </div>

                                                <div class="col-5 caja">
                                                    <asp:Button ID="cmdGrabarInfTec" runat="server" Text="GRABAR" OnClick="cmdGrabarInfTec_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-5 caja">
                                                    <asp:Button ID="btnConsultaEquifax" Visible="true" runat="server" CssClass="col-10" Text="Consulta Equifax" OnClick="btnConsultaEquifax_Click" />
                                                    <asp:Button ID="cmdImpInfTec" runat="server" Visible="false" Text="IMPRIMIR (PDF)" CssClass="col-10" OnClick="cmdImpInfTec_Click" />
                                                </div>
                                                <div class="col-10">
                                                    <asp:Label ID="lblMensajeGrabarInfTec" runat="server" Style="font-weight: 700; font-size: medium"></asp:Label>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Excepciones de Crédito</legend>
                                                <div id="divScroll" onscroll="saveScrollPos();" style="height: 270px; width: 460px; overflow: scroll; overflow-x: scroll; overflow-y: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdExcepciones" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                        Width="100%" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Codigo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoExceptionGRDEXCEP" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_EXCEPCION")%> ' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDEXCEP" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> ' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Estado">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblEstadoGRDEXCEP" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> ' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtObservacionesGRDEXCEP" Height="50px" Enabled="false" TextMode="MultiLine" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> ' runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="S">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" Checked='<%# DataBinder.Eval(Container.DataItem, "EXISTE").ToString() != "0"   ? true : false %> ' OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                                </ItemTemplate>
                                                                <HeaderStyle Width="20px" />
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </fieldset>
                                        </div>

                                    </div>

                                    <div class="col-10 caja flex flex-wrap">
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label71" runat="server" Text="Calificación Equifax" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>


                                        <div class="col-5 caja flex flex-wrap flex-just-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label73" runat="server" Text="Titular" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label72" runat="server" Text="Titular: "></asp:Label>
                                                <asp:TextBox ID="txtCaliCentRiesTitular" runat="server" CssClass="col-5"></asp:TextBox>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label70C" runat="server" Text="Conyuge: "></asp:Label>
                                                <asp:TextBox ID="txtCaliRiesConyuge" runat="server" CssClass="col-5"></asp:TextBox>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label74" runat="server" Text="Comp.Central: "></asp:Label>
                                                <asp:TextBox ID="txtCompromisioCentralTitular" runat="server" CssClass="col-4"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-5 caja flex flex-wrap flex-just-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label75" runat="server" Text="Garante" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label76" runat="server" Text="Garante: "></asp:Label>
                                                <asp:TextBox ID="txtCaliRiesGarante" runat="server" CssClass="col-5"></asp:TextBox>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label77" runat="server" Text="Conyuge: "></asp:Label>
                                                <asp:TextBox ID="txtCaliRiesgoConyGarante" runat="server" CssClass="col-5"></asp:TextBox>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label78" runat="server" Text="Comp.Central: "></asp:Label>
                                                <asp:TextBox ID="txtCompCentGarante" runat="server" CssClass="col-4"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-10">
                                            <fieldset class="col-10">
                                                <legend>Análisis de las 5 C de Crédito</legend>
                                                <div style="height: 200px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdCincoCredito" runat="server" CellPadding="4" ForeColor="#333333"
                                                        GridLines="None" AutoGenerateColumns="False" CssClass="table"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Codigo">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCodigo" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_cinco_cs")%> '
                                                                        runat="server" ReadOnly="True" Width="60px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Aspecto">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtAspecto" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '
                                                                        runat="server" ReadOnly="True" Width="250px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Observación">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtObservacion" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '
                                                                        runat="server" Width="350px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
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
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div class="col-10">
                                        <div>
                                            <fieldset class="col-10">
                                                <legend>Score de Crédito</legend>
                                                <div class="col-10">
                                                    <div style="height: 200px; overflow: scroll;" class="tablaFija">
                                                        <asp:GridView ID="grdScore" runat="server" Width="100%" CellPadding="4" ForeColor="#333333"
                                                            GridLines="None" AutoGenerateColumns="False" CssClass="table txt-small"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Codigo">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCodigo" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_tipo_acreedor")%> '
                                                                            runat="server" ReadOnly="true" Width="60px"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Tipo Acreedor">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtTipoAcreedor" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_tipo_acreedor")%> '
                                                                            runat="server" ReadOnly="true" Width="300px"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="# Acre">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtNumAcre" Text='<%# DataBinder.Eval(Container.DataItem, "numero_creditos")%> '
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Saldo Deuda">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtSaldoDeuda" Text='<%# DataBinder.Eval(Container.DataItem, "saldo")%> '
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Deuda Directa">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtDeudaDirecta" Text='<%# DataBinder.Eval(Container.DataItem, "deuda")%> '
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Deuda Indirecta">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtDeudaIndirecta" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_deuda")%> '
                                                                            runat="server" Width="50px"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Calificación Credito">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="cmbCalificar" Text='<%# DataBinder.Eval(Container.DataItem, "calificacion_act")%> '
                                                                            runat="server" Width="70px">
                                                                            <asp:ListItem>A</asp:ListItem>
                                                                            <asp:ListItem>B</asp:ListItem>
                                                                            <asp:ListItem>C</asp:ListItem>
                                                                            <asp:ListItem>D</asp:ListItem>
                                                                            <asp:ListItem>E</asp:ListItem>
                                                                            <asp:ListItem>F</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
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
                                                    </div>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div class="col-10">
                                        <div>
                                            <fieldset>
                                                <legend>Totales</legend>
                                                <div class="col-10 flex">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label16CS" runat="server" Text="Codigo Score: " Style="margin-right: 10px"></asp:Label>
                                                        <asp:TextBox ID="txtCodigoScore" runat="server" CssClass="col-2"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:Label ID="Label16CA" runat="server" Text="Calf A: " Style="margin-right: 10px"></asp:Label>
                                                        <asp:TextBox ID="txtCalfA" runat="server" CssClass="col-2"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:Label ID="Label16CB" runat="server" Text="Calf B: " Style="margin-right: 10px"></asp:Label>
                                                        <asp:TextBox ID="txtCalfB" runat="server" CssClass="col-2"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:Label ID="Label16CC" runat="server" Text="Calf C: " Style="margin-right: 10px"></asp:Label>
                                                        <asp:TextBox ID="txtCalfC" runat="server" CssClass="col-2"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:Label ID="Label16CD" runat="server" Text="Calf D: " Style="margin-right: 10px"></asp:Label>
                                                        <asp:TextBox ID="txtCalfD" runat="server" CssClass="col-2"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:Label ID="Label16CE" runat="server" Text="Calf E: " Style="margin-right: 10px"></asp:Label>
                                                        <asp:TextBox ID="txtCalfE" runat="server" CssClass="col-2"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvHistoCred">HISTORIAL CREDITICIO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10">
                                        <fieldset>
                                            <legend>Créditos</legend>
                                            <div style="height: 200px; overflow: scroll;" class="tablaFija">
                                                <asp:GridView ID="grdHistCabecera" Width="100%" runat="server" CellPadding="4" ForeColor="#333333"
                                                    GridLines="None" AutoGenerateColumns="False" OnRowCommand="grdHistCabecera_RowCommand"
                                                    CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Producto" DataField="producto" />
                                                        <asp:TemplateField HeaderText="# Credito">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumCredito" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITO")%> ' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Cant. Sol." DataField="CANT_SOLI" />
                                                        <asp:BoundField HeaderText="T. dias Mora" DataField="TOT_DIAS_MORA" />
                                                        <asp:BoundField HeaderText="Estado" DataField="estado" />
                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                            <ControlStyle ForeColor="#000099" />
                                                            <ItemStyle Width="80px" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                    <EditRowStyle BackColor="#2461BF" />
                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                    <RowStyle BackColor="#EFF3FB" />
                                                    <SelectedRowStyle BackColor="Yellow" Font-Bold="True" ForeColor="#333333" />
                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                </asp:GridView>
                                            </div>
                                        </fieldset>
                                    </div>
                                    <div class="col-10">
                                        <div>
                                            <fieldset>
                                                <legend>Detalle del Crédito</legend>
                                                <div style="height: 200px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdHistDetalle" Width="100%" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                        ForeColor="#333333" GridLines="None" CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField HeaderText="No" DataField="ORDENCAL">
                                                                <HeaderStyle Width="10px" />
                                                                <ItemStyle Width="10px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField HeaderText="F. Inicial" DataField="FECINICAL" />
                                                            <asp:BoundField HeaderText="F. Final" DataField="FECFINCAL" />
                                                            <asp:BoundField HeaderText="Saldo" DataField="SALDO" />
                                                            <asp:BoundField HeaderText="Capital" DataField="CAPITAL" />
                                                            <asp:BoundField HeaderText="Interes" DataField="INTERES" />
                                                            <asp:BoundField HeaderText="Dias Mora" DataField="DIASMORACAL" />
                                                            <asp:BoundField HeaderText="Mora" DataField="MORA" />
                                                            <asp:BoundField HeaderText="Rubros" DataField="RUBROS" />
                                                            <asp:BoundField HeaderText="Total" DataField="total" />
                                                            <asp:BoundField HeaderText="Est" DataField="ESTADOCAL">
                                                                <ItemStyle Width="50px" />
                                                            </asp:BoundField>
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
                                                </div>
                                            </fieldset>
                                        </div>
                                        <div class="txt-align-right">
                                            <asp:Label ID="Label16" runat="server" Text="Total del Crédito: "></asp:Label>
                                            <asp:Label ID="lblTotalCreditos" runat="server"></asp:Label>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="dvColaterales">COLATERALES</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div>
                                        <asp:Label ID="Label67" runat="server" Text="Ingrese El Número de Cédula:"></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtNumCedula" runat="server" CssClass="configuracionControles"></asp:TextBox>

                                    </div>
                                    <div>
                                        <asp:Button ID="cmdProcesar" runat="server" OnClick="cmdProcesar_Click" Text="Procesar" CssClass="bg-high-blue" OnClientClick="this.disabled = true ; this.value='Procesando...';" UseSubmitBehavior="false" />
                                    </div>
                                    <div>
                                        <asp:Label ID="lblMensajeCola" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap">
                                    <div>
                                        <div style="height: 275px; overflow: scroll;" class="tablaFija">
                                            <asp:GridView ID="grdColateral" runat="server" AutoGenerateColumns="False" GridLines="None" Width="100%"
                                                CssClass="table txt-small" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue">
                                                <AlternatingRowStyle CssClass="filaAlterna" />
                                                <RowStyle CssClass="fila" />
                                                <Columns>
                                                    <asp:BoundField HeaderText="Fecha" DataField="fecha_credito" />
                                                    <asp:BoundField HeaderText="Nombre" DataField="nombre" />
                                                    <asp:BoundField HeaderText="Cant Sol" DataField="cant_soli" />
                                                    <asp:BoundField HeaderText="Sal Cap" DataField="saldo_capital" />
                                                    <asp:BoundField HeaderText="Producto" DataField="producto" />
                                                    <asp:BoundField HeaderText="# Cuotas Mora" DataField="num_cuotas_en_mora" />
                                                    <asp:BoundField HeaderText="Dias Tot Mora" DataField="TOTAL_DIAS_MORA" />
                                                    <asp:BoundField HeaderText="# Credito" DataField="numero_credito" />
                                                    <asp:BoundField HeaderText="Estado" DataField="estado" />
                                                    <asp:BoundField HeaderText="Tipo Credito" DataField="PG" />
                                                </Columns>
                                                <FooterStyle CssClass="pieTabla" />
                                                <HeaderStyle CssClass="cabeceraTabla" />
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

                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;" class="modal">
                <iframe id="frameeditexpanse" frameborder="0"
                    src="ListadoSocioPopup.aspx?tipo=1&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel1" Drag="true" OkControlID="btnOkay1" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="Panel22" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>


            <div id="Panel22" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="frmPlanCuentasFlujoCaja.aspx" class="col-10" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel2" Drag="true" OkControlID="btnOkay2" OnCancelScript="Cancelar2();"
                OnOkScript="NewExpanseOkay2();" PopupControlID="Panel222" TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>
            <div id="Panel222" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="frmPlanCuentasInfFinanciera.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel3" Drag="true" OkControlID="btnOkay3" OnCancelScript="Cancelar3();"
                OnOkScript="NewExpanseOkay3();" PopupControlID="Panel33" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay3" value="Done" type="button" />
                <input id="btnCancel3" value="Cancel" type="button" />
            </div>
            <div id="Panel33" style="display: none;" class="modal">
                <iframe id="Iframe3" frameborder="0" src="ListadoCreditoSocio.aspx?producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                <%----%>
            </div>

            <asp:LinkButton ID="LinkButton4" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel4" Drag="true" OkControlID="btnOkay4" OnCancelScript="Cancelar4();"
                OnOkScript="NewExpanseOkay4();" PopupControlID="Panel44" TargetControlID="LinkButton4">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay4" value="Done" type="button" />
                <input id="btnCancel4" value="Cancel" type="button" />
            </div>

            <div id="Panel44" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="resumenflujo.aspx?moneda=<%= txtMoneda.Text %>&numcredito=<%= txtNumCreditoAux.Text %>&codigosocio=<%= txtCodigoSocioAux.Text %>&cantidadsolicitada=<%= txtCantSolSocio.Text %>"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server"
                CancelControlID="btnCancelG" Drag="true" OkControlID="btnOkayG" OnCancelScript="CancelarG();"
                OnOkScript="NewExpanseOkayG();" PopupControlID="PanelG" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayG" value="Done" type="button" />
                <input id="btnCancelG" value="Cancel" type="button" />
            </div>

            <%--class="modal"--%>
            <div id="PanelG" style="display: none;">
                <%--class="modal-itemPopup"--%>
                <iframe id="Iframe5" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="cmdBuscarSocio" runat="server" Text="Button" OnClick="cmdBuscarSocio_Click"
                Style="display: none;" />
            <asp:Button ID="cmbCantSolicitadaSocio" runat="server" Text="Button" Style="display: none;"
                OnClick="cmbCantSolicitadaSocio_Click" />
            <asp:Button ID="cmbSacaConfiguracion" runat="server" Text="Button" Style="display: none;"
                OnClick="cmbSacaConfiguracion_Click" />
            <asp:Button ID="cmdNewNegociacion" runat="server" Text="Nueva Fila Negocio" Style="display: none;"
                OnClick="cmdNewNegociacion_Click" />
            <asp:Button ID="btnCalculaVentas" runat="server" OnClick="btnCalculaVentas_Click" Text="Button" Style="display: none;" />
            <asp:Button ID="cmdRefrescar" runat="server" Text="Button" Style="display: none;"
                OnClick="cmdRefrescar_Click" />
            <asp:Button ID="cmdRefrescarInfFinanciera" runat="server" Text="Button" Style="display: none;"
                OnClick="cmdRefrescarInfFinanciera_Click" />
            <asp:Button ID="cmdBuscarCredito" runat="server" Style="display: none;" Text="busca cred"
                OnClick="cmdBuscarCredito_Click" />
            <asp:Button ID="cmdRefrescaTablaAmortizacion" runat="server" Style="display: none;" Text="Refresca Credito"
                OnClick="cmdRefrescaTablaAmortizacion_Click" />

            <asp:Panel ID="pnlCreditoVigentes" runat="server" CssClass="modal">
                <div id="Div4" class="modal-container" runat="server">
                    <div class="modal-header">
                        <h2>LISTA DE CRÉDITOS VIGENTES</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancelcv();">
                        <span class="modal-close fa fa-times-circle color-desire txt-big"></span>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel9" runat="server" ScrollBars="Vertical" Height="200px" CssClass="tablaFija">
                            <asp:GridView ID="grdCreditoVigentes" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No hay Datos..."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Num.Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_PRODUCTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCreditoGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CREDITO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto Soli.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoSolicitadoGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MONTO_SOLICITADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Saldo Capital">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoCapitalGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SALDO_CAPITAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Interes">
                                        <ItemTemplate>
                                            <asp:Label ID="lblInteresGRDCREDVIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"INTERES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelec" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>

                        <div class="col-10 flex flex-just-end">
                            <div class="col-3">
                                <asp:Label ID="Label81" runat="server" Text="Total Saldo Capital:" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="lblTotalSaldoCapital" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                        </div>

                        <div>
                            <input id="btnCancelCN" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="DivTabRol" class="modal-container" runat="server">
                    <div class="modal-header">
                        <h2>LISTA DE CREDITOS LIQUIDADOS DEL SOCIO</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel1();">
                        <span class="modal-close fa fa-times-circle color-desire txt-big"></span>
                    </div>
                    <div class="modal-content">
                        <div>
                            <asp:Panel ID="Panel17" runat="server" ScrollBars="Vertical" Height="200px" CssClass="tablaFija">
                                <asp:GridView ID="grdCreditosLiquidados" runat="server" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%"
                                    OnSelectedIndexChanged="grdCreditosLiquidados_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodDredGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodProGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Des. Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesProGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_PRODUCTO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSocioGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombres">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombresGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFecCredGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CREDITO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cant. Soli.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCanSoliGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CANT_SOLI") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Est. Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstCredGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CRED") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Des. Est. Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesEstCredGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_ESTADOCRED") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Ofi. Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOfiCredGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OFICRE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nom. Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOfiGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES_OFICIAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="OBS">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOBSGRDLISTCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBS") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                        <div>
                            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <br>
            <asp:Panel ID="pnlCargaBusquedaSector" runat="server" CssClass="modal">
                <div id="Div1" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>SECTOR</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>
                    <div class="TitlebarRight" onclick="cancel1();">
                        <span class="modal-close fa fa-times-circle color-desire"></span>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div style="margin-right: 10px">
                                <asp:Label ID="lblSector" CssClass="txt-medium" runat="server" Text="Buscar Sector : "></asp:Label>
                            </div>
                            <div style="margin-right: 10px">
                                <asp:TextBox ID="txtFiltro" CssClass="txt-medium" runat="server" Width="300px"></asp:TextBox>
                            </div>
                            <div style="margin-right: 10px">
                                <label for="MainContent_btnSector" class="fa fa-search" runat="server"></label>
                                <asp:Button ID="btnSector" runat="server" Style="display: none" OnClick="btnSector_Click" CssClass="fa fa-search btn bg-high-blue color-white" />
                            </div>
                        </div>
                        <br />
                        <div class="col-10 flex">
                            <asp:Panel ID="Panel12" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 250px">
                                <asp:GridView ID="grdSectores" runat="server" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-blue-horizon"
                                    AutoGenerateColumns="False" CssClass="table" EmptyDataText="No hay Datos..."
                                    OnSelectedIndexChanged="grdSectores_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Sector">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion Sector">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                        <div class="col-10">
                            <input id="Button3" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlActividad" runat="server" CssClass="modal">
                <div id="Div2" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>ACTIVIDAD</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div style="margin-right: 10px">
                                <asp:Label ID="Label70" CssClass="txt-medium" runat="server" Text="Buscar Actividad: "></asp:Label>
                            </div>
                            <div style="margin-right: 10px">
                                <asp:TextBox ID="txtBuscaActividad" CssClass="txt-medium" runat="server" Width="300px"></asp:TextBox>
                            </div>
                            <div style="margin-right: 10px">
                                <label for="MainContent_btnBuscaAct" class="fa fa-search" runat="server"></label>
                                <asp:Button ID="btnBuscaAct" runat="server" Style="display: none" OnClick="btnBuscaAct_Click" CssClass="fa fa-search btn bg-high-blue color-white" />
                            </div>
                        </div>

                        <div class="col-10 flex" style="margin-top: 5px">
                            <asp:Panel ID="Panel7" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 250px">
                                <asp:GridView ID="grdActividad" runat="server" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-blue-horizon"
                                    AutoGenerateColumns="False" CssClass="table" EmptyDataText="No ha encontrado ninguna actividad..."
                                    OnSelectedIndexChanged="grdActividad_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Nivel">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivelGRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NIVEL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Código">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoGRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Niv.4">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoNivel4GRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_NIVEL4") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Niv.3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoNivel3GRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_NIVEL3") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Niv.2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoNivel2GRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_NIVEL2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Niv.1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoNivel1GRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_NIVEL1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip.Niv.1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripNivel1GRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descrip_nivel1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlAutorizarDembolso" runat="server" CssClass="modal">
                <div id="Div3" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>AUTORIZAR DESEMBOLSO</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <asp:Label ID="Label79" runat="server" Text="Razón por la que el socio no autoriza el desembolso por la APP"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <asp:TextBox ID="txtObservacionesDesembolso" CssClass="col-10" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-10 flex" style="margin-top: 5px">
                            <asp:Button ID="btnGuardarDesembolso" runat="server" Text="Guardar" OnClick="btnGuardarDesembolso_Click" CssClass="col-10" />
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <asp:Label ID="lblMensajeDesembolso" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlExcepcionesCredito" runat="server" CssClass="modal">
                <div id="Div5" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>EXCEPCIONES DEL CRÉDITO</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap" style="margin-bottom: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label83" runat="server" Text="Número de Crédito: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNumeroCreditoExc" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                        </div>
                        <asp:GridView ID="grdExcepcionesCredito" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                            EmptyDataText="No existen registro..." runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuarioGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_NOMBRES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoExcepcionGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EXCEPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionExcepcionGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_EXCEPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Crédito" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCreditoGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaGRDEXCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton9" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender11"
                TargetControlID="LinkButton9"
                BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelCN"
                PopupControlID="pnlCreditoVigentes"
                runat="server">
            </asp:ModalPopupExtender>

            <asp:LinkButton ID="LinkButton6" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender7"
                TargetControlID="LinkButton6"
                BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC"
                PopupControlID="pnlCargaBusqueda"
                runat="server">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkLN" value="Done" type="button" />
                <input id="btnCancelLN" value="Cancel" type="button" />
            </div>
            <asp:Button ID="Button11" runat="server" Text="Button" Style="display: none" />
            <div id="Panel11" style="display: none;">
                <iframe id="Iframe6"
                    frameborder="0"
                    src="LugaresPopup2.aspx?"
                    class="col-10"
                    style="position: fixed; top: 0; left: 0; height: 100vh;"
                    scrolling="auto"></iframe>
            </div>

            <asp:Label ID="lblMenSectorActividad" runat="server" ForeColor="#FF6600"></asp:Label>&nbsp; &nbsp;
            <asp:LinkButton ID="LinkSector" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender8"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkLN2"
                PopupControlID="pnlCargaBusquedaSector"
                TargetControlID="LinkSector" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkLN2" value="Done" type="button" />
                <input id="Button5" value="Cancel" type="button" />
            </div>


            <asp:LinkButton ID="LinkButton7" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender9"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkLNA"
                PopupControlID="pnlActividad"
                TargetControlID="LinkButton7" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkLNA" value="Done" type="button" />
                <input id="Button5A" value="Cancel" type="button" />
            </div>

            <asp:LinkButton ID="LinkButton8" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender10"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkAUTDESEM"
                PopupControlID="pnlAutorizarDembolso"
                TargetControlID="LinkButton8" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkAUTDESEM" value="Done" type="button" />
                <input id="ButtonAUTDESEM" value="Cancel" type="button" />
            </div>

            <asp:LinkButton ID="LinkButton10" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender12"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkExc"
                PopupControlID="pnlExcepcionesCredito"
                TargetControlID="LinkButton10" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkExc" value="Done" type="button" />
            </div>


            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="LinkButtonLICIFONDOS" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderLICIFONDOS" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="CancelarLF();" OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButtonLICIFONDOS">
            </asp:ModalPopupExtender>

            <div id="pnlConcep" style="display: none;">
                <iframe id="IframeLICIFONDOS" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--PRECANCELACIONES CREA-->
            <asp:LinkButton ID="LinkButton11" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender13" TargetControlID="LinkButton11"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                CancelControlID="btnCancelBI"
                PopupControlID="pnlBuscaInstituciones" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlBuscaInstituciones" CssClass="modal" runat="server">
                <div id="Div1Ins" style="" class="modal-container col-8">
                    <div class="modal-header" id="Div2Ins">
                        <h3>Busqueda de Instituciones</h3>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancelBI();"></span>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div id="divTipoInstituciones" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label86" runat="server" Text="Tipo Inst. Finan:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodTipInsFinan" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipInsFinan" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="ddlTipInsFinan_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="div7" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label87" runat="server" Text="Valor:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtValorInstitucion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValorInstitucion"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorInstitucion">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div id="div6" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label88" runat="server" Text="Nombre de la Institución:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon col-10" OnClick="btnBuscar_Click" Text="Buscar" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensajeInstituciones" Font-Size="14px" runat="server"></asp:Label>
                                </div>

                                <asp:Panel ID="Panel10" runat="server" CssClass="col-10" Style="height: 150px; margin-top: 5px" ScrollBars="Vertical">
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


                                            <asp:ButtonField CommandName="agregar" Text="Agregar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:ButtonField>

                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white" />
                                    </asp:GridView>
                                </asp:Panel>

                                <input id="btnCancelBI" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                            </div>
                            <div class="col-6 caja">
                                <asp:Panel ID="pnlInstitucionesSelec" runat="server" CssClass="col-10" Style="height: 270px;" ScrollBars="Vertical">
                                    <asp:GridView ID="grdInstitucionesSelec" runat="server" Width="100%" AutoGenerateColumns="False"
                                        CssClass="table" HeaderStyle-CssClass="table-header color-white"
                                        OnRowCommand="grdInstitucionesSelec_RowCommand" EmptyDataText="No Hay Datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Tipo Ins." HeaderStyle-CssClass="table-header color-white">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoInsGRDINSSELEC" Text='<%#Eval("codigo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Institución" HeaderStyle-CssClass="table-header color-white">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoInstitucionGRDINSSELEC" Text='<%#Eval("descripcion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cta.Corriente Ins." HeaderStyle-CssClass="table-header color-white" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCtaCorrienteInsGRDINSSELEC" Text='<%#Eval("cta_corriente") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Institución" HeaderStyle-CssClass="table-header color-white">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreInstitucionGRDINSSELEC" Text='<%#Eval("nombre_financiera") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor" HeaderStyle-CssClass="table-header color-white">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDINSSELEC" Text='<%#Eval("monto_cancelar") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:ButtonField>
                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" style="display: none" />
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImprimeSol" />
            <asp:PostBackTrigger ControlID="cmdImpPagare" />
            <asp:PostBackTrigger ControlID="cmdImpAutorizacion" />
            <asp:PostBackTrigger ControlID="cmdReImpLiquidacion" />
            <asp:PostBackTrigger ControlID="cmdReimInfTecnico" />
            <asp:PostBackTrigger ControlID="cmdImprimir" />
            <asp:PostBackTrigger ControlID="cmdImpInfTec" />
            <asp:PostBackTrigger ControlID="cmdReImpActa" />

        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
