<%@ Page Title="Estado de Cuenta" Language="C#" EnableEventValidation="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ESTADOCUENTA.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = "";
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function botonok() {
        }
        function botonok1() {
        }
        function cancel() {
            window.parent.document.getElementById('btnOkay0').click();
        }
        function cancel1() {
            window.parent.document.getElementById('btnOkay1').click();
        }

        function ProperCheckedDate(sender, args) {

        }

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();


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
                    alert("No hay impresoras instaladas");
                }
            }

            function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
                alert("No hay impresoras instaladas.");
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" EnableScriptGlobalization='True' EnableScriptLocalization='True' runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">

                <!--BOTONES-->
                <div class="col-2">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerDetalleCheques" runat="server" Text="Ver Detalle Cheques"
                            OnClick="cmdVerDetalleCheques_Click" CssClass="col-10" />
                        <asp:LinkButton ID="LinkButton1" Style="display: none" runat="server">..</asp:LinkButton>
                        <asp:ModalPopupExtender ID="ModalPopupExtender2" TargetControlID="LinkButton1" OnOkScript="botonok()"
                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel0" OkControlID="btnOkay0" PopupControlID="pnlDetalleCheques" runat="server">
                        </asp:ModalPopupExtender>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerDetalleBloqueo" runat="server" Text="Ver Detalle Bloqueo"
                            OnClick="cmdVerDetalleBloqueo_Click" CssClass="col-10" />
                        <asp:LinkButton ID="LinkButton2" Style="display: none" runat="server">..</asp:LinkButton>
                        <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton2" OnOkScript="botonok1()"
                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" OkControlID="btnOkay1" PopupControlID="pnlDetalleBloqueo" runat="server">
                        </asp:ModalPopupExtender>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprime" runat="server" Text="Estado Cta. TXT" CssClass="col-10" OnClick="cmdImprime_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdEstCuePdf" runat="server" OnClick="cmdEstCuePdf_Click" Text="Estado Cta. PDF" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnRegEstEcono" runat="server" OnClick="btnRegEstEcono_Click" Visible="False" CssClass="col-10" Font-Bold="True" BorderColor="#000066" BorderStyle="Double" />
                    </div>

                    <div class="col-10 caja">
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" class="txt-small" checked="checked" />
                            <strong class="txt-small">Impresora por defecto</strong>
                        </label>

                        <div id="loadPrinters" class="col-10">
                            <input type="button" class="bg-high-blue col-10" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." />
                        </div>

                        <div id="installedPrinters" style="visibility: hidden" class="col-10">
                            <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" id="installedPrinterName"></select>
                        </div>

                        <input id="Button2" type="button" style="font-size: 1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="false" />
                        <asp:CheckBox ID="chkImpD" runat="server" CssClass="col-10" Text="Impresión Directa" />
                    </div>
                </div>

                <!--INGRESO DE DATOS Y DATOS DEL SOCIO-->
                <div class="col-8 flex flex-wrap">

                    <!--INGRESO DE DATOS-->
                    <div class="col-5 caja">
                        <div class="col-10 txt-align-center">
                            <asp:Label ID="Label14" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Moneda: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True"
                                    OnTextChanged="txtMoneda_TextChanged" CssClass="col-1"></asp:TextBox>
                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" CssClass="col-8">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Producto: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True"
                                    OnTextChanged="txtProducto_TextChanged" CssClass="col-1"></asp:TextBox>
                                <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged" CssClass="col-8">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Num. Cuenta: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNumeroCuenta" runat="server" OnBlur="CargarDatos()" CssClass="col-3"></asp:TextBox>
                                <asp:TextBox ID="txtNombreCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                <asp:Button ID="btnBuscaCuenta" runat="server" Text="..." />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="Panel1"
                                    TargetControlID="btnBuscaCuenta">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />
                            </div>
                        </div>

                        <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                            <div class="col-2">
                                <asp:Label ID="Label28" runat="server" Text="Canal"></asp:Label>
                            </div>
                            <div class="col-8">
                                <div id="divCanal" runat="server" class="col-4 caja">
                                    <asp:Label ID="lblCanal" CssClass="col-10 flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoCanal" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblEmail" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblNumeroCelular" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Origen Cuenta: "></asp:Label>
                            </div>
                            <div class="col-8 flex flex-wrap flex-just-center flex-align-content-center">
                                <div class="col-2">
                                    <asp:TextBox ID="txtCodigoSucursal" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                </div>

                                <div class="col-8">
                                    <asp:TextBox ID="txtNombreSucursal" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                                </div>

                                <div class="col-2">
                                    <asp:TextBox ID="txtCodigoAgencia" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                </div>

                                <div class="col-8">
                                    <asp:TextBox ID="txtNombreAgencia" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                                    <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Fecha Inicial: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="col-3"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server"
                                    Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                    TargetControlID="txtFechaInicio">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Fecha Final: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-3"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server"
                                    Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4" OnClientDateSelectionChanged="ProperCheckedDate"
                                    TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image4" runat="server"
                                    ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <asp:Button ID="btnProcesar" runat="server" Text="Procesar" CssClass="col-10" OnClick="btnProcesar_Click" />
                            </div>
                        </div>
                    </div>

                    <!--DATOS DEL SOCIO Y BENEFICIARIO-->
                    <div class="col-5 caja">
                        <div class="col-10 txt-align-center">
                            <asp:Label ID="Label15" runat="server" Text="Datos del Socio y Beneficiario" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Socio: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoSocio" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-7"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Cedula/Ruc: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCedulaSocio" runat="server" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Nombre Cuenta: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtNombreCuenta1" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                            </div>
                        </div>

                        <!--BENEFICIARIO-->
                        <div class="col-10 txt-align-center">
                            <asp:Label ID="Label16" runat="server" Text="Beneficiario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Benef. Cuenta: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtNombreBeneficiario" runat="server" ReadOnly="True" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Cedula/Ruc: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCedulaBeneficiario" runat="server" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Num Libreta: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtNumLibreta" runat="server" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                            </div>

                            <div class="col-8">
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!--MOVIMIENTO DEL SOCIO Y DATOS DE LA CUENTA-->
            <div class="col-10 flex flex-wrap">
                <div class="col-7  caja">

                    <!--MOVIMIENTOS DEL SOCIO-->
                    <div class="col-10 txt-align-left" style="margin-bottom: 5px">
                        <asp:Label ID="Label25" runat="server" Text="Movimientos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div style="overflow: auto; width: 100%; height: 200px; margin-bottom: 5px" class="tablaFija">
                        <asp:Panel ID="Panel2" runat="server">
                                <asp:DataList ID="dtLstTransaccion" runat="server" CssClass="table col-10" style="border-collapse: inherit;"
                                    OnItemDataBound="dtLstTransaccion_ItemDataBound">
                                    <HeaderTemplate>

                                        <tr>
                                            <td class="table-header color-white bg-high-blue color-white bg-high-blue"></td>
                                            <td colspan="5" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label1" runat="server" Text="TRANSACCION" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="2" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label11" runat="server" Text="INGRESOS" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="2" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label12" runat="server" Text="EGRESOS" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="2" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label13" runat="server" Text="TOTALES" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="3" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue"></td>
                                        </tr>
                                        <tr class="tableHeader">
                                            <td align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="lblFecha" runat="server" Text="Fecha Tran" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="2" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="lblTran" runat="server" Text="Transaccion" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="2" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="lblConcepto" runat="server" Text="Concepto" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label2" runat="server" Text="Transacción" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td  align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label3" runat="server" Text="Efect. Ing." CssClass="color-white"></asp:Label>
                                            </td>
                                            <td  align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label4" runat="server" Text="Cheq. Ing." CssClass="color-white"></asp:Label>
                                            </td>
                                            <td  align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label5" runat="server" Text="Efect. Egr." CssClass="color-white"></asp:Label>
                                            </td>
                                            <td  align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label6" runat="server" Text="Cheq. Egr." CssClass="color-white"></asp:Label>
                                            </td>
                                            <td  align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label7" runat="server" Text="Total" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td  align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label8" runat="server" Text="Saldo" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label9" runat="server" Text="Observaciones" CssClass="color-white"></asp:Label>
                                            </td>
                                            <td colspan="2" align="center" class="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <asp:Label ID="Label10" runat="server" Text="Auditoria" CssClass="color-white"></asp:Label>
                                            </td>
                                        </tr>

                                    </HeaderTemplate>
                                    <ItemTemplate>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblFecha" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_TRANSA")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblIdTran" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_TRANSACCION")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTran" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "TRANSACCION")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblIdConcepto" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CONCEPTO")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblConcepto" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "CONCEPTO")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTransaccion" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "ABREVIADO")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEfecIng" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "EFECTIVO_INGRESO")%> '></asp:Label>
                                            </td>
                                            <td >
                                                <asp:Label ID="lblCheqIng" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "CHEQUE_INGRESO")%> '></asp:Label>
                                            </td>
                                            <td >
                                                <asp:Label ID="lblEfecEgr" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "EFECTIVO_EGRESO")%> '></asp:Label>
                                            </td>
                                            <td >
                                                <asp:Label ID="lblCheqEgr" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "CHEQUE_EGRESO")%> '></asp:Label>
                                            </td>
                                            <td >
                                                <asp:Label ID="lblTotal" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "TOTAL")%> '></asp:Label>
                                            </td>
                                            <td >
                                                <asp:Label ID="lblSaldo" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "SALDO")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblObservaciones" runat="server"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Image ID="ImageButtonDetTarjeta" runat="server" ImageUrl="~/Images/find.png"
                                                    Width="18px" Style="cursor: pointer;" />
                                                <asp:PopupControlExtender ID="PopupTarjeta" runat="server"
                                                    DynamicServiceMethod="GetDynamicContentTarjeta"
                                                    DynamicContextKey='<%#Eval("REFERENCIA") + "$" + Eval("ESTABLECIMIENTO") + "$"%>'
                                                    TargetControlID="ImageButtonDetTarjeta"
                                                    Position="Right"
                                                    DynamicControlID="detallesgridPanel2"
                                                    PopupControlID="detallesgridPanel2">
                                                </asp:PopupControlExtender>
                                            </td>
                                            <td>
                                                <asp:Image ID="ImageButtonDetalles" runat="server" ImageUrl="~/Images/find.png"
                                                    Width="18px" Style="cursor: pointer;" />
                                                <asp:PopupControlExtender ID="PopupDetalles" runat="server"
                                                    DynamicServiceMethod="GetDynamicContent"
                                                    DynamicContextKey='<%#Eval("FECHA_SISTEMA") + "$" + Eval("USUARIO") + "$" + Eval("TERMINAL") + "$" + Eval("AGENCIA_ELAB_TRANSA") + "$"%>'
                                                    TargetControlID="ImageButtonDetalles"
                                                    Position="Right"
                                                    DynamicControlID="detallesgridPanel"
                                                    PopupControlID="detallesgridPanel">
                                                </asp:PopupControlExtender>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:DataList>
                        </asp:Panel>
                    </div>

                    <!--TOTALES-->
                    <asp:Panel ID="Panel3" runat="server">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label18" runat="server" CssClass="txt-medium" Text="Totales" Font-Bold="true" ForeColor="#000066"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap caja flex-align-items-center flex-just-s-between flex-just-center">
                            <div class="txt-align-center">
                                <asp:Label ID="Label21" runat="server" Text="Efectivo Ingresos" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotEfecIngresos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                            </div>
                            <div class="txt-align-center">
                                <asp:Label ID="Label22" runat="server" Text="Cheque Ingresos" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotCheqIngresos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                            </div>
                            <div class="txt-align-center">
                                <asp:Label ID="Label23" runat="server" Text="Efectivo Egresos" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotEfecEgresos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                            </div>
                            <div class="txt-align-center">
                                <asp:Label ID="Label24" runat="server" Text="Cheque Egresos" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotCheqEgresos" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </div>

                <!--DATOS DE LA CUENTA-->
                <div class="col-3 caja">
                    <div class="col-10 txt-align-center">
                        <asp:Label ID="Label20" runat="server" Text="Datos de la Cuenta" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label17" runat="server" Text="DISPONIBLE: " Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtDisponible" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label13" runat="server" Text="BLOQUEADO: " Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtBloqueado" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label18SalDoTot" runat="server" Text="SALDO TOTAL: " Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtSaldoTotal" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label18EstCuen" runat="server" Text="ESTADO CUENTA: " Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtCodigoEstado" runat="server" ReadOnly="True" CssClass="col-2 txt-medium" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                            <asp:TextBox ID="txtNombreEstado" runat="server" CssClass="col-7 txt-medium" Font-Bold="true" ForeColor="#000066" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label19" runat="server" Text="SALDO INICIAL: " Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtTotalInicial" runat="server" CssClass="col-5" Font-Bold="true" ForeColor="#000066" ReadOnly="True" Font-Size="Large"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none;" />

            <asp:Panel ID="detallesgridPanel" runat="server"
                Style="display: none; background-color: #FFFFCC; font-size: 11px; border: solid 1px Black;">
            </asp:Panel>

            <asp:Panel ID="detallesgridPanel2" runat="server"
                Style="display: none; background-color: #FFFFCC; font-size: 11px; border: solid 1px Black;">
            </asp:Panel>

            <asp:Panel ID="pnlDetalleCheques" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="" class="modal-container col-5">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>Detalle de Cheques</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-just-s-between">
                                    <div>
                                        <asp:RadioButton ID="optTodos" runat="server" CssClass="txt-small" Text="Todos" AutoPostBack="True" GroupName="g" OnCheckedChanged="optTodos_CheckedChanged" />
                                    </div>

                                    <div>
                                        <asp:RadioButton ID="optPendientes" runat="server" CssClass="txt-small" Text="Pendientes" AutoPostBack="True" Checked="True" OnCheckedChanged="optPendientes_CheckedChanged" GroupName="g" />
                                    </div>

                                    <div>
                                        <asp:RadioButton ID="optEfectivizados" runat="server" CssClass="txt-small" Text="Efectivizados" AutoPostBack="True" GroupName="g" OnCheckedChanged="optEfectivizados_CheckedChanged" />
                                    </div>
                                </div>

                                <div class="col-10">
                                    <div style="overflow: auto; width: 100%; height: 150px" class="tablaFija">
                                        <asp:GridView ID="grdDetalleCheques" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table"
                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                            EmptyDataText="No existe detalle de cheques...">
                                            <Columns>
                                                <asp:BoundField DataField="codigo_movimiento" HeaderText="C.Mov" />
                                                <asp:BoundField DataField="Banco" HeaderText="Banco" />
                                                <asp:BoundField DataField="numero_cuenta" HeaderText="Cuenta Banco" />
                                                <asp:BoundField DataField="numero_cheque" HeaderText="Num. Cheque" />
                                                <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                <asp:BoundField DataField="cheq_fecha_efec" HeaderText="Fec. Efect." />
                                                <asp:BoundField DataField="estado" HeaderText="E" />
                                                <asp:BoundField DataField="nombre_sucursal" HeaderText="Agencia" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 txt-align-right">
                                    <asp:Label ID="Label26" runat="server" Text="Total Valor Cheque: " CssClass="txt-medium" ForeColor="#333399" Font-Bold="true"></asp:Label>

                                    <asp:Label ID="lblTotalDetCheq" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="col-10" style="display: none">
                            <input id="btnOkay0" value="Aceptar" type="button" class="botonesFormularios" />
                            <input id="btnCancel0" style="display: none" value="Cancelar" type="button" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlDetalleBloqueo" runat="server" CssClass="modal">
                <div id="DivCheques" class="modal-container col-5">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Detalle de Bloqueos</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <div style="overflow: auto; width: 100%; height: 150px" class="tablaFija">
                                <asp:GridView ID="grdBloqueos" runat="server" ShowFooter="True"
                                    AutoGenerateColumns="False" Width="100%" EmptyDataText="No existe detalle de bloqueos..."
                                    CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                    <Columns>
                                        <asp:BoundField DataField="codigo_bloqueo" HeaderText="Codigo">
                                            <ItemStyle Width="50px" Wrap="false" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="descripcion_bloqueo"
                                            HeaderText="Descripcion Bloqueo">
                                            <ItemStyle Width="250px" Wrap="False" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="fecha_inicio_bloqueo" HeaderText="Fec. Ini." />
                                        <asp:BoundField DataField="fecha_fin_bloqueo" HeaderText="Fec. Fin." />
                                        <asp:BoundField DataField="valor_bloqueo" HeaderText="Valor Bloqueo" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 txt-align-right">
                            <asp:Label ID="Label27" runat="server" Text="Total Valor Bloqueado: " CssClass="txt-medium" Font-Bold="true" ForeColor="#333399"></asp:Label>

                            <asp:Label ID="lblValorBloqueo" CssClass="txt-medium" runat="server" Font-Bold="true" ForeColor="#000066"></asp:Label>
                        </div>

                        <div class="col-10" style="display: none">
                            <input id="btnOkay1" value="Aceptar" type="button" class="botonesFormularios" />
                            <input id="btnCancel1" style="display: none" value="Cancelar" type="button" />
                        </div>

                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImprime" />
            <asp:PostBackTrigger ControlID="cmdEstCuePdf" />
        </Triggers>

    </asp:UpdatePanel>
</asp:Content>

