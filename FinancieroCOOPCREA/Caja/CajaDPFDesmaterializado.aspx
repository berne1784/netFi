<%@ Page Language="C#" Title="DPF Desmaterializado" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CajaDPFDesmaterializado.aspx.cs" Inherits="Caja_CajaDPFDesmaterializado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery-1.8.2.js"></script>
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = '#228b22';
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdCuentas.ClientID%>");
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
        function CheckOtherIsCheckedByGVID1(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = '#228b22';
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdCuentas0.ClientID%>");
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
        function cancel() {
            window.parent.document.getElementById('btnOkPnlCesCert').click();
        }
        function cancel1() {
            window.parent.document.getElementById('btnOkpnlBuscarCer').click();
        }

        function cancelP() {
            window.parent.document.getElementById('btnOkpnlBuscarCer1').click();
        }

        function cancel2() {
            window.parent.document.getElementById('btnOkpnlBuscarCer1').click();
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtSocio.ClientID %>').value != '')
                __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function CargarDatos22() {
            document.getElementById('<%=txtDiasPlazo.ClientID %>').value = "";
            __doPostBack("<%=btnCapiltal.UniqueID%>", "")
        }
        function CargarDatos2() {
            if (document.getElementById('<%=txtCapital.ClientID %>').value != '')
                if (document.getElementById('<%=txtDiasPlazo.ClientID %>').value != '')
                    __doPostBack("<%= Button3.UniqueID %>", "");
        }
        function CargarDatos1() {
            __doPostBack("<%= Button2.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtSocio.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtSocio.ClientID %>').value = "";
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay1() {
            document.getElementById('<%=txtSocioCesion.ClientID %>').value = window.parent.document.getElementById('Hidden2').value;
            __doPostBack("<%= Button2.UniqueID %>", "");
        }
        function Cancelar1() {
            document.getElementById('<%=txtSocioCesion.ClientID %>').value = "";
            __doPostBack("<%= Button2.UniqueID %>", "");
        }

<%--        function NewFila() {
            var totalBlanco = 0;
            var grid = document.getElementById('<%=grdBeneficiario.ClientID %>');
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
        }--%>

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
                alert("No hay impresoras instaladas.");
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
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" RenderMode="Inline">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox5" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox6" runat="server" />


            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox4" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">

                    <div class="col-10 caja">
                        <asp:Button ID="cmdNuevoCertificado" runat="server" Text="Nuevo Certificado" OnClick="cmdNuevoCertificado_Click" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Panel ID="pnlBtnGuardar" runat="server">
                            <asp:Button ID="cmdGrabarCertificado" runat="server" OnClick="cmdGrabarCertificado_Click" OnClientClick="this.disabled = true" UseSubmitBehavior="false" Text="Grabar Certificado" CssClass="col-10 bg-high-blue" />
                        </asp:Panel>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdBuscarCertificado" runat="server" Text="Buscar Certificado" OnClick="cmdBuscarCertificado_Click" CssClass="col-10" />
                        <asp:Button ID="btnReport" runat="server" CssClass="col-10" OnClick="GenerateReport" Text="Generate Report" Visible="False" />
                    </div>

                    <div id="divCesiones" runat="server" class="col-10 caja">
                        <asp:Button ID="cmdCesionCertificado" runat="server" Text="Cesión Certificado" OnClientClick="this.disabled = true" UseSubmitBehavior="false" OnClick="cmdCesionCertificado_Click" CssClass="col-10 bg-high-blue" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdTablaAmort" runat="server" Text="Tabla de Ref." OnClick="cmdTablaAmort_Click" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprimirCertificado" runat="server" Text="Imp Certificado Word" Width="150px" CssClass="botonesFormularios" OnClick="cmdImprimirCertificado_Click" Visible="False" />
                        <asp:Button ID="ImpCertPdf" runat="server" Text="Imp Certificado Pdf" CssClass="col-10" OnClick="ImpCertPdf_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="ImpCertPdfTabla" runat="server" CssClass="col-10" OnClick="ImpCertPdfTabla_Click" Text="Imprimir Tabla" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnImpTablaExcel" runat="server" CssClass="col-10" BackColor="#00cc66" OnClick="btnImpTablaExcel_Click" Text="Imprimir Tabla Excel" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnDocumentos" runat="server" Text="Digitalización Documentos" CssClass="col-10" OnClick="btnDocumentos_Click" />
                    </div>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="Label1Rea" runat="server" CssClass="txt-small" ForeColor="#000066" Font-Bold="true" Text="Reasignación Nro. Documento"></asp:Label>
                        <asp:ListBox ID="lstLista" runat="server" Visible="false" AutoPostBack="True" OnSelectedIndexChanged="lstLista_SelectedIndexChanged" CssClass="col-10"></asp:ListBox>
                        <asp:Label ID="lblAccionNroDocumento" runat="server" Visible="false"></asp:Label>
                        <asp:Button ID="cmdReasignacion" runat="server" Text="Reasignación Nro. Documento" OnClick="cmdReasignacion_Click" CssClass="col-10" />
                    </div>


                    <div class="col-10">
                        <strong class="txt-small">En caso de NO seleccionar esta opción, el documento irá directamente a  la impresora:
                            <br />
                            <br />
                            <asp:CheckBox ID="chkWord" runat="server" Checked="True" Text="Imprimir a Word" />
                        </strong>
                    </div>
                    <div class="col-10">
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                            <strong class="txt-small">Impresora por defecto</strong>
                        </label>
                    </div>
                    <div class="col-10">
                        <div id="loadPrinters">
                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();"
                                value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                            <br />
                        </div>
                    </div>
                </div>

                <div class="col-8 caja flex flex-wrap flex-align-content-start">

                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="440px"
                        Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS DEL SOCIO">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 caja flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <asp:Label ID="Label3" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos Generales"></asp:Label>
                                        </div>
                                        <div style="display: none">
                                            <asp:Label ID="Label4" runat="server" Text="Moneda: " CssClass="txt-small"></asp:Label><asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" TabIndex="2" Width="25px" CssClass="configuracionControles"></asp:TextBox><asp:DropDownList ID="lstMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="lstMoneda_SelectedIndexChanged" Width="90px" CssClass="configuracionControles"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label5" runat="server" Text="Actividad: " CssClass="txt-small"></asp:Label><br />
                                            <asp:TextBox ID="txtActividad" runat="server" TabIndex="3" ReadOnly="True" CssClass="col-1"></asp:TextBox><asp:TextBox ID="txtNombreActividad" runat="server" ReadOnly="True" CssClass="col-8"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label6" runat="server" Text="Producto: " CssClass="txt-small"></asp:Label><br />
                                            <asp:TextBox ID="txtProducto" runat="server" ReadOnly="True" TabIndex="4" CssClass="col-1"></asp:TextBox><asp:TextBox ID="txtNombreProducto" runat="server" CssClass="col-8"></asp:TextBox>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label8" runat="server" Text="Secuencial: " CssClass="txt-small"></asp:Label><br />
                                            <asp:TextBox ID="txtSecuencial" ForeColor="#000066" Font-Bold="true" runat="server" ReadOnly="True" CssClass="txt-medium col-10"></asp:TextBox>
                                        </div>
                                        <div class="col-2 txt-align-center" style="margin-left: 5px; width: 15%">
                                            <asp:Label ID="Label9" runat="server" Text="Cod. del Certificado: " CssClass="txt-small"></asp:Label><br />
                                            <asp:TextBox ID="txtCodigoCertificado" ForeColor="#000066" Font-Bold="true" runat="server" ReadOnly="True" TabIndex="1" CssClass="txt-medium col-5"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label7" runat="server" Text="Estado: " CssClass="txt-small"></asp:Label><br />
                                            <asp:LinkButton ID="lnkEstado" runat="server" Text="PENDIENTE" CssClass="txt-medium" Font-Bold="true" OnClick="lnkEstado_Click"></asp:LinkButton>
                                            <asp:Label ID="lblOriginal" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="lblCopia" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="lblPagCopia" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="lblNumeroCuenta" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblCodProdSelec" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblTieneLicitud" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblSecuenciaLicitud" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblCambiaTasa" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="lblModificaBeneficiario" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="lblNumRegEdicion" runat="server" Style="display: none"></asp:Label>
                                            <asp:Label ID="lblCodigoUsuarioAsesor" runat="server" Style="display: none"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label39" runat="server" Text="Est.Auto."></asp:Label><br />
                                            <asp:LinkButton ID="lnkEstadoAtoriza" runat="server" OnClick="lnkEstadoAtoriza_Click" CssClass="txt-medium" Font-Bold="true"></asp:LinkButton><asp:Label ID="lblEstadAutorizaAux" runat="server" Visible="false" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap caja" style="margin-top: 10px">
                                        <div class="col-10 txt-align-center">
                                            <asp:Label ID="Label12" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos del Socio"></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:Label ID="Label10" runat="server" CssClass="txt-small" Text="Socio: "></asp:Label><asp:TextBox ID="txtSocio" runat="server" TabIndex="5" OnBlur="CargarDatos()" CssClass="col-1"></asp:TextBox><asp:TextBox ID="txtNombreSocio" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox><asp:Button ID="lnkSocio"
                                                CssClass="botonesAbrePopUp"
                                                Text="..."
                                                runat="server" /><asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel" OkControlID="btnOkay" TargetControlID="lnkSocio"
                                                    PopupControlID="Panel1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();">
                                                </asp:ModalPopupExtender>
                                            <input id="Hidden1" type="hidden" /><asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server" BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCancel" OkControlID="btnOkay" TargetControlID="lnkSocio"
                                                PopupControlID="Panel1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();">
                                            </asp:ModalPopupExtender>
                                            <input id="Hidden3" type="hidden" />
                                        </div>
                                        <div class="col-3">
                                            <asp:Label ID="Label11" runat="server" Text="Numero ID: " CssClass="txt-small"></asp:Label><asp:TextBox ID="txtNumeroID" runat="server" Enabled="False" CssClass="col-4"></asp:TextBox><asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label2" runat="server" Text="Tipo Persona: " CssClass="txt-small"></asp:Label><asp:TextBox ID="txtTipoPersona" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                            <asp:Label ID="lblInsFinan" runat="server" Style="display: none"></asp:Label>
                                            <asp:TextBox ID="txtinstitucionfinanciera" runat="server" Style="display: none" CssClass="col-2"></asp:TextBox>
                                        </div>
                                        <div class="col-10 txt-medium txt-align-left" style="margin-top: 10px">
                                            <asp:Label ID="Label13" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Cuentas"></asp:Label>
                                        </div>
                                        <div class="col-10" style="margin-top: 10px">
                                            <div style="overflow-y: scroll; height: 150px" class="tablaFija">
                                                <asp:GridView ID="grdCuentas" runat="server" AutoGenerateColumns="False" GridLines="None" Width="100%" EmptyDataText="El socio no tiene cuentas asigandadas..."
                                                    CssClass="table" HeaderStyle-CssClass="tableHeader tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Producto" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCodProd" Text='<%# Eval("codigo_producto") %>'
                                                                    ReadOnly="true" Width='80px' runat="server"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="#Cuenta" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtNumCuenta" Text='<%# Eval("cuen_numero_cuenta") %>'
                                                                    ReadOnly="true" Width='80px' runat="server"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="# Cuenta" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="cuen_nombre" HeaderText="Sinónimo" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="cuen_nombre_bene" HeaderText="Nombre Ben" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="cuen_saldo_disp" HeaderText="Saldo Act." ItemStyle-HorizontalAlign="Center" />
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:RadioButton ID="optSeleccionar" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);"
                                                                    Text="Selec" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-center">
                                            <asp:Button ID="btnRegEstEcono" runat="server" Text="REGRESAR" Height="37px" Font-Bold="True" Font-Underline="False" ForeColor="Black" OnClick="btnRegEstEcono_Click" Visible="False" CssClass="botonesFormularios" Width="223px" BorderColor="#000066" BorderStyle="Double" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="NEGOCIACION">
                            <ContentTemplate>
                                <div class="col-10">
                                    <asp:Panel ID="Panel2" runat="server">
                                        <div class="col-10 flex flex-just-center" style="display: none">
                                            <asp:Label ID="Label14" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big" Text="Negociación"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-6" runat="server" id="divConfigTasas">
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Panel ID="pnlConfigTasas" CssClass="col-5 caja" runat="server">
                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label43" runat="server" Text="Tipo Poliza:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCoditoTipoPoliza" CssClass="col-2" runat="server"></asp:TextBox>
                                                                <asp:DropDownList ID="ddlTpoPoliza" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTpoPoliza_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server" id="divAutorizacionNuevo" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label47" CssClass="col-10 txt-align-center" runat="server" Text="Habilitar"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:CheckBox ID="chkForzarNuevo" runat="server" CssClass="col-10 txt-align-center" AutoPostBack="true" OnCheckedChanged="chkForzarNuevo_CheckedChanged" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" id="divDatosPolizaCancelada" runat="server" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label44" runat="server" Text="Poliza Nro:"></asp:Label><br />
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCodigoPolizaCancelada" runat="server" CssClass="col-4"></asp:TextBox>
                                                                <asp:Button ID="btnBuscaPolizaCancelada" runat="server" Text="..." OnClick="btnBuscaPolizaCancelada_Click" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" id="divCapitalPoliza" runat="server" style="display: none; margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label46" runat="server" Text="Capital Póliza"></asp:Label><br />
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:Label ID="lblCapitalPolizaANT" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-right: 5px; margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label15" runat="server" Text="Capital:" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCapital" runat="server" OnBlur="CargarDatos22()" TabIndex="6" CssClass="col-4"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCapital"
                                                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                                <asp:Button ID="btnCapiltal" runat="server" Text="Button" OnClick="btnCapiltal_Click" Style="display: none" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label16" runat="server" Text="Dias Plazo:" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtDiasPlazo" runat="server" OnBlur="CargarDatos2()" TabIndex="7" CssClass="col-4"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtDiasPlazo"
                                                                    FilterType="Custom, Numbers" runat="server">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </div>

                                                        <div id="divTasaInteres" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label17" runat="server" Text="Tasa Interes" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtTazaInteres" runat="server" CssClass="col-4" OnTextChanged="txtTazaInteres_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                                <asp:CheckBox ID="chkModificarTasa" Text="Modifica Tasa" TextAlign="Left" AutoPostBack="true" OnCheckedChanged="chkModificarTasa_CheckedChanged" runat="server" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server" id="divObsTasa" style="margin-top: 5px">
                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                                <div class="col-2">
                                                                    <asp:Label ID="Label38" runat="server" Text="Observaciones"></asp:Label>
                                                                </div>
                                                                <div class="col-8">
                                                                    <asp:TextBox ID="txtObservacionesCambioTasa" CssClass="col-9" TextMode="MultiLine" Height="40px" runat="server"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-10" id="div_Exception" runat="server">
                                                                <asp:Label ID="Label42" runat="server" Text="Excepciones"></asp:Label><br />
                                                                <asp:DropDownList ID="ddlExcepciones" CssClass="col-9" runat="server"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="lbltipo" runat="server" CssClass="txt-small">Forma de Pago Int:</asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:DropDownList ID="cmbTipo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipo_SelectedIndexChanged" CssClass="col-10"></asp:DropDownList>
                                                                <asp:TextBox ID="txtTipo" runat="server" AutoPostBack="True" Enabled="False" OnTextChanged="txtTipo_TextChanged" Visible="False"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label18" runat="server" Text="Referido por" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCodRef" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodRef_TextChanged"></asp:TextBox>
                                                                <asp:DropDownList ID="cmbUsuarios" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="cmbUsuarios_TextChanged"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="lblPorcentajes" runat="server" CssClass="txt-small" Text="Porcentajes" Visible="False"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCodPorcentaje" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCodPorcentaje_TextChanged" Enabled="False" Visible="False"></asp:TextBox><asp:DropDownList ID="cmbPorcentajes" runat="server" AutoPostBack="True"
                                                                    CssClass="col-7" OnSelectedIndexChanged="cmbPorcentajes_SelectedIndexChanged" OnTextChanged="cmbPorcentajes_TextChanged" Visible="False">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2"></div>
                                                            <div class="col-8">
                                                                <asp:CheckBox ID="chkRetencion" runat="server" Text="Con Retención" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="chkRetencion_CheckedChanged" TabIndex="8" CssClass="txt-small col-10" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2"></div>
                                                            <div class="col-8">
                                                                <asp:CheckBox ID="chkRenovacion" runat="server" CssClass="txt-small col-10" TabIndex="11" Text="Renovación" TextAlign="Left" />
                                                            </div>
                                                        </div>
                                                    </asp:Panel>

                                                    <div class="col-5 caja">
                                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                            <asp:Label ID="Label25" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Total"></asp:Label>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-3">
                                                                <asp:Label ID="Label19" runat="server" Text="Interes" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-7">
                                                                <asp:TextBox ID="txtTotalInteres" runat="server" ReadOnly="True" CssClass="col-5 txt-medium txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-3">
                                                                <asp:Label ID="Label20" runat="server" Text="Ret. Imp. Pago Int." CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-7">
                                                                <asp:TextBox ID="txtTotalRetImpPagoInt" runat="server" ReadOnly="True" CssClass="col-5 txt-medium txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-3">
                                                                <asp:Label ID="lblCertAportacion" runat="server" Text="Cert. Aportación:" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-7">
                                                                <asp:TextBox ID="txtCertAportacion" runat="server" ReadOnly="True" CssClass="col-5 txt-medium txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-3">
                                                                <asp:Label ID="lblIntMensual" runat="server" Text="Interes Mensual" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-7">
                                                                <asp:TextBox ID="txtTotalIntMensual" runat="server" ReadOnly="True" CssClass="col-5 txt-medium txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-3">
                                                                <asp:Label ID="Label21" runat="server" Text="Total" CssClass="txt-small"></asp:Label>
                                                            </div>
                                                            <div class="col-7">
                                                                <asp:TextBox ID="txtTotalTotal" runat="server" ReadOnly="True" CssClass="col-5 txt-medium txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-4">
                                                <div class="col-10 caja flex flex-wrap">
                                                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                                                        <asp:Label ID="Label22" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Fecha de Captación y de Vencimiento"></asp:Label>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label23" runat="server" Text="Captación:" CssClass="txt-small"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtFechaCaptacion" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label24" runat="server" Text="Vencimiento:" CssClass="txt-small"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtFechaVencimiento" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label49" runat="server" Text="Dia: "></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:Label ID="lblDia" runat="server" ForeColor="#000066" CssClass="txt-big" Font-Bold="true"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-10 caja flex flex-wrap">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label26" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Parametros de Certificación"></asp:Label>
                                                    </div>
                                                    <div style="overflow-y: scroll; height: 120px; width: 100%; margin-top: 5px" class="tablaFija">
                                                        <asp:GridView ID="grdParametros" Width="100%" runat="server" AutoGenerateColumns="False" GridLines="None"
                                                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                            <Columns>
                                                                <asp:BoundField DataField="codigo_capta_vista" HeaderText="Codigo" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="tasa" HeaderText="Tasa" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="periodicidad" HeaderText="Periocidad" ItemStyle-HorizontalAlign="Center" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="OTROS BENEFICIARIOS" Visible="false">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2"></div>
                                            <div class="col-8"></div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label48" runat="server" Text="Tipo de Beneficiario: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlTipoBeneficiario" runat="server" CssClass="col-9" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoBeneficiario_SelectedIndexChanged" BackColor="#FFFF66" Font-Bold="True" ForeColor="#000066">
                                                    <asp:ListItem Value="99">SELECCIONE</asp:ListItem>
                                                    <asp:ListItem Value="1">INDIVIDUAL</asp:ListItem>
                                                    <asp:ListItem Value="2">HEREDEROS</asp:ListItem>
                                                </asp:DropDownList><br />
                                                <asp:Label ID="lblMensajeRC" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                            <div class="col-2">
                                                <asp:Label ID="lblCedula" runat="server" Text="Cédula/RUC:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCedulaRucRC" runat="server" CssClass="col-4" OnTextChanged="txtCedualRucRC_TextChanged" AutoPostBack="True"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                            <div class="col-2">
                                                <asp:Label ID="lblBeneficiario" runat="server" Text="Nombres beneficiario"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="lblNombresBeneficiario" runat="server" CssClass="col-9 txt-small" ForeColor="#000066" Font-Bold="true" Visible="false"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                            <div class="col-2">
                                                <asp:Label ID="lblParentesco" runat="server" Text="Parentesco"></asp:Label><br />
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlParentesco" CssClass="col-9" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top:5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-6 caja">
                                        <div id="divScrollUsuPermisos" onscroll="saveScrollPosUsuPermisos();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdbeneficiarios" Width="100%" runat="server" CssClass="table"
                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False"
                                                EmptyDataText="No existe registros..." OnRowCommand="grdbeneficiarios_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cedula">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCedula" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cedula") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombres" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Parentesco">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblParentesco" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"parentesco") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CodParentesco">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoParentesco" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cod_parentesco") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="#CC0000" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="pnlSocioAux" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="../ListadoSocioPopupAux.aspx?tipo=1&producto=1&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none; height: 26px" />
            <asp:Button ID="Button2" runat="server" Text="Button" OnClick="Button2_Click"
                Style="display: none; height: 26px" />
            <asp:Button ID="cmdNuevoRegistro" runat="server" Style="display: none;"
                OnClick="cmdNuevoRegistro_Click" Text="Nuevo Registro" />


            <asp:LinkButton ID="LinkButton1" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkPnlCesCert" CancelControlID="btnCancel1" TargetControlID="LinkButton1" PopupControlID="pnlCargarCessionCertificado"
                Drag="false">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargarCessionCertificado" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="" class="modal-container col-4">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>Cesión de Certificación</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-2">
                                <asp:Label ID="Label28" runat="server" CssClass="txt-small" Text="Tipo Comprador: "></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:RadioButton ID="optSocio" runat="server" GroupName="g" Text="Socio" AutoPostBack="True" Checked="True" OnCheckedChanged="optSocio_CheckedChanged" />
                            </div>
                            <div class="col-3">
                                <asp:RadioButton ID="optNoSocio" runat="server" GroupName="g" Text="No Socio" AutoPostBack="True" OnCheckedChanged="optNoSocio_CheckedChanged" />
                            </div>
                        </div>

                        <asp:Panel ID="pnlSocio" runat="server" CssClass="col-10">
                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label1" runat="server" Text="Codigo Socio" CssClass="txt-small"></asp:Label>
                                </div>
                                <div>
                                    <asp:TextBox ID="txtSocioCesion" runat="server" TabIndex="6" OnBlur="CargarDatos1()" CssClass="col-3"></asp:TextBox>
                                    <asp:Button ID="LinkButton4" CssClass="botonesAbrePopUp" Text="..." runat="server" OnClientClick="LinkButton4_Click" Visible="false" />
                                    <asp:LinkButton ID="LinkButton3" Style="display: none;" runat="server">......</asp:LinkButton>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCancel1" OkControlID="btnOkay1" TargetControlID="LinkButton4"
                                        PopupControlID="pnlSocioAux" Drag="true" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();">
                                    </asp:ModalPopupExtender>
                                    <input id="Hidden2" type="hidden" />
                                </div>
                                <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Nombre Socio: " CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNombreSocioCesion" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                        <asp:Label ID="lblEmail" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Id. Socio: " CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNumeroIDSecion" runat="server" CssClass="txt-small col-4"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label31" runat="server" Text="Cuenta a Acreditar: " CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:GridView ID="grdCuentas0" runat="server" AutoGenerateColumns="False" Width="100%"
                                            GridLines="None" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Producto" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCodProd0" runat="server" ReadOnly="true"
                                                            Text='<%# Eval("codigo_producto") %>' Width="80px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="#Cuenta" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtNumCuenta0" runat="server" ReadOnly="true"
                                                            Text='<%# Eval("cuen_numero_cuenta") %>' Width="80px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="# Cuenta" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="cuen_nombre" HeaderText="Sinónimo" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="cuen_nombre_bene" HeaderText="Nombre Ben" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="cuen_saldo_disp" HeaderText="Saldo Act." ItemStyle-HorizontalAlign="Center" />
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="optSeleccionar0" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID1(this);"
                                                            Text="Seleccionar" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>

                                            <EditRowStyle BackColor="#9966FF" />
                                            <FooterStyle CssClass="pieTabla" BackColor="#5D7B9D" ForeColor="White" />
                                            <PagerStyle CssClass="paginadorTabla" />
                                            <SelectedRowStyle CssClass="filaSeleccionada" />
                                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label32" runat="server" Text="Fecha Cesión: " CssClass="txt-small"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtFechaCesion" runat="server" CssClass="col-3"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtFechaCesion_CalendarExtender" runat="server"
                                            Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                            TargetControlID="txtFechaCesion">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlNoSocio" runat="server">
                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label33" runat="server" Text="Nombres Cliente: " CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNombreSocioNoCesion" runat="server" CssClass="col-7"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label34" runat="server" Text="Id Cliente: " CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtIdSocioNoCesion" runat="server" CssClass="col-3"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label35" runat="server" Text="Fecha Cesión: " CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtFechaCesionNoCliente" runat="server" CssClass="col-3"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaCesionNoCliente_CalendarExtender" runat="server"
                                        Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                        TargetControlID="txtFechaCesionNoCliente">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server"
                                        ImageUrl="~/Images/Calendar_scheduleHS.png" Height="16px" Width="18px" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label36" runat="server" Text="Dirección: " CssClass="txt-small"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDireccionSocioNoCesion" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label37" runat="server" Text="Telefono: " CssClass="txt-small"></asp:Label>

                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtTelefonoSocioNoCesion" runat="server" CssClass="col-3"></asp:TextBox>
                                </div>
                            </div>

                        </asp:Panel>

                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <div class="caja" style="display: none">
                                <input id="btnOkPnlCesCert" value="Cancelar" type="button" class="bg-high-blue col-10" />
                            </div>
                            <div class="caja col-4">
                                <asp:Button ID="cmdGrabar" runat="server" Text="Grabar" OnClick="cmdGrabar_Click" CssClass="col-10" />
                                <asp:Label ID="lblSemillas" runat="server" Style="display: none"> </asp:Label>
                                <asp:Label ID="lblValidaSemillas" runat="server" Style="display: none"> </asp:Label>
                                <asp:Label ID="lblCodigoMovimiento" runat="server" Style="display: none"> </asp:Label>


                            </div>
                            <div class="caja col-4" style="display: none">
                                <asp:Button ID="cmdImprimir" runat="server" Text="Imprimir" CssClass="col-10" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


            <asp:LinkButton ID="LinkButton7" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender8" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkpnlBuscarCer" TargetControlID="LinkButton7" PopupControlID="pnlPolizasCanceladas"
                Drag="true">
            </asp:ModalPopupExtender>
            <asp:Panel ID="pnlPolizasCanceladas" runat="server" CssClass="modal">
                <div id="DivPoliza" style="" class="modal-container col-6">
                    <div class="modal-header" id="Div2Header">
                        <div>
                            <h2>Polizas Canceladas</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <div id="divScroll" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdPolizasCanceladas" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado ninguna poliza cancelada..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo Plazo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoPlazoGRDPC" runat="server" ReadOnly="true" Text='<%# Eval("codigo_plazo") %>' Width="80px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Captación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCaptacionGRDPC" runat="server" ReadOnly="true" Text='<%# Convert.ToDateTime(Eval("fecha_captacion")).ToString("dd/MM/yyyy") %>' Width="80px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Vencimiento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaVencimientoGRDPC" runat="server" ReadOnly="true" Text='<%# Convert.ToDateTime(Eval("fecha_Vencimiento")).ToString("dd/MM/yyyy") %>' Width="80px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Capital">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCapitalGRDPC" runat="server" ReadOnly="true" Text='<%# Eval("capital") %>' Width="80px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tasa Interes">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDPC" runat="server" ReadOnly="true" Text='<%# Eval("Tasa_interes") %>' Width="80px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRDPC" runat="server" ReadOnly="true" Text='<%# Eval("estado") %>' Width="80px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="UsuAsesor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUsuarioAsesor" runat="server" ReadOnly="true" Text='<%# Eval("codigo_usuario_asesor") %>' Width="80px"></asp:Label>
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
                            </div>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center">
                            <div class="col-1">
                                <asp:Label ID="Label45" runat="server" Text="Total Capital:"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="lblTotalCapital" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton2" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkpnlBuscarCer" TargetControlID="LinkButton2" PopupControlID="pnlCargaBusqueda"
                Drag="true">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-6">
                    <div class="modal-header" id="Div2">
                        <div>
                            <h2>Busqueda de Certificados</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" Width="100%"
                                OnRowCommand="grdBusqueda_RowCommand"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                CssClass="table" Height="73px" EmptyDataText="No hay certificados..." AllowPaging="True" OnPageIndexChanging="grdBusqueda_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Plazo" Visible="False" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodigoPlazo" runat="server" ReadOnly="true"
                                                Text='<%# Eval("codigo_plazo") %>' Width="80px"></asp:TextBox>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="codigo_plazo" HeaderText="Codigo Plazo" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="fecha_captacion" HeaderText="Fec. Captacion" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="fecha_vencimiento" HeaderText="Fec. Vencimiento" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="capital" HeaderText="Capital" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="estado" HeaderText="Estado" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="Estado" Visible="False" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtEstado" runat="server" ReadOnly="true"
                                                Text='<%# Eval("estado") %>' Width="80px"></asp:TextBox>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Obs. Excepción" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesExcepGRD" runat="server" Text='<%# Eval("OBSERVAC_EXCEPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Obs. Autoriza" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesAutoGRD" runat="server" Text='<%# Eval("OBSERVAC_AUTORIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Est.Auto." Visible="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoAutorizaGRD" runat="server" Text='<%# Eval("ESTADO_AUTORIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center">
                                        <ControlStyle ForeColor="#000099" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                            <input id="btnOkpnlBuscarCer" value="Cancelar" type="button" style="display: none" class="botonesFormularios" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton6" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender7" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkpnlBuscarCer" TargetControlID="LinkButton6" PopupControlID="pnlObservaciones"
                Drag="true">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlObservaciones" runat="server" CssClass="modal">
                <div id="Div1Obs" style="" class="modal-container col-5">
                    <div class="modal-header" id="Div2obs">
                        <div>
                            <h2>Observaciones</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-just-center">
                                    <asp:Label ID="Label40" runat="server" Text="Observaciones Excepción" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Label ID="lblObservacionesException" CssClass="txt-align-justify" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-just-center">
                                    <asp:Label ID="Label41" runat="server" Text="Observaciones Autorización" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Label ID="lblObservacionesAuto" CssClass="txt-align-justify" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton5" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkpnlBuscarCer1" TargetControlID="LinkButton5" PopupControlID="pnlTablaAmortizacion"
                Drag="true">
            </asp:ModalPopupExtender>


            <asp:Panel ID="pnlTablaAmortizacion" runat="server" CssClass="modal">
                <div id="Div3" style="" class="modal-container col-5">
                    <div class="modal-header" id="Div4">
                        <div>
                            <h2>Tabla de Referencial de Pago de Interes</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelP();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel5" runat="server" Height="300px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="100%"
                                OnRowCommand="grdBusqueda_RowCommand" GridLines="None" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                <Columns>
                                    <asp:BoundField DataField="orden_cuota" HeaderText="Orden" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="fecha_vence" HeaderText="Fecha Vence" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="valor_interes" HeaderText="Interés" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="valor_retimpret" HeaderText="Retención" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="total" HeaderText="Total" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-center">
                        <div class="col-2 caja" style="display: none">
                            <input id="btnOkpnlBuscarCer1" value="Cancelar" type="button" class="col-10" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnImpPDFTabla" runat="server" CssClass="col-10" OnClick="btnImpPDFTabla_Click" Text="Imp. PDF" />
                        </div>
                    </div>
                </div>

            </asp:Panel>
            <asp:Button ID="Button3" Style="display: none;" runat="server" OnClick="Button3_Click" Text="Button" />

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

        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="ImpCertPdf" />
            <asp:PostBackTrigger ControlID="ImpCertPdfTabla" />
            <asp:PostBackTrigger ControlID="btnImpPDFTabla" />
        </Triggers>

    </asp:UpdatePanel>
</asp:Content>
