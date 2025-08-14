<%@ Page Title="Información del Socio" Language="C#" MasterPageFile="~/principal.master" ValidateRequest="false" AutoEventWireup="true" CodeFile="informaciosocio.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkm() {
        }
        function Cancelarm() {
        }
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
        function NewExpanseOkayvin() {
            document.getElementById('<%=txtVinCodigo.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttonvin.UniqueID %>", "");
        }

        function cargardatos() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = "";
        }
        function Cancelarvin() {
            document.getElementById('<%=txtVinCodigo.ClientID %>').value = "";
        }
        function NewExpanseOkayLG(vari) {
            if (vari == 'GAR') {
                document.getElementById('<%=txtCodigoLugarNac.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtNombreLugar.ClientID %>').value = document.getElementById('hidNomL').value;
            }
            if (vari == 'PARR') {
                document.getElementById('<%=txtCodParrDir.ClientID %>').value = document.getElementById('hidCodLP').value;
                document.getElementById('<%=txtNomParrDir.ClientID %>').value = document.getElementById('hidNomLP').value;
            }
            if (vari == 'CONY') {
                document.getElementById('<%=txtCodigoLugarNaciConyu.ClientID %>').value = document.getElementById('hidCodLConyu').value;
                document.getElementById('<%=txtNombreLugarConyu.ClientID %>').value = document.getElementById('hidNomLConyu').value;
            }
            if (vari == 'PARRCONY') {
                document.getElementById('<%=txtConyuCodParrDir.ClientID %>').value = document.getElementById('hidCodLPConyu').value;
                document.getElementById('<%=txtConyuNomParrDir.ClientID %>').value = document.getElementById('hidNomLPConyu').value;
            }
        }
        function CancelarLG() {
        }

        function limpiar() {
            var txt1 = document.getElementById('<%=txtTipoPersona.ClientID%>').value;
            //alert("El valor es " + txt1);

            if (txt1 == 1) {

                document.getElementById('<%=txtNumSoli.ClientID%>').value = '';
                document.getElementById('<%=txtAgencia.ClientID%>').value = '';
                document.getElementById('<%=txtSucursal.ClientID%>').value = '';

                document.getElementById('<%=txtClasePersona.ClientID%>').value = '';
                document.getElementById('<%=txtEstado.ClientID%>').value = '';

                document.getElementById('<%=txtNombres.ClientID%>').value = '';
                document.getElementById('<%=txtApellidoPat.ClientID%>').value = '';

                document.getElementById('<%=txtApellidoMat.ClientID%>').value = '';
                document.getElementById('<%=txtNumeroId.ClientID%>').value = '';
                document.getElementById('<%=txtObservaciones.ClientID%>').value = '';

                document.getElementById('<%=Panel1.ClientID%>').style.display = 'none';
                document.getElementById('<%=cmdGrabar.ClientID%>').style.display = 'none';

                document.getElementById('<%=txtRazonSocial.ClientID%>').style.display = 'none';
                document.getElementById('<%=txtFechaConst.ClientID%>').style.display = 'none';
            }
            if (txt1 == 2) {

                document.getElementById('<%=txtNumeroId.ClientID%>').value = '';

                document.getElementById('<%=txtRazonSocial.ClientID%>').value = '';
                document.getElementById('<%=txtFechaConst.ClientID%>').value = '';

                document.getElementById('<%=Panel1.ClientID%>').style.display = 'none';
                document.getElementById('<%=cmdGrabar.ClientID%>').style.display = 'none';

                document.getElementById('<%=txtNumSoli.ClientID%>').value = '';
                document.getElementById('<%=txtAgencia.ClientID%>').value = '';
                document.getElementById('<%=txtSucursal.ClientID%>').value = '';

                document.getElementById('<%=txtClasePersona.ClientID%>').value = '';
                document.getElementById('<%=txtEstado.ClientID%>').value = '';

                document.getElementById('<%=txtNombres.ClientID%>').value = '';
                document.getElementById('<%=txtApellidoPat.ClientID%>').value = '';

                document.getElementById('<%=txtApellidoMat.ClientID%>').value = '';

                document.getElementById('<%=txtObservaciones.ClientID%>').value = '';
            }
        }

        /*******************FLUJO DE CAJA********************/
        function NewFila() {
            __doPostBack("<%= cmdNewNegociacion.UniqueID %>", "");
        }

        function Cancelar1() {
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function NewExpanseOkay1() {
            __doPostBack("<%= cmdRefrescar.UniqueID %>", "");
        }
        /*******************FIN FLUJO DE CAJA********************/


        /*******************INF. FINANCIERA********************/
        function Cancelar2() {
        }

        function NewExpanseOkay2() {
            __doPostBack("<%= cmdRefrescarInfFinanciera.UniqueID %>", "");
        }

        function cancelRC() {
            window.parent.document.getElementById('btnCancelREGCIVIL').click();
        }

        /*******************FIN INF. FINANCIERA********************/
        function CargarDatosConyuge() {
            __doPostBack("<%= btnDatosConyuge.UniqueID %>", "");
        }

        function EliminarCookie() {
            document.cookie = 'IdAcordeon=0';
        }

        $(document).ready(function () {
            var acordeonId = getCookie('IdAcordeon');
            $('#' + acordeonId).next('.acordeon-content').show();
        });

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
            tablaFija();
        });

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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel12" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server"/>
            <asp:TextBox ID="txtCodigoSucursal" runat="server" Width="20px"></asp:TextBox>
            <asp:TextBox ID="txtCodigoAgencia" runat="server" Width="20px"></asp:TextBox>
            <asp:TextBox ID="txtCodigoEstado" runat="server" Width="20px"></asp:TextBox>

            <div class="col-10 flex flex-wrap">
                <!--CONTROL BOTONES-->
                <div class="col-2">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>

                    <asp:Panel ID="Panel4" runat="server" CssClass="col-10">
                        <div class="col-10 caja">
                            <asp:Button ID="cmdGrabar" runat="server" CssClass="col-10" OnClick="cmdGrabar_Click" Text="Grabar" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnDocumentos" runat="server" Text="Digitalización Documentos" CssClass="col-10" OnClick="btnDocumentos_Click" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="cmdGenerarCodigoWEB" runat="server" Text="Generar Codigo WEB" OnClick="cmdGenerarCodigoWEB_Click" CssClass="col-10" />
                        </div>
                        <div class="col-10 caja" style="display:none">
                            <asp:Button ID="cmdAsignacionCuentas" runat="server" CssClass="col-10" OnClick="cmdAsignacionCuentas_Click" Text="Asignacion Cuentas" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnRegistroCivil" runat="server" Text="Registro Civil" CssClass="col-10" OnClick="btnRegistroCivil_Click" />
                        </div>
                        <div class="col-10 caja" style="display:none">
                            <asp:Button ID="btnImprimrSolicitud" runat="server" CssClass="col-10" Text="Imp.Solicitud" OnClick="btnImprimrSolicitud_Click" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="cmdFichaEmpleado" runat="server" Text="Imp. Ficha Empleado" CssClass="col-10" OnClick="cmdFichaEmpleado_Click" Enabled="False" />
                        </div>
                        <div class="col-10 caja" id="divImpPDF" runat="server">
                            <asp:Button ID="btnImpPDFDatosModAutorizacion" runat="server" Text="Imp. Autorización" CssClass="col-10 bg-blue-horizon" OnClick="btnImpPDFDatosModAutorizacion_Click" />
                        </div>
                        <div class="col-10 caja" style="display: none">
                            <asp:Button ID="btnSoliCred" runat="server" BorderColor="#0099CC" BorderStyle="Double" CssClass="col-10" OnClick="btnSoliCred_Click" Visible="False" />
                        </div>
                    </asp:Panel>
                </div>

                <!--CONTENIDO-->
                <div class="col-6">

                    <!--DATOS PRINCIPALES DEL SOCIO-->
                    <div class="col-10 flex flex-wrap">

                        <!--DATOS DEL SOCIO-->
                        <div class="col-5 flex flex-wrap flex-just-center flex-align-items-center caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label37" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="Label26" runat="server" Text="Código Socio: "></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-6" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                    <input id="Hiddeni" type="hidden" />
                                    <asp:Label ID="lblFechaRegistroSocio" Visible="false" runat="server" Text="Label"></asp:Label>
                                    <asp:Label ID="lblauxLicitud" Visible="false" runat="server" Text="Label"></asp:Label>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label28" runat="server" Text="Num. Solicitud: "></asp:Label>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtNumSoli" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label35" runat="server" Text="Sucursal"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtSucursal" runat="server" CssClass="col-6" ReadOnly="True"></asp:TextBox>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label36" runat="server" Text="Agencia"></asp:Label>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtAgencia" CssClass="col-10" runat="server" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label42" runat="server" Text="Est.Soli.: "></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtEstado" CssClass="col-3" runat="server" ReadOnly="True"></asp:TextBox>
                            </div>

                            <!--DATOS PERSONA NATURAL-->
                            <asp:Panel ID="pnlNatural" runat="server" CssClass="flex flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-2" style="margin-top: 5px">
                                    <asp:Label ID="Label43" runat="server" Text="Nombres: "></asp:Label>
                                </div>
                                <div class="col-8" style="margin-top: 5px">
                                    <asp:TextBox ID="txtNombres" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label44" runat="server" Text="Apellido Pat.: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtApellidoPat" CssClass="col-10" runat="server" ReadOnly="True"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label45" runat="server" Text="Apellido Mat.: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtApellidoMat" CssClass="col-10" runat="server" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:Panel>

                            <!--DATOS PERSONA JURIDICA-->
                            <asp:Panel ID="pnlJuridico" runat="server" CssClass="flex flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-2" style="margin-top: 5px">
                                    <asp:Label ID="Label46" runat="server" Text="Razon Social: "></asp:Label>
                                </div>
                                <div class="col-8" style="margin-top: 5px">
                                    <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                </div>

                                <div class="col-2" style="margin-top: 5px">
                                    <asp:Label ID="Label47" runat="server" Text="Fecha Constitución: "></asp:Label>
                                </div>
                                <div class="col-8" style="margin-top: 5px">
                                    <cc1:DatePicker ID="txtFechaConst" runat="server" Width="85px" Enabled="false" />
                                </div>
                            </asp:Panel>

                            <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label1TID" runat="server" Text="Tipo de Id: "></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtTipoId" runat="server" CssClass="col-1" AutoPostBack="True" OnTextChanged="txtTipoId_TextChanged" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="cmbTipoId" runat="server" CssClass="col-8" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoId_SelectedIndexChanged" Enabled="False">
                                </asp:DropDownList>
                            </div>

                            <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label3NID" runat="server" Text="Número de Id: "></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtNumeroId" runat="server" CssClass="col-3" AutoPostBack="True" ReadOnly="True"></asp:TextBox>
                            </div>

                            <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label1OBS" runat="server" Text="Observaciones: "></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtObservaciones" runat="server" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <!--DATOS ADICIONALES DEL SOCIO-->
                        <div class="col-5 flex flex-wrap flex-just-center flex-align-items-center caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label38" runat="server" Text="Información del Tipo de Persona" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label39" runat="server" Text="Estado: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblNormalEliminato" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label40" runat="server" Text="Clase Persona: "></asp:Label>
                                <asp:Label ID="lblSingTipoEdadSocio" runat="server" Text="" ></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtClasePersona" runat="server" CssClass="col-1" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="ddlClasePersona" CssClass="col-5" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlClasePersona_SelectedIndexChanged" Enabled="False">
                                    <asp:ListItem Value="1">Socio</asp:ListItem>
                                    <asp:ListItem Value="2">Cliente</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label1TP" runat="server" Text="Tipo de Persona: "></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtTipoPersona" runat="server" AutoPostBack="True" CssClass="col-1" OnTextChanged="txtTipoPersona_TextChanged" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="cmbTipoPersona" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="cmbTipoPersona_SelectedIndexChanged" Enabled="False">
                                </asp:DropDownList>
                                <asp:Label ID="lblMenTipoPersona" runat="server" ForeColor="#FF6600"></asp:Label>
                            </div>

                            <!--DATOS APROBACIÓN DE CONSEJO-->
                            <div class="col-10 txt-align-center">
                                <asp:Label ID="Label41" runat="server" Text="Datos Informativos Aprobación Consejo" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <br />
                                <asp:Label ID="Label20" runat="server" Text="Ingreso" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Acta: " Font-Size="8pt"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblActaIngreso" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblBuscar" runat="server" Visible="False"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label23" runat="server" Text="Fecha: " Font-Size="8pt"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblFechaIngreso" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10" style="display: none">
                                <asp:Label ID="Label21" runat="server" Font-Size="10pt" Text="SALIDA" Visible="False"></asp:Label>
                                <asp:Label ID="Label25" runat="server" Font-Size="9pt" Text="Acta" Visible="False"></asp:Label>
                                <asp:Label ID="lblActaSalida" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Visible="False"></asp:Label>
                                <asp:Label ID="Label27" runat="server" Font-Size="9pt" Text="Fecha" Visible="False"></asp:Label>
                                <asp:Label ID="lblFechaSalida" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Visible="False"></asp:Label>
                            </div>

                        </div>
                    </div>


                </div>

                <div class="col-2 caja">
                    <div class="col-10 caja flex flex-just-center">
                        <asp:Image ID="ImgFotoSocio" runat="server" Style="width: 60%" />
                    </div>
                    <div class="col-10 caja flex flex-just-center">
                        <asp:Image ID="ImgFotoFirma" runat="server" Style="width: 90%" />
                    </div>
                    <div class="col-10 caja" id="divNIvelRiesgo" runat="server">
                        <div class="col-10 flex flex-just-center" style="border-bottom:1px solid #c2c2c2">
                            <asp:Label ID="Label213" runat="server" Text="Nivel de Riesgo" CssClass="txt-align-center" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between">
                            <asp:Label ID="lblTotalPonderacion" CssClass="txt-align-center" Font-Bold="true" runat="server"></asp:Label>
                            <asp:Label ID="lblNivelRiesgo" CssClass="txt-align-center" Font-Bold="true" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <!--INFORMACIÓN DEL SOCIO ACORDEON-->
                <asp:Panel ID="Panel1" runat="server" CssClass="col-10">
                    <div class="col-10">
                        <div class="acordeon col-10">
                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatSocio">DATOS</div>
                                <div class="acordeon-content">

                                    <!--DATOS DE LA PERSONA NATURAL-->
                                    <asp:Panel ID="pnlNaturalD" runat="server" CssClass="col-10 flex flex-wrap">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-5 flex flex-wrap caja">
                                                <div class="col-10 flex flex-wrap flex-align-items-center">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label5ESTCIV" runat="server" Text="Estado Civil: "></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:DropDownList ID="ddlEsCivilSocio" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEsCivilSocio_SelectedIndexChanged" CssClass="col-9">
                                                            <asp:ListItem Value="1">Casado(a)</asp:ListItem>
                                                            <asp:ListItem Value="2">Soltero(a)</asp:ListItem>
                                                            <asp:ListItem Value="4">Viudo(a)</asp:ListItem>
                                                            <asp:ListItem Value="3">Divorciado(a)</asp:ListItem>
                                                            <asp:ListItem Value="5">Unión Libre</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-1">
                                                        <asp:Label ID="Label8SEXO" runat="server" Text="Sexo: "></asp:Label>
                                                    </div>
                                                    <div class="col-4">
                                                        <asp:RadioButtonList ID="optSexo" runat="server" RepeatDirection="Horizontal" CssClass="col-10 txt-small">
                                                            <asp:ListItem Selected="True" Value="M">Masculino</asp:ListItem>
                                                            <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label34" runat="server" Text="Apoderado: "></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                     <asp:CheckBox ID="chkApoderado" runat="server" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="chkApoderado_CheckedChanged"/>
													</div>
													<div class="col-1">
														<asp:Label ID="lblInterdicto" runat="server" Text="Interdicto:"></asp:Label>
													</div>
													<div class="col-1">
														<asp:CheckBox ID="chkInterdicto" runat="server" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="chkInterdicto_CheckedChanged" />
													</div>

													<div class="col-2">
                                                        <asp:Label ID="Label31" runat="server" Text="Discapacidad: "></asp:Label>
                                                    </div>
                                                    <div class="col-1">
                                                        <asp:CheckBox ID="chkDiscapacidad" runat="server" TextAlign="Left" />
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:Label ID="Label32" runat="server" Text="Tiene Bono DH: "></asp:Label>
                                                    </div>
                                                    <div class="col-1">
                                                        <asp:CheckBox ID="chkTieneBono" runat="server" />
                                                    </div>
													
                                                </div>
												<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="lblVulnerable" runat="server" Text="Vulnerable : "></asp:Label>
                                                    </div>
                                                    <div class="col-1">
                                                        <asp:DropDownList ID="ddlVulnerabilidad" runat="server" CssClass="col-10">
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

												<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">

                                                    <div class="col-2">
                                                        <asp:Label ID="Label48" runat="server" Text="Nivel Instrucción: "></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtCodigoInstrucion" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoInstrucion_TextChanged" CssClass="col-2"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbInstruccion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbInstruccion_SelectedIndexChanged" CssClass="col-7">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-1">
                                                        <asp:Label ID="Label218" runat="server" Text="Etnia:"></asp:Label>
                                                    </div>
                                                        <div class="col-4">
                                                        <asp:DropDownList ID="ddlEtnia" runat="server" AutoPostBack="True" CssClass="col-10">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <!--DATOS DEL APODERADO-->
                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <asp:Panel ID="pnlRepre" runat="server" CssClass="col-10 flex flex-wrap flex-align-items-center">
														<div class="col-2">
															<asp:Label ID="lblIdApoderado" runat="server" Text="Id. Apoderado :" Visible="false"></asp:Label>
															<asp:Label ID="lblIdInterdicto" runat="server" Text="Id. Interdicto :" Visible="false"></asp:Label>
														</div>
														<div class="col-3">
                                                            <asp:TextBox ID="txtIdApoderado" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>

                                                        <div class="col-1">
                                                            <asp:Label ID="lblNombApoderado" runat="server" Text="Nombre Apoder:" Visible="false"></asp:Label>
                                                            <asp:Label ID="lblNombInterdicto" runat="server" Text="Nombre Interdic:" Visible="false"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtNomApoderado" runat="server" CssClass="col-10"></asp:TextBox>
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                                     
                                                <div class="col-10 flex flex-wrap flex-align-items-center">

                                                    <div class="col-2">
                                                        <asp:Label ID="Label49" runat="server" Text="E-mail:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="lblAuxMail" Visible="false" runat="server"></asp:Label>

                                                        <asp:Label ID="lblModEmail" Visible="false" runat="server"></asp:Label>
                                                        <asp:Label ID="lblModDireccion" Visible="false" runat="server"></asp:Label>
                                                        <asp:Label ID="lblModTelefono" Visible="false" runat="server"></asp:Label>

                                                        <asp:Label ID="lblSecuencia" Visible="false" runat="server"></asp:Label>
                                                    </div>
                                                    
                                                    <div class="col-1">
                                                        <asp:Label ID="lblObservacionEmail" runat="server" Text="Obs. Email:"></asp:Label>
                                                    </div>
                                                    <div class="col-4">
                                                        <asp:TextBox ID="txtObservacionEmail" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>

                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label50" runat="server" Text="Profesión:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtCodigoProfecion" runat="server" AutoPostBack="true" OnTextChanged="txtCodigoProfecion_TextChanged" CssClass="col-2"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbProfesion" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbProfesion_SelectedIndexChanged" CssClass="col-7">
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="col-1">
                                                        <asp:Label ID="Label33" runat="server" Text="Obs. Profesión: "></asp:Label>
                                                    </div>
                                                    <div class="col-4">
                                                        <asp:TextBox ID="txtObservacionProf" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label51" runat="server" Text="Lugar de Nacimento:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCodigoLugarNac" runat="server" Enabled="false" CssClass="col-2"></asp:TextBox>
                                                        <asp:TextBox ID="txtNombreLugar" runat="server" Enabled="false" CssClass="col-7"></asp:TextBox>
                                                        <asp:Button ID="btnBuscaLugarNaci" runat="server" Text="..." OnClick="btnBuscaLugarNaci_Click" />
                                                        <input id="hidCodL" type="hidden" /><input id="hidNomL" type="hidden" />
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label52" runat="server" Text="Fecha de Nacimiento:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtFecha" runat="server" CssClass="col-7"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskFecha" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                        <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:Label ID="Label53" runat="server" Text="Asesor de Negocios:"></asp:Label>
                                                    </div>
                                                    <div class="col-4">
                                                        <asp:TextBox ID="txtCodigoAsesor" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoAsesor_TextChanged" CssClass="col-2"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbAsesor" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbAsesor_SelectedIndexChanged" CssClass="col-7">
                                                        </asp:DropDownList>
                                                        <asp:Label ID="lblMenAsesor" runat="server" ForeColor="#FF6600"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-5 flex flex-wrap caja flex-align-content-start">
                                                <div class="col-10 flex flex-wrap flex-align-items-center">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label54" runat="server" Text="Num Doc Serv Basico:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtNumDocServBasicos" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label55" runat="server" Text="Descripción Serv Basico:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:DropDownList ID="txtDescripcionSerBasicos" runat="server" CssClass="col-10">
                                                            <asp:ListItem>AGUA</asp:ListItem>
                                                            <asp:ListItem>ENERGIA ELECTRICA</asp:ListItem>
                                                            <asp:ListItem>TELEFONO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label56" runat="server" Text="Núcleo Familiar:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtNucleoFamiliar" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label57" runat="server" Text="Cargas Familiares:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtCargasFamiliares" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label17" runat="server" Text="Sueldo Promedio Mensual"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtSueldoFamiliar" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                <%--    <div class="col-3">
                                                        <asp:Label ID="Label6" runat="server" Text="Benef en Caso de Muerte "></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtBenefMuerte" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div> --%>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label1" runat="server" Text="Propósito Relacion Comercial:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtProRelaComer" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label18" runat="server" Text="Ori.del Ingre.Econo:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtOriIngEcono" runat="server" CssClass="col-2"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlOriIngEco" runat="server" AutoPostBack="True" OnTextChanged="ddlOriIngEco_TextChanged" CssClass="col-7">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label3" runat="server" Text="Causal Vinculacion"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCauVin" runat="server" CssClass="col-2"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlCauVin" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlCauVin_TextChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label4" runat="server" Text="Fecha Vinculacion"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtFechaCauVin" runat="server" CssClass="col-7"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaCauVin" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                        <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaCauVin" />
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label58" runat="server" Text="Fecha Desvinculación:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="dpFecDesvin" runat="server" CssClass="col-6"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskedEditExtender2" runat="server" TargetControlID="dpFecDesvin" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                        <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                        <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="dpFecDesvin" />
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label7" runat="server" Text="Tipo de Relación con la Cooperativa:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtCodTipRelaCoop" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlTipRelaCoop" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipRelaCoop_SelectedIndexChanged" CssClass="col-7">
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label13" runat="server" Text="Socio Expuesto Políticamente:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:DropDownList ID="cmdExpPolitica" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmdExpPolitica_SelectedIndexChanged" CssClass="col-10">
                                                            <asp:ListItem Value="0">----</asp:ListItem>
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label14" runat="server" Text="Cargo:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtCargoPolitico" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label15" runat="server" Text="Vinculo/Parentesco PEP'S:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtVinculoPolitico" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="lblNombExpPoliti" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtNombPersonaPol" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-3">
                                                        <asp:Label ID="Label16" runat="server" Text="Vinculo/Parentesco:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:TextBox ID="txtVinculoPersona" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <!--DATOS DE LA PERSONA JUDIRIDICA-->
                                    <asp:Panel ID="pnlJuridicoD" runat="server" CssClass="col-10 flex flex-wrap">
                                        <div class="col-5 flex flex-wrap">

                                            <!--DATOS DEL PRIMER REPRESENTANTE-->
                                            <div class="col-5 flex flex-wrap caja">
                                                <div class="col-10 txt-align-left">
                                                    <asp:Label ID="Label22" runat="server" Text="Datos del Primer Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label59" runat="server" Text="Tipo Id:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtTipoIDRep1" runat="server" CssClass="col-1" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlTipoIDRepre1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIDRepre1_SelectedIndexChanged" CssClass="col-8">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label60" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaRepEmp1" runat="server" CssClass="col-10"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtCedulaRepEmp1_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCedulaRepEmp1">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label61" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtRepreNom1" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label62" runat="server" Text="Apellido:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtRepreApe1" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label30" runat="server" Text="Género:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:DropDownList ID="ddlGeneroRepres1" runat="server" AutoPostBack="True" CssClass="col-10">
                                                            <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                            <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>

                                            <!--DATOS DEL SEGUNDO REPRESENTANTE-->
                                            <div class="col-5 flex flex-wrap caja">
                                                <div class="col-10 txt-align-center">
                                                    <asp:Label ID="Label24" runat="server" Text="Datos del Segundo Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label63" runat="server" Text="Tipo ID:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtTipoIDRepre2" runat="server" CssClass="col-1" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlTipoIDRepre2" runat="server" OnSelectedIndexChanged="ddlTipoIDRepre2_SelectedIndexChanged" CssClass="col-8" AutoPostBack="True">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label64" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCedulaRepEmp2" runat="server" CssClass="col-10"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtCedulaRepEmp2_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCedulaRepEmp2">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label65" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtRepreNom2" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label66" runat="server" Text="Apellido:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtRepreApe2" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label29" runat="server" Text="Género: "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:DropDownList ID="ddlGeneroRepres2" runat="server" AutoPostBack="True" CssClass="col-10">
                                                            <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                            <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <!--DATOS ADICIONALES DE LA PERSONA JUDIRICA-->
                                        <div class="col-5 flex flex-wrap caja flex-align-content-start">
                                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                                <div class="col-1">
                                                    <asp:Label ID="Label67" runat="server" Text="E-mail:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtRepreEmail" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label ID="Label9" runat="server" Text="Sueldo Promedio Mensual "></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:TextBox ID="txtSueldoProMenPJ" runat="server" CssClass="col-10 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center flex-align-content-start" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label11" runat="server" Text="Causal Vinculación"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodCausalVinPJ" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlCausalVinPJ" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCausalVinPJ_SelectedIndexChanged" CssClass="col-7">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center flex-align-content-start" style="margin-top: 5px">
                                                <div class="col-1">
                                                    <asp:Label ID="Label10" runat="server" Text="Origen Ingre. Eco."></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:TextBox ID="txtCodOriIngreEcoPJ" runat="server" CssClass="col-1"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlOriIngreEcoPJ" runat="server" AutoPostBack="True" CssClass="col-8" OnSelectedIndexChanged="ddlOriIngreEcoPJ_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label ID="Label8" runat="server" Text="Asesor de Negocios"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtCodAsesorSJ" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlAsesorSocioJuri" runat="server" AutoPostBack="True" CssClass="col-8" OnSelectedIndexChanged="ddlAsesorSocioJuri_SelectedIndexChanged" Width="120px">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center flex-align-content-start" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label12" runat="server" Text="Fecha Vinculación:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="dtpFechaVinPJ" runat="server" CssClass="col-6"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender3" runat="server" TargetControlID="dtpFechaVinPJ" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="dtpFechaVinPJ" />
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label68" runat="server" Text="Fecha Desvinculación:"></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:TextBox ID="dpFechaDesvinPerJuri" runat="server" CssClass="col-7"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender4" runat="server" TargetControlID="dpFechaDesvinPerJuri" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImageButton4" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ImageButton4" runat="server" Format="dd/MM/yyyy" TargetControlID="dpFechaDesvinPerJuri" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center flex-align-content-start" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label19" runat="server" Text="¿Es Institución Financiera?"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:DropDownList ID="ddlInsFinancieraPerJuri" runat="server" AutoPostBack="True" CssClass="col-5">
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div style="display: none">
                                                    <asp:DropDownList ID="cmdExpPoliticaJur" runat="server" AutoPostBack="True" Width="50px" Style="display: none">
                                                        <asp:ListItem Value="0">----</asp:ListItem>
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div class="col-10 flex flex-wrap">
                                        <div class=" col-5 flex flex-wrap caja  flex-align-content-start">
                                            <div class="col-5">
                                                <div class="col-10 flex flex-align-content-center flex-wrap flex-align-items-center">
                                                    <div class="col-7">
                                                        <asp:Label ID="Label214" runat="server" Text="¿Tiene cuentas en otras Instituciones Financieras?"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:DropDownList ID="ddlCuentasOtrInsFinan" CssClass="col-9" runat="server">
                                                            <asp:ListItem Selected="True" Value="99">Seleccionar</asp:ListItem>
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div id="divFinaLucro" runat="server" class="col-10 flex flex-align-content-center flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-7">
                                                        <asp:Label ID="Label215" runat="server" Text="¿Tiene Finalidad de Lucro?"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:DropDownList ID="ddlFinaLucroJuri" CssClass="col-9" runat="server">
                                                            <asp:ListItem Selected="True" Value="99">Seleccionar</asp:ListItem>
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" id="divTieneSeguro" runat="server">
                                                    <div class="col-7">
                                                        <asp:Label ID="Label5" runat="server" Text="Tiene Seguro "></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:CheckBox ID="chkTieSegu" runat="server" OnCheckedChanged="chkTieSegu_CheckedChanged" AutoPostBack="True" />
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" id="div1" runat="server" style="margin-top: 5px">
                                                    <div class="col-7">
                                                        <asp:Label ID="Label216" runat="server" Text="Autorizo la solicitud de tarjeta de débito:"></asp:Label>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:DropDownList ID="ddlAutorizoTC" CssClass="col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlAutorizoTC_SelectedIndexChanged" runat="server">
                                                            <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div id="divMotivoTC" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label217" runat="server" Text="Motivo:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtMotivoTC" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-5">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-3">
                                                        <asp:Label ID="Label6" runat="server" Text="Canal:"></asp:Label>
                                                    </div>
                                                    <div class="col-7">
                                                        <asp:DropDownList ID="ddlCanal" CssClass="col-4" runat="server"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class=" col-5 flex flex-wrap caja  flex-align-content-start">
                                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                                <div>
                                                    <asp:Label ID="lblRelaExt" runat="server" Text="Recibirá en su Cta. o Enviará desde su Cta. de la Cooperativa, Transferencias del/al Exterior (si/no)"></asp:Label>
                                                    <asp:CheckBox ID="chkRelaExt" runat="server" AutoPostBack="True" Text="  SI /NO" OnCheckedChanged="chkRelaExt_CheckedChanged" CssClass="txt-small" />
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-items-center">
                                                    <asp:Panel ID="panelRelaExt" runat="server" Visible="False" CssClass="col-10 flex flex-wrap flex-align-items-center">

                                                        <div class="col-2">
                                                            <asp:Label ID="lblrecibire" runat="server" Text="Recibiré"></asp:Label>

                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtRecibire" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>

                                                        <div class="col-2">
                                                            <asp:Label ID="lblenviare" runat="server" Text="Enviaré"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtEnviare" runat="server" CssClass="col-10"></asp:TextBox>
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item" id="divDatosAdi" runat="server">
                                <div class="acordeon-header txt-align-center" id="DatTelefonos">DATOS ADICIONALES</div>
                                <div class="acordeon-content">
                                    <asp:Panel ID="pnlNaturalD1" runat="server" CssClass=" col-10 flex flex-wrap">

                                        <!--CERTIFICADO DE VOTACION DEL SOCIO-->
                                        <div class="col-5 flex flex-wrap caja">
                                            <div class="col-10 txt-align-left">
                                                <asp:Label ID="Label69" runat="server" Text="Certificados De Votación" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                                <div class="col-2">
                                                    <asp:Label ID="Label70" runat="server" Text="# Cert"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCertNum" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label ID="Label71" runat="server" Text="Fecha"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCertFecha" runat="server" CssClass="col-7"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender5" runat="server" TargetControlID="txtCertFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImageButton5" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="CalendarExtender5" PopupButtonID="ImageButton5" runat="server" Format="dd/MM/yyyy" TargetControlID="txtCertFecha" />
                                                </div>

                                                <div class="col-4">
                                                    <asp:Label ID="Label72" runat="server" Text="Observaciones"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCertObservacion" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <div>
                                                        <asp:Button ID="cmdAgregarCert" runat="server" OnClick="cmdAgregarCert_Click" Text="Agregar" CssClass="col-10" />
                                                    </div>
                                                    <div style="margin-top: 5px">
                                                        <asp:Button ID="cmdNuevoCert" runat="server" OnClick="cmdNuevoCert_Click" Text="Nuevo" CssClass="col-10" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <div style="overflow-y: scroll; height: 150px" class="tablaFija">
                                                    <asp:GridView ID="grdCertificadosVotacion" runat="server"
                                                        AutoGenerateColumns="False" OnRowCommand="grdCertificadosVotacion_RowCommand" Width="100%" CssClass="table"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                        <Columns>
                                                            <asp:BoundField DataField="NUM_CERTIFICADO" HeaderText="# Cert" />
                                                            <asp:BoundField DataField="FECHA_CERT" HeaderText="Fecha" />
                                                            <asp:BoundField DataField="OBSERVA_CERT" HeaderText="Observacion" />
                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                                <ItemStyle Width="60px" ForeColor="#000066" />
                                                            </asp:ButtonField>
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                                <ItemStyle Width="60px" ForeColor="#CC0000" />
                                                            </asp:ButtonField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>

                                            <div class="col-10" style="display: none">
                                                <asp:Label ID="lblNuevoCert" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>

                                        <!--DATOS DEL BENEFICIARIO-->
                                        <div class="col-5 flex flex-wrap caja">
                                            <asp:Panel ID="PanelBeneficiarios" runat="server" Visible="False" CssClass="col-10 flex flex-wrap">
                                                <div class="col-10 txt-align-left">
                                                    <asp:Label ID="Label73" runat="server" Text="Beneficiarios Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-just-s-between">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label74" runat="server" Text="Nombres y Apellidos"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtNombresBenef" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:Label ID="Label75" runat="server" Text="Parentesco"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtParentescoBenef" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:Label ID="Label76" runat="server" Text="Porcentaje"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPorcenBenef" runat="server" CssClass="col-4"></asp:TextBox>
                                                    </div>

                                                    <div class="col-2">
                                                        <div>
                                                            <asp:Button ID="cmdBenef" runat="server" OnClick="cmdBenef_Click" Text="Agregar" CssClass="col-10" />
                                                        </div>
                                                        <div style="margin-top: 5px">
                                                            <asp:Button ID="cmdNuevoBenef" runat="server" OnClick="cmdNuevoBenef_Click" Text="Nuevo" CssClass="col-10" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-10" style="margin-top: 5px">
                                                    <div style="overflow-y: scroll; height: 100px" class="tablaFija">
                                                        <asp:GridView ID="grdBeneficiarios" runat="server" AutoGenerateColumns="False" OnRowCommand="grdBeneficiarios_RowCommand" CssClass="table"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%">
                                                            <Columns>
                                                                <asp:BoundField DataField="nombres_apellidos" HeaderText="Nombres y Apellidos" />
                                                                <asp:BoundField DataField="parentesco" HeaderText="Parentesco" />
                                                                <asp:BoundField DataField="porcentaje" HeaderText="Porcentaje" />
                                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                                    <ItemStyle Width="60px" ForeColor="#000066" />
                                                                </asp:ButtonField>
                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                                    <ItemStyle Width="60px" ForeColor="#CC0000" />
                                                                </asp:ButtonField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div style="display: none">
                                                    <asp:Label ID="lblNuevoBenef" runat="server" Visible="False"></asp:Label>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </asp:Panel>
                                    <!--DATOS CARGAS FAMILIARES-->
                                    <asp:Panel ID="pnlNaturalD2" runat="server" CssClass="col-10 caja">
                                        <div class="col-10 txt-align-left">
                                            <asp:Label ID="Label81" runat="server" Text="Cargas Familiares" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label82" runat="server" Text="Parentesco"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="cmbCargasFamParentesco" runat="server" CssClass="col-9"></asp:DropDownList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label83" runat="server" Text="Fecha Nacimiento"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCargasFamFecNac" runat="server" CssClass="col-7"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender6" runat="server" TargetControlID="txtCargasFamFecNac" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton6" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender6" PopupButtonID="ImageButton6" runat="server" Format="dd/MM/yyyy" TargetControlID="txtCargasFamFecNac" />
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label84" runat="server" Text="Sexo"></asp:Label>
                                                <br />
                                                <asp:RadioButtonList ID="optCargasFamSexo" runat="server" RepeatDirection="Horizontal" CssClass="col-9 txt-small">
                                                    <asp:ListItem Selected="True" Value="M">Masculino</asp:ListItem>
                                                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label85" runat="server" Text="Cédula"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCedCarFamiliares" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label86" runat="server" Text="Nombres"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCargasFamNombres" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label87" runat="server" Text="Instrucción"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="cmbCargasFamInstruccion" runat="server" CssClass="col-9">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label88" runat="server" Text="Educativo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCargasFamEstablecEducativo" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label89" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCargasFamObservaciones" runat="server" CssClass="col-9" TextMode="MultiLine" Height="50px"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <div>
                                                    <asp:Button ID="cmdAgregarCargasFamiliares" runat="server" OnClick="cmdAgregarCargasFamiliares_Click" Text="Agregar" CssClass="col-10" />
                                                </div>
                                                <div style="margin-top: 5px">
                                                    <asp:Button ID="cmdNuevoCargasFamiliares" runat="server" OnClick="cmdNuevoCargasFamiliares_Click" Text="Nuevo" CssClass="col-10" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                                <asp:GridView ID="grdCargasFamiliares" runat="server" AutoGenerateColumns="False"
                                                    OnRowCommand="grdCargasFamiliares_RowCommand" Width="100%" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:BoundField DataField="NOMBRE_PARENTESCO" HeaderText="Parentesco" />
                                                        <asp:BoundField DataField="FECHA_NACIMIENTO" HeaderText="Fecha Naci" />
                                                        <asp:BoundField DataField="GENERO" HeaderText="Sexo" />
                                                        <asp:BoundField DataField="CEDULA" HeaderText="Cedula" />
                                                        <asp:BoundField DataField="NOMBRES" HeaderText="Nombres" />
                                                        <asp:BoundField DataField="NOMBRE_ESCOLARIDAD" HeaderText="Instrucion" />
                                                        <asp:BoundField DataField="NOMBRE_ESTAB_EDU" HeaderText="Estable Educativo" />
                                                        <asp:BoundField DataField="OBSER" HeaderText="Observacion" />
                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                            <ItemStyle Width="60px" ForeColor="#000066" />
                                                        </asp:ButtonField>
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" ForeColor="#CC0000" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="col-10" style="display: none">
                                            <asp:Label ID="lblNuevoCargasFamiliares" runat="server" Visible="False"></asp:Label>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatDireccion">DIRECCIONES Y NÚMEROS DE CELULAR</div>
                                <div class="acordeon-content">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label90" runat="server" Text="Dirección del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <!--DIRECCIONES DEL SOCIO-->
                                    <div class="col-10 flex flex-wrap flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label91" runat="server" Text="Tipo de Sector:"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:RadioButtonList ID="optTipoSector" runat="server" RepeatDirection="Horizontal" CssClass="txt-small">
                                                <asp:ListItem Value="U" Selected="True">Urbano</asp:ListItem>
                                                <asp:ListItem Value="R">Rural</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="col-2">
                                            <asp:CheckBox ID="chkMarginalUoR" runat="server" Text="MARGINAL U O R" CssClass="txt-align-center" />
                                        </div>
                                        <div style="display: none">
                                            <asp:Label ID="lblNewDireSocio" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label92" runat="server" Text="Fecha Ingreso"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtDirecFechaIng" runat="server" CssClass="col-7"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender7" runat="server" TargetControlID="txtDirecFechaIng" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton7" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="CalendarExtender7" PopupButtonID="ImageButton7" runat="server" Format="dd/MM/yyyy" TargetControlID="txtDirecFechaIng" />
                                        </div>

                                        <div class="col-4">
                                            <asp:Label ID="Label93" runat="server" Text="Parroquia"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodParrDir" runat="server" CssClass="col-2"></asp:TextBox>
                                            <asp:TextBox ID="txtNomParrDir" runat="server" CssClass="col-7"></asp:TextBox>
                                            <asp:Button ID="btnBuscaParroquia" runat="server" Text="..." OnClick="btnBuscaParroquia_Click" />
                                            <input id="hidCodLP" type="hidden" />
                                            <input id="hidNomLP" type="hidden" />
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label94" runat="server" Text="Refencia:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefencia" runat="server" CssClass="col-9" Height="50px" TextMode="MultiLine"></asp:TextBox></td>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label95" runat="server" Text="Calle Principal:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCallePrincipal" runat="server" CssClass="col-9"></asp:TextBox></td>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label97" runat="server" Text="Calle Secundaria:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCalleSegundaria" runat="server" CssClass="col-9"></asp:TextBox></td>
                                        </div>

                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label96" runat="server" Text="Número:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNumero" runat="server" CssClass="col-8"></asp:TextBox></td>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label98" runat="server" Text="Sector"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtSector" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label99" runat="server" Text="telefonos"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTelefonos" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtTelefonos_TextChanged"></asp:TextBox>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="lblCodPostal" runat="server" Text="Codigo Postal"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodPostal" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label100" runat="server" Text="Residencia"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbRecidencia" runat="server" CssClass="col-9"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label101" runat="server" Text="Tiempo"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTiempo" runat="server" CssClass="col-2"></asp:TextBox>
                                            <asp:DropDownList ID="cmbTiempo" runat="server" CssClass="col-5"></asp:DropDownList>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label102" runat="server" Text="Latitud"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtLatitud" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label103" runat="server" Text="Longitud"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtLongitud" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarDirecc" runat="server" Text="Agregar" OnClick="cmdAgregarDirecc_Click" CssClass="col-10" />
                                        </div>
                                        <div class="col-1 caja">

                                            <asp:Button ID="cmdNuevoDirecc" runat="server" OnClick="cmdNuevoDirecc_Click" Text="Nuevo" CssClass="col-10" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div style="overflow-y: scroll; height: 150px" class="tablaFija">
                                            <asp:GridView ID="grdDireccion" runat="server" Width="100%" AutoGenerateColumns="False"
                                                OnRowCommand="grdDireccion_RowCommand" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:BoundField DataField="fecha_ingreso" HeaderText="F. Ingreso" Visible="False" />
                                                    <asp:BoundField DataField="NOMBRE_LUGAR_DIR" HeaderText="Parroquia" />
                                                    <asp:BoundField DataField="mcli_barrio" HeaderText="Referencia" />
                                                    <asp:BoundField DataField="mcli_calle_prin" HeaderText="Calle Principal" />
                                                    <asp:BoundField DataField="mcli_numerocasa" HeaderText="# Casa" />
                                                    <asp:BoundField DataField="mcli_calle_secu" HeaderText="Calle Segundaria" />
                                                    <asp:BoundField DataField="mcli_sector" HeaderText="Sector" />
                                                    <asp:BoundField DataField="mcli_telefonos" HeaderText="Telefonos" Visible="False" />
                                                    <asp:BoundField DataField="codigo_postal" HeaderText="CodigoPostal" Visible="False" />
                                                    <asp:BoundField DataField="Nombre_residencia" HeaderText="Residencia" Visible="true" />
                                                    <asp:BoundField DataField="tiempo_residencia" HeaderText="TT" Visible="True" />
                                                    <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" Visible="true" />
                                                    <asp:BoundField DataField="mcli_lat" HeaderText="Latitud" Visible="False" />
                                                    <asp:BoundField DataField="mcli_long" HeaderText="Longitud" Visible="False" />
                                                    <asp:BoundField DataField="tipo_sector" HeaderText="T Sector" Visible="False" />
                                                    <asp:BoundField DataField="marginal" HeaderText="Mariginal U o R" Visible="False" />
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <ItemStyle Width="60px" CssClass="txt-small" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="vermapa" Text="Ver Mapa">
                                                        <ItemStyle Width="55px" CssClass="txt-small" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="40px" CssClass="txt-small" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="lblAS" runat="server" Text="Actualización Dirección del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" Visible="true"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <%--<div style="overflow-y: scroll; height: 150px;" class="tablaFija">--%>
                                            <asp:GridView ID="grdDireccionNueva" runat="server" Width="100%" AutoGenerateColumns="False" Visible ="true"
                                                OnRowCommand="grdDireccionNueva_RowCommand" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>                                                  
                                                    <asp:BoundField DataField="CODIGO_PARROQUIA" HeaderText="Cod. Parroquia" />
                                                    <asp:BoundField DataField="NOMBRE_PARROQUIA" HeaderText="Parroquia" />
                                                    <asp:BoundField DataField="REFERENCIA" HeaderText="Referencia" />
                                                    <asp:BoundField DataField="CALLE_PRINCIPAL" HeaderText="Calle Principal" />
                                                    <asp:BoundField DataField="NUMERO_CASA" HeaderText="# Casa" />
                                                    <asp:BoundField DataField="CALLE_SECUNDARIA" HeaderText="Calle Segundaria" />
                                                    <asp:BoundField DataField="LATITUD" HeaderText="Latitud" />
                                                    <asp:BoundField DataField="LONGITUD" HeaderText="Longitud"/>
                                                    <asp:BoundField DataField="TIPO_VIVIENDA" HeaderText="Residencia"/>                                                    
                                                    <asp:BoundField DataField="SECTOR" HeaderText="Sector"/>                                                    
                                                </Columns>
                                            </asp:GridView>
                                        <%--</div>--%>
                                    </div>
                                    <br />
                                    <br />
                                    <!--CELULARES DEL SOCIO-->
                                    <div class=" col-5 flex flex-wrap caja  flex-align-content-start">
                                        <div class="col-10 txt-align-left">
                                            <asp:Label ID="Label77" runat="server" Text="Celulares del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label78" runat="server" Text="Número"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCelularNumero" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtCelularNumero_TextChanged"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label79" runat="server" Text="Operadora"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="txtCelularOperadora" runat="server" CssClass="col-9">
                                                    <asp:ListItem>MOVISTAR</asp:ListItem>
                                                    <asp:ListItem>CLARO</asp:ListItem>
                                                    <asp:ListItem>OTROS</asp:ListItem>
                                                    <asp:ListItem>CNT</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label80" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCelularObservacion" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <div>
                                                    <asp:Button ID="cmdAgregarCelular" runat="server" OnClick="cmdAgregarCelular_Click" Text="Agregar" CssClass="col-10" />
                                                </div>
                                                <div style="margin-top: 5px">
                                                    <asp:Button ID="cmdNuevoCelular" runat="server" OnClick="cmdNuevoCelular_Click" Text="Nuevo" CssClass="col-10" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div style="overflow-y: scroll; height: 150px" class="tablaFija">
                                                <asp:GridView ID="grdCelulares" runat="server" AutoGenerateColumns="False" OnRowCommand="grdCelulares_RowCommand" Width="100%" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:BoundField DataField="NUMERO" HeaderText="Numero" />
                                                        <asp:BoundField DataField="COMPANIA" HeaderText="Operadora" />
                                                        <asp:BoundField DataField="OBSERVACIONES" HeaderText="Observacion" />
                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                            <ItemStyle Width="60px" ForeColor="#000066" />
                                                        </asp:ButtonField>
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" ForeColor="#CC0000" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>

                                        <div style="display: none">
                                            <asp:Label ID="lblNuevoCelular" runat="server" Visible="False"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatTrabajos" runat="server">TRABAJOS</div>
                                <div class="acordeon-content">
                                    <!--ACTIVIDADES PRINCIPALES-->
                                    <div class="col-10 caja">
                                        <div class="col-10 txt-align-left">
                                            <asp:Label ID="Label104" runat="server" Text="Actividades Principales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label105" runat="server" Text="Fecha Ingreso"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinFechaIngreso" runat="server" CssClass="col-7"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender8" runat="server" TargetControlID="txtTrabPrinFechaIngreso" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton8" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender8" PopupButtonID="ImageButton8" runat="server" Format="dd/MM/yyyy" TargetControlID="txtTrabPrinFechaIngreso" />
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label106" runat="server" Text="Setor"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinCodSector" runat="server" AutoPostBack="True" OnTextChanged="txtTrabPrinCodSector_TextChanged" CssClass="col-2"></asp:TextBox>
                                                <asp:TextBox ID="txtTrabPrinSector" runat="server" CssClass="col-6"></asp:TextBox>
                                                <asp:Button ID="brnSector" runat="server" CssClass="botonesAbrePopUp" OnClick="brnSector_Click" Text="..." />
                                                <asp:LinkButton ID="LinkSector" runat="server" Style="display: none">......</asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender7" runat="server" BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancelLC" OkControlID="btnOkLN" PopupControlID="pnlCargaBusqueda" TargetControlID="LinkSector" OnCancelScript="CancelarLN();">
                                                </asp:ModalPopupExtender>

                                                <div class="popup_Buttons" style="display: none">
                                                    <input id="btnOkLN" value="Done" type="button" />
                                                    <input id="btnCancelLN" value="Cancel" type="button" />
                                                </div>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label107" runat="server" Text="Sub Sector"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinSubSector" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTrabPrinSubSector_TextChanged"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTrabPrinSubSector" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTrabPrinSubSector_SelectedIndexChanged"></asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label108" runat="server" Text="Industria Uno"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinCodigoIndustria" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTrabPrinCodigoIndustria_TextChanged"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTrabPrinIndustria" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTrabPrinIndustria_SelectedIndexChanged"></asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label109" runat="server" Text="Cat Ocupacion"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="cmbTrabPrinCargo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTrabPrinSector_SelectedIndexChanged" CssClass="col-10">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label110" runat="server" Text="Nombre Institucion"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinEmpleador" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label111" runat="server" Text="Dirección"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinDireccion" runat="server" CssClass="col-9"></asp:TextBox></td>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label112" runat="server" Text="Teléfono"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinTelefono" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtTrabPrinTelefono_TextChanged"></asp:TextBox></td>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label113" runat="server" Text="T.T Tiempo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinTT" runat="server" CssClass="col-3"></asp:TextBox></td>
                                        <asp:DropDownList ID="cmbTrabPrinTiempo" runat="server" CssClass="col-6"></asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label114" runat="server" Text="Actividad de la Empresa"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabPrinObservacion" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-1 caja">
                                                <asp:Button ID="cmdAgregarActPrincipal" runat="server" Text="Agregar" OnClick="cmdAgregarActPrincipal_Click" CssClass="col-10" />
                                            </div>

                                            <div class="col-1 caja">
                                                <asp:Button ID="cmdNuevoActPrincipal" runat="server" OnClick="cmdNuevoActPrincipal_Click" Text="Nuevo" CssClass="col-10" />
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div class="tablaFija" style="overflow-y: scroll; height: 150px">
                                                <asp:GridView ID="grdTrabajoPrin" runat="server" Width="100%" AutoGenerateColumns="False"
                                                    OnRowCommand="grdTrabajoPrin_RowCommand" CssClass="table" HeaderStyle-CssClass="table table color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:BoundField DataField="fecha_ingreso" HeaderText="Fec Ing" />
                                                        <asp:BoundField DataField="nombre_sector" HeaderText="Sector" />
                                                        <asp:BoundField DataField="nombre_subsector" HeaderText="Sub Sector" />
                                                        <asp:BoundField DataField="nombre_industria_nivel1" HeaderText="Industria" />
                                                        <asp:BoundField DataField="cargo" HeaderText="C. Ocupacion" />
                                                        <asp:BoundField DataField="razon_social" HeaderText="Nomb.Institucion" />
                                                        <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                        <asp:BoundField DataField="telefono" HeaderText="Telefono" />
                                                        <asp:BoundField DataField="tiempo_act_principal" HeaderText="TT" />
                                                        <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" />
                                                        <asp:BoundField DataField="observaciones" HeaderText="Act.Empresa" />
                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                            <ItemStyle Width="60px" />
                                                        </asp:ButtonField>
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>

                                        <div class="col-10" style="display: none">
                                            <asp:Label ID="lblbandera" runat="server"></asp:Label>
                                            <asp:Label ID="lblNuevoActPrincipal" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <!--ACTIVIDADES SECUNDARIAS-->
                                    <div class="col-10 caja">
                                        <div class="col-10 txt-align-left">
                                            <asp:Label ID="Label115" runat="server" Text="Actividades Secundarias" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label116" runat="server" Text="Fecha Ingreso"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecFechaIngreso" runat="server" CssClass="col-7"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender9" runat="server" TargetControlID="txtTrabSecFechaIngreso" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton9" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender9" PopupButtonID="ImageButton9" runat="server" Format="dd/MM/yyyy" TargetControlID="txtTrabSecFechaIngreso" />
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label117" runat="server" Text="Setor"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecCodSector" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTrabSecCodSector_TextChanged"></asp:TextBox>
                                                <asp:TextBox ID="txtTrabPrinSectorSecu" runat="server" CssClass="col-6"></asp:TextBox>
                                                <asp:Button ID="brnSectorSecu" runat="server" CssClass="botonesAbrePopUp" OnClick="brnSectorSecu_Click" Text="..." />

                                                <asp:LinkButton ID="LinkSectorSecu" runat="server" Style="display: none">......</asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender8" runat="server" BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancelLC" OkControlID="btnOkLN" PopupControlID="pnlCargaBusqueda" TargetControlID="LinkSectorSecu" OnCancelScript="CancelarLN();">
                                                </asp:ModalPopupExtender>

                                                <div class="popup_Buttons" style="display: none">
                                                    <input id="btnOk" value="Done" type="button" />
                                                    <input id="btnCanc" value="Cancel" type="button" />
                                                </div>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label118" runat="server" Text="Sub Sector"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecSubSector" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTrabSecSubSector_TextChanged"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTrabSecSubSector" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTrabSecSubSector_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label119" runat="server" Text="Industria Uno"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecCodigoIndustria" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTrabSecCodigoIndustria_TextChanged"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTrabSecIndustria" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTrabSecIndustria_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label120" runat="server" Text="Cat Ocupacion"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="cmbTrabSecCargo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTrabPrinSector_SelectedIndexChanged" CssClass="col-10">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label121" runat="server" Text="Nombre Empleador"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecEmpleador" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label122" runat="server" Text="Dirección"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label123" runat="server" Text="Telefono"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecTelefono" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtTrabSecTelefono_TextChanged"></asp:TextBox>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label124" runat="server" Text="T.T Tiempo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecTT" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTrabSecTiempo" runat="server" CssClass="col-6">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label125" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTrabSecObservacion" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-1 caja">
                                                <asp:Button ID="cmdAgregarActSecundaria" runat="server" Text="Agregar" OnClick="cmdAgregarActSecundaria_Click" CssClass="col-10" />
                                            </div>

                                            <div class="col-1 caja">
                                                <asp:Button ID="cmdNuevoActSecundaria" runat="server" OnClick="cmdNuevoActSecundaria_Click" Text="Nuevo" CssClass="col-10" />
                                            </div>
                                        </div>

                                        <div class="col-10" style="display: none">
                                            <asp:Label ID="lblNuevoActSecundaria" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div class="tablaFija" style="overflow-y: scroll; height: 150px">
                                                <asp:GridView ID="grdTrabajoSec" runat="server" Width="100%" AutoGenerateColumns="False"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                    OnRowCommand="grdTrabajoSec_RowCommand" CssClass="table">
                                                    <Columns>
                                                        <asp:BoundField DataField="fecha_ingreso" HeaderText="Fec Ing" />
                                                        <asp:BoundField DataField="nombre_sector" HeaderText="Sector" />
                                                        <asp:BoundField DataField="nombre_subsector" HeaderText="Sub Sector" />
                                                        <asp:BoundField DataField="nombre_industria_nivel1" HeaderText="Industria" />
                                                        <asp:BoundField DataField="cargo" HeaderText="C. Ocupacion" />
                                                        <asp:BoundField DataField="razon_social" HeaderText="Nom Empleador" />
                                                        <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                        <asp:BoundField DataField="direccion" HeaderText="Telefono" />
                                                        <asp:BoundField DataField="tiempo_act_sec" HeaderText="TT" />
                                                        <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" />
                                                        <asp:BoundField DataField="observaciones" HeaderText="Observaciones" />
                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                            <ItemStyle Width="60px" />
                                                        </asp:ButtonField>
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatRefBancarias" runat="server">REFERENCIAS BANCARIAS</div>
                                <div class="acordeon-content">
                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label126" runat="server" Text="Tipo Cta"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefBTipoCta" runat="server" CssClass="col-9"></asp:TextBox></td>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label127" runat="server" Text="Número Cta"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefBNumCta" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label128" runat="server" Text="Institución"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefBInstitucion" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label129" runat="server" Text="Cifra"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefBCifras" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label130" runat="server" Text="Observaciones"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefBObservaciones" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarRefBanc" runat="server" Text="Agregar" OnClick="cmdAgregarRefBanc_Click" CssClass="col-10" />
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdNuevoRefBanc" runat="server" OnClick="cmdNuevoRefBanc_Click" Text="Nuevo" CssClass="col-10" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="tablaFija" style="overflow-y: scroll; height: 200px">
                                            <asp:GridView ID="grdRefBancarias" runat="server" Width="100%" AutoGenerateColumns="False"
                                                OnRowCommand="grdRefBancarias_RowCommand" CssClass="table"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:BoundField DataField="refb_tipo_cta" HeaderText="Tipo Cta" />
                                                    <asp:BoundField DataField="refb_num_cta" HeaderText="Num Cta" />
                                                    <asp:BoundField DataField="refb_nom_inst" HeaderText="Institucion" />
                                                    <asp:BoundField DataField="refb_cifras" HeaderText="Cifras" />
                                                    <asp:BoundField DataField="refb_observac" HeaderText="Observaciones" />
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>

                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10" style="display: none">
                                        <asp:Label ID="lblNuevoReferenciaBan" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatRefPersonales" runat="server">REFERENCIAS PERSONALES</div>
                                <div class="acordeon-content">
                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label131" runat="server" Text="Nombre:"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:TextBox ID="txtRefPNombre" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label132" runat="server" Text="Dirección:"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:TextBox ID="txtRefPDireccion" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label133" runat="server" Text="Telefono:"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <asp:TextBox ID="txtRefPTelefono" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtRefPTelefono_TextChanged"></asp:TextBox>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarRefPer" runat="server" Text="Agregar" OnClick="cmdAgregarRefPer_Click" CssClass="col-10" />
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdNuevoRefPer" runat="server" OnClick="cmdNuevoRefPer_Click" Text="Nuevo" CssClass="col-10" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="tablaFija" style="overflow-y: scroll; height: 200px">
                                            <asp:GridView ID="grdRefPersonales" runat="server" Width="100%"
                                                AutoGenerateColumns="False" OnRowCommand="grdRefPersonales_RowCommand"
                                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:BoundField DataField="rper_nombre" HeaderText="Nombre" />
                                                    <asp:BoundField DataField="rper_direccion" HeaderText="Direccion" />
                                                    <asp:BoundField DataField="rper_telefono" HeaderText="Telefono" />
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="col-10" style="display: none">
                                        <asp:Label ID="lblNuevoReferenciaPer" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatRefComerciales" runat="server">REFERENCIAS COMERCIALES</div>
                                <div class="acordeon-content">
                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label134" runat="server" Text="Establecimiento:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefCEstablecimiento" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label135" runat="server" Text="Mto. Deuda:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefCMtoDeuda" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label136" runat="server" Text="Plazo:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefCPlazo" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label137" runat="server" Text="Periodo Plazo:"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbRefCPerPlazo" runat="server" CssClass="col-9"></asp:DropDownList>
                                        </div>


                                        <div class="col-1">
                                            <asp:Label ID="Label138" runat="server" Text="Teléfono:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefCTelefono" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtRefCTelefono_TextChanged"></asp:TextBox>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarCorm" runat="server" Text="Agregar" OnClick="cmdAgregarCorm_Click" CssClass="col-10" />
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdNuevoCorm" runat="server" OnClick="cmdNuevoCorm_Click" Text="Nuevo" CssClass="col-10" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="tablaFija" style="overflow-y: scroll; height: 200px">
                                            <asp:GridView ID="grdRefComerciales" runat="server" Width="100%" AutoGenerateColumns="False"
                                                OnRowCommand="grdRefComerciales_RowCommand" CssClass="table"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:BoundField DataField="reco_estableci" HeaderText="Establecimiento" />
                                                    <asp:BoundField DataField="reco_deuda" HeaderText="Mto Deuda" />
                                                    <asp:BoundField DataField="reco_plazo" HeaderText="Plazo" />
                                                    <asp:BoundField DataField="nombre_per_plazo" HeaderText="Per Plazo" />
                                                    <asp:BoundField DataField="reco_telefono" HeaderText="Telefono" />
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10" style="display: none">
                                        <asp:Label ID="lblNuevoReferenciaCom" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatRedRelaciones" runat="server">RED RELACIONES</div>
                                <div class="acordeon-content col-10">
                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label139" runat="server" Text="Red de Relaciones"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbRefRedRedRelacion" runat="server" CssClass="col-9"></asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label140" runat="server" Text="Nombre"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefRedNombre" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label141" runat="server" Text="Dirección"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefRedDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label142" runat="server" Text="Teléfono"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefRedTelefono" runat="server" CssClass="col-9" AutoPostBack="true" OnTextChanged="txtRefRedTelefono_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-3 flex flex-just-center">
                                            <asp:Label ID="Label143" runat="server" Text="Socio: "></asp:Label>
                                            <br />
                                            <asp:RadioButtonList ID="optRefRedSocio" runat="server" RepeatDirection="Horizontal" CssClass="col-9 txt-small">
                                                <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label144" runat="server" Text="Tipo de Relación"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbRefRedTipoRelacion" runat="server" CssClass="col-9"></asp:DropDownList>
                                        </div>

                                        <div class="col-3">
                                            <asp:Label ID="Label145" runat="server" Text="Socio"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtRefRedSocio" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label146" runat="server" Text="Calificación"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbRefRedCalificacion" runat="server" CssClass="col-9">
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarRedRelacion" runat="server" Text="Agregar" OnClick="cmdAgregarRedRelacion_Click" CssClass="col-10" />
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdNuevoRedRelacion" runat="server" OnClick="cmdNuevoRedRelacion_Click" Text="Nuevo" CssClass="col-10" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="tablaFija" style="overflow-y: scroll; height: 200px">
                                            <asp:GridView ID="grdRefRedRelacion" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdRefRedRelacion_RowCommand"
                                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="mcli_parentesco" HeaderText="Red Relacion" />
                                                    <asp:BoundField DataField="mcli_fami_o_socio" HeaderText="Nombre" />
                                                    <asp:BoundField DataField="mcli_direc_fami" HeaderText="Direccion" />
                                                    <asp:BoundField DataField="mcli_telef_fami" HeaderText="Telefono" />
                                                    <asp:BoundField DataField="nom_socio_si_no" HeaderText="Socio" />
                                                    <asp:BoundField DataField="nom_tipo_relacion" HeaderText="Tipo Relacion" />
                                                    <asp:BoundField DataField="conocido_por" HeaderText="Socio" />
                                                    <asp:BoundField DataField="nom_calificacion" HeaderText="Calificacion" />
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10" style="display: none">
                                        <asp:Label ID="lblNuevoRedRelaciones" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item" id="divDatosConyuge" runat="server">
                                <div class="acordeon-header txt-align-center" id="DatDatConyuge" runat="server">DATOS DEL CONYUGE</div>
                                <div class="acordeon-content">
                                    <div class="col-10 txt-align-right">
                                        <asp:Label ID="Label147" runat="server" Text="Cargar Código"></asp:Label>
                                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center">
                                        <div class="col-5 caja">
                                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label148" runat="server" Text="Tipo Id:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="cmbTipoIDConyugue" runat="server" CssClass="col-10">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label149" runat="server" Text="Número de Id:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNumeroIdConyuge" onBlur="CargarDatosConyuge();" runat="server" CssClass="col-5"></asp:TextBox>
                                                    <asp:Button ID="btnDatosConyuge" runat="server" Text="Button" OnClick="btnDatosConyuge_Click" style="display:none" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label150" runat="server" Text="Nombres:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombresConyuge" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label151" runat="server" Text="Apellidos:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtApellidosConyuge" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label152" runat="server" Text="Sexo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:RadioButtonList ID="optSexoConyuge" runat="server" RepeatDirection="Horizontal" CssClass="col-5 txt-small">
                                                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label153" runat="server" Text="Fecha Nacimiento:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaNacimientoConyu" runat="server" CssClass="col-2"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label154" runat="server" Text="Lugar Nacimiento:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoLugarNaciConyu" Enabled="false" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreLugarConyu" CssClass="col-7" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnBuscarLugCony" runat="server" Text="..." OnClick="btnBuscarLugCony_Click" />
                                                    <input id="hidCodLConyu" type="hidden" /><input id="hidNomLConyu" type="hidden" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label155" runat="server" Text="Profesión:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoProfecionConyuge" runat="server" AutoPostBack="true" OnTextChanged="txtCodigoProfecion_TextChanged" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbProfesionConyuge" runat="server" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="cmbProfesionConyuge_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label156" runat="server" Text="Actividad Economica:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoSectorConyu" runat="server" AutoPostBack="true" OnTextChanged="txtCodigoSectorConyu_TextChanged" CssClass="col-2"></asp:TextBox>
                                                    <asp:TextBox ID="txtProfesionConyuge" runat="server" CssClass="col-7"></asp:TextBox>
                                                    <asp:Button ID="brnLnkSectorConyu" runat="server" CssClass="botonesAbrePopUp" OnClick="brnLnkSectorConyu_Click" Text="..." />
                                                    <asp:LinkButton ID="LnkSectorConyu" runat="server" Style="display: none">......</asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelLC" OkControlID="btnOkLN"
                                                        OnCancelScript="CancelarLN();" PopupControlID="pnlCargaBusqueda" TargetControlID="LnkSectorConyu">
                                                    </asp:ModalPopupExtender>
                                                    <div class="popup_Buttons" style="display: none">
                                                        <input id="btnOk0" type="button" value="Done" />
                                                        <input id="btnCanc0" type="button" value="Cancel" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2"></div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoSubSectorConyu" runat="server" AutoPostBack="true" OnTextChanged="txtCodigoSubSectorConyu_TextChanged" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbSubSectorConyu" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbSubSectorConyu_SelectedIndexChanged" CssClass="col-7">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label157" runat="server" Text="Ocupación:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoIndustriaConyuge" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoIndustriaConyuge_TextChanged" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbIndustriaConyuge" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbIndustriaConyuge_SelectedIndexChanged" CssClass="col-7">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label158" runat="server" Text="Nivel Instrucción:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoNivelInstrucionConyuge" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoNivelInstrucionConyuge_TextChanged" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbInstrccionConyuge" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbInstrccionConyuge_SelectedIndexChanged" CssClass="col-7">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label159" runat="server" Text="Ingresos Conyuge:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtIngresosConyuge" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label160" runat="server" Text="Lugar Trabajo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtLugarTrabajoConyuge" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item" id="divDireccionConyuge" runat="server">
                                <div class="acordeon-header txt-align-center" id="DatDirConyuge" runat="server">DIRECCIÓN DEL CONYUGE</div>
                                <div class="acordeon-content">
                                    <div class="col-10 flex flex-wrap flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label161" runat="server" Text="Fecha Ingreso"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuDirecFechaIng" runat="server" CssClass="col-7"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender10" runat="server" TargetControlID="txtConyuDirecFechaIng" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton10" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="CalendarExtender10" PopupButtonID="ImageButton10" runat="server" Format="dd/MM/yyyy" TargetControlID="txtConyuDirecFechaIng" />
                                        </div>

                                        <div class="col-3">
                                            <asp:Label ID="Label162" runat="server" Text="Parroquia"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuCodParrDir" runat="server" CssClass="col-2"></asp:TextBox>
                                            <asp:TextBox ID="txtConyuNomParrDir" runat="server" CssClass="col-6"></asp:TextBox>
                                            <asp:Button ID="btnBusConyParroquia" runat="server" Text="..." OnClick="btnBusConyParroquia_Click" />
                                            <input id="hidCodLPConyu" type="hidden" />
                                            <input id="hidNomLPConyu" type="hidden" />
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label163" runat="server" Text="Refencia"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuRefencia" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label164" runat="server" Text="Calle Principal"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuCallePrincipal" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label166" runat="server" Text="Calle Secundaria"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuCalleSegundaria" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label165" runat="server" Text="Número"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuNumero" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label167" runat="server" Text="Sector"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuSector" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label168" runat="server" Text="Teléfono"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuTelefonos" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label169" runat="server" Text="Residencia"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbConyuRecidencia" runat="server" CssClass="col-9"></asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label170" runat="server" Text="Tiempo"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtConyuTiempo" runat="server" CssClass="col-2"></asp:TextBox>
                                            <asp:DropDownList ID="cmbConyuTiempo" runat="server" CssClass="col-7"></asp:DropDownList>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdConyuAgregarDirecc" runat="server" OnClick="cmdConyuAgregarDirecc_Click" Text="Agregar" CssClass="col-10" />
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdConyuNuevoDirecc" runat="server" OnClick="cmdConyuNuevoDirecc_Click" Text="Nuevo" CssClass="col-10" />
                                        </div>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="tablaFija" style="overflow-y: scroll; height: 200px">
                                            <asp:GridView ID="grdDireccionConyu" runat="server" AutoGenerateColumns="False"
                                                OnRowCommand="grdConyuDireccion_RowCommand" Width="100%" CssClass="table"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="Fecha_Ingreso" HeaderText="F. Ingreso" />
                                                    <asp:BoundField DataField="NOMBRE_LUGAR_DIR" HeaderText="Parroquia" />
                                                    <asp:BoundField DataField="MCLI_BARRIO" HeaderText="Barrio" />
                                                    <asp:BoundField DataField="Mcli_Calle_Prin" HeaderText="Calle Principal" />
                                                    <asp:BoundField DataField="Mcli_Numerocasa" HeaderText="# Casa" />
                                                    <asp:BoundField DataField="Mcli_Calle_Secu" HeaderText="Calle Segundaria" />
                                                    <asp:BoundField DataField="Mcli_Sector" HeaderText="Sector" />
                                                    <asp:BoundField DataField="Mcli_Telefonos" HeaderText="Telefonos" />
                                                    <asp:BoundField DataField="Nombre_residencia" HeaderText="Residencia" />
                                                    <asp:BoundField DataField="Tiempo_Residencia" HeaderText="TT" />
                                                    <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" />
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="60px" />
                                                    </asp:ButtonField>
                                                </Columns>

                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10" style="display: none">
                                        <asp:Label ID="lblNuevoDireConyu" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatSocioVinculados" runat="server">SOCIOS VINCULADOS</div>
                                <div class="acordeon-content">
                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label171" runat="server" Text="Socio"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtVinCodigo" runat="server" CssClass="col-5"></asp:TextBox>
                                            <asp:Button ID="btnBuscaSocioVin" runat="server" Text="..." OnClick="btnBuscaSocioVin_Click" />
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label172" runat="server" Text="Cédula"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblVinCedula" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label173" runat="server" Text="Nombre Socio"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblVinNombres" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label174" runat="server" Text="Relación"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbVinParentesco" runat="server" CssClass="col-9"></asp:DropDownList>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label175" runat="server" Text="Teléfono"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblVinTelefono" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label176" runat="server" Text="Observaciones"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtVinObservacion" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarVin" runat="server" Text="Agregar" CssClass="col-10" OnClick="cmdAgregarVin_Click" />
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div class="tablaFija" style="overflow-y: scroll; height: 200px">
                                                <asp:GridView ID="grdVinculados" runat="server" Width="100%" AutoGenerateColumns="False"
                                                    OnRowCommand="grdVinculados_RowCommand" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:BoundField DataField="codigo_socio_v" HeaderText="Socio Vinculado" />
                                                        <asp:BoundField DataField="mcli_numero_id" HeaderText="Cedula" />
                                                        <asp:BoundField DataField="nombre_socio_vincula" HeaderText="Nombres Socio" />
                                                        <asp:BoundField DataField="nombre_parentesco" HeaderText="Relacion" />
                                                        <asp:BoundField DataField="telefono" HeaderText="Telefono" />
                                                        <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="100px" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatFlujoCaja" runat="server">FLUJO DE CAJA</div>
                                <div class="acordeon-content">
                                    <div class="col-10 txt-align-left caja">
                                        <asp:Label ID="Label177" runat="server" Text="DETALLE DEL FLUJO DE CAJA MENSUAL FAMILIAR" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10 txt-align-left">
                                                <asp:Label ID="Label178" runat="server" Text="Montos Aproximados de endeudamiento y cuota a pagar" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-5 flex flex-wrap flex-align-items-center caja">
                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label179" runat="server" Text="Monto Total de Endeudamiento:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtTotalEndeudamiento" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label181" runat="server" Text="Nombre del Negocio:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtNombNego" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label183" runat="server" Text="Cargo:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtCargoNego" runat="server"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label184" runat="server" Text="Fecha Ingreso:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtFechaIng" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-5 flex flex-wrap flex-align-items-center caja">
                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label180" runat="server" Text="Cuota Mensual:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtCuotaMensual" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label182" runat="server" Text="Ingresos:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtIngresosNego" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label185" runat="server" Text="Actividad Negocio:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtActNego" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label186" runat="server" Text="Dirección:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtDirNego" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-5" style="margin-top: 5px">
                                                    <asp:Label ID="Label187" runat="server" Text="Teléfono:"></asp:Label>
                                                </div>
                                                <div class="col-5">
                                                    <asp:TextBox ID="txtTelfNego" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 caja">
                                            <div class="col-10 txt-align-left">
                                                <asp:Label ID="Label189" runat="server" Text="Negocios del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-10 txt-align-left flex flex-wrap" style="margin-bottom: 5px">
                                                <asp:Label ID="Label188" runat="server" Text="Tiene Negocio: " Style="margin-right: 10px"></asp:Label>
                                                <asp:CheckBox ID="chkTieneNegocio" runat="server" AutoPostBack="True" CssClass="txt-small" Text="SI/NO" OnCheckedChanged="chkTieneNegocio_CheckedChanged" />
                                            </div>

                                            <asp:Panel ID="Panel5" runat="server" CssClass="col-10">
                                                <div style="width: 100%; height: 150px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdNegocio" runat="server" AutoGenerateColumns="False"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                        OnRowCommand="grdNegocio_RowCommand" Width="100%" CssClass="table">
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
                                                            <asp:TemplateField HeaderText="Ventas">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtVentas" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtVentas"
                                                                        FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                    </asp:FilteredTextBoxExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Ctas x Cobrar">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCtasxCobrar" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtCtasxCobrar"
                                                                        FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                    </asp:FilteredTextBoxExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Compr/Cost.V">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtComprasCost" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtComprasCost"
                                                                        FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                    </asp:FilteredTextBoxExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="ManoOb. Directa">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtManoObraDirecta" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtManoObraDirecta"
                                                                        FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                    </asp:FilteredTextBoxExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Gast. Empresa">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtGastosEmpresa" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtGastosEmpresa"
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
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="Panel6" runat="server">
                                                <div class="col-10 caja">
                                                    <div class="col-10 txt-align-left">
                                                        <asp:Label ID="Label190" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                                        <div class="col-1 txt-align-right">
                                                            <asp:Label ID="Label191" runat="server" Text="Ventas" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblTotalVentas" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>

                                                        <div class="col-1 txt-align-right">
                                                            <asp:Label ID="Label192" runat="server" Text="Ctas X Cobrar" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblTotalCtasCobrar" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>

                                                        <div class="col-1 txt-align-right">
                                                            <asp:Label ID="Label193" runat="server" Text="Compra / Costos" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblTotalComprarCosto" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>

                                                        <div class="col-1 txt-align-right">
                                                            <asp:Label ID="Label194" runat="server" Text="Valor Mano Directo" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblTotalManoDirecto" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>

                                                        <div class="col-1 txt-align-right">
                                                            <asp:Label ID="Label195" runat="server" Text="Gasto Empresa" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblTotalGastoEmpresa" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>

                                                        <div class="col-1 txt-align-right">
                                                            <asp:Label ID="Label196" runat="server" Text="Deuda Empresa" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblTotalDeudaEmpresa" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-10 txt-align-center flex flex-just-center">
                                                    <div class="col-2 caja">
                                                        <asp:Button ID="cmdIngresosEgresos" runat="server" CssClass="col-10" OnClick="cmdIngresosEgresos_Click" Text="INGRESOS - EGRESOS" />
                                                    </div>
                                                </div>
                                                <div class="col-5 caja">
                                                    <div class="col-10 txt-align-center">
                                                        <asp:Label ID="Label197" runat="server" Text="Ingresos" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                                                    </div>

                                                    <div class="col-10">
                                                        <div style="width: 100%; height: 130px; overflow: scroll;" class="tablaFija">
                                                            <asp:GridView ID="grdIngresos" runat="server" AutoGenerateColumns="False" Width="100%"
                                                                OnRowCommand="grdIngresos_RowCommand" CssClass="table"
                                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                                <Columns>
                                                                    <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                    <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Ingreso" />
                                                                    <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                    <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 txt-align-center">
                                                        <asp:Label ID="Label199" runat="server" Text="Total Ingresos: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        <asp:Label ID="lblTotalIngresos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-5 caja">
                                                    <div class="col-10 txt-align-center">
                                                        <asp:Label ID="Label198" runat="server" Text="Gastos" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                                                    </div>

                                                    <div class="col-10">
                                                        <div style="width: 100%; height: 130px; overflow: scroll;" class="tablaFija">
                                                            <asp:GridView ID="grdEgresos" runat="server" AutoGenerateColumns="False" Width="100%"
                                                                OnRowCommand="grdEgresos_RowCommand" CssClass="table"
                                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                                <Columns>
                                                                    <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                    <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Egreso" />
                                                                    <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                    <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 txt-align-center">
                                                        <asp:Label ID="Label200" runat="server" Text="Total Gastos: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        <asp:Label ID="lblTotalGastos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 caja">
                                                <div class="col-10 txt-align-left">
                                                    <asp:Label ID="Label201" runat="server" Text="Indicadores" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-just-center">
                                                    <div class="col-2 txt-align-right">
                                                        <asp:Label ID="Label202" runat="server" Text="Total Ingresos General" ForeColor="#000066"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTotalIngresosGeneral" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>

                                                    <div class="col-2 txt-align-right">
                                                        <asp:Label ID="Label203" runat="server" Text="Saldo Neto" ForeColor="#000066"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblSaldoNeto" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>

                                                    <div class="col-2 txt-align-right">
                                                        <asp:Label ID="Label204" runat="server" Text="Utilidad Neta" ForeColor="#000066"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblUtilidadNeta" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="acordeon-item">
                                <div class="acordeon-header txt-align-center" id="DatInfoFianciera" runat="server">INFORMACIÓN FINANCIERA</div>
                                <div class="acordeon-content">
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <div class="col-2 caja">
                                                <asp:Button ID="cmdGenerarInformacion" runat="server" Text="GENERAR INFORMACION" OnClick="cmdGenerarInformacion_Click" CssClass="col-10" />
                                            </div>
                                        </div>

                                        <div class="col-5 caja">
                                            <div class="col-10 txt-align-center">
                                                <asp:Label ID="Label205" runat="server" Text="Activos (Bienes que Posee)" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10">
                                                <div style="width: 100%; height: 150px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdActivos" runat="server" AutoGenerateColumns="False"
                                                        OnRowCommand="grdActivos_RowCommand" CssClass="table" Width="100%"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                        <Columns>
                                                            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Activo" />
                                                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                            <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-5 caja">
                                            <div class="col-10 txt-align-center">
                                                <asp:Label ID="Label206" runat="server" Text="Pasivos (Deudas que Tiene)" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10">
                                                <div style="width: 100%; height: 150px; overflow: scroll;" class="tablaFija">
                                                    <asp:GridView ID="grdPasivos" runat="server" AutoGenerateColumns="False"
                                                        OnRowCommand="grdPasivos_RowCommand" CssClass="table" Width="100%"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                        <Columns>
                                                            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Pasivo" />
                                                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                            <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center caja">
                                            <div class="col-10 txt-align-left">
                                                <asp:Label ID="Label207" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label208" runat="server" Text="Activos" ForeColor="#000066"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalActivos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label209" runat="server" Text="Pasivos" ForeColor="#000066"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalPasivos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label210" runat="server" Text="Patrimonio" ForeColor="#000066"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblTotalPatrimonio" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </asp:Panel>

                <div class="col-10" style="display: none">
                    <asp:Label ID="lblCW" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblNC" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblTipoEdad" runat="server" Visible="False"></asp:Label>
                </div>
            </div>

            <asp:Panel ID="pnlCargaBusqueda" Style="top: 100px" runat="server" CssClass="modal">
                <div id="DivTabRol" style="top: 100px" class="modal-container col-6" runat="server">
                    <div class="modal-header">
                        <div class="TitlebarLeft">
                            <h2>SECTOR</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="lblSector" runat="server" Text="Buscar Sector : "></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="btnSector" runat="server" OnClick="btnSector_Click" Text="Buscar" CssClass="col-10" />
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <asp:Panel ID="Panel17" runat="server" Height="300px" ScrollBars="Vertical" Width="100%" CssClass="tablaFija">
                                <asp:GridView ID="grdSectores" runat="server" AutoGenerateColumns="False" CssClass="table" EmptyDataText="No hay Datos..."
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%"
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
                        <div class="col-10" style="display: none">
                            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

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
                                <asp:Label ID="Label211" runat="server" Text="Cédula/RUC:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCedualRucRC" runat="server"  CssClass="col-5"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label212" runat="server" Text="Código Dactilar: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoDactilarRC" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top:5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultar_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top:5px">
                            <asp:Label ID="lblMensajeRC" runat="server"></asp:Label>
                        </div>


                        <div style="display:none">
                            <input id="btnCancelREGCIVIL" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <%--INFORMACION FINANCIERA--%>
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
                <iframe id="Iframe3" frameborder="0" src="InfoPlanCuentasInfFinancieraSocio.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="cmdRefrescarInfFinanciera" runat="server" Text="Button" Style="display: none;"
                OnClick="cmdRefrescarInfFinanciera_Click" />
            <%--FIN INFORMACION FINANCIERA--%>

            <%-- FLUJO DE CAJA--%>
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none"></asp:LinkButton>

            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel1" Drag="true" OkControlID="btnOkay1" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="Panel22" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>




            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="Panel22" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="InfoPlanCuentasFlujoCajaSocios.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="cmdRefrescar" runat="server" Text="Button" Style="display: none;"
                OnClick="cmdRefrescar_Click" />

            <asp:Button ID="cmdNewNegociacion" runat="server" Text="Nueva Fila Negocio" Style="display: none;"
                OnClick="cmdNewNegociacion_Click" />
            <%-- FIN FLUJO DE CAJA--%>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
            <asp:Button ID="Buttonvin" runat="server" Text="Button" OnClick="Buttonvin_Click" Style="display: none;" />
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
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <asp:LinkButton ID="lnkBtnRegCivil" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4"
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

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdFichaEmpleado" />
            <asp:PostBackTrigger ControlID="btnImpPDFDatosModAutorizacion"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>