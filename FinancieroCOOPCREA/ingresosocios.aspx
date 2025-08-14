<%@ Page Title="Mantenimiento de Socios" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ingresosocios.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function NewFila() {
            var totalBlanco = 0;
            var grid = document.getElementById('<%=grdRefBanca.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevoRegistro.UniqueID %>", "");
        }

        function NewFila1() {
            var totalBlanco = 0;
            var grid = document.getElementById('<%=grdRComercio.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevoRegistro1.UniqueID %>", "");
        }

        function NewFila2() {
            var totalBlanco = 0;
            var grid = document.getElementById('<%=grdRPersonales.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevoRegistro2.UniqueID %>", "");
        }

        function NewFilaResidFiscal() {
            var totalBlanco = 0;
            var grid = document.getElementById('<%=grdResidFiscal.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[1];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevoRegistro3.UniqueID %>", "");
        }

        function NewFilaConsejoAccionistas() {
            var totalBlanco = 0;
            var grid = document.getElementById('<%=grdAccionistas.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[3];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value == "") {
                            totalBlanco++;
                        }
                    }
                }
            }
            if (totalBlanco == 0)
                __doPostBack("<%= cmdNuevoRegistro4.UniqueID %>", "");
        }

        function Caracteres() {
            __doPostBack("<%= cmdNuevoRucCed.UniqueID %>", "");
        }


        function NewExpanseOkay() {

            document.getElementById('<%=txtLugarSoli2.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");

        }



        function Cancelar() {
            document.getElementById('<%=txtLugarSoli2.ClientID %>').value = "";

        }

        function NewExpanseOkayPaises() {

            document.getElementById('<%=txtCodPais.ClientID %>').value = window.parent.document.getElementById('HiddenResidF').value;
            __doPostBack("<%= btnDatosPais.UniqueID %>", "");

        }




        function CancelarPaises() {
            document.getElementById('<%=txtLugarSoli2.ClientID %>').value = "";

        }

        function Cancelar1() {
            document.getElementById('<%=txtLugarNaciSocCod.ClientID %>').value = "";

        }

        function NewExpanseOkay1() {
            document.getElementById('<%=txtLugarNaciSocCod.ClientID %>').value = window.parent.document.getElementById('Hidden11').value;
            __doPostBack("<%= Button11.UniqueID %>", "");
        }

        function Cancelar2() {
            document.getElementById('<%=txtLugarUbicaCod.ClientID %>').value = "";
        }

        function NewExpanseOkay2() {
            document.getElementById('<%=txtLugarUbicaCod.ClientID %>').value = window.parent.document.getElementById('Hidden12').value;
            __doPostBack("<%= Button12.UniqueID %>", "");
        }

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

        function NewExpanseOkayu() {
            document.getElementById('<%=txtCodSocio.ClientID %>').value = window.parent.document.getElementById('Hidden_2').value;
            __doPostBack("<%= Button_1.UniqueID %>", "");
        }

        function Cancelaru() {
            document.getElementById('<%=txtCodSocio.ClientID %>').value = "";
        }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%=txtCodSocio.ClientID %>').value = "";
        }

        function NewExpanseOkayRepr() {
            document.getElementById('<%=txtCedulaConyuge.ClientID %>').value = window.parent.document.getElementById('Hiddenrep').value;
            __doPostBack("<%= btnRepresentante.UniqueID %>", "");
        }

        function CancelarRepr() {
            document.getElementById('<%=txtCedulaConyuge.ClientID %>').value = "";
        }

        function CancelarLN() {
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function cancelRC() {
            window.parent.document.getElementById('btnCancelREGCIVIL').click();
        }

        function letrasNumeros(e) {
            tecla = (document.all) ? e.keyCode : e.which;
            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }
            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z0-9]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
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

        function limpiar() {
        }

        function Respons() {
            document.location.href = 'ingresosocios.aspx';
            document.getElementById("txtCodSocio").focus();
        }

        function CargarDatos() {
            if (document.getElementById('<%= txtCodSocio.ClientID %>').value != '') {
                __doPostBack("<%= Buttoni.UniqueID %>", "");
            }
        }
        function CargarDatosRepr() {
            if (document.getElementById('<%= txtCedulaConyuge.ClientID %>').value != '') {
                __doPostBack("<%= btnRepresentante.UniqueID %>", "");
            }
        }

        function NuevaPestana() {
            var sCodigoSocio = document.getElementById('<%=txtCodSocio.ClientID %>').value
            if (sCodigoSocio.length != 0) {
                window.open('InformacioSocio.aspx?sCodSocio=' + (sCodigoSocio), '_ blank');
            }
            else {
                alert("No se puede verificar la información del socio debido a que no existe el código.")
            }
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
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap txt-align-left flex-align-items-center">
                    <div class="col-2">
                        <asp:Label ID="Label5" runat="server" Text="MANTENIMIENTO DE SOCIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                </div>

                <!--BOTONES OPCIONES-->
                <div class="col-10 flex flex-wrap flex-just-center">
                    <div class="col-1 caja">
                        <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnImprimirSoliSocio" CssClass="col-10" runat="server" Text="Imp.Solicitud" OnClick="btnImprimirSoliSocio_Click" Enabled="false" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnImprimirContaratoIngre" runat="server" CssClass="col-10" Text="Imp.Contrato" OnClick="btnImprimirContaratoIngre_Click" Enabled="false" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnImprimeEspMonetaria" runat="server" CssClass="col-10" Text="Imp.Espe.Mone." OnClick="btnImprimeEspMonetaria_Click" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnReimActualizaInf" runat="server" CssClass="col-10" Text="Re-imp.Actualiza Inf." OnClick="btnReimActualizaInf_Click" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnRegistroCivil" runat="server" Text="Registro Civil" CssClass="col-10" OnClick="btnRegistroCivil_Click" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnInformacionSocio" CssClass="col-10" runat="server" Text="Info.Socio" OnClientClick="NuevaPestana();" />
                    </div>
                </div>

                <!--CABECERA-->
                <div class="col-10 caja flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                    <div class="col-2 caja">
                        <asp:Label ID="Label6" runat="server" Text="Sucursal"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtSucursal1" runat="server" CssClass="col-2"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtSucursal1_FilteredTextBoxExtender" runat="server" TargetControlID="txtSucursal1" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                        <asp:TextBox ID="txtSucursal2" runat="server" CssClass="col-7"></asp:TextBox>
                    </div>

                    <div class="col-2 caja">
                        <asp:Label ID="Label7" runat="server" Text="Agencia"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtAgencia1" runat="server" CssClass="col-2"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtAgencia1_FilteredTextBoxExtender" runat="server" TargetControlID="txtAgencia1" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                        <asp:TextBox ID="txtAgencia2" runat="server" CssClass="col-7"></asp:TextBox>
                    </div>

                    <div class="col-2 caja">
                        <asp:Label ID="Label8" runat="server" Text="Clase persona"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtClasePersona1" runat="server" CssClass="col-2" Enabled="False">1</asp:TextBox>
                        <asp:DropDownList ID="ddlClasePersona" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlClasePersona_SelectedIndexChanged">
                            <asp:ListItem Value="1">Socio</asp:ListItem>
                            <asp:ListItem Value="2">Cliente</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-1 caja">
                        <asp:Label ID="Label9" runat="server" Text="Socio Cod"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtCodSocio" runat="server" CssClass="col-6" Font-Bold="true" OnTextChanged="txtCodSocio_TextChanged" AutoPostBack="True" onClick="limpiar()" onBlur="CargarDatos()"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCodSocio_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodSocio" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>

                        <asp:Button ID="btnBuscarSocio" runat="server" Text="..." />
                        <asp:ModalPopupExtender ID="btnBuscarSocio_ModalPopupExtender" runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCanceli" OkControlID="btnOkayi"
                            PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                            TargetControlID="btnBuscarSocio">
                        </asp:ModalPopupExtender>

                        <input id="Hiddeni" type="hidden" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Label ID="Label10" runat="server" Text="Solicitud #"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNumSolicitud" runat="server" CssClass="col-10"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtNumSolicitud_FilteredTextBoxExtender" runat="server" TargetControlID="txtNumSolicitud" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>

                    </div>

                    <div class="col-1 caja">
                        <asp:Label ID="Label11" runat="server" Text="Carpeta #"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtCarpetaNUm" runat="server" CssClass="col-10"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCarpetaNUm_FilteredTextBoxExtender" runat="server" FilterType="Numbers" TargetControlID="txtCarpetaNUm">
                        </asp:FilteredTextBoxExtender>
                        <asp:Label ID="lblDato" runat="server" Visible="False"></asp:Label>
                    </div>

                    <div class="col-1 caja">
                        <asp:Label ID="Label12" runat="server" Text="Fecha"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtFechSolicitud" runat="server" CssClass="col-10"></asp:TextBox>
                    </div>
                </div>

                <div class="col-10 caja flex flex-wrap" id="dvDatos1" runat="server">
                    <div class="col-2">
                        <asp:Label ID="Label13" runat="server" Text="Tipo Persona: "></asp:Label>
                        <br />
                        <asp:TextBox ID="txtTipoPersona1" runat="server" CssClass="col-1" OnTextChanged="txtTipoPersona1_TextChanged" AutoPostBack="True">1</asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtTipoPersona1_FilteredTextBoxExtender" runat="server" TargetControlID="txtTipoPersona1" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>

                        <asp:DropDownList ID="ddlTipoPersona2" runat="server" OnTextChanged="ddlTipoPersona2_TextChanged" AutoPostBack="True" CssClass="col-8">
                        </asp:DropDownList>

                    </div>

                    <div class="col-4">
                        <asp:Label ID="Label14" runat="server" Text="Lugar: "></asp:Label>
                        <br />
                        <asp:TextBox ID="txtLugarSoli2" runat="server" CssClass="col-2" Enabled="false" AutoPostBack="True" TabIndex="1" OnTextChanged="txtLugarSoli2_TextChanged"></asp:TextBox>

                        <asp:TextBox ID="txtLugarSoli1" runat="server" CssClass="col-7"></asp:TextBox>

                        <asp:Button ID="btnBuscarLugares" runat="server" Text="..." OnClick="btnBuscarLugares_Click" />

                        <asp:ModalPopupExtender ID="btnBuscarLugares_ModalPopupExtender"
                            runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCancel" OkControlID="btnOkay"
                            PopupControlID="Panel1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                            TargetControlID="btnBuscarLugares">
                        </asp:ModalPopupExtender>

                        <input id="Hidden1" type="hidden" />

                    </div>

                    <div class="col-4">
                        <asp:Label ID="Label15" runat="server" Text="Valida Socio: "></asp:Label>
                        <br />
                        <asp:TextBox ID="txtValidaSocio1" runat="server" CssClass="col-1" AutoPostBack="True" TabIndex="2" OnTextChanged="txtValidaSocio1_TextChanged" MaxLength="1"></asp:TextBox>

                        <asp:DropDownList ID="ddlValidaSocio2" runat="server" CssClass="col-6" AutoPostBack="True" OnTextChanged="ddlValidaSocio2_TextChanged"></asp:DropDownList>

                        <asp:TextBox ID="txtValidaSocio3" runat="server" MaxLength="13" CssClass="col-2" Style="width: 25%" AutoPostBack="True" TabIndex="3" OnTextChanged="txtValidaSocio3_TextChanged"></asp:TextBox>
                        <asp:Label ID="lblBandValSocio" runat="server" Visible="false"></asp:Label>

                    </div>

                    <div class="col-1">
                        <asp:Button ID="btnLicitud" runat="server" BorderColor="#0099CC" BorderStyle="Double" CssClass="botonesFormularios" Font-Bold="True" ForeColor="Black" Height="30px" OnClick="btnLicitud_Click" Visible="False" Width="110px" />
                    </div>
                </div>

                <!--DATOS DE LA PERSONA NATURAL Y JURIDICA, PATRONO-->
                <div class="col-10 flex flex-wrap">
                    <div class="col-6 caja">

                        <!--DATOS DE LA PERSONA NATURAL-->
                        <asp:Panel ID="pnatural" runat="server">
                            <div class="col-10">
                                <asp:Label ID="Label16" runat="server" Text="Datos de Persona natural" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-6">
                                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-7 caja">
                                            <asp:Image ID="ImgFotoFirma" runat="server" Style="width: 90%" />
                                        </div>
                                        <div class="col-3 caja">
                                            <asp:Image ID="ImgFotoSocio" runat="server" Style="width: 90%" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-4">
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <div class="col-10">
                                            <asp:Label ID="Label17" runat="server" Text="Apellido Paterno"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtApelPaterSocio" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10">
                                            <asp:Label ID="Label18" runat="server" Text="Apellido Materno"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtApelMaterSocio" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10">
                                            <asp:Label ID="Label19" runat="server" Text="Nombres Socio"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombresSocio" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap">

                                <asp:Panel runat="server" ID="PnFechaLugNacimiento" CssClass="col-10 flex flex-wrap">
                                    <div class="col-2">
                                        <asp:Label ID="Label22" runat="server" Text="Fecha Nacimiento"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="dpNacSocio" runat="server" AutoPostBack="True" CssClass="col-6" OnTextChanged="dpNacSocio_TextChanged"></asp:TextBox>
                                        <asp:CalendarExtender ID="dpNacSocio_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image4" TargetControlID="dpNacSocio">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="Image4" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                        <asp:MaskedEditExtender ID="dpNacSocio_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="dpNacSocio">
                                        </asp:MaskedEditExtender>
                                        <asp:TextBox ID="dpNacSocioh" runat="server" AutoPostBack="True" Style="display: none;" Width="80px"></asp:TextBox>
                                    </div>

                                    <div class="col-8">
                                        <asp:Label ID="Label21" runat="server" Text="Lugar de Nacimiento"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtLugarNaciSocCod" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtLugarNaciSocCod_TextChanged"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtLugarNaciSocCod" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>

                                        <asp:TextBox ID="txtLugarNaciSocDes" runat="server" CssClass="col-6" OnTextChanged="txtLugarNaciSocDes_TextChanged"></asp:TextBox>

                                        <asp:Button ID="btnBuscarLugarNaci" runat="server" Text="..." OnClick="btnBuscarLugarNaci_Click" />

                                        <asp:ModalPopupExtender ID="btnBuscarLugarNaci_ModalPopupExtender"
                                            runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel1" OkControlID="btnOkay1"
                                            PopupControlID="Panel11" Drag="True" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();"
                                            TargetControlID="btnBuscarLugarNaci" DynamicServicePath="" Enabled="True">
                                        </asp:ModalPopupExtender>
                                        <input id="Hidden11" type="hidden" />
                                    </div>
                                </asp:Panel>
                            </div>
                       

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-2">
                                    <asp:Label ID="Label20" runat="server" Text="Tipo Edad"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlEdadSocio" runat="server" AutoPostBack="True" CssClass="col-9" OnTextChanged="ddlEdadSocio_TextChanged">
                                        <asp:ListItem Value="1">Mayor de Edad</asp:ListItem>
                                        <asp:ListItem Value="2">Menor de Edad</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label23" runat="server" Text="Estado Civil"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlEsCivilSocio" runat="server" CssClass="col-10" OnTextChanged="ddlEsCivilSocio_TextChanged" AutoPostBack="True">
                                        <asp:ListItem Value="1">Casado(a)</asp:ListItem>
                                        <asp:ListItem Value="2">Soltero(a)</asp:ListItem>
                                        <asp:ListItem Value="4">Viudo(a)</asp:ListItem>
                                        <asp:ListItem Value="3">Divorciado(a)</asp:ListItem>
                                        <asp:ListItem Value="5">Unión de Hecho</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label24" runat="server" Text="Género"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlGeneroSocio" runat="server" CssClass="col-10" OnTextChanged="ddlGeneroSocio_TextChanged" AutoPostBack="true">
                                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-2">
                                    <asp:Label ID="Label218" runat="server" Text="Etnia:"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlEtnia" runat="server" AutoPostBack="True" CssClass="col-10">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <asp:Panel ID="P1" runat="server" CssClass="col-10 flex flex-wrap flex-just-s-between">
                                    <div class="col-3">
                                        <asp:Label ID="Label25" runat="server" Text="Nivel de Instrucción"></asp:Label>
                                        <br />

                                        <asp:TextBox ID="txtNivelInstSocio1" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtNivelInstSocio1_TextChanged"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtNivelInstSocio1" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>

                                        <asp:DropDownList ID="ddlNivelInstSocio2" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlNivelInstSocio2_TextChanged">
                                        </asp:DropDownList>

                                    </div>

                                    <div class="col-4">
                                        <asp:Label ID="Label26" runat="server" Text="Profesión"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtProfesionSocio1" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtProfesionSocio1_TextChanged"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtProfesionSocio1" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>

                                        <asp:DropDownList ID="ddlProfesionSocio2" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlProfesionSocio2_TextChanged">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="Obs. Profesión"></asp:Label>

                                        <br />
                                        <asp:TextBox ID="TxtObsProfesion" runat="server" CssClass="col-10" TextMode="MultiLine" Height="50px"></asp:TextBox>

                                    </div>
                                </asp:Panel>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <asp:Panel ID="P2" runat="server" CssClass="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblEtiTipoIDReprePN" runat="server" Text="Tipo ID:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtTIpoIDConyRepre" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoIdConyRepre" CssClass="col-6" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIdConyRepre_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblc2" runat="server" CssClass="configuracionControles" Text="Nom.Conyuge:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtNombreConyuge" runat="server" CssClass="col-9" OnTextChanged="txtNombreConyuge_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblc3" runat="server" CssClass="configuracionControles" Text="Ape.Pat. Conyuge:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtApelPatConyuge" runat="server" CssClass="col-9" OnTextChanged="txtApelPatConyuge_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblEtiGeneroReprePN" runat="server" Text="Genero: "></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:DropDownList ID="ddlGeneroReprePN" CssClass="col-5" runat="server" AutoPostBack="True">
                                                    <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblc1" runat="server" CssClass="configuracionControles" Text="Cédula Conyuge:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCedulaConyuge" runat="server" CssClass="col-5" onClick="limpiar()" onBlur="CargarDatosRepr()" OnTextChanged="txtCedulaConyuge_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                <asp:Button ID="btnBuscaRepresentante" runat="server" Text="Representante" OnClick="btnBuscaRepresentante_Click" Visible="false" />

                                                <asp:ModalPopupExtender ID="ModalPopupExtender2"
                                                    runat="server"
                                                    BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancelr" OkControlID="btnOkayr"
                                                    PopupControlID="DivRepresentante" Drag="True" OnCancelScript="CancelarRepr();" OnOkScript="NewExpanseOkayRepr();"
                                                    TargetControlID="btnBuscaRepresentante" Enabled="True">
                                                </asp:ModalPopupExtender>
                                                <input id="Hiddenrep" type="hidden" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblc4" runat="server" CssClass="configuracionControles" Text="Ape.Mat. Conyuge:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtApelMatConyuge" runat="server" CssClass="col-10" OnTextChanged="txtApelMatConyuge_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblc5" runat="server" CssClass="configuracionControles" Text="Fecha Nac. Conyuge"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="dpFechaNacConyuge" runat="server" CssClass="col-4" AutoPostBack="true" OnTextChanged="dpFechaNacConyuge_TextChanged"></asp:TextBox>

                                                <asp:MaskedEditExtender ID="dpFechaNacConyuge_MaskedEditExtender"
                                                    Mask="99/99/9999"
                                                    MaskType="Date"
                                                    runat="server" TargetControlID="dpFechaNacConyuge">
                                                </asp:MaskedEditExtender>

                                                <asp:CalendarExtender ID="dpFechaNacConyuge_CalendarExtender" runat="server"
                                                    Format="dd/MM/yyyy"
                                                    PopupButtonID="Image5"
                                                    TargetControlID="dpFechaNacConyuge">
                                                </asp:CalendarExtender>


                                                <asp:Image ID="Image5" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />

                                                <asp:TextBox ID="dpFechaNacConyugeh" runat="server" Style="display: none;" Width="80px" AutoPostBack="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>

                            <!--ACTIVIDAD ECONOMICA Y OCUPACION DEL SOCIO-->
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label28" runat="server" Text="Actividad Económica y Ocupación del Socio" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:Panel ID="P3" runat="server" CssClass="col-10">

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10">
                                                <asp:Label ID="Label29" runat="server" Text="Actividad Económica"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodSubActi" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodSubActi_TextChanged"></asp:TextBox>
                                                <asp:TextBox ID="txtDescSector" runat="server" CssClass="col-6"></asp:TextBox>
                                                <asp:Button ID="brnSector" runat="server" OnClick="brnSector_Click" Text="..." />
                                            </div>

                                            <div class="col-10">
                                                <asp:Label ID="Label30" runat="server" Text="Industria Nivel Act."></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtSubCod" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSubCodOcupaInd" runat="server" CssClass="col-7" OnTextChanged="ddlSubCodOcupaInd_TextChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:TextBox ID="txtDesOcupa" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlDesOcupaInd" runat="server" CssClass="col-7" OnTextChanged="ddlDesOcupaInd_TextChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <div class="col-5">
                                    <asp:Panel ID="P4" runat="server">

                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label31" runat="server" Text="Dirección Comercial"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtDirecComercialSocio" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label32" runat="server" Text="Fuente de Ingresos"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFuenteIngSocio" runat="server" CssClass="col-10" AutoPostBack="True" OnTextChanged="txtFuenteIngSocio_TextChanged"></asp:TextBox>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </asp:Panel>

                        <!--DATOS DE LA PERSONA JURIDICA-->
                        <asp:Panel ID="pjuridica" runat="server">
                            <div class="col-10 caja flex flex-wrap flex-align-items-center">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label33" runat="server" Text="Datos de la Persona Juridica" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="Label34" runat="server" Text="Nombre de la Empresa (Persona Jurídica)"></asp:Label>
                                    <br />

                                    <asp:Label ID="Label35" runat="server" Text="Razón Social:"></asp:Label>

                                    <asp:TextBox ID="txtRazonSocialEmp" runat="server" CssClass="col-7"></asp:TextBox>
                                </div>

                                <div class="col-3">
                                    <asp:Label ID="Label3" runat="server" Text="E-mail: " Visible="true"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtEmailJuridico" runat="server" CssClass="col-9" Visible="true"></asp:TextBox>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Fecha Constitución: " Visible="true"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaConstitucion" runat="server" CssClass="col-6" Visible="true"></asp:TextBox>
                                    <asp:MaskedEditExtender ID="MaskedEditExtender1"
                                        Mask="99/99/9999"
                                        MaskType="Date"
                                        runat="server" TargetControlID="txtFechaConstitucion">
                                    </asp:MaskedEditExtender>

                                    <asp:CalendarExtender ID="CalendarExtender1" runat="server"
                                        Format="dd/MM/yyyy"
                                        PopupButtonID="Image1"
                                        TargetControlID="txtFechaConstitucion">
                                    </asp:CalendarExtender>

                                    <asp:Image ID="Image1" runat="server"
                                        ImageUrl="~/Images/Calendar_scheduleHS.png" Visible="true" />
                                </div>
                            </div>

                            <!--DATOS DEL PRIMER REPRESENTANTE-->
                            <div class="col-10 caja flex flex-wrap flex-align-items-center">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label36" runat="server" Text="Datos del Primer Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-5">
                                    <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label37" runat="server" Text="Tipo Id: "></asp:Label>
                                        </div>

                                        <div class="col-8">
                                            <asp:TextBox ID="txtTipoIDRep1" runat="server" Enabled="False" CssClass="col-1"></asp:TextBox>
                                            <asp:DropDownList ID="ddlTipoIDRepre1" CssClass="col-8" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIDRepre1_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label39" runat="server" Text="Nombres: "></asp:Label>
                                        </div>

                                        <div class="col-8">
                                            <asp:TextBox ID="txtNomRepEmp1" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label1" runat="server" Text="Género"></asp:Label>
                                        </div>

                                        <div class="col-8">
                                            <asp:DropDownList ID="ddlGeneroRepPerJu1" runat="server" AutoPostBack="True" CssClass="col-9">
                                                <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                <asp:ListItem Value="F">Femenino</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-5">
                                    <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label38" runat="server" Text="Cédula 1: "></asp:Label>
                                        </div>

                                        <div class="col-8">
                                            <asp:TextBox ID="txtCedulaRepEmp1" runat="server" CssClass="col-5"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="txtCedulaRepEmp1_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCedulaRepEmp1">
                                            </asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>

                                    <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label40" runat="server" Text="Apellidos: "></asp:Label>
                                        </div>

                                        <div class="col-8">
                                            <asp:TextBox ID="txtApeRepEmp1" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label41" runat="server" Text="Fecha Naci.: "></asp:Label>
                                        </div>

                                        <div class="col-8">
                                            <asp:TextBox ID="dpFechaNacRep1" runat="server" CssClass="col-3" OnTextChanged="dpFechaNacRep1_TextChanged" AutoPostBack="True"></asp:TextBox>

                                            <asp:MaskedEditExtender ID="dpFechaNacRep1_MaskedEditExtender"
                                                Mask="99/99/9999"
                                                MaskType="Date"
                                                runat="server" TargetControlID="dpFechaNacRep1">
                                            </asp:MaskedEditExtender>

                                            <asp:CalendarExtender ID="dpFechaNacRep1_CalendarExtender" runat="server"
                                                Format="dd/MM/yyyy"
                                                PopupButtonID="Image6"
                                                TargetControlID="dpFechaNacRep1">
                                            </asp:CalendarExtender>

                                            <asp:Image ID="Image6" runat="server"
                                                ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!--DATOS DEL SEGUNDO REPRESENTANTE-->
                            <div class="col-10 caja flex flex-wrap flex-align-items-center">
                                <asp:Panel ID="P11" runat="server" CssClass="col-10 flex flex-wrap flex-align-items-center">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label42" runat="server" Text="Datos del Segundo Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-5">
                                        <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label43" runat="server" Text="Tipo ID: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTipoIDRepre2" runat="server" Enabled="False" CssClass="col-1"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoIDRepre2" CssClass="col-8" runat="server" OnSelectedIndexChanged="ddlTipoIDRepre2_SelectedIndexChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label45" runat="server" Text="Nombres: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNomRepEmp2" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="Género: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlGenroRepPerJu2" runat="server" CssClass="col-9">
                                                    <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label44" runat="server" Text="Cédula: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCedulaRepEmp2" runat="server" CssClass="col-5"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtCedulaRepEmp2_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCedulaRepEmp2">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label46" runat="server" Text="Apellidos: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtApeRepEmp2" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label47" runat="server" Text="Fecha Naci.: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="dpFechaNacRep2" runat="server" CssClass="col-3" AutoPostBack="True" OnTextChanged="dpFechaNacRep2_TextChanged"></asp:TextBox>

                                                <asp:MaskedEditExtender ID="dpFechaNacRep2_MaskedEditExtender"
                                                    Mask="99/99/9999"
                                                    MaskType="Date"
                                                    runat="server" TargetControlID="dpFechaNacRep2">
                                                </asp:MaskedEditExtender>

                                                <asp:CalendarExtender ID="dpFechaNacRep2_CalendarExtender" runat="server"
                                                    Format="dd/MM/yyyy"
                                                    PopupButtonID="Image7"
                                                    TargetControlID="dpFechaNacRep2">
                                                </asp:CalendarExtender>

                                                <asp:Image ID="Image7" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>


                            <!--ACTIVIDAD ECONÓMICA Y OCUPACIÓN-->
                            <div class="col-10 caja flex flex-wrap">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label48" runat="server" Text="Actividad Económica y Ocupación" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-5">
                                    <asp:Panel ID="P22" runat="server" CssClass="col-10">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10">
                                                <asp:Label ID="Label49" runat="server" Text="Actividad Económica"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodSubActi2" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCodSubActi2_TextChanged"></asp:TextBox>
                                                <asp:TextBox ID="txtDescSectorJur" runat="server" CssClass="col-6"></asp:TextBox>
                                                <asp:Button ID="brnSectorJur" runat="server" CssClass="botonesAbrePopUp" Text="..." OnClick="brnSectorJur_Click" />
                                            </div>

                                            <div class="col-10">
                                                <asp:Label ID="Label50" runat="server" Text="Industria Nivel Act."></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtSudCod2" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSubCodOcupaInd2" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="ddlSubCodOcupaInd2_TextChanged">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:TextBox ID="txtDesOcupa2" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlDesOcupaInd2" runat="server" CssClass="col-7" OnTextChanged="ddlDesOcupaInd2_TextChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="col-5">
                                    <asp:Panel ID="P33" runat="server">
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label51" runat="server" Text="Dirección Comercial"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtDirecComercialSocio2" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label52" runat="server" Text="Fuente de Ingresos"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFuenteIngSocio2" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label85" runat="server" Text="Objeto Social"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtObjSocial" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </asp:Panel>

                        <div class="col-10 caja flex flex-wrap flex flex-align-items-center">
                            <div class="col-5">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-4">
                                        <asp:Label ID="Label87" runat="server" Text="¿Tiene cuentas en otras Instituciones Financieras?"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:DropDownList ID="ddlCuentasOtrInsFinan" runat="server">
                                            <asp:ListItem Selected="True" Value="99">Seleccionar</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                            </div>
                            <div id="divFinanlidadLucro" class="col-5" runat="server">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-4">
                                        <asp:Label ID="Label84" runat="server" Text="¿Tiene Finalidad de Lucro?"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:DropDownList ID="ddlFinaLucroJuri" runat="server">
                                            <asp:ListItem Selected="True" Value="99">Seleccionar</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!--DATOS PATRONO-->
                        <asp:Panel ID="phecho" runat="server">

                            <!--DATO GENERALES-->
                            <div class="col-10 caja flex flex-wrap flex-align-items-center">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label53" runat="server" Text="Datos Patrono" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="Label56" runat="server" Text="Nombre de la Organización de hecho"></asp:Label>
                                    <br />
                                    <asp:Label ID="Label54" runat="server" Text="Razón Social: "></asp:Label>
                                    <asp:TextBox ID="txtRazonSocOrga" runat="server" CssClass="col-7"></asp:TextBox>
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="Label55" runat="server" Text="Finalidad Org."></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFinalidadOrga" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>

                            </div>

                            <!--DATOS DEL PRIMER REPRESENTANTE-->
                            <div class="col-10 caja flex flex-wrap flex-align-items-center">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label57" runat="server" Text="Datos del Primer Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between">
                                    <div class="col-2">
                                        <asp:Label ID="Label58" runat="server" Text="Nombres"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtNomRepEmp3" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label59" runat="server" Text="Apellidos"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtApeRepEmp3" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label60" runat="server" Text="Cédula"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCedulaRep3" runat="server" CssClass="col-10"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtCedulaRep3_FilteredTextBoxExtender" runat="server" TargetControlID="txtCedulaRep3" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label61" runat="server" Text="Fecha Naci."></asp:Label>
                                        <br />
                                        <asp:TextBox ID="dpNacRep3" runat="server" CssClass="col-8" OnTextChanged="dpNacRep3_TextChanged" AutoPostBack="True"></asp:TextBox>

                                        <asp:MaskedEditExtender ID="dpNacRep3_MaskedEditExtender"
                                            Mask="99/99/9999"
                                            MaskType="Date"
                                            runat="server" TargetControlID="dpNacRep3">
                                        </asp:MaskedEditExtender>


                                        <asp:CalendarExtender ID="dpNacRep3_CalendarExtender" runat="server"
                                            Format="dd/MM/yyyy"
                                            PopupButtonID="Image8"
                                            TargetControlID="dpNacRep3">
                                        </asp:CalendarExtender>

                                        <asp:Image ID="Image8" runat="server"
                                            ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                    </div>
                                </div>
                            </div>

                            <!--DATO DEL SEGUNDO REPRESENTANTE-->
                            <div class="col-10 caja flex flex-wrap flex-just-s-between">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label62" runat="server" Text="Datos del Segundo Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <asp:Panel ID="P111" runat="server" CssClass="col-10 flex flex-wrap flex-just-s-between">

                                    <div class="col-2">
                                        <asp:Label ID="Label63" runat="server" Text="Nombres"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtNomRepEmp4" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label64" runat="server" Text="Apellidos"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtApeRepEmp4" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label65" runat="server" Text="Cédula"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCedulaRep4" runat="server" CssClass="col-10"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtCedulaRep4_FilteredTextBoxExtender" runat="server" TargetControlID="txtCedulaRep4" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label66" runat="server" Text="Fecha Naci."></asp:Label>
                                        <br />
                                        <asp:TextBox ID="dpNacRep4" runat="server" CssClass="col-8" OnTextChanged="dpNacRep4_TextChanged" AutoPostBack="True"></asp:TextBox>

                                        <asp:MaskedEditExtender ID="dpNacRep4_MaskedEditExtender"
                                            Mask="99/99/9999"
                                            MaskType="Date"
                                            runat="server" TargetControlID="dpNacRep4">
                                        </asp:MaskedEditExtender>


                                        <asp:CalendarExtender ID="dpNacRep4_CalendarExtender" runat="server"
                                            Format="dd/MM/yyyy"
                                            PopupButtonID="Image9"
                                            TargetControlID="dpNacRep4">
                                        </asp:CalendarExtender>

                                        <asp:Image ID="Image9" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                    </div>
                                </asp:Panel>

                            </div>

                            <!--ACTIVIDAD ECONOMICA Y OCUPACIÓN-->
                            <div class="col-10 caja flex flex-wrap">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label67" runat="server" Text="Actividad Económica y Ocupación" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-5">
                                    <asp:Panel ID="P222" runat="server" CssClass="col-10">
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-10">
                                                <asp:Label ID="Label68" runat="server" Text="Actividad Económica"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodSubActi3" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodSubActi3_TextChanged"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSecActi3" runat="server" CssClass="col-6" OnTextChanged="ddlSecActi3_TextChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-10">
                                                <asp:Label ID="Label69" runat="server" Text="Industria Nivel Act."></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtSubCodOcupa3" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSubCodOcupaInd3" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="ddlSubCodOcupaInd3_TextChanged">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:TextBox ID="txtDesOcupaInd3" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlDesOcupaInd3" runat="server" CssClass="col-7" OnTextChanged="ddlDesOcupaInd3_TextChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="col-5">
                                    <asp:Panel ID="P333" runat="server">
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label70" runat="server" Text="Dirección Comercial"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtDirecComercialSocio3" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <asp:Label ID="Label71" runat="server" Text="Fuente de Ingresos"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFuenteIngSocio3" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </asp:Panel>

                        <!--APORTES OBLIGATORIOS-->
                        <div class="col-10" style="display: none">
                            <fieldset style="display: none">
                                <legend>Aportes Obligatorios</legend>
                                <table>
                                    <tr>
                                        <td valign="top">
                                            <asp:GridView ID="grdSocioTipRubros" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdSocioTipRubros_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod. Rubro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_RUB")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionRubGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtValorGRD" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '
                                                                runat="server" Width="50px"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Frec. Carga">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFecCargarGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FREC_CARGA")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="agregar" Text="Agregar" />
                                                </Columns>
                                            </asp:GridView>

                                        </td>
                                        <td valign="top">
                                            <asp:Label ID="lblCodR" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblCodRE" runat="server" Visible="False"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblCodV" runat="server" Visible="False"></asp:Label>
                                        </td>
                                        <td valign="top">

                                            <asp:GridView ID="grdSocioAgregaRub" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdSocioAgregaRub_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod. Rubro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodRubSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_RUB")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesRubSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblvalorRubSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Frec. Carga">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFrecRubSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FREC_CARGA")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>

                                                </Columns>
                                            </asp:GridView>

                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </div>

                    </div>
                    <div class="col-4 caja">
                        <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="500px"
                            CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabUbicacion" runat="server" HeaderText="Ubicación">
                                <ContentTemplate>
                                    <asp:Panel ID="pUbicacion" runat="server" CssClass="col-10">
                                        <div class="col-10 txt-align-center">
                                            <asp:Label ID="Label72" runat="server" Text="Tipos de Sector" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-s-between">
                                            <div>
                                                <asp:RadioButton ID="chkUrbano" runat="server" Text="Urbano" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkUrbano_CheckedChanged" Checked="True" />
                                            </div>
                                            <div>
                                                <asp:RadioButton ID="chkRural" runat="server" Text="Rural" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkRural_CheckedChanged" />
                                            </div>
                                            <div>
                                                <asp:CheckBox ID="chkMarginal" runat="server" Text="Marginal" CssClass="txt-small" OnCheckedChanged="chkMarginal_CheckedChanged" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-7">
                                                <asp:Label ID="Label73" runat="server" Text="Tipo de Indent"></asp:Label>
                                                <br />
                                                <asp:TextBox runat="server" ID="txtUbiTipoId1" CssClass="col-1" MaxLength="1"></asp:TextBox>
                                                <asp:TextBox runat="server" ID="txtUbiTipoId2" CssClass="col-8"></asp:TextBox>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label74" runat="server" Text="Número de Indent."></asp:Label>
                                                <br />
                                                <asp:TextBox runat="server" CssClass="col-10" ID="txtUbiTipoId3" AutoPostBack="True" OnTextChanged="txtUbiTipoId3_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>

                                        <asp:Panel ID="pnlDireccion" runat="server">
                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label75" runat="server" Text="Dirección: "></asp:Label>
                                                </div>

                                                <div class="col-8">
                                                    <asp:TextBox ID="txtLugarUbicaCod" runat="server" CssClass="col-3" Enabled="false" AutoPostBack="True" OnTextChanged="txtLugarUbicaCod_TextChanged"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtLugarUbicaCod" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>

                                                    <asp:TextBox ID="txtLugarUbicaDes" runat="server" CssClass="col-5" AutoPostBack="True" OnTextChanged="txtLugarUbicaDes_TextChanged"></asp:TextBox>
                                                    <asp:Button ID="btnBuscaLugarUbi" runat="server" Text="..." OnClick="btnBuscaLugarUbi_Click" />
                                                    <asp:ModalPopupExtender ID="btnBuscaLugarUbi_ModalPopupExtender"
                                                        runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel2" OkControlID="btnOkay2"
                                                        PopupControlID="Panel12" Drag="true" OnCancelScript="Cancelar2();" OnOkScript="NewExpanseOkay2();"
                                                        TargetControlID="btnBuscaLugarUbi">
                                                    </asp:ModalPopupExtender>
                                                    <input id="Hidden12" type="hidden" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lbl01" runat="server" Text="Calle Principal:"></asp:Label>
                                                </div>
                                                <div class="col-8">

                                                    <asp:TextBox runat="server" ID="txtCallePrinc" CssClass="col-10"></asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-4 flex flex-wrap">
                                                    <div class="col-5">
                                                        <asp:Label ID="lbl02" runat="server" Text="# de Casa:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox runat="server" ID="txtNumCasa" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-6 flex flex-wrap">
                                                    <div class="col-4">
                                                        <asp:Label ID="lbl03" runat="server" Text="Calle Secundaria:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox runat="server" ID="txtCalleSec" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label76" runat="server" Text="Sector: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox runat="server" ID="txtSector" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-6 flex flex-wrap flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="Label77" runat="server" Text="Teléfono:"></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:RadioButton ID="rdbTelefonoSi" runat="server" Text="Si" GroupName="activaTelefono" OnCheckedChanged="rdbTelefonoSi_CheckedChanged" AutoPostBack="True" CssClass="txt-small" />
                                                    </br>
                                                    <asp:RadioButton ID="rdbTelefonoNo" runat="server" Text="No" GroupName="activaTelefono" OnCheckedChanged="rdbTelefonoNo_CheckedChanged" AutoPostBack="True" CssClass="txt-small" Checked="True" />
                                                </div>
                                                <div class="col-5">

                                                    <asp:TextBox ID="txtPrefijo" runat="server" CssClass="col-3" MaxLength="2" Enabled="false"></asp:TextBox>
                                                    <asp:TextBox runat="server" ID="txtTelefono" CssClass="col-6" MaxLength="7" OnTextChanged="txtTelefono_TextChanged" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                                    <asp:Label ID="lblTelefonoTemp" runat="server" Visible="false"></asp:Label>
                                                    <asp:Label ID="lblPrefijoTemp" runat="server" Visible="false"></asp:Label>
                                                    <asp:FilteredTextBoxExtender ID="txtTelefono_FilteredTextBoxExtender"
                                                        runat="server" TargetControlID="txtTelefono" FilterType="Numbers"
                                                        Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                                <div style="display: none">
                                                    <asp:Label ID="lbltipopais" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-4 flex flex-wrap flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="Label78" runat="server" Text="Celular: "></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox runat="server" ID="txtCelular" CssClass="col-10" OnTextChanged="txtCelular_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCelular_FilteredTextBoxExtender"
                                                        runat="server" TargetControlID="txtCelular" FilterType="Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>

                                                </div>
                                            </div>



                                            <%--<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lblCodPostal" runat="server" Text="Codigo Postal: "></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:TextBox runat="server" ID="txtCodigoPostal" CssClass="col-4"></asp:TextBox>
                                                </div>
                                            </div>--%>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-7 flex flex-wrap">
                                                <div class="col-3">
                                                    <asp:Label ID="Label79" runat="server" Text="Tipo de Residencia:"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:DropDownList ID="ddlTipoReesidencia" runat="server" CssClass="col-10" OnTextChanged="ddlTipoReesidencia_TextChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-3 flex flex-wrap">
                                                <div class="col-4">
                                                    <asp:Label ID="Label80" runat="server" Text="Est. del Socio: "></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:DropDownList ID="ddlEstadoSo" runat="server" CssClass="col-10">
                                                        <asp:ListItem Value="1">Activo</asp:ListItem>
                                                        <asp:ListItem Value="2">Anulado</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label81" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox runat="server" ID="txtObservaciones" CssClass="col-10"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label82" runat="server" Text="Grupo Organizado:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox runat="server" Width="50px" ID="txtGrupoOrg1" CssClass="col-2" AutoPostBack="True"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtGrupoOrg1_FilteredTextBoxExtender"
                                                    runat="server" FilterType="Numbers" TargetControlID="txtGrupoOrg1">
                                                </asp:FilteredTextBoxExtender>

                                                <asp:DropDownList runat="server" ID="ddlGrupoOrg2" CssClass="col-8" AutoPostBack="True" OnSelectedIndexChanged="ddlGrupoOrg2_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Ref.Bancaria">
                                <ContentTemplate>
                                    <asp:Panel ID="pRbancarias" runat="server">
                                        <div class="col-10">
                                            <asp:Panel ID="paBanca" runat="server" Height="430px" Width="100%" CssClass="tablaFija" ScrollBars="Vertical">
                                                <asp:GridView ID="grdRefBanca" runat="server" AutoGenerateColumns="False" Width="100%"
                                                    CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Institución">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRBinstitucion" runat="server" Width="70px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Tip.Cuenta">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="ddlRBTipCuenta" runat="server" Width="90px" CssClass="configuracionControles">
                                                                    <asp:ListItem Value="TC">Tarjeta Crédito</asp:ListItem>
                                                                    <asp:ListItem Value="CA">Cta.Ahorros</asp:ListItem>
                                                                    <asp:ListItem Value="CC">Cta.Corriente</asp:ListItem>
                                                                    <asp:ListItem Value="NA">Ninguno</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="#Cuenta">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtNumCuenta" runat="server" Width="70px" CssClass="configuracionControles"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtNumCuenta_FilteredTextBoxExtender" runat="server" TargetControlID="txtNumCuenta" FilterType="Numbers">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cifras">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRBCifras" runat="server" Width="50px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Observaciones">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRBObserva" runat="server" onblur="NewFila()" Width="100px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Ref.Comercial">
                                <ContentTemplate>
                                    <asp:Panel ID="pRcomerciales" runat="server">
                                        <div class="col-10">
                                            <asp:Panel ID="paComercio" runat="server" Height="430px" Width="100%" CssClass="tablaFija" ScrollBars="Vertical">
                                                <asp:GridView ID="grdRComercio" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Establecimiento">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtREstablec" runat="server" Width="100px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Deuda">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRCDeuda" runat="server" Width="70px" CssClass="configuracionControles"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtRCDeuda_FilteredTextBoxExtender" runat="server" TargetControlID="txtRCDeuda" FilterType="Numbers">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Val.Plazo">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRCValPlazo" runat="server" Width="50px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Period.Plazo">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="ddlRCPPlazo" runat="server" Width="50px" CssClass="configuracionControles">
                                                                    <asp:ListItem Value="D">Dia(s)</asp:ListItem>
                                                                    <asp:ListItem Value="M">Mes(es)</asp:ListItem>
                                                                    <asp:ListItem Value="A">Año(s)</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Teléfono">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRCTelefono" runat="server" onblur="NewFila1()" Width="80px" CssClass="configuracionControles"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtRCTelefono_FilteredTextBoxExtender" runat="server" TargetControlID="txtRCTelefono" FilterType="Numbers">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Ref.Personal">
                                <ContentTemplate>
                                    <asp:Panel ID="pRpersonales" runat="server">
                                        <div class="col-10">
                                            <asp:Panel ID="paPersona" runat="server" Height="430px" Width="100%" CssClass="tablaFija" ScrollBars="Vertical">
                                                <asp:GridView ID="grdRPersonales" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Nombres">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRPNombres" runat="server" Width="180px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Dirección">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRPDireccion" runat="server" Width="150px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Teléfono">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRPTelefono" runat="server" Width="70px" onblur="NewFila2()"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtRPTelefono_FilteredTextBoxExtender" runat="server" TargetControlID="txtRPTelefono" FilterType="Numbers">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="Residencia Fiscal">
                                <ContentTemplate>
                                    <asp:Panel ID="pResidFiscal" runat="server">
                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="caja">
                                                <div class="col-10 ">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center ">
                                                        <div class="col-8">
                                                            <asp:Label ID="lblPregunta1" runat="server" Text=" 1) ¿Es una persona estadounidense para fines fiscales? "></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlPersonaEEUU" runat="server" OnSelectedIndexChanged="ddlPersonaEEUU_SelectedIndexChanged1" AutoPostBack="true">
                                                                <asp:ListItem Selected="True" Value="N">NO</asp:ListItem>
                                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-10">
                                                        <asp:Label ID="lbldescPreg1" runat="server" Text="Nro. Idenficacion : " Visible="False"></asp:Label>
                                                        <asp:TextBox runat="server" ID="txtIdPersEEUU" CssClass="col-1" MaxLength="13" Width="90px" Visible="False" onblur="Caracteres();"></asp:TextBox>
                                                        <asp:Label ID="txtFlagSocialSecurity" runat="server" Visible="false"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center ">
                                                        <div class="col-8">
                                                            <asp:Label ID="lblPregunta2" runat="server" Text="2) ¿Es residente de cualquier otro país distinto de Estados Unidos para fines fiscales? "></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlResideEEUU" runat="server" OnSelectedIndexChanged="ddlResideEEUU_SelectedIndexChanged" AutoPostBack="true">
                                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <asp:TextBox ID="txtCodPais" runat="server" CssClass="col-2" AutoPostBack="True" TabIndex="1" Visible="true" OnTextChanged="txtCodPais_TextChanged" Style="display: none"></asp:TextBox>
                                                <asp:Label ID="lblNumrow" runat="server" Text="" Style="display: none"></asp:Label>
                                                <div class="col-10">
                                                    <asp:Panel ID="Panel3" runat="server" Height="100px" Width="100%" CssClass="tablaFija" ScrollBars="Vertical">
                                                        <asp:GridView ID="grdResidFiscal" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" OnRowCommand="grdResidFiscal_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="CodigoPais">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCodPaisgrd" runat="server" Width="40px" CssClass="configuracionControles" Enabled="false"></asp:TextBox>
                                                                        <%--<asp:Button ID="btnPais" runat="server" Text="..." OnClick="btnPais_Click" />--%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Pais">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtPais" runat="server" Width="150px" CssClass="configuracionControles" Enabled="false"></asp:TextBox>
                                                                        <%--<asp:Button ID="btnPais" runat="server" Text="..." OnClick="btnPais_Click" />--%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:ButtonField CommandName="Pais" Text="Paises" />

                                                                <asp:TemplateField HeaderText="Identificacion">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtidentificacion" runat="server" Width="130px" MaxLength="30" CssClass="configuracionControles" onkeypress="return letrasNumeros(event)" onblur="NewFilaResidFiscal();"></asp:TextBox>
                                                                        <%--<asp:FilteredTextBoxExtender ID="txtidentificacion_filter" runat="server" TargetControlID="txtidentificacion" FilterType="Numbers">
                                                                        </asp:FilteredTextBoxExtender>--%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        <asp:Button ID="btnPais" runat="server" Style="display: none" />
                                                        <asp:Button ID="btnDatosPais" runat="server" Style="display: none" OnClick="btnDatosPais_Click" />
                                                        <asp:ModalPopupExtender ID="btnPais_ModalPopupExtender"
                                                            runat="server"
                                                            BackgroundCssClass="ModalPopupBG"
                                                            CancelControlID="btnCancel" OkControlID="btnOkay3"
                                                            PopupControlID="PanelPaises" Drag="true" OnCancelScript="CancelarPaises();" OnOkScript="NewExpanseOkayPaises();"
                                                            TargetControlID="btnPais">
                                                        </asp:ModalPopupExtender>

                                                        <input id="HiddenResidF" type="hidden" />
                                                        <div id="PanelPaises" style="display: none;">
                                                            <iframe id="Iframe" frameborder="0" src="PaisesPopup.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                                        </div>

                                                    </asp:Panel>


                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                                <div>
                                                    <asp:CheckBox ID="chkEsFinanciera" runat="server" Text=" Personas Juridicas No Financiera" CssClass="txt-small" OnCheckedChanged="chkEsFinanciera_CheckedChanged" AutoPostBack="true" />
                                                </div>
                                            </div>

                                            <div id="divSociedad" runat="server" class="caja" visible="false">
                                                <div class="col-10">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center ">
                                                        <div class="col-8">
                                                            <asp:Label ID="lblJuridPreg1" runat="server" Text="1) ¿Es una institución financiera o entidad de inversión? "></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlJuridPreg1" runat="server">
                                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-10">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center ">
                                                        <div class="col-8">
                                                            <asp:Label ID="lblJuridPreg2" runat="server" Text="2) ¿Es una entidad de depósito, custodia o compañía de seguros? "></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlJuridPreg2" runat="server">
                                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-10">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center ">
                                                        <div class="col-8">
                                                            <asp:Label ID="lblJuridPreg3" runat="server" Text="3) ¿Es una entidad cuyas acciones se cotizan en bolsa? "></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlJuridPreg3" runat="server" OnSelectedIndexChanged="ddlJuridPreg3_SelectedIndexChanged" AutoPostBack="true">
                                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:Label ID="lblJuridPreg3tit" runat="server" Text="Si marca la opción si, indique cual es el nombre del mercado en donde se cotiza" Visible="False"></asp:Label>
                                                        </div>
                                                        <div class="col-10">
                                                            <asp:TextBox runat="server" ID="txtJuridPreg3" CssClass="col-1" MaxLength="100" Width="190px" Visible="False">
                                                            </asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-10">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center ">
                                                        <div class="col-8">
                                                            <asp:Label ID="lblJuridPreg4" runat="server" Text="4) ¿Es una entidad gubernamental u organismo internacional?"></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlJuridPreg4" runat="server">
                                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                    </asp:Panel>

                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="Consejo Accionistas">
                                <ContentTemplate>
                                    <asp:Panel ID="prAccionistas" runat="server">
                                        <div class="caja">
                                            <asp:Label ID="lblConsejoAccionistas" runat="server" Text="INFORMACIÓN DE LOS MIEMBROS DEL CONSEJO DE ADMINISTRACIÓN O ACCIONISTAS"></asp:Label>
                                        </div>

                                        <div class="col-10">
                                            <asp:Panel ID="prConsejAccionistas" runat="server" Height="230px" Width="100%" CssClass="tablaFija" ScrollBars="Vertical">
                                                <asp:GridView ID="grdAccionistas" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Identificacion">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtIdAccionistas" runat="server" Width="100px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Razon Social">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtRazonSocial" runat="server" Width="150px" CssClass="configuracionControles"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Nacionalidad">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtNacionalidad" runat="server" Width="100px"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="% Accionistas">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtPorcentAccionistas" runat="server" Width="40px" onblur="NewFilaConsejoAccionistas();"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtPorcentAccionistas_FilteredTextBoxExtender" runat="server" TargetControlID="txtPorcentAccionistas" FilterType="Numbers">
                                                                </asp:FilteredTextBoxExtender>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>

                </div>

            </div>

            <div class="col-10" style="display: none">
                <asp:TextBox ID="txtSocioTipSeg" runat="server" Width="40px" Style="display: none"></asp:TextBox>
                <asp:DropDownList ID="ddlSocioTipSegmento" runat="server" AutoPostBack="True" Style="display: none">
                </asp:DropDownList>

                <asp:TextBox ID="oculto" runat="server" Visible="false"></asp:TextBox>
                <asp:Label ID="lblbandera" runat="server"></asp:Label>
                <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblNumCuenta" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodigoProducto" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblSaldoTransa" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblConcepto" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodTransa" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblSecuenciaLicitud" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblefectivo" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblcheque" runat="server" Visible="False"></asp:Label>

                <asp:Label ID="lblGrabar" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblEditar" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblImprimir" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblBuscar" runat="server" Visible="False"></asp:Label>

                <asp:Label ID="lblFechaApertura" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblApoderado" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblIdApodInterdicto" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblNombApodInterdico" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblInterdicto" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblCanal" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblCuentaAhorro" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblCodProdAhorro" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblTipoCuenta" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblCuenNombreBene" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblPersJuridica" runat="server" Style="display: none"></asp:Label>
                <asp:Label ID="lblCuenCedulaBene" runat="server" Style="display: none"></asp:Label>

                <asp:TextBox ID="modo" runat="server" Visible="False"></asp:TextBox>
            </div>

            <div class="col-10" style="display: none">
                <div>
                    <asp:LinkButton ID="lnkbaja" runat="server"
                        Text="bajar cliente de impresión..." OnClick="lnkbaja_Click"></asp:LinkButton>
                </div>
                <div>
                    <label class="checkbox">
                        <input type="checkbox" id="useDefaultPrinter" checked="checked" runat="server" />
                        <strong id="Etiqueta" runat="server">Impresora por defecto</strong>
                    </label>
                    <div id="loadPrinters">
                        <input id="btnImprime" runat="server" type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                    </div>
                </div>
                <div>
                    <div id="installedPrinters" style="visibility: hidden">
                        <br />
                        <label for="installedPrinterName">
                        Seleccione una impresora instalada:/label>
                        "installedPrinterName" id="installedPrinterName">elect>
                    </div>
                    <input id="Button2" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                </div>
            </div>

            <asp:Button ID="cmdNuevoRegistro" runat="server" Style="display: none;"
                OnClick="cmdNuevoRegistro_Click" Text="Nuevo Registro" />

            <asp:Button ID="cmdNuevoRegistro1" runat="server" Style="display: none;"
                OnClick="cmdNuevoRegistro1_Click" Text="Nuevo Registro" />

            <asp:Button ID="cmdNuevoRegistro2" runat="server" Style="display: none;"
                OnClick="cmdNuevoRegistro2_Click" Text="Nuevo Registro" />

            <asp:Button ID="cmdNuevoRegistro3" runat="server" Style="display: none;"
                OnClick="cmdNuevoRegistro3_Click1" Text="Nuevo Registro" />

            <asp:Button ID="cmdNuevoRegistro4" runat="server" Style="display: none;"
                OnClick="cmdNuevoRegistro4_Click" Text="Nuevo Registro" />

            <asp:Button ID="cmdNuevoRucCed" runat="server" Style="display: none;"
                OnClick="cmdNuevoRucCed_Click" />


            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            <asp:Button ID="Button11" runat="server" Text="Button" Style="display: none" />
            <asp:Button ID="Button12" runat="server" Text="Button" Style="display: none" />

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="DivTabRol" runat="server" class="modal-container col-6">
                    <div class="modal-header">
                        <h2>SECTOR</h2>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div>
                                <asp:Label ID="lblSector" runat="server" Text="Buscar Sector : "></asp:Label>
                            </div>
                            <div>
                                <asp:TextBox ID="txtFiltro" runat="server" Width="90px"></asp:TextBox>
                            </div>
                            <div>
                                <asp:Button ID="btnSector" runat="server" CssClass="bg-high-blue" OnClick="btnSector_Click" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" Text="Buscar" />
                            </div>
                        </div>

                        <div class="col-10">
                            <asp:Panel ID="Panel17" runat="server" Height="300px" ScrollBars="Vertical" CssClass="tablaFija">
                                <asp:GridView ID="grdSectores" runat="server" AutoGenerateColumns="False" CssClass="table" EmptyDataText="No hay Datos..."
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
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
                                <asp:Label ID="Label83" runat="server" Text="Cédula/RUC:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCedualRucRC" runat="server" CssClass="col-5"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label86" runat="server" Text="Código Dactilar: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:CheckBox ID="chkCodigoDactilar" AutoPostBack="true" OnCheckedChanged="chkCodigoDactilar_CheckedChanged" runat="server" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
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
            <asp:ModalPopupExtender ID="ModalPopupExtender1"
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

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnOkay3" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="LugaresPopup.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div id="Panel11" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="LugaresPopup2.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <div id="Panel12" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="LugaresPopup3.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay_1" value="Done" type="button" />
                <input id="btnCancel_1" value="Cancel" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
                <input id="btnOkayi" value="Cancel" type="button" />
                <input id="btnCancelr" value="Cancel" type="button" />
                <input id="btnOkayr" value="Cancel" type="button" />
            </div>

            <div id="Div1" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <input id="Hidden_2" type="hidden" />

            <asp:Button ID="Button_1" runat="server" Text="Button" OnClick="Button_1_Click" Style="display: none" />

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />

            <div id="DivRepresentante" style="display: none;">
                <iframe id="IframeRepr" frameborder="0" src="ListadoSocioPopupRepre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="btnRepresentante" runat="server" Text="Button" OnClick="btnRepresentante_Click" Style="display: none" />

            <asp:LinkButton ID="LinkSector" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender7"
                runat="server"
                BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC"
                OkControlID="btnOkLN"
                OnCancelScript="CancelarLN();"
                PopupControlID="pnlCargaBusqueda"
                TargetControlID="LinkSector">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkLN" type="button" value="Done" />
                <input id="btnCancelLN" type="button" value="Cancel" />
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
                <iframe id="Iframe5" frameborder="0" runat="server"
                    style="height: 600px; width: 1000px;"></iframe>
            </div>
            </label>
        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirSoliSocio" />
            <asp:PostBackTrigger ControlID="btnImprimeEspMonetaria" />
            <asp:PostBackTrigger ControlID="SINOMessageBox1" />
            <asp:PostBackTrigger ControlID="btnGuardar" />
            <asp:PostBackTrigger ControlID="btnImprimirContaratoIngre" />
            <asp:PostBackTrigger ControlID="btnReimActualizaInf" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

