<%@ Page Title="Liquidación de Cuentas" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="LIQUIDACIONDECUENTAS.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>


    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function cancel() {
            window.parent.document.getElementById('btnOkay1').click();
        }
        function cancel1() {
            window.parent.document.getElementById('btnOkpnlBuscar').click();
        }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtSocio.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtSocio.ClientID %>').value = "";
             __doPostBack("<%= Button1.UniqueID %>", "");
         }
         function concatenar(valor) {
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
                             totalcol1 += Math.round((parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;
                             col3.childNodes[j].value = Math.round((parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;
                         }
                         else
                             col3.childNodes[j].value = "";
                     }
                 }
             }
             var vPagar = Math.round((parseFloat(document.getElementById('<%=txtPagarTotal.ClientID %>').value)) * 100) / 100;
             totalcol1 = Math.round(totalcol1 * 100) / 100;
             if (totalcol1 > vPagar) {
                 for (i = 0; i < grid.rows.length; i++) {
                     col1 = grid.rows[i].cells[2];
                     col2 = grid.rows[i].cells[3];
                     col3 = grid.rows[i].cells[4];
                     for (j = 0; j < col1.childNodes.length; j++) {
                         if (col1.childNodes[j].type == "text") {
                             if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value != "" && col1.childNodes[j].value == valor) {
                                 totalcol1 -= Math.round((parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;
                                 col3.childNodes[j].value = "";
                                 col2.childNodes[j].value = "";
                             }
                         }
                     }
                 }
             }
             document.getElementById('<%=TotalTotal.ClientID %>').value = Math.round(totalcol1 * 100) / 100;
             document.getElementById('<%=txtSaldo.ClientID %>').value = Math.round((vPagar - totalcol1) * 100) / 100;
             document.getElementById('<%=txtDesglose.ClientID %>').value = Math.round(totalcol1 * 100) / 100;
             document.getElementById('<%=txtLiquidacion.ClientID %>').value = Math.round(totalcol1 * 100) / 100;
         }

         function botonok() {
             CalculoTotal()
         }
         function CalculoTotal() {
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
                 alert("No encuentro la impresora.");
             }
         }

         function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
             alert("No encuentro la impresora.");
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

        function NuevaPestanaBloqDesbloqTC(codigoSocio) {
            window.open('TarjetasCredito/TCBloqueoDesbloqueo.aspx?modulo=LC&codigoSocio=' + (codigoSocio), '_ blank');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <div class="col-10 flex flex-wrap">

                <!--DATOS DEL SOCIO-->
                <div class="col-4 caja flex flex-wrap flex-align-items-center">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label1Et" runat="server" Text="Liquidación de Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label1CL" runat="server" Text="Código Liquidacion:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtCodigoLiquidacion" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                            <asp:Label ID="lblCodLiquidacion" runat="server" Text="Label" Visible="False"></asp:Label>
                        </div>

                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Fecha de Liquidación:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtFechaLiquidacion" runat="server" ReadOnly="True" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label1CS" runat="server" Text="Código Socio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtSocio" runat="server" OnBlur="CargarDatos()" TabIndex="1" CssClass="col-2"></asp:TextBox>

                            <asp:TextBox ID="txtNombreSocio" runat="server" Enabled="False" CssClass="col-6"></asp:TextBox>

                            <asp:Button ID="lnkSocio" CssClass="botonesAbrePopUp" Text="..." runat="server" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1"
                                TargetControlID="lnkSocio">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblTieneLicitud" runat="server"></asp:Label>
                        <asp:Label ID="lblNumeroLicitud" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoProLicitud" runat="server"></asp:Label>
                        <asp:Label ID="lblCuentaLicitud" runat="server"></asp:Label>
                        <asp:Label ID="lblValorLicitud" runat="server"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Identificación:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNumeroID" runat="server" Enabled="False" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px; display: none">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Moneda:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="lstMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="lstMoneda_SelectedIndexChanged" CssClass="col-6"></asp:DropDownList>
                        </div>
                    </div>
                </div>

                <!--CUENTAS DELSOCIO-->
                <div class="col-6 caja flex flex-wrap flex-align-items-center">
                    <asp:Panel ID="Panel2" runat="server" CssClass="col-10">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label5" runat="server" Text="Cuentas del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 tablaFija" style="overflow-y: scroll; height: 100px">
                            <asp:GridView ID="grdCuentas" runat="server" AutoGenerateColumns="False"
                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" Width="100%">
                                <Columns>
                                    <asp:BoundField DataField="codigo_producto" HeaderText="Producto"
                                        Visible="False" />
                                    <asp:BoundField DataField="nombre_producto" HeaderText="Producto" />
                                    <asp:BoundField DataField="cuen_nombre" HeaderText="Nombre" />
                                    <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="Num. Cuenta" />
                                    <asp:BoundField DataField="cuen_saldo_disp" HeaderText="Saldo Act." />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <asp:Panel ID="Panel3" runat="server" CssClass="col-10 flex flex-wrap">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-5">

                            <!--CREDITO PENDIENTE-->
                            <div class="col-10 caja">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label6" runat="server" Text="Cuentas a Credito Pendiente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10">
                                    <div class="col-10 tablaFija" style="overflow-y: scroll; height: 143px">
                                        <asp:GridView ID="grdNoLiquidar" runat="server" AutoGenerateColumns="False" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            CssClass="table">
                                            <Columns>
                                                <asp:BoundField DataField="codigo_producto" HeaderText="Cod Producto"
                                                    Visible="False" />
                                                <asp:BoundField DataField="nombre_producto" HeaderText="Descripcion" />
                                                <asp:BoundField DataField="cuen_nombre" HeaderText="Cuenta" />
                                                <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="Num. Cuenta" />
                                                <asp:BoundField DataField="cuen_saldo_total" HeaderText="Saldo Total" />
                                                <asp:BoundField DataField="cuen_saldo_bloqueado" HeaderText="Saldo Bloq" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <!--CUENTAS A LIQUIDAR-->
                            <div class="col-10 caja">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label7" runat="server" Text="Cuentas que pueden estar disponibles para liquidar" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-end">
                                    <asp:Label ID="lblLiquidaCuentas" Visible="false" runat="server"></asp:Label>
                                    <asp:CheckBox ID="chkLiquidarTodasCuentas" CssClass="txt-small" style="margin-right:25px" OnCheckedChanged="chkLiquidarTodasCuentas_CheckedChanged" AutoPostBack="true" Text="Liquidar todas las cuentas" TextAlign="Left" runat="server" />
                                </div>

                                <div class="col-10">
                                    <div class="col-10 tablaFija" style="overflow-y: scroll; height: 138px">
                                        <asp:GridView ID="grdLiquidar" runat="server" AutoGenerateColumns="False" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table">
                                            <Columns>
                                                <asp:BoundField DataField="codigo_producto" HeaderText="Cod Prod"
                                                    Visible="False" />
                                                <asp:BoundField DataField="nombre_producto" HeaderText="Descripción" />
                                                <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="Num. Cuenta" />
                                                <asp:BoundField DataField="cuen_saldo_total" HeaderText="Saldo Cuenta" />
                                                <asp:BoundField DataField="provision" HeaderText="Interes" />
                                                <asp:BoundField DataField="total" HeaderText="Total Cuenta" />
                                                <asp:BoundField DataField="descripcion_estado_cuenta" HeaderText="Estado Cuenta" ControlStyle-Font-Bold="true" />
                                                <asp:BoundField DataField="codigo_estado" HeaderText="Estado" ControlStyle-Font-Bold="true" />
                                                <asp:TemplateField HeaderText="OP">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True"
                                                            OnCheckedChanged="CheckBox1_CheckedChanged" />
                                                        <asp:TextBox ID="txtCodigoProducto" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "codigo_producto")%> ' Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtNumeroCuenta" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "cuen_numero_cuenta")%> ' Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtTotal" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "total")%> ' Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtNombreCuenta" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "nombre_producto")%> ' Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtSaldo" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "cuen_saldo_total")%> ' Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtProvision" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "provision")%> ' Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="txtEstado" runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "codigo_estado")%> ' Visible="False"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-5 flex flex-wrap">
                            <div class="col-8 caja">
                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="Label8" runat="server" Text="Datos Adicionales a la Liquidación" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label9" runat="server" Text="Total de la Cuenta:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTotal" runat="server" CssClass="col-3 txt-medium">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label10" runat="server" Text="Motivo de la Devolución:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtMotivoDevolucion" runat="server" Height="40px" Wrap="False" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Valor Deducción:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtValorDevolucion" runat="server" CssClass="col-3">0</asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtValorDevolucion_FilteredTextBoxExtender" TargetControlID="txtValorDevolucion"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                        </asp:FilteredTextBoxExtender>
                                        <asp:Button ID="btnEfectivo" runat="server" Text="..." OnClick="btnEfectivo_Click" />
                                        <asp:LinkButton ID="LinkButton1" Style="display: none" runat="server">......</asp:LinkButton>
                                        <asp:ModalPopupExtender ID="ModalPopupExtender2" TargetControlID="LinkButton1" OnOkScript="botonok()"
                                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" OkControlID="btnOkay1"
                                            PopupControlID="pnlEfectivo" runat="server">
                                        </asp:ModalPopupExtender>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label12" runat="server" Text="Total de Desglose:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtDesglose" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label13" runat="server" Text="Total Liquidación:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtLiquidacion" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label1" runat="server" Text="Motivo Salida:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodMotivoSalida" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddMotivoSalida" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddMotivoSalida_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label14" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtObservacion" runat="server" Height="64px" TextMode="MultiLine" Wrap="False" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-wrap">
                                    <div class="col-3">
                                        <label class="checkbox">
                                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                            <strong class="txt-x-small">Impresora por defecto</strong>
                                        </label>
                                    </div>
                                    <div class="col-2">
                                        <div id="loadPrinters">
                                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="txt-x-small col-10" />
                                        </div>
                                    </div>
                                    <div id="installedPrinters" style="visibility: hidden" class="col-5 flex flex-wrap">
                                        <div class="col-5">
                                            <label for="installedPrinterName" class="txt-x-small">Seleccione una impresora:</label>
                                        </div>
                                        <div class="col-5">
                                            <select id="installedPrinterName" name="installedPrinterName" class="col-10 txt-x-small"></select>
                                        </div>
                                    </div>

                                    <div class="col-2" style="display: none">
                                        <input id="Button2" type="button" style="font-size: 1px; width: 1px;" class="col-10 txt-x-small"
                                            runat="server"
                                            value="Imprime Bloque de texto..." visible="false" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-2 caja">
                                <!--OPCIONES BOTONES-->
                                <div class="col-10">
                                    <asp:Panel ID="Panel4" CssClass="flex flex-wrap col-10" runat="server">
                                        <div class="col-10 caja">
                                            <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" CssClass="col-10" Text="Nuevo" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true" UseSubmitBehavior="false" Text="Grabar" />
                                        </div>
                                    </asp:Panel>

                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdBuscarLiquidacion" runat="server" Text="Buscar" CssClass="col-10" OnClick="cmdBuscarLiquidacion_Click" />
                                    </div>

                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdReimprimir" runat="server" Text="ReImprimir" CssClass="col-10" OnClick="cmdReimprimir_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Panel ID="pnlEfectivo" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="" class="modal-container col-6">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>Desgloce de Efectivo</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:GridView ID="grdBilletes" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdBilletes_RowDataBound"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table" Width="100%">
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
                                            <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' CssClass="configuracionControles" Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCantidad" runat="server" CssClass="configuracionControles"></asp:TextBox>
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

                        <div class="col-10 caja flex flex-wrap flex-just-center">
                            <div class="col-2">
                                <asp:Label ID="Label15" runat="server" Text="Total a Pagar"></asp:Label>
                                <br />
                                <asp:TextBox ID="TotalTotal" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label16" runat="server" Text="El Valor a Pagar"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtPagarTotal" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label17" runat="server" Text="Saldo"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtSaldo" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-2 caja">
                                <input id="btnOkay1" value="Aceptar" type="button" class="col-10 bg-high-blue" />
                            </div>
                            <div class="col-2 caja">
                                <input id="btnCancel1" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-4">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Busqueda de Cession</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                        </div>
                    </div>

                    <div class="modal-content">
                        <asp:GridView ID="grdBusqueda" runat="server" Width="100%" GridLines="None" AutoGenerateColumns="False"
                            OnRowCommand="grdBusqueda_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            CssClass="table">
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCodigoLiquidacionB" ReadOnly="true" Text='<%# Eval("codigo_liquidacion") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigo_liquidacion" HeaderText="Cod. Liqui." />
                                <asp:BoundField DataField="fecha_liquidacion" HeaderText="Fec. Lqui." />
                                <asp:BoundField DataField="total_liquidacion" HeaderText="Total Liquidación" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>

                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <input id="btnOkpnlBuscar" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none; height: 26px" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

