<%@ Page Title="Ahorro Programado" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AHORROLARGOPLAZO.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>
<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/jscript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");


        }
        function Cancelar() {
            //document.getElementById('<=txtNumeroCuenta.ClientID %>').value = "";

        }

        function Button3() {
            window.parent.document.getElementById('btnCancel').click();
        }


        function botonok() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function cancel() {
            window.parent.document.getElementById('Button3').click();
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

         function RadioCheck(rb) {
             var gv = document.getElementById("<%=grdCuentasSocio.ClientID%>");
             var rbs = gv.getElementsByTagName("input");
             var row = rb.parentNode.parentNode.parentNode;

             for (var i = 0; i < rbs.length; i++) {

                 if (rbs[i].type == "radio") {

                     if (rbs[i].checked && rbs[i] != rb) {

                         rbs[i].checked = false;

                         break;
                     }
                 }
             }
         }

         function cancel2() {
             window.parent.document.getElementById('btnCancel2').click();
         }

         function cancel3() {
             window.parent.document.getElementById('btnCancel3').click();
         }

         function mostrarMensaje() {
             __doPostBack("<%= Button4.UniqueID %>", "");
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />

            <div class="col-10 flex flex-wrap">
                <!--CONTROL BOTONES-->
                <div class="col-2">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdNuevo" runat="server" CssClass="col-10" OnClick="cmdNuevo_Click" Text="Nuevo" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabaTrans" runat="server" CssClass="col-10" OnClick="cmdGrabaTrans_Click" Text="Guardar Transacción" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdEliminaAhorroP" runat="server" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true" UseSubmitBehavior="false" Text="Eliminar Ahorro Programado" OnClick="cmdEliminaAhorroP_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdBuscaTrans" runat="server" CssClass="col-10" Text="Buscar Transacción" />
                        <asp:ModalPopupExtender ID="cmdBuscaTrans_ModalPopupExtender"
                            runat="server"
                            CancelControlID="btnCancel3"
                            BackgroundCssClass="ModalPopupBG"
                            PopupControlID="dvBuscaAhorro"
                            TargetControlID="cmdBuscaTrans">
                        </asp:ModalPopupExtender>
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerAmortiza" runat="server" CssClass="col-10" OnClick="cmdVerAmortiza_Click" Text="Generar Tabla de Amortización" />
                    </div>
                    <div class="col-10 caja" id="divBtnVerTabla" runat="server">
                        <asp:Button ID="btnVerTabla" runat="server" Text="Ver Tabla De Amortización" CssClass="col-10"  />
                        <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG" CancelControlID="Button3" PopupControlID="DivAmortiza" TargetControlID="btnVerTabla">
                        </asp:ModalPopupExtender>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprime" runat="server" CssClass="col-10" Text="Contrato Word" OnClick="cmdImprime_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdpdf" runat="server" CssClass="col-10" Text="Contrato PDF" OnClick="cmdpdf_Click1" />
                    </div>
                    <div class="col-10 caja txt-align-center" id="timprime" runat="server">
                        <strong class="txt-small">En caso de NO seleccionar esta opción, el documento irá directamente a la impresora:
                                                            <br />
                            <br />
                            <asp:CheckBox ID="chkWord" runat="server" Text="Imprimir a Word"
                                Checked="True" />
                        </strong>

                        <br />
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />

                            <strong class="txt-small">Impresora por defecto</strong>

                        </label>

                        <div id="loadPrinters">

                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" class="bg-high-blue col-10" />

                        </div>
                        <div id="installedPrinters" style="visibility: hidden">
                            <label class="txt-small" for="installedPrinterName">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" id="installedPrinterName"></select>
                        </div>

                        <input id="Button5" type="button" style="font-size: 1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="False" />
                    </div>

                </div>
                <div class="col-8 flex flex-wrap">

                    <!--DATOS GENERALES-->
                    <div class="col-5 caja">
                        <div class="col-10 txt-align-center">
                            <asp:Label ID="Label1" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos Generales"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Secuencia: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtSecuencia" runat="server" CssClass="col-2 txt-medium txt-align-center" ForeColor="#000066" Font-Bold="true">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtSecuencia_FilteredTextBoxExtender" runat="server" TargetControlID="txtSecuencia" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Moneda: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="col-1"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoneda0" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>

                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" CssClass="configuracionControles"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Producto: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtProducto" runat="server" ForeColor="#0000CC" AutoPostBack="True" OnSelectedIndexChanged="txtProducto_SelectedIndexChanged" CssClass="col-1" OnTextChanged="txtProducto_TextChanged" ReadOnly="True">1</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtProducto_FilteredTextBoxExtender" runat="server" TargetControlID="txtProducto" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>

                                <asp:DropDownList ID="cmbProducto" runat="server" CssClass="col-8" AutoPostBack="True" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged" Enabled="False"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Ahorro Programado: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="ddlAhorro1" runat="server" AutoPostBack="True" OnTextChanged="ddlAhorro1_TextChanged" CssClass="col-1"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ddlAhorro1_FilteredTextBoxExtender" runat="server" TargetControlID="ddlAhorro1" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>

                                <asp:DropDownList ID="ddlAhorro2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlAhorro2_SelectedIndexChanged" CssClass="col-8">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Transacción: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoTRX" runat="server" ForeColor="#0000CC" CssClass="col-1">1</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCodigoTRX_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodigoTRX" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>

                                <asp:DropDownList ID="cmbCodigoTRX" runat="server" CssClass="configuracionControles"
                                    AutoPostBack="True" OnSelectedIndexChanged="cmbCodigoTRX_SelectedIndexChanged"
                                    Enabled="False">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Concepto: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtConceptoTRX" runat="server" AutoPostBack="True" CssClass="col-1"
                                    OnTextChanged="txtConceptoTRX_TextChanged" ForeColor="#0000CC" ReadOnly="True">1</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtConceptoTRX_FilteredTextBoxExtender" runat="server" TargetControlID="txtConceptoTRX" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>

                                <asp:DropDownList ID="cmbConceptoTRX" runat="server" CssClass="col-8" AutoPostBack="True" OnSelectedIndexChanged="cmbConceptoTRX_SelectedIndexChanged" Enabled="False"></asp:DropDownList>

                                <asp:Label ID="lblConceptoTRX" runat="server" ForeColor="#FF6600" Style="display: none"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Fecha: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-3">
                                <cc1:DatePicker ID="dpFecha" runat="server" CssClass="txt-small" Width="80px" />
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Lbetiquetaestado" runat="server" Text=" ESTADO: " Font-Bold="true" Visible="false"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:Label ID="Lbestado" runat="server" Text="" Visible="false" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblMenMoneda" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <!--DATOS DEL SOCIO-->
                    <div class="col-5 caja">
                        <div class="col-10 txt-align-center">
                            <asp:Label ID="Label9" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big" Text="Datos del Socio"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Socio: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtNumeroCuenta_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" runat="server" TargetControlID="txtNumeroCuenta" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>

                                <asp:TextBox ID="txtCliente" runat="server" AutoPostBack="True" Enabled="false" CssClass="col-6"></asp:TextBox>

                                <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />

                                <asp:ModalPopupExtender ID="ModalPopupExtender1"
                                    runat="server" BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" OkControlID="btnOkay" TargetControlID="btnBuscaSocio"
                                    PopupControlID="Panel1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Cédula: " CssClass="txt-small"></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtId" runat="server" CssClass="col-3" Enabled="false"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtId_FilteredTextBoxExtender" runat="server" TargetControlID="txtId" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                    </div>

                    <!--CUENTAS DE SOCIO-->
                    <div class="col-10 caja" id="ttabla1" runat="server">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label12" runat="server" Text="Cuentas del Socio" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10">
                            <asp:Panel ID="vegrill" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                <asp:GridView ID="grdCuentasSocio" runat="server" Width="100%" GridLines="None"
                                    CssClass="table" HeaderStyle-CssClass="tableHeader tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:BoundField DataField="CUEN_NUMERO_CUENTA" HeaderText="Numero Cuenta" />
                                        <asp:BoundField DataField="CODIGO_PRODUCTO" HeaderText="Numero Producto" />
                                        <asp:BoundField DataField="NOMBRE_PRODUCTO" HeaderText="Producto" />
                                        <asp:BoundField DataField="CUEN_NOMBRE" HeaderText="Nombre" />
                                        <asp:BoundField DataField="CUEN_SALDO_TOTAL" HeaderText="Saldo Total" />
                                        <asp:BoundField DataField="CUEN_SALDO_DISP" HeaderText="Saldo Disp." />

                                        <asp:TemplateField HeaderText="Op.">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlCuentaDC" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCuentaDC_SelectedIndexChanged">
                                                    <asp:ListItem>--</asp:ListItem>
                                                    <asp:ListItem>Debitar</asp:ListItem>
                                                    <asp:ListItem>Acreditar</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </asp:Panel>
                        </div>
                    </div>


                    <!--CONTRATO Y BENEFICIARIO-->
                    <div class="col-10 caja flex flex-wrap" id="ttabla2" runat="server">

                        <!--CONTRATO-->
                        <div class="col-3 caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label13" runat="server" Text="Contrato" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-big"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label14" runat="server" Text="Cuotas:"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtCuotas" runat="server" AutoPostBack="True" OnTextChanged="txtCuotas_TextChanged" CssClass="col-5">12</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtCuotas_FilteredTextBoxExtender" runat="server" TargetControlID="txtCuotas" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label15" runat="server" Text="Período: "></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:DropDownList ID="ddlPeriodo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlPeriodo_SelectedIndexChanged" CssClass="col-10">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label16" runat="server" Text="Aporte per. Mínimo:"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtAporteMin" runat="server" AutoPostBack="True" OnTextChanged="txtAporteMin_TextChanged" CssClass="col-5">0.0</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtAporteMin_FilteredTextBoxExtender" runat="server" TargetControlID="txtAporteMin" FilterType="Numbers, Custom" ValidChars=".">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label17" runat="server" Text="Interés: "></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtInteres" runat="server" AutoPostBack="True" ForeColor="#0000CC" CssClass="col-5" ReadOnly="true">0</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label18" runat="server" Text="Días Primer pago: "></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtDias1Pago" runat="server" AutoPostBack="True" OnTextChanged="txtDias1Pago_TextChanged" CssClass="col-5">0</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtDias1Pago_FilteredTextBoxExtender" runat="server" TargetControlID="txtDias1Pago" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label19" runat="server" Text="Días Atraso: "></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtDiasAtraso" runat="server" AutoPostBack="True" ForeColor="#0000CC" CssClass="col-5" Enabled="false">0</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:Label ID="Label20" runat="server" Text="Fecha Inicial: "></asp:Label>
                                </div>
                                <div class="col-5">
                                    <cc1:DatePicker ID="dpFInicial" runat="server" AutoPostBack="True" Width="80px" OnDateChanged="dpFInicial_DateChanged" CssClass="configuracionControles" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-5">
                                    <asp:CheckBox ID="chkDebito" runat="server" Checked="True" Text="Débito Automático" Width="130px" CssClass="configuracionControles" />
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="lblCodCuentaAho" runat="server" Text="Label"></asp:Label>
                                </div>

                                <div class="col-5">
                                    <asp:Label ID="lblValorDebita" runat="server"  Style="display: none"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="lblCuentaAhorroVista" runat="server" Style="display: none"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="lblCodProdAhoVista" runat="server" Style="display: none"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <!--BENEFICIARIO-->
                        <div class="col-7 caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label21" runat="server" Text="Beneficiarios" CssClass="txt-align-center txt-big" ForeColor="#000066" Font-Bold="true" Visible="false"></asp:Label>
                            </div>

                            <div class="col-10">
                                <asp:Panel ID="Panel2" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija" Visible="false">
                                    <asp:GridView ID="grdBeneficiario" runat="server" CssClass="table" HeaderStyle-CssClass="table table color-white bg-high-blue color-white bg-high-blue"
                                        AutoGenerateColumns="False" CellPadding="4" Width="100%" Visible="false">
                                        <Columns>
                                            <asp:BoundField DataField="RowNumber" HeaderText="N." />
                                            <asp:TemplateField HeaderText="Cédula">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCedulaBene" runat="server" Width="115px"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCedulaBene_FilteredTextBoxExtender" runat="server" TargetControlID="txtCedulaBene" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Apellidos">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtApellidoBene" runat="server" Width="180px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nombres">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNombreBene" runat="server" Width="180px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Parentesco">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtParentesco" runat="server" onblur="NewFila()" Width="120px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>

                </div>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
            <asp:Button ID="Button4" runat="server" Text="Button" Style="display: none" OnClick="Button4_Click" />

            <div id="DivAmortiza" class="modal">
                <div class="modal-container col-6">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>TABLA DE AMORTIZACIÓN</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();" style="color: #000000;">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" ScrollBars="Vertical" Height="300px">
                                <asp:GridView ID="grdAmortiza" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                    <Columns>
                                        <asp:BoundField HeaderText="Cod" DataField="ORDEN_CUOTA" />
                                        <asp:BoundField HeaderText="F. Vencimiento" DataField="FECHA_VENCE" />
                                        <asp:BoundField HeaderText="V. Cuota" DataField="VALOR_CUOTA" />
                                        <asp:BoundField HeaderText="V. Acumulado" DataField="VALOR_ACUMULADO" />
                                        <asp:BoundField HeaderText="Interes" DataField="INTERES" />
                                        <asp:BoundField HeaderText="Seguro" />
                                        <asp:BoundField HeaderText="Total" DataField="TOTAL" />
                                        <asp:BoundField HeaderText="V. Recaudado" />
                                        <asp:BoundField HeaderText="F. Recaudacion" />
                                        <asp:BoundField HeaderText="F. Castigo" DataField="FECHA_VENCE" />
                                        <asp:BoundField HeaderText="Est." DataField="ESTADO" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                        <div class="col-10 flex flex-just-center">
                            <div class="caja col-2" style="display: none">
                                <input id="Button2" value="Imprimir" class="col-10 bg-high-blue" type="button" />
                            </div>
                            <div class="caja col-2" style="display: none">
                                <input id="Button3" value="Volver" class="col-10 bg-high-blue" type="button" />
                            </div>
                            <div class="caja col-2" style="display: none">
                                <asp:Button ID="cmdNuevoRegistro" runat="server" Style="display: none;" OnClick="cmdNuevoRegistro_Click" Text="Nuevo Registro" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="dvBuscaAhorro" class="modal">
                <div class="modal-container col-5">
                    <div class="modal-header" id="Div2">
                        <div>
                            <h2>Ahorros del Socio</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel3();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:UpdatePanel ID="UpdatePanel55" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="Panel3c" runat="server" CssClass="tablaFija" Height="300px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdListaAhorros" runat="server" AutoGenerateColumns="False" EmptyDataText="El socio no tiene ningun ahorro programado..."
                                            OnRowCommand="grdListaAhorros_RowCommand" Width="100%" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                            <Columns>
                                                <asp:BoundField DataField="CODIGO_AHORRO_LP" HeaderText="Codigo Ahorro" />
                                                <asp:BoundField DataField="TRUNC(FECHA_INICIAL)" HeaderText="Fecha Inicial" />
                                                <asp:ButtonField Text="Seleccionar" CommandName="cierra" />

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <input id="btnCancel3" value="Cerrar" type="button" class="botonesFormularios" style="display: none" />
                            <asp:Label ID="lbesp" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupC.aspx?tipo=0&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda0.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="Cancelar1();"  OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    height="400px" width="1000px" scrolling="auto"></iframe>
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

            <div id="pnlConcep1" style="display: none;">
                <iframe id="IframeLICIFONDOS" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdpdf"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

