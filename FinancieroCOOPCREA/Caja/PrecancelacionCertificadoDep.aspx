<%@ Page Language="C#" Title="Precancelación Certificados de Depósito" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="PrecancelacionCertificadoDep.aspx.cs" Inherits="Caja_PrecancelacionCertificadoDep" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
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

        function cancel2() {
            window.parent.document.getElementById('btnOkpnlBuscarCer1').click();
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtSocio.ClientID %>').value != '')
                __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function CargarDatos22() {
            document.getElementById('<%=txtDiasPlazo.ClientID %>').value = "";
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

        function NewFila() {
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
                alert("No hay impresoras instaladas.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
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

        function cancelP() {
            window.parent.document.getElementById('btnOkpnlBuscarCer1').click();
        }
    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" RenderMode="Inline">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <!--DATOS GENERALES-->
            <div class="col-10 caja flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label5" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos Generales"></asp:Label>
                </div>

                <div style="display: none">
                    <asp:Label ID="Label6" runat="server" Text="Moneda:"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True"
                        OnTextChanged="txtMoneda_TextChanged" TabIndex="2" Width="25px" CssClass="configuracionControles"></asp:TextBox>
                    <asp:DropDownList ID="lstMoneda" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="lstMoneda_SelectedIndexChanged" Width="90px" CssClass="configuracionControles">
                    </asp:DropDownList>

                    <asp:ListBox ID="lstLista" runat="server" Visible="False" Width="150px" AutoPostBack="True" OnSelectedIndexChanged="lstLista_SelectedIndexChanged" CssClass="configuracionControles"></asp:ListBox>
                </div>

                <div class="col-3">
                    <asp:Label ID="Label7" runat="server" Text="Actividad"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtActividad" runat="server" TabIndex="3" ReadOnly="True" CssClass="col-1"></asp:TextBox>

                    <asp:TextBox ID="txtNombreActividad" runat="server" ReadOnly="True" CssClass="col-8"></asp:TextBox>
                </div>

                <div class="col-3">
                    <asp:Label ID="Label8" runat="server" Text="Producto"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtProducto" runat="server" ReadOnly="True" TabIndex="4" CssClass="col-1"></asp:TextBox>
                    <asp:TextBox ID="txtNombreProducto" runat="server" CssClass="col-8"></asp:TextBox>
                </div>

                <div class="col-1">
                    <asp:Label ID="Label9" runat="server" Text="Secuencial"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtSecuencial" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                </div>

                <div class="col-2 txt-align-center">
                    <asp:Label ID="Label10" runat="server" Text="Código del Certificado"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtCodigoCertificado" runat="server" ReadOnly="True" ForeColor="#000066" Font-Bold="true" TabIndex="1" CssClass="txt-medium col-5"></asp:TextBox>
                </div>

                <div class="col-1">
                    <asp:Label ID="Label11" runat="server" Text="Estado"></asp:Label>
                    <br />
                    <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10">PENDIENTE</asp:Label>
                    <asp:Label ID="lblOriginal" runat="server" Style="display: none"></asp:Label>
                    <asp:Label ID="lblCopia" runat="server" Style="display: none"></asp:Label>
                    <asp:Label ID="lblPagCopia" runat="server" Style="display: none"></asp:Label>
                </div>
            </div>

            <!--DATOS DEL SOCIO-->
            <div class="col-10 flex flex-wrap caja" style="margin-top: 10px">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label12" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos del Socio"></asp:Label>
                </div>

                <div class="col-5">
                    <asp:Label ID="Label13" runat="server" Text="Socio:"></asp:Label>
                    <asp:TextBox ID="txtSocio" runat="server" TabIndex="5" OnBlur="CargarDatos()" CssClass="col-1"></asp:TextBox>

                    <asp:TextBox ID="txtNombreSocio" runat="server" Enabled="False" Width="250px" CssClass="col-7"></asp:TextBox>

                    <asp:Button ID="lnkSocio" CssClass="botonesAbrePopUp" Text="..." runat="server" />

                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel" OkControlID="btnOkay" TargetControlID="lnkSocio"
                        PopupControlID="Panel1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();">
                    </asp:ModalPopupExtender>
                    <input id="Hidden1" type="hidden" />

                    <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel" OkControlID="btnOkay" TargetControlID="lnkSocio"
                        PopupControlID="Panel1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();">
                    </asp:ModalPopupExtender>
                    <input id="Hidden3" type="hidden" />
                </div>

                <div class="col-3">
                    <asp:Label ID="Label14" runat="server" Text="Numero ID:"></asp:Label>
                    <asp:TextBox ID="txtNumeroID" runat="server" Enabled="False" CssClass="col-4"></asp:TextBox>
                    <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                </div>

                <div class="col-2">
                    <asp:Label ID="Label2" runat="server" Text="Tipo Persona: "></asp:Label>
                    <asp:TextBox ID="txtTipoPersona" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                </div>
            </div>

            <!--CUENTAS DEL SOCIO Y CANCELACION DE LA POLIZA-->
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 txt-align-center">
                        <asp:Label ID="Label15" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Cuentas del Socio"></asp:Label>
                    </div>

                    <div class="tablaFija" style="overflow-y: scroll; height: 150px">
                        <asp:GridView ID="grdCuentas" runat="server" AutoGenerateColumns="False" CssClass="table"
                            Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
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

                <!--DATOS DE LA PRECACELACION-->
                <div class="col-5 caja">
                    <div class="col-10 txt-align-center">
                        <asp:Label ID="Label16" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Precancelación"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Precacelación: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaPrecacelacion" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MasktxtFechaPrecacelacion" runat="server" TargetControlID="txtFechaPrecacelacion" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaPrecacelacion_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaPrecacelacion" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Motivo Precancelación: "></asp:Label>
                        </div>

                        <div class="col-8">
                            <asp:DropDownList ID="drMotivoPrecancelacion" runat="server">
                                <asp:ListItem Text="Seleccione un motivo" Value="" />
                                <asp:ListItem Text="Fallecimiento" Value="Fallecimiento" />
                                <asp:ListItem Text="Caso fortuito" Value="Caso fortuito" />
                                <asp:ListItem Text="Calamidad domestica" Value="Calamidad domestica" />
                                <asp:ListItem Text="Fuerza mayor" Value="Fuerza mayor" />
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="cmdBuscarCertificado" runat="server" Text="Buscar Certificado" OnClick="cmdBuscarCertificado_Click" CssClass="col-10" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar Solicitud" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnImprimeSolicitud" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimeSolicitud_Click" Visible="false" />
                        </div>

                        <div style="display: none">
                            <asp:Button ID="btnRegEstEcono" runat="server" Text="REGRESAR" Height="37px" Font-Bold="True" Font-Underline="False" ForeColor="Black" OnClick="btnRegEstEcono_Click" Visible="False" CssClass="botonesFormularios" Width="223px" BorderColor="#000066" BorderStyle="Double" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="acordeon col-10">
                <div class="acordeon-item">
                    <div class="acordeon-header txt-align-center txt-big" id="DatSocio">INFORMACIÓN DE LA NEGOCIACIÓN</div>
                    <div class="acordeon-content">

                        <div class="col-10">
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label17" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big" Text="Negociación"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja flex flex-wrap">
                                    <div class="col-2" style="margin-right: 5px">
                                        <asp:Label ID="Label18" runat="server" Text="Capital"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCapital" runat="server" OnBlur="CargarDatos22()" TabIndex="6" CssClass="col-10"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCapital" FilterType="Custom, Numbers" ValidChars="." runat="server"></asp:FilteredTextBoxExtender>
                                    </div>

                                    <div class="col-2" style="margin-right: 5px">
                                        <asp:Label ID="Label19" runat="server" Text="Dias Plazo"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDiasPlazo" runat="server" OnBlur="CargarDatos2()" TabIndex="7" CssClass="col-10"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtDiasPlazo" FilterType="Custom, Numbers" runat="server"></asp:FilteredTextBoxExtender>
                                    </div>

                                    <div class="col-2" style="margin-right: 5px">
                                        <asp:Label ID="Label20" runat="server" Text="Tasa Interes"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtTazaInteres" runat="server" CssClass="col-10" OnTextChanged="txtTazaInteres_TextChanged" AutoPostBack="True"></asp:TextBox>
                                    </div>

                                    <div class="col-3">
                                        <asp:Label ID="lbltipo" runat="server">Forma de Pago Int:</asp:Label>
                                        <br />

                                        <asp:DropDownList ID="cmbTipo" runat="server" AutoPostBack="True"
                                            OnSelectedIndexChanged="cmbTipo_SelectedIndexChanged" CssClass="col-10">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtTipo" runat="server" AutoPostBack="True" Enabled="False"
                                            OnTextChanged="txtTipo_TextChanged" Visible="False" Width="16px"></asp:TextBox>
                                    </div>

                                    <div class="col-5">
                                        <asp:Label ID="Label21" runat="server" Text="Refeferido por"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodRef" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodRef_TextChanged"></asp:TextBox>
                                        <asp:DropDownList ID="cmbUsuarios" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="cmbUsuarios_TextChanged"></asp:DropDownList>
                                    </div>

                                    <div class="col-5">
                                        <asp:Label ID="lblPorcentajes" runat="server" Text="Porcentajes" Visible="False"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodPorcentaje" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCodPorcentaje_TextChanged" Enabled="False" Visible="False"></asp:TextBox>

                                        <asp:DropDownList ID="cmbPorcentajes" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbPorcentajes_SelectedIndexChanged" OnTextChanged="cmbPorcentajes_TextChanged" Visible="False"></asp:DropDownList>
                                    </div>

                                    <div class="col-5" style="margin-top: 5px">
                                        <asp:CheckBox ID="chkRetencion" runat="server" Text="Con Retención" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="chkRetencion_CheckedChanged" TabIndex="8" CssClass="txt-small col-10" />
                                    </div>

                                    <div class="col-5" style="margin-top: 5px">
                                        <asp:CheckBox ID="chkRenovacion" runat="server" CssClass="txt-small col-10" TabIndex="11" Text="Renovación" TextAlign="Left" />
                                    </div>
                                </div>

                                <!--PARAMETROS DE CERTIFICACION-->
                                <div class="col-5 caja flex flex-wrap">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label26" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Parametros de Certificación"></asp:Label>
                                    </div>

                                    <div style="overflow-y: scroll; height: 150px; width: 100%" class="tablaFija">
                                        <asp:GridView ID="grdParametros" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                            <Columns>
                                                <asp:BoundField DataField="codigo_capta_vista" HeaderText="Codigo" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="tasa" HeaderText="Tasa" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="periodicidad" HeaderText="Periocidad" ItemStyle-HorizontalAlign="Center" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <!--TOTAL-->
                                <div class="col-5 caja flex flex-wrap flex-just-s-between">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label25" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Total"></asp:Label>
                                    </div>

                                    <div class="col-4 flex flex-just-s-between">
                                        <asp:Label ID="Label22" runat="server" Text="Interes:"></asp:Label>
                                        <asp:TextBox ID="txtTotalInteres" runat="server" ReadOnly="True" CssClass="col-6 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                    </div>

                                    <div class="col-5 flex flex-just-s-between">
                                        <asp:Label ID="Label23" runat="server" Text="Ret. Imp. Pago Int.:"></asp:Label>
                                        <asp:TextBox ID="txtTotalRetImpPagoInt" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                    </div>

                                    <div class="col-4 flex flex-just-s-between" style="margin-top: 5px">
                                        <asp:Label ID="Label24" runat="server" Text="Total:"></asp:Label>
                                        <asp:TextBox ID="txtTotalTotal" runat="server" ReadOnly="True" CssClass="col-6 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                    </div>

                                    <div class="col-5 flex flex-just-s-between" style="margin-top: 5px">
                                        <asp:Label ID="lblIntMensual" runat="server" Text="Interes Mensual:"></asp:Label>
                                        <asp:TextBox ID="txtTotalIntMensual" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                    </div>
                                </div>

                                <!--FECHA DE CAPTACION Y VENCIMIENTO-->
                                <div class="col-5 caja flex flex-wrap">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label27" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Fecha de Captación y de Vencimiento"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-2">
                                            <asp:Label ID="Label28" runat="server" Text="Captación:"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:TextBox ID="txtFechaCaptacion" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-2">
                                            <asp:Label ID="Label29" runat="server" Text="Vencimiento:"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:TextBox ID="txtFechaVencimiento" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                        </div>
                                        <div style="margin-left: 10px">
                                            <asp:Label ID="lblDia" runat="server" ForeColor="#000066" CssClass="txt-big" Font-Bold="true"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <!--OTROS BENEFICIARIOS-->
                                <div class="col-10 flex flex-wrap caja">
                                    <div class="col-10 txt-align-left">
                                        <asp:Label ID="Label30" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Otros Beneficiarios para el Certificado de Depósito"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <div style="overflow-y: scroll; height: 150px" class="tablaFija">
                                            <asp:GridView ID="grdBeneficiario" Width="100%" runat="server" AutoGenerateColumns="False"
                                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:TemplateField HeaderText="Nombre Beneficiario" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtNombreBeneficiario" runat="server" Width="180px" CssClass="configuracionControles"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cedula" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCedula" runat="server" Width="80px" CssClass="configuracionControles"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Parentesco" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtParentesco" runat="server" Width="180px" onblur="NewFila()" CssClass="configuracionControles"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="cmdTablaAmort" runat="server" Text="Ver Tabla " OnClick="cmdTablaAmort_Click" CssClass="col-10" />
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
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="pnlSocioAux" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="ListadoSocioPopupAux.aspx?tipo=1&producto=1&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxPrecancelacion" runat="server" />

            <asp:LinkButton ID="LinkButton1" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkPnlCesCert" CancelControlID="btnCancel1" TargetControlID="LinkButton1" PopupControlID="pnlCargarCessionCertificado"
                Drag="false">
            </asp:ModalPopupExtender>
            <asp:Panel ID="pnlCargarCessionCertificado" runat="server">
                <div id="DivEfectivo" style="" class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Cession de Certificacion
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                        </div>
                    </div>

                    <table style="width: 100%;">
                        <tr>
                            <td class="style13">&nbsp;</td>
                            <td class="style14">&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="style13">&nbsp;</td>
                            <td class="style14">
                                <table style="width: 100%;">
                                    <tr>
                                        <td class="etiquetaFormulario">Tipo Comprador</td>
                                        <td class="style12">
                                            <asp:RadioButton ID="optSocio" runat="server" GroupName="g" Text="Socio"
                                                AutoPostBack="True" Checked="True" OnCheckedChanged="optSocio_CheckedChanged" />
                                        </td>
                                        <td>
                                            <asp:RadioButton ID="optNoSocio" runat="server" GroupName="g" Text="No Socio"
                                                AutoPostBack="True" OnCheckedChanged="optNoSocio_CheckedChanged" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="style13">&nbsp;</td>
                            <td class="style14">
                                <asp:Panel ID="pnlSocio" runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td class="etiquetaFormulario">
                                                <asp:Label ID="Label1" runat="server" Text="Codigo Socio"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSocioCesion" runat="server" TabIndex="6" OnBlur="CargarDatos1()"
                                                    Width="89px" CssClass="configuracionControles"></asp:TextBox>
                                                <asp:Button ID="LinkButton4"
                                                    CssClass="botonesAbrePopUp"
                                                    Text="..."
                                                    runat="server"
                                                    OnClientClick="LinkButton4_Click" />
                                                <asp:LinkButton ID="LinkButton3" Style="display: none;" runat="server">......</asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel1" OkControlID="btnOkay1" TargetControlID="LinkButton3"
                                                    PopupControlID="pnlSocioAux" Drag="true" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();">
                                                </asp:ModalPopupExtender>
                                                <input id="Hidden2" type="hidden" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Nombre Socio</td>
                                            <td>
                                                <asp:TextBox ID="txtNombreSocioCesion" runat="server" Enabled="False"
                                                    Width="250px" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Id. Socio.</td>
                                            <td>
                                                <asp:TextBox ID="txtNumeroIDSecion" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" class="etiquetaFormulario">Cuenta a Acreditar</td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:GridView ID="grdCuentas0"
                                                    runat="server"
                                                    AutoGenerateColumns="False"
                                                    Width="100%"
                                                    GridLines="None"
                                                    CssClass="grids">
                                                    <RowStyle CssClass="fila" BackColor="#CCCCCC" ForeColor="#333333" />
                                                    <AlternatingRowStyle CssClass="filaAlterna" BackColor="White" ForeColor="#284775" />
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
                                                    <HeaderStyle CssClass="cabeceraTabla" BackColor="#669999" />
                                                    <%--<EditRowStyle BackColor="#2461BF" />--%>
                                                    <%--<FooterStyle CssClass="pieTabla"/>
                                                    <HeaderStyle CssClass="cabeceraTabla"/>--%>
                                                    <PagerStyle CssClass="paginadorTabla" />
                                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Fecha Cesion</td>
                                            <td>
                                                <asp:TextBox ID="txtFechaCesion" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaCesion_CalendarExtender" runat="server"
                                                    Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                                    TargetControlID="txtFechaCesion">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image3" runat="server"
                                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <asp:Panel ID="pnlNoSocio" runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td class="etiquetaFormulario">Nombres Cliente</td>
                                            <td>
                                                <asp:TextBox ID="txtNombreSocioNoCesion" runat="server" Width="300px" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Id Cliente</td>
                                            <td>
                                                <asp:TextBox ID="txtIdSocioNoCesion" runat="server" Width="250px" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Fecha Cesion</td>
                                            <td>
                                                <asp:TextBox ID="txtFechaCesionNoCliente" runat="server" Width="250px" CssClass="configuracionControles"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaCesionNoCliente_CalendarExtender" runat="server"
                                                    Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                                    TargetControlID="txtFechaCesionNoCliente">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image1" runat="server"
                                                    ImageUrl="~/Images/Calendar_scheduleHS.png" Height="16px" Width="18px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Direccion</td>
                                            <td>
                                                <asp:TextBox ID="txtDireccionSocioNoCesion" runat="server" Width="250px" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="etiquetaFormulario">Telefono</td>
                                            <td>
                                                <asp:TextBox ID="txtTelefonoSocioNoCesion" runat="server" Width="250px" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="style13">&nbsp;</td>
                            <td class="style14">
                                <table style="width: 100%;">
                                    <tr>
                                        <td align="center">
                                            <input id="btnOkPnlCesCert" value="Cancelar" type="button" class="botonesFormularios" />
                                        </td>
                                        <td align="center">
                                            <asp:Button ID="cmdGrabar" runat="server" Text="Grabar" Width="100px"
                                                OnClick="cmdGrabar_Click" CssClass="botonesFormularios" />
                                        </td>
                                        <td align="center">
                                            <asp:Button ID="cmdImprimir" runat="server" Text="Imprimir" Width="100px" CssClass="botonesFormularios" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                    </table>

                    &nbsp;
                </div>
            </asp:Panel>


            <asp:LinkButton ID="LinkButton2" runat="server" Style="display: none;">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="ModalPopupBG"
                OkControlID="btnOkpnlBuscarCer" TargetControlID="LinkButton2" PopupControlID="pnlCargaBusqueda"
                Drag="true">
            </asp:ModalPopupExtender>
            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-5">
                    <div class="modal-header" id="Div2">
                        <div>
                            <h2>Busqueda de Cession</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-just-center">
                            <div class="col-5">
                                <asp:RadioButtonList ID="rblClasePoliza" runat="server" CssClass="col-10 txt-small" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblClasePoliza_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="N">Poliza Normal</asp:ListItem>
                                    <asp:ListItem Value="D">Poliza Desmaterializada</asp:ListItem>
                                </asp:RadioButtonList>
                                <asp:Label ID="lblClasePoliza" runat="server" style="display:none"></asp:Label>
                            </div>
                        </div>
                        <div class="col-10">
                            <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" Width="100%"
                                OnRowCommand="grdBusqueda_RowCommand"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                CssClass="table" Height="73px" AllowPaging="True" OnPageIndexChanging="grdBusqueda_PageIndexChanging">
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
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImpPDFTabla" />
            <asp:PostBackTrigger ControlID="btnImprimeSolicitud" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
