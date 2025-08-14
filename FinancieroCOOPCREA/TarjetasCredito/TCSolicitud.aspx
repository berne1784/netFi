<%@ Page Title="Solicitud de Tarjeta de Crédito" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="TCSolicitud.aspx.cs" Inherits="TCSolicitud" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery.min.js"></script>
    <script>

        function NewExpanseOkm() {
        }
        function Cancelarm() {
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelpnlBuscar').click();
            __doPostBack("<%= btnSalirModalGestionTC.UniqueID %>", "");
        }

        function NewExpanseOkay1() {
            __doPostBack("<%= cmdRefrescar.UniqueID %>", "");
        }

        function NewExpanseOkay2() {
            __doPostBack("<%= cmdRefrescarInfFinanciera.UniqueID %>", "");
        }

        // INICIO - Acordeon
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
        // FIN - Acordeon

        // INICIO - Abrir modal buscar socio
        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }
        // FIN - Abrir modal buscar socio

        function NewExpanseOkay3() {
            document.getElementById('<%=txtNroSolicitud.ClientID %>').value = window.parent.document.getElementById('txtNumeroSolcitud').value;
            document.getElementById('<%=txtCodigoSocioAux.ClientID %>').value = window.parent.document.getElementById('txtCodigoSocioOculto').value;
            document.getElementById('<%=txtTipoSolicitudAux.ClientID %>').value = window.parent.document.getElementById('txtTipoSolicitud').value;
            document.getElementById('<%=txtEstadoSolicitudAux.ClientID %>').value = window.parent.document.getElementById('txtEstadoSolicitud').value;

            __doPostBack("<%= btnRecueperaDatosSoli.UniqueID %>", "");
        }

        function NewExpanseOkay4() {
            document.getElementById('<%=txtCodigoSocioAux.ClientID %>').value = window.parent.document.getElementById('txtCodigoSocioOculto').value;
            document.getElementById('<%=txtTModalValidacionAux.ClientID %>').value = window.parent.document.getElementById('txtTModalValidacion').value;


            __doPostBack("<%= btnRecueperaDatosSoliM.UniqueID %>", "");
        }

        function EliminarCookie() {
            document.cookie = 'IdAcordeon=0';
        }

        function mostrarAcorMode() {
            document.getElementById('acordeonModelo').style.display = 'block';
        }

        function mostrarAcorManual() {
            document.getElementById('acordeonPM').style.display = 'block';
        }

        function ocultarAcordeon() {
            document.getElementById('acordeonPM').style.display = 'none';
            document.getElementById('acordeonModelo').style.display = 'none';
        }

        function mostrarMensaje() {
            alert("CONSULTA EQUIFAX REALIZADA");
        }

        function cargarEstados() {
            __doPostBack("<%= btnCargaEstado.UniqueID %>", "");
        }
		function activaPasosM(sEstadoCredito) {

            if (sEstadoCredito == 'R') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
            }

            if (sEstadoCredito == 'E') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
                $('#A').addClass('activo');
                $('#E').addClass('activo');
            }
        }									   			
        function activaPasos(sEstadoCredito) {

            // window.parent.document.getElementById('acordeonPM').style["display"] = "block";
            //document.getElementById('acordeonPM').style.visibility = 'visible'

           // document.getElementById('acordeonPM').style.display = 'block';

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

            if (sEstadoCredito == 'A' || sEstadoCredito == 'N' || sEstadoCredito == 'D') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
                $('#A').addClass('activo');

                if (sEstadoCredito == 'N') {
                    $('#A').text("Negado");
                }

                if (sEstadoCredito == 'D') {
                    $('#A').text("Devolución");
                }
            }

            if (sEstadoCredito == 'E') {
                $('#P').addClass('activo');
                $('#T').addClass('activo');
                $('#R').addClass('activo');
                $('#A').addClass('activo');
                $('#E').addClass('activo');
            }
        }

        function ValidaCupo() {
            __doPostBack("<%= btnValidaCupo.UniqueID %>", "");
        }

		function ValidaCupoM() {
            __doPostBack("<%= btnValidaCupoM.UniqueID %>", "");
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

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocioGar.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnDatosSocioGarante.UniqueID %>", "");
        }

        function nombreGarante() {
            __doPostBack("<%= btnDatosSocioGarante.UniqueID %>", "");
        }

        function NuevaPestana() {
            var sCodigoSocio = document.getElementById('<%=txtCodigoSocioGar.ClientID %>').value
            if (sCodigoSocio.length != 0) {
                window.open('../InformacioSocio.aspx?sCodSocio=' + (sCodigoSocio), '_ blank');
            }
            else {
                alert("No se puede verificar la información del socio debido a que no existe el código.")
            }
        }

        function Cancelari() {
            __doPostBack("<%= btnRecueperaDatosSoli.UniqueID %>", "");
        }


        function CheckOtherIsCheckedByGVIDM(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdDetalleCuentasM.ClientID%>");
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

        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdDetalleCuentasM.ClientID%>");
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


    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <asp:Label ID="lblError" runat="server"></asp:Label>
            <div style="display: none">
                <asp:Label ID="lblURL" runat="server"></asp:Label>
                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                <asp:Label ID="lblTipoTransaccion" runat="server"></asp:Label>
            </div>
            <!-- INFO DE LA SESION -->
            <div class="col-10" style="display: none">
                <div>
                    <asp:Label ID="Label1" runat="server" Text="Moneda" Visible="false"></asp:Label><br />
                    <asp:TextBox ID="txtMoneda" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px"></asp:TextBox>
                    <asp:DropDownList ID="cmbMoneda" Visible="false" runat="server" Width="89px"
                        AutoPostBack="True" CssClass="configuracionControles">
                    </asp:DropDownList>
                </div>
                <div style="margin-left: 10px">
                    <asp:Label ID="Label2" runat="server" Visible="false" Text="Tipo Cliente"></asp:Label><br />
                    <asp:TextBox ID="txtTipoPersona" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px"></asp:TextBox>
                    <asp:DropDownList ID="cmbTipoPersona" Visible="false" runat="server" Width="79px"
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
                    <asp:TextBox ID="txtTipoSolicitudAux" runat="server" Width="50px"></asp:TextBox>
                    <asp:TextBox ID="txtEstadoSolicitudAux" runat="server" Width="50px"></asp:TextBox>
                    <asp:TextBox ID="txtTModalValidacionAux" runat="server" Width="50px"></asp:TextBox>
					<asp:TextBox ID="txtTAprobarModelo" runat="server" Width="50px"></asp:TextBox>																			  
                    <asp:Label ID="lblTieneLicitud" runat="server"></asp:Label>
                    <asp:Label ID="lblSecuenciaLicitud" runat="server"></asp:Label>
                </div>
            </div>

            <!-- PASOS E INFORMACION DE LA SOLICITUD -->
            <div class="col-10 flex flex-wrap" style="margin-bottom: 10px;">
                <div class="col-3 caja">
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <span>Nro. Solicitud:</span>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" Font-Size="17px" CssClass="col-10 txt-align-center"></asp:TextBox></td>
                        </div>
                    </div>
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <span>Nro. de Tarjeta:</span>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNroTarjeta" runat="server" CssClass="col-10 txt-align-center"></asp:TextBox></td>
                        </div>
                    </div>
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <span>Canal:</span>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNombreCanal" runat="server" CssClass="col-10 txt-align-center"></asp:TextBox></td>
                        </div>
                    </div>
                    <div class="caja flex flex-just-s-between">
                        <div class="col-5">
                            <asp:Label ID="Label25" runat="server" Text="Estado: "></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:DropDownList ID="cmbEstado" runat="server" BackColor="#FFFF66" Font-Bold="True" Font-Size="12pt" ForeColor="#000066" Style="margin-left: 1px" CssClass="col-10" Enabled="False" EnableTheming="True">
                                <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                <asp:ListItem Value="D">Devolución</asp:ListItem>
                                <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                <asp:ListItem Value="T">Aprobación Técnica</asp:ListItem>
                                <asp:ListItem Value="R">Revisión</asp:ListItem>
                                <asp:ListItem Value="N">Negado</asp:ListItem>
                                <asp:ListItem Value="E">Entregado</asp:ListItem>
                                <asp:ListItem Value="X">Excepción</asp:ListItem>
                                <asp:ListItem Value="V">Vinculado</asp:ListItem>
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
                                <li id="E">Entregado</li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <!-- CONTENEDOR OPCIONES -->
                <div class="col-2 caja" style="width: 15%">
                    <div class="caja">
                        <asp:Label ID="Label27" runat="server" Text="Fecha"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="col-10"></asp:TextBox></td>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscarSolicitud" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarSolicitud_Click" />
                        <asp:Button ID="btnRecueperaDatosSoli" runat="server" Text="Button" Style="display: none" OnClick="btnRecueperaDatosSoli_Click" />
                        <asp:Button ID="btnRecueperaDatosSoliM" runat="server" Text="Button" Style="display: none" OnClick="btnRecueperaDatosSoliM_Click" />
                        <asp:Button ID="btnCargaEstado" runat="server" Text="Button" Style="display: none" OnClick="btnCargaEstado_Click" />
                        <input id="txtNumeroSolcitud" type="hidden" />
                        <input id="txtCodigoSocioOculto" type="hidden" />
                        <input id="txtTipoSolicitud" type="hidden" />
                        <input id="txtEstadoSolicitud" type="hidden" />
                        <input id="txtTModalValidacion" type="hidden" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>

                    <asp:Panel ID="pnlImpresiones" CssClass="col-10" runat="server">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label28" runat="server" Text="Impresiones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnImpresionSolicitud" runat="server" Text="Imp.Solicitud" CssClass="col-10" OnClick="btnImpresionSolicitud_Click" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnInfoTecnico" runat="server" Text="Imp.Acta Tecnica" CssClass="col-10" OnClick="btnInfoTecnico_Click" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnImpContrato" runat="server" Text="Contrato" CssClass="col-10" OnClick="btnImpContrato_Click" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnDigitalizacion" runat="server" Text="Digitalizacion" CssClass="col-10" OnClick="btnDigitalizacion_Click" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnEnvBanAnalista" runat="server" Text="Enviar bandeja Analista de TC" CssClass="col-10" OnClick="btnEnvBanAnalista_Click" />
                        </div>

                        <div id="divRecSoli" runat="server" class="col-10 caja" style="margin-top: 5px">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label30" runat="server" Text="Recuperar Solicitud" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 caja" style="margin-top: 5px">
                                <asp:Button ID="btnRecuperarSoli" runat="server" Text="Recuperar" OnClick="btnRecuperarSoli_Click" CssClass="col-10 bg-blue-horizon" />
                            </div>
                        </div>

                        <div id="divNegarSolicitud" runat="server" class="col-10 caja" style="margin-top: 5px">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label31" runat="server" Text="Negar Solicitud" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 caja" style="margin-top: 5px">
                                <asp:Button ID="btnNegarSolicitud" runat="server" Text="Negar Solicitud" OnClick="btnNegarSolicitud_Click" CssClass="col-10 bg-blue-horizon" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>

                <!-- CONTENEDOR ACORDEON -->
                <div class="col-8 caja" style="width: 85%">
                    <!-- CABECERA - INFORMACION SOCIO -->
                    <div class="col-10 flex caja" style="margin-bottom: 10px;">
                        <div>
                            <asp:Label ID="Label6" runat="server" Text="Nro.Socio"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNroSocio" runat="server" Width="90px" CssClass="configuracionControles" OnTextChanged="txtNroSocio_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Numbers"
                                runat="server" TargetControlID="txtNroSocio">
                            </asp:FilteredTextBoxExtender>

                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoSocio" type="hidden" />
                            <asp:Button ID="btnDatosSocio" runat="server" Text="Button" Style="display: none" OnClick="btnDatosSocio_Click" />
                        </div>
                        <div style="margin-left: 10px">
                            <asp:Label ID="Label7" runat="server" Text="Socio"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNombreSocio" runat="server" Width="300px" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                            <asp:Button ID="Button2" runat="server" Text="Button" Visible="False" />
                        </div>
                        <div style="margin-left: 10px">
                            <asp:Label ID="Label8" runat="server" Text="C.I."></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNorIdentificacion" runat="server" Width="100px" Enabled="False"></asp:TextBox>
                            <asp:Label ID="lblTipoPersona" runat="server" Visible="false"></asp:Label>
                        </div>
                    </div>

                    <!--- ACORDEON -->
                    <div id="acordeonPM" class="acordeon col-10" style="display: none">
                        <!--DATOS DE LA TARJETA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="datos_tarjeta">DATOS DE LA TARJETA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <!-- CUENTAS DEL SOCIO -->
                                    <div class="col-10 flex">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10">
                                                <div class="col-10 flex flex-just-center">
                                                </div>
                                            </div>
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoProdAH" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblNumCuentaAH" runat="server" Visible="false"></asp:Label>
                                                <asp:TextBox ID="txtIDCuenta" runat="server" Style="display: none"></asp:TextBox>
                                            </div>
                                            <br />
                                            <br />
                                        </div>
                                    </div>

                                    <!-- INFORMACION DE LA TARJETA -->
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5 caja">
                                            <!-- VINCULADO -->
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label4" runat="server" Text="Vinculado:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:RadioButtonList ID="rblSocioVinculado" Enabled="false" CssClass="txt-small" RepeatDirection="Vertical" runat="server">
                                                        <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label5" runat="server" Text="BIN:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtBin" Enabled="false" CssClass="col-5" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label9" runat="server" Text="Cupo solicitado:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtCupoSolicitado" CssClass="col-5 txt-align-right" OnBlur="ValidaCupo();" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtCupoSolicitado"
                                                        FilterType="Custom, Numbers" runat="server">
                                                    </asp:FilteredTextBoxExtender>
                                                    <asp:Button ID="btnValidaCupo" OnClick="btnValidaCupo_Click" Style="display: none" runat="server" Text="Button" />
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label11" runat="server" Text="E-mail:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtEmail" CssClass="col-9" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label12" runat="server" Text="Tipo de pago:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:DropDownList ID="ddlTipoPago" CssClass="col-9" runat="server">
                                                        <asp:ListItem Selected="True" Value="1">Pago Minimo</asp:ListItem>
                                                        <%--<asp:ListItem Value="2">Pago total de la cuota</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label13" runat="server" Text="Tipo de cobro:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:DropDownList ID="ddlTipoCobro" CssClass="col-9" runat="server">
                                                        <asp:ListItem Selected="True" Value="D">Débito automático</asp:ListItem>
                                                        <%--<asp:ListItem Value="E">Pago en efectivo</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label15" runat="server" Text="Nombre del plástico:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlNombrePlastico" CssClass="col-9" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <%--Se agrega punto Georeferencial--%>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label34" runat="server" Text="Punto Georeferencial:"></asp:Label>
                                                </div>

                                                <div class="col-2">
                                                    <asp:TextBox ID="txtLatitud" CssClass="col-9" runat="server" placeholder="Latitud" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:TextBox ID="txtLongitud" CssClass="col-9" runat="server" placeholder="Longitud" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:LinkButton ID="btnVerMapa" CssClass="col-9 txt-small" Text="Ver Mapa" runat="server" OnClick="btnVerMapa_Click"></asp:LinkButton>
                                                </div>
                                            </div>

                                             <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label14" runat="server" Text="Seguro de Desgravamen:"></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:LinkButton ID="btnVerSeguro" CssClass="col-9 txt-small" Text="Ver detalles" runat="server" OnClick="btnVerSeguro_Click"></asp:LinkButton>
                                                </div>
                                                <div class="col-4">
                                                    <asp:CheckBox ID="chkSeguroManual" runat="server" AutoPostBack="true" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label17" runat="server" Text="Garante:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox ID="chkGarante" runat="server" AutoPostBack="true" OnCheckedChanged="chkGarante_CheckedChanged" />
                                                </div>
                                            </div>

                                            <div id="divDatosGarante" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label29" runat="server" Text="Nombre Garante:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoSocioGar" CssClass="col-2" OnBlur="nombreGarante();" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCodSocio_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodigoSocioGar" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                    <asp:TextBox ID="txtNombreSocioGar" CssClass="col-7" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnBuscaSocioGarante" runat="server" Text="..." />
                                                    <asp:Button ID="btnDatosSocioGarante" runat="server" Text="Button" Style="display: none" OnClick="btnDatosSocioGarante_Click" />
                                                    <asp:LinkButton ID="lnkVerInfoGarante" CssClass="txt-small" runat="server" OnClientClick="NuevaPestana();">Ver Datos Garante</asp:LinkButton>

                                                    <asp:ModalPopupExtender ID="btnBuscaSocioGarante_ModalPopupExtender" runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                                        PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                                        TargetControlID="btnBuscaSocioGarante">
                                                    </asp:ModalPopupExtender>

                                                    <input id="Hiddeni" type="hidden" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <asp:Label ID="Label16" runat="server" Text="Lugar de entrega"></asp:Label>
                                                <br />
                                                <div style="display: none">
                                                    <asp:Label ID="lblLugarEntrega" runat="server"></asp:Label>
                                                    <asp:Label ID="lblDireccion" runat="server"></asp:Label>
                                                    <asp:Label ID="lblNomAgencia" runat="server"></asp:Label>
                                                </div>
                                                <asp:Panel ID="Panel2" runat="server" CssClass="col-10" ScrollBars="Vertical" Height="100px">
                                                    <asp:GridView ID="grdLugarEntrega" Width="100%" runat="server" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdLugarEntrega_RowCommand"
                                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro." OnRowDataBound="grdLugarEntrega_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Lugar entrega">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLugarEntregaGRDLUGENT" Text='<%# Bind ("LUGAR_ENTREGA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Dirección">
                                                                <ItemTemplate>
                                                                    <asp:DropDownList ID="ddlDireccionSucursal" AutoPostBack="true" Enabled="false" OnSelectedIndexChanged="ddlDireccionSucursal_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                                    <asp:Label ID="lblDireccionGRDLUGENT" Text='<%# Bind ("direccion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                                <ItemStyle ForeColor="#000066" />
                                                            </asp:ButtonField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px" id="divCheckGestionTC" runat="server">
                                                <div class="col-2">
                                                    <asp:Label ID="Label35" runat="server" Text="Tarjeta en Gestión:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox ID="chkGestionTarjeta" runat="server" AutoPostBack="true" OnCheckedChanged="chkGestionTarjeta_CheckedChanged" />
                                                </div>
                                            </div>

                                            <div id="divTarjetaGestion" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <%--<asp:Label ID="Label37" runat="server" Text="Nombre Garante:"></asp:Label>--%>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtComentarioGestionTC" runat="server" TextMode="MultiLine" Height="50" CssClass="col-9"></asp:TextBox>
                                                    <asp:LinkButton ID="btnVerComentariosGestionTC" CssClass="txt-small" runat="server" OnClick="ViewDataGestionTC">Ver Comentario</asp:LinkButton>
                                                </div>

                                                <div class="col-5"></div>
                                                <div class="col-5">
                                                    <asp:Button ID="btnGuardarGestionTC" runat="server" Text="Guardar" OnClick="btnGuardarGestionTC_Click" />
                                                </div>
                                            </div>
                                            <%--Para mostrar el popup de los Comentarios Gesión Tarjeta--%>
                                            <asp:LinkButton ID="Linkbtn" runat="server"></asp:LinkButton>
                                            <asp:ModalPopupExtender
                                                ID="ModalPopupExtenderComentariosGestionTC" TargetControlID="Linkbtn"
                                                PopupControlID="pnlViewCommentsGestionTC" runat="server">
                                            </asp:ModalPopupExtender>

                                            <asp:Panel ID="pnlViewCommentsGestionTC" runat="server" CssClass="modal" Style="display: none">
                                                <div class="modal-container col-4">
                                                    <div class="modal-header" style="text-align: center">
                                                        <div class="TitlebarLeft" style="text-align: center">
                                                            <h4>Historial Gestión Tarjetas de Crédito</h4>
                                                        </div>
                                                        <div class="TitlebarRight" onclick="cancelB();">
                                                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                                        </div>
                                                    </div>

                                                    <div class="modal-content">
                                                        <div class="col-10" style="margin-top: 5px">
                                                            <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" ScrollBars="Vertical" Height="200px">
                                                                <asp:GridView ID="grdComentariosGestionTC" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                                                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Nro" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblNumeroComentarioGRDTABAMOR" Text='<%# Eval ("ORDEN_COMENTARIO") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Fecha Comentario">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblFComentarioGRDCGTC" Text='<%# Convert.ToDateTime(Eval ("FECHA_COMENTARIO")).ToString("dd/MM/yyyy HH:mm")  %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Descripción">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDescripcionGRDCGTC" Text='<%# Eval ("COMENTARIO").ToString().ToUpper() %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Usuario">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblUsuarioGRDCGTC" Text='<%# Eval ("NOMBRE_USUARIO") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </asp:Panel>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <div style="display: none">
                                                <asp:Button ID="btnSalirModalGestionTC" runat="server" Text="Salir" CssClass="col-10" Width="100px" />
                                                <input id="btnCancelpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                                            </div>
                                        </div>

                                        <div class="col-5 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label3" runat="server" Text="Cuentas del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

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
                                                                <asp:CheckBox ID="chkCalculaSaldo" runat="server" AutoPostBack="True" Checked='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO").ToString()!="0"   ? true : false %> ' /><asp:TextBox ID="txtSaldo" runat="server"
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
                                </div>
                            </div>
                        </div>

                        <!--FLUJO DE CAJA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="flujo_caja">FLUJO DE CAJA</div>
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
                                                    <asp:CheckBox ID="chkTieneNegocio" runat="server" AutoPostBack="True" Text="SI/NO" />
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
                                                    CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Num">
                                                            <ItemTemplate>
                                                                <%--<asp:Label ID="lblSec" runat="server"
                                                                    Text='<%# DataBinder.Eval(Container.DataItem, "RowNumber")%>'>
                                                                </asp:Label>--%>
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
                                            <asp:Button ID="cmdIngresosEgresos" runat="server" Text="INGRESOS - EGRESOS" OnClick="cmdIngresosEgresos_Click" />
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
                                                                <asp:TemplateField HeaderText="Código">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodigoGRDING" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDescripionGRDING" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorGRDING" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblObservacionesGRDING" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="eliminar" ItemStyle-ForeColor="#990033" Text="Eliminar" />
                                                            </Columns>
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
                                                            CellPadding="4" ForeColor="#333333" GridLines="None"
                                                            CssClass="table" Width="100%" OnRowCommand="grdEgresos_RowCommand"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                            EmptyDataText="No hay Datos...">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Código">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodigoGRDEGR" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDescripionGRDEGR" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorGRDEGR" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblObservacionesGRDEGR" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="eliminar" ItemStyle-ForeColor="#990033" Text="Eliminar" />
                                                            </Columns>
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
                                                <div style="margin-right: 30px; display: none">
                                                    <asp:Label ID="lblEtiquetaTotGenInd" runat="server" Text="Total General"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblTotalIngresosGeneral" runat="server"></asp:Label>
                                                </div>
                                                <div style="margin-right: 30px">
                                                    <asp:Label ID="Label62" runat="server" Text="Saldo Neto"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblSaldoNeto" runat="server"></asp:Label>
                                                </div>
                                                <div style="margin-right: 30px; display: none">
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

                        <!--INFORMACIÓN FINANCIERA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="info_financiera">INFORMACIÓN FINANCIERA</div>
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
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="table" OnRowCommand="grdActivos_RowCommand"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDACT" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripionGRDACT" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDACT" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRDACT" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="eliminar" ItemStyle-ForeColor="#990033" Text="Eliminar" />
                                                        </Columns>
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
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="table" OnRowCommand="grdPasivos_RowCommand"
                                                        HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue"
                                                        EmptyDataText="No hay Datos...">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDPAS" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripionGRDPAS" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDPAS" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRDPAS" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="eliminar" ItemStyle-ForeColor="#990033" Text="Eliminar" />
                                                        </Columns>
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

                        <!--INFORME TÉCNICO-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="informe_tecnico">INFORME TÉCNICO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <asp:Panel ID="pnlInfoTec" CssClass="col-10 flex flex-wrap" runat="server">
                                        <div class="col-4 caja">
                                            <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                                                <div class="col-3"></div>
                                                <div class="col-10">
                                                    <asp:Label ID="lblEtiquetaRS" runat="server" Text="Calificación Equifax" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label26" runat="server" Text="Score Deudor: "></asp:Label>
                                                </div>
                                                <div class="col-7 caja">
                                                    <asp:Label ID="lblScoreDeudorSocio" Font-Bold="true" CssClass="txt-big" ForeColor="#000066" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label19" runat="server" Text="Segmentación: "></asp:Label>
                                                </div>
                                                <div class="col-7 caja">
                                                    <asp:Label ID="lblSegmentacionSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label36" runat="server" Text="Tipo de Producto: "></asp:Label>
                                                </div>
                                                <div class="col-7 caja">
                                                    <asp:Label ID="lblTipoProductoSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-6 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                                <asp:Label ID="Label44" runat="server" Text="ANALISIS DE LAS 5 C" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label50" runat="server" Text="ASPECTO" CssClass="col-2" Style="margin-left: auto; margin-right: auto; text-align: center;" Font-Bold="true"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="Label51" runat="server" Text="OBSERVACIÓN" CssClass="col-8" Style="margin-left: auto; margin-right: auto; text-align: center;" Font-Bold="true"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label45" runat="server" Text="CARÁCTER:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCaracterObservacion" runat="server" CssClass="col-9" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label46" runat="server" Text="CAPACIDAD DE GESTIÓN:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCapacidadGestionObservacion" runat="server" CssClass="col-9" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label47" runat="server" Text="CAPITAL:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCapitalObservacion" runat="server" CssClass="col-9" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label48" runat="server" Text="COLATERAL:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtColateralObservacion" runat="server" CssClass="col-9" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label49" runat="server" Text="CONDICIONES:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCondicionesObservacion" runat="server" CssClass="col-9" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label32" runat="server" Text="Observaciones y aclaratoria" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:TextBox ID="txtObservacionesAclaratorias" CssClass="col-10" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardarInfoTecnico" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarInfoTecnico_Click" />
                                            </div>
                                        </div>
                                        <div style="display: none">
                                            <asp:Label ID="lblCupoAprobadoSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!--- ACORDEON MODELO-->
                    <div id="acordeonModelo" class="acordeon col-10" style="display: none">
                        <!--DATOS DE LA TARJETA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="datos_tarjetaM">DATOS DE LA TARJETA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <!-- CUENTAS DEL SOCIO -->
                                    <div class="col-10 flex">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10">
                                                <div class="col-10 flex flex-just-center">
                                                </div>
                                            </div>
                                            <div class="col-10">
                                                <asp:Label ID="Label37" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="Label38" runat="server" Visible="false"></asp:Label>
                                                <asp:TextBox ID="TextBox1" runat="server" Style="display: none"></asp:TextBox>
                                            </div>
                                            <br />
                                            <br />
                                        </div>
                                    </div>

                                    <!-- INFORMACION DE LA TARJETA -->
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5 caja">
                                            <!-- VINCULADO -->
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label40" runat="server" Text="Vinculado:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:RadioButtonList ID="rblSocioVinculadoM" Enabled="false" CssClass="txt-small" RepeatDirection="Vertical" runat="server">
                                                        <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label41" runat="server" Text="BIN:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtBINM" Enabled="false" CssClass="col-5" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label42" runat="server" Text="Cupo Preaprobado:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtCupoPreM" Enabled="false" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label43" runat="server" Text="E-mail:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtMailM" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label112" runat="server" Text="Cupo Solicitado:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtcupoSoliM" CssClass="col-5 txt-align-right" OnBlur="ValidaCupoM();" runat="server"></asp:TextBox>
													<asp:Button ID="btnValidaCupoM" OnClick="btnValidaCupoM_Click" Style="display: none" runat="server" Text="Button" />
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label113" runat="server" Text="N. Celular:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtcelularM" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label52" runat="server" Text="Tipo de pago:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:DropDownList ID="ddlTipoPagoM" CssClass="col-9" runat="server">
                                                        <%-- <asp:ListItem Selected="True" Value="1">Pago Minimo</asp:ListItem>
                                                        <%--<asp:ListItem Value="2">Pago total de la cuota</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label53" runat="server" Text="Tipo de cobro:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:DropDownList ID="ddlTipoCobroM" CssClass="col-9" runat="server">
                                                        <%-- <asp:ListItem Selected="True" Value="D">Débito automático</asp:ListItem>
                                                        <%--<asp:ListItem Value="E">Pago en efectivo</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label66" runat="server" Text="Nombre del plástico:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlNombrePlasticoM" CssClass="col-9" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <%--Se agrega punto Georeferencial--%>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label67" runat="server" Text="Punto Georeferencial:"></asp:Label>
                                                </div>

                                                <div class="col-2">
                                                    <asp:TextBox ID="txtLatitudM" CssClass="col-9" runat="server" placeholder="Latitud" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:TextBox ID="txtLongitudM" CssClass="col-9" runat="server" placeholder="Longitud" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-2">
                                                    <asp:LinkButton ID="LinkButton4" CssClass="col-9 txt-small" Text="Ver Mapa" runat="server" OnClick="btnVerMapa_Click"></asp:LinkButton>
                                                </div>
                                            </div>


                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label68" runat="server" Text="Seguro de Desgravamen:"></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:LinkButton ID="lnkSeguro" CssClass="col-9 txt-small" Text="Ver detalles" runat="server" OnClick="btnVerSeguro_Click"></asp:LinkButton>
                                                </div>
                                                <div class="col-4">
                                                    <asp:CheckBox ID="chkSelecSeguro" runat="server" AutoPostBack="true" />
                                                </div>
                                            </div>


                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <asp:Label ID="Label70" runat="server" Text="Lugar de entrega"></asp:Label>
                                                <br />
                                                <div style="display: none">
                                                    <asp:Label ID="lblLugarEntregaM" runat="server"></asp:Label>
                                                    <asp:Label ID="lblDireccionM" runat="server"></asp:Label>
                                                    <asp:Label ID="lblDireccionIDM" runat="server"></asp:Label>
                                                    <asp:Label ID="lblNomAgenciaM" runat="server"></asp:Label>
                                                </div>
                                                <asp:Panel ID="Panel4" runat="server" CssClass="col-10" ScrollBars="Vertical" Height="100px">
                                                    <asp:GridView ID="grdLugarEntregaM" Width="100%" runat="server" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdLugarEntregaM_RowCommand"
                                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro." OnRowDataBound="grdLugarEntregaM_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Lugar entrega">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLugarEntregaMGRDLUGENT" Text='<%# Bind ("LUGAR_ENTREGA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Dirección">
                                                                <ItemTemplate>
                                                                    <asp:DropDownList ID="ddlDireccionSucursalM" AutoPostBack="true" Enabled="false" OnSelectedIndexChanged="ddlDireccionSucursalM_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                                    <asp:Label ID="lblDireccionMGRDLUGENT" Text='<%# Bind ("direccion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                                <ItemStyle ForeColor="#000066" />
                                                            </asp:ButtonField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>
                                        </div>

                                        <div class="col-5 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label75" runat="server" Text="Cuentas del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div style="max-height: 200px;" class="tablaFija col-10 scroll">
                                                <asp:GridView ID="grdDetalleCuentasM" runat="server" AutoGenerateColumns="False"
                                                    GridLines="None"
                                                    CssClass="table col-10" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                                    <RowStyle CssClass="fila" />
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCodigoProductoM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '
                                                                    Visible="False"></asp:TextBox><asp:TextBox ID="txtNumCuentaM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '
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
                                                                <asp:Label ID="lblCUEN_NUMERO_CUENTAM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Saldo Total" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCUEN_SALDO_TOTALM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_TOTAL")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Saldo Disponible" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCUEN_SALDO_DISPM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_DISP")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <%-- <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkCalculaSaldoM" runat="server" AutoPostBack="True" Checked='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO").ToString()!="0"   ? true : false %> ' /><asp:TextBox ID="txtSaldo" runat="server"
                                                                    Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO")%> ' Visible="False"></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>--%>
                                                        <asp:TemplateField HeaderText="Saldo Promedio" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoPromedioM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Orden" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtOrdenM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN_PIGNORA")%> ' Width="40px"></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Valor a Pignorar" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVALOR_PIGNORAM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PIGNORA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="A" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:RadioButton ID="opSeleccionaM" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem, "ACREDITA").Equals("S") ? true : false %> '
                                                                    onclick="javascript:CheckOtherIsCheckedByGVIDM(this);" />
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
                                </div>
                            </div>
                        </div>

                        <!--FLUJO DE CAJA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="flujo_caja">FLUJO DE CAJA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <%--  <div class="col-10 flex flex-just-center">
                                        <div id="div5" runat="server" class="col-10 flex flex-just-center">
                                            <fieldset class="flex">
                                                <legend>Montos aproximados de endeudamiento y cuotas a pagar</legend>
                                                <div style="margin-right: 10px">
                                                    <asp:Label ID="Label76" runat="server" Text="Monto Total de Endeudamiento:"></asp:Label>
                                                    <asp:TextBox ID="TextBox10" runat="server"></asp:TextBox>
                                                </div>
                                                <div style="margin-right: 10px">
                                                    <asp:Label ID="Label77" runat="server" Text="Cuota Mensual: "></asp:Label>
                                                    <asp:TextBox ID="TextBox11" runat="server"></asp:TextBox>
                                                </div>
                                                <div>
                                                    <asp:Label ID="Label78" runat="server" Text="Tiene Negocio: "></asp:Label>
                                                    <asp:CheckBox ID="CheckBox3" runat="server" AutoPostBack="True" Text="SI/NO" />
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>
                                    <div style="display: none">
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <asp:Panel ID="Panel9" CssClass="col-10 caja" runat="server">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label79" runat="server" Text="Negocios del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div style="height: 130px; overflow-y: scroll; overflow-x: scroll" class="tablaFija col-10">
                                                <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False"
                                                    CellPadding="4" ForeColor="#333333" GridLines="None"
                                                    CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Num">
                                                            <ItemTemplate>                                                             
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
                                        <asp:Panel ID="Panel10" runat="server">
                                            <div class="col-10 flex flex-just-center">
                                                <fieldset class="col-10 flex flex-wrap">
                                                    <legend>Totales</legend>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label80" runat="server" Text="Ventas Mensuales"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label81" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label82" runat="server" Text="Ventas Anuales"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label83" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label85" runat="server" Text="Ctas X Cobrar"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label86" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label87" runat="server" Text="Compra/Costos"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label88" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label90" runat="server" Text="Valor Mano Directo"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label91" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label92" runat="server" Text="Gasto Empresa"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label93" runat="server"></asp:Label>
                                                    </div>
                                                    <div style="margin-right: 20px">
                                                        <asp:Label ID="Label94" runat="server" Text="Deuda Empresa"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="Label95" runat="server"></asp:Label>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </asp:Panel>
                                    </div>--%>
                                    <br />
                                    <div class="col-10 flex flex-wrap">
                                        <%--<div class="col-10 flex flex-just-center">
                                            <asp:Button ID="Button7" runat="server" Text="INGRESOS - EGRESOS" OnClick="cmdIngresosEgresos_Click" />
                                        </div>--%>
                                        <div class="col-5">
                                            <div>
                                                <fieldset>
                                                    <legend>Ingresos</legend>
                                                    <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                        <asp:GridView ID="grdIngresosM" runat="server" AutoGenerateColumns="False"
                                                            CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdIngresosM_RowCommand"
                                                            CssClass="table" Width="100%" EmptyDataText="No hay Datos..."
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Código">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodigoGRDINGM" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDescripionGRDINGM" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorGRDINGM" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblObservacionesGRDINGM" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </fieldset>
                                            </div>
                                            <div>
                                                <asp:Label ID="Label96" runat="server" Text="Total Ingresos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalIngresosM" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-5">
                                            <div>
                                                <fieldset>
                                                    <legend>Gastos</legend>
                                                    <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                        <asp:GridView ID="grdEgresosM" runat="server" AutoGenerateColumns="False"
                                                            CellPadding="4" ForeColor="#333333" GridLines="None"
                                                            CssClass="table" Width="100%" OnRowCommand="grdEgresosM_RowCommand"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                            EmptyDataText="No hay Datos...">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Código">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodigoGRDEGRM" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDescripionGRDEGRM" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorGRDEGRM" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblObservacionesGRDEGRM" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </fieldset>
                                            </div>
                                            <div>
                                                <asp:Label ID="Label98" runat="server" Text="Total Gastos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalGastosM" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-center">
                                            <fieldset class="col-8 flex flex-just-center">
                                                <legend>Indicadores</legend>
                                                <div style="margin-right: 30px; display: none">
                                                    <asp:Label ID="Label100" runat="server" Text="Total General"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblTotalIngresosGeneralM" runat="server"></asp:Label>
                                                </div>
                                                <div style="margin-right: 30px">
                                                    <asp:Label ID="Label102" runat="server" Text="Saldo Neto"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblSaldoNetoM" runat="server"></asp:Label>
                                                </div>
                                                <div style="margin-right: 30px; display: none">
                                                    <asp:Label ID="Label104" runat="server" Text="Utilidad Neta"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblUtilidadNetaM" runat="server"></asp:Label>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>

                        <!--INFORMACIÓN FINANCIERA-->
                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="info_financiera">INFORMACIÓN FINANCIERA</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <%--  <div class="col-10 flex flex-just-center">
                                        <asp:Button ID="Button8" runat="server" Text="GENERAR INFORMACIÓN" OnClick="cmdGenerarInformacion_Click" />
                                    </div>--%>
                                    <div class="col-5">
                                        <div>
                                            <fieldset>
                                                <legend>Activos(Bienes que Posee)</legend>
                                                <div style="height: 130px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdActivosM" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="table"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDACTM" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripionGRDACTM" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDACTM" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRDACTM" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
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
                                                    <asp:GridView ID="grdPasivosM" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="table"
                                                        HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white bg-high-blue"
                                                        EmptyDataText="No hay Datos...">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDPASM" Text='<%# Eval ("codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripionGRDPASM" Text='<%# Eval ("descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDPASM" Text='<%# Eval ("valor") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRDPASM" Text='<%# Eval ("observacion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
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
                                                <asp:Label ID="Label106" runat="server" Text="Total Activos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalActivosM" runat="server"></asp:Label>
                                            </div>
                                            <div style="margin-right: 30px">
                                                <asp:Label ID="Label108" runat="server" Text="Total Pasivos"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalPasivosM" runat="server"></asp:Label>
                                            </div>
                                            <div style="margin-right: 30px">
                                                <asp:Label ID="Label110" runat="server" Text="Patrimonio"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalPatrimonioM" runat="server" Text=""></asp:Label>
                                            </div>
                                        </fieldset>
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
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=26&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="cmdRefrescar" runat="server" Text="Button" Style="display: none;" OnClick="cmdRefrescar_Click" />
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
                <iframe id="Iframe1" frameborder="0" src="PopupPlanCuentasFlujoCaja.aspx" class="col-10" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!-- MODAL TARJETA APROBADA -->
            <asp:LinkButton ID="LinkButton8" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderTC" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelTC" Drag="true" OkControlID="btnOkayTC" OnCancelScript="CancelarTC();"
                PopupControlID="PanelAprobTC" TargetControlID="LinkButton8">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayTC" value="Done" type="button" />
                <input id="btnCancelTC" value="Cancel" type="button" />
            </div>

            <div id="PanelAprobTC" style="display: none;">
                <iframe id="frameTC" frameborder="0" src="PopupAprobacionTCModelo.aspx?cupo=<%= txtCupoPreM.Text %>" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--BUSQUEDA DE SOLICITUDES-->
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
                <iframe id="Iframe3" frameborder="0" src="PopupTCBusquedaSolicitudes.aspx?producto=1&tipopersona=1" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <%--MODAL VER MAPA--%>
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayiMapa" value="Done" type="button" />
                <input id="btnCanceliMapa" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe6" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!-- MODAL VALIDACIONES -->
            <asp:LinkButton ID="LinkButton6" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderAN" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelAN" Drag="true" OkControlID="btnOkayAN"
                OnOkScript="NewExpanseOkay4();" PopupControlID="PanelAprobAN" TargetControlID="LinkButton6">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayAN" value="Done" type="button" />
                <input id="btnCancelAN" value="Cancel" type="button" />
            </div>

            <div id="PanelAprobAN" style="display: none;">
                <iframe id="frameTCV" frameborder="0" src="PopupTCReqPoliSocio.aspx?codigoSocio=<%= txtCodigoSocioAux.Text %>" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <asp:Button ID="cmdRefrescarInfFinanciera" runat="server" Text="Button" Style="display: none;" OnClick="cmdRefrescarInfFinanciera_Click" />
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
                <iframe id="Iframe2" frameborder="0" src="PopupTCPlanCuentasInfFinanciera.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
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


			<!--CARGA LOS  DOCUMENTO SEGURO DESGRAVAMENTE-->
            <asp:LinkButton ID="LinkButtonDOCU" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCU" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCU" Drag="true"
                OkControlID="btnOkayDOCU" PopupControlID="PanelDOCU"
                TargetControlID="LinkButtonDOCU">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCU" value="Done" type="button" />
                <input id="btnCancelDOCU" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCU" type="hidden" />
            <div id="PanelDOCU" style="display: none">
                <iframe id="IframeDOCU" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>



            <div class="popup_Buttons" style="display: none">
                <input id="btnCanceli" value="Cancel" type="button" />
                <input id="btnOkayi" value="Cancel" type="button" />
            </div>
            <div id="Div1" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="../ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButtonConozca" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderConozca" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="CancelarNeg();"
                OnOkScript="NewExpanseOkayG();" PopupControlID="pnlConozca" TargetControlID="LinkButtonConozca">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <div id="pnlConozca" style="display: none;">
                <iframe id="Iframe5" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <%--VARIABLES GLOBALES--%>
            <div style="display: none">
                <asp:Label ID="lblCodigoUsuarioEjecutivo" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImpresionSolicitud" />
            <asp:PostBackTrigger ControlID="btnInfoTecnico" />
            <asp:PostBackTrigger ControlID="btnImpContrato" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
