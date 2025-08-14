<%@ Page Title="Guía de Depósito en Bancos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="GUIASDEPOSITOBANCO.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtDeposito.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= btnBuscar.UniqueID %>", ""); //btnMovGuia
        }

        function Cancelari() {
            document.getElementById('<%= txtDeposito.ClientID %>').value = "";
        }

        function btnOkayi() {
            document.getElementById('<%= txtDeposito.ClientID %>').value = "";
         }

         function CargarDatos() {
             if (document.getElementById('<%=txtDeposito.ClientID %>').value != '')
                 __doPostBack("<%= btnBuscar.UniqueID %>", "");

         }

         var styleToSelect;

         function PrepareNOpenDialogEfectivo() {
             var moneda = "<%= txtMoneda0.Text %>";
             var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:700px"
             // ALTER BELOW LINE - supply correct URL forlistado Child Form
             var MyArgs = window.showModalDialog("ListadoEfectivo.aspx?moneda=" + moneda, "", WinSettings);
             alert(MyArgs)
             if (MyArgs == null) {
                 window.alert("No ha cambiado ningún valor en la ventana de opción");
             }
             else {
                 document.getElementById("<%= txtEfectivo.ClientID %>").value = MyArgs;
             }
         }

         function Calculo(m1, m2, m3) {
             var valor = m1.value;
             m2.value = valor * m3;
             var cadena = "";
             var total = 0;
             var frm = document.getElementById("Form1");
             for (i = 0; i < frm.elements.length; i++) {
                 cadena = frm.elements[i].id;
                 if (cadena.indexOf('Val_') != -1) {
                     i++;
                     if (frm.elements[i].value != "")
                         total += parseFloat(frm.elements[i].value);
                 }
             }
             document.getElementById("TotalTotal").value = total;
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
             document.getElementById('<%=txtTotalEfectivoT.ClientID %>').value = Math.round(totalcol1 * 100) / 100;;
                  }

                  function botonok() {
                      document.getElementById('<%=txtEfectivo.ClientID %>').value = document.getElementById('<%=txtTotalEfectivoT.ClientID %>').value
            CalculoTotal()
        }

        function CalculoTotal() {
            //alert('hola')
            var a1 = 0;
            var a2 = 0;
            if (!isNaN(parseFloat(document.getElementById('<%=txtEfectivo.ClientID %>').value)))
                a1 = parseFloat(document.getElementById('<%=txtEfectivo.ClientID %>').value);
            if (!isNaN(parseFloat(document.getElementById('<%=txtTotalCheques.ClientID %>').value)))
                a2 = parseFloat(document.getElementById('<%=txtTotalCheques.ClientID %>').value);
            document.getElementById('<%=txtTotal.ClientID %>').value = a1 + a2
        }


        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }

        function cancel2() {
            window.parent.document.getElementById('btnCancel2').click();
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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">

                <!--CONTROLES BOTONES-->
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnLimpiar" runat="server" CssClass="col-10" OnClick="btnLimpiar_Click" Text="Nuevo" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabar" runat="server" CssClass="col-10 bg-high-blue" OnClick="cmdGrabar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" Text="Guardar" UseSubmitBehavior="false" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdReimprime" runat="server" CssClass="botonesFormularios" OnClick="cmdReimprime_Click" Text="Reimprimir" />
                    </div>
                    <div class="col-10">
                        <asp:Label ID="lblMensa" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-10 caja txt-align-center">
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                            <strong class="txt-small">Impresora por defecto</strong>
                        </label>
                        <div id="loadPrinters" class="col-10">
                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="col-10 bg-high-blue" />
                        </div>
                        <hr />
                        <asp:CheckBox ID="chkImpD" runat="server" CssClass="txt-align-center" Text="Impresión Directa" />

                        <div id="installedPrinters" class="col-10" style="visibility: hidden">
                            <br />
                            <label for="installedPrinterName" class="txt-small">
                                Seleccione una impresora instalada:</label>
                            <select id="installedPrinterName" name="installedPrinterName">
                            </select>
                        </div>

                        <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                        <div class="popup_Buttons" style="display: none">
                            <input id="btnCanceli" value="Cancel" type="button" />
                            <input id="btnOkayi" value="Cancel" type="button" />
                        </div>
                        <div id="pnGuiaMov" style="display: none;">
                            <iframe id="Iframe1" frameborder="0" height="400px" scrolling="auto" src="BuscarGuia.aspx?tipo=1" width="700px"></iframe>
                        </div>
                        <input id="Hiddeni" type="hidden" />

                    </div>
                    <div class="col-10">
                        <asp:Button ID="btnBuscar" runat="server" OnClick="btnBuscar_Click" Style="display: none" Text="Button" />
                    </div>
                </div>

                <!--DATOS DE LA GUIA Y TOTALES-->
                <div class="col-8 caja flex flex-wrap">

                    <!--DATOS DE LA GUIA DE DEPOSITOS-->
                    <div class="col-5 caja">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label2" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos de la Guía de Depósito"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Depósito #: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDeposito" runat="server" CssClass="col-3" AutoPostBack="True" OnBlur="CargarDatos();" OnTextChanged="txtDeposito_TextChanged"></asp:TextBox>

                                <asp:LinkButton ID="lnkMovGuia" runat="server" CssClass="txt-align-center" Font-Bold="true" Text="Recuperar Guia" ToolTip="Recuperar Guia"></asp:LinkButton>
                                <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCanceli" Drag="True" DynamicServicePath="" Enabled="True" OkControlID="btnOkayi"
                                    OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkay();" PopupControlID="Div1" TargetControlID="lnkMovGuia">
                                </asp:ModalPopupExtender>

                                <div class="popup_Buttons" style="display: none">
                                    <input id="btnOkay_1" value="Done" type="button" />
                                    <input id="btnCancel_1" value="Cancel" type="button" />
                                    <input id="Button2" value="Cancel" type="button" />
                                    <input id="Button3" value="Cancel" type="button" />
                                </div>
                                <div id="Div1" style="display: none;">
                                    <iframe id="Iframe4" frameborder="0" src="GuiasBusqueda.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                </div>
                                <input id="Hidden1" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Moneda: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" CssClass="col-1" OnTextChanged="txtMoneda0_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" FilterType="Numbers" TargetControlID="txtMoneda0">
                                </asp:FilteredTextBoxExtender>
                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-8" OnTextChanged="cmbMoneda_TextChanged">
                                </asp:DropDownList>
                                <asp:Label ID="lblMenMoneda" runat="server" Text=""></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1Fecha" runat="server" Text="Fecha: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <cc1:DatePicker ID="DPFecha" runat="server" AutoPostBack="True" Width="82px" OnDateChanged="dpAhora_DateChanged" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Banco: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtBanco1" runat="server" AutoPostBack="True" CssClass="col-1" OnTextChanged="txtBanco1_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtBanco1_FilteredTextBoxExtender" runat="server" FilterType="Numbers" TargetControlID="txtBanco1">
                                </asp:FilteredTextBoxExtender>
                                <asp:DropDownList ID="ddlBanco" runat="server" AutoPostBack="True" CssClass="col-8" OnSelectedIndexChanged="ddlBanco_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Cuenta Banco #: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCuentaBanco" runat="server" CssClass="col-3" OnTextChanged="txtCuentaBanco_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCuentaBanco_FilteredTextBoxExtender" runat="server" FilterType="Numbers" TargetControlID="txtCuentaBanco">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Cod. Depósito #: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodDep" runat="server" CssClass="col-3">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txtCodDep">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                    </div>

                    <!--TOTALES-->
                    <div class="col-5 caja">
                        <div class="col-10 txt-left">
                            <asp:Label ID="Label8" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1TotEfec" runat="server" Text="Total Efectivo: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtEfectivo" runat="server" AutoPostBack="True" CssClass="col-3 txt-big" ForeColor="#000066" Font-Bold="true">0.00</asp:TextBox>
                                <%--LLAMADA A LOGICA POPUP--%>
                                <asp:Button ID="LinkButton1" runat="server" CssClass="botonesAbrePopUp" OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" Text="..." />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" OkControlID="btnOkay" OnOkScript="botonok()" PopupControlID="DivEfectivo" TargetControlID="LinkButton1">
                                </asp:ModalPopupExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Total Cheques: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTotalCheques" runat="server" AutoPostBack="True" CssClass="col-3 txt-big" ForeColor="#000066" Font-Bold="true">0.00</asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Total General: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTotal" runat="server" AutoPostBack="True" CssClass="col-3 txt-big" ForeColor="#000066" Font-Bold="true">0.00</asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <!--Detalle de Cheques-->
                    <div class="col-10 caja">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label11" runat="server" Text="Detalle de Cheques" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                        </div>

                        <div class="col-10">
                            <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                        </div>

                        <div class="col-10">
                            <asp:Panel ID="vegrill" CssClass="tablaFija" runat="server" Height="200px" ScrollBars="Vertical">
                                <asp:GridView ID="grdCheques" runat="server" AutoGenerateColumns="False"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" Width="100%">
                                    <Columns>
                                        <asp:BoundField HeaderText="# Transacción" DataField="CODIGO_TRANSACCION" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Banco" DataField="NOMBRE" />
                                        <asp:BoundField HeaderText="# Cuenta Cheque" DataField="NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="# Cheque" DataField="NUMERO_CHEQUE" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Valor" DataField="VALOR" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Fecha" DataField="MOVI_FECHA_TRANSA" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="# Cuenta Socio" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Deposita" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="ChkCheque" AutoPostBack="true" runat="server" Style="position: static" OnCheckedChanged="ChkCheque_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>

            <div id="DivEfectivo" class="modal">
                <div class="modal-container col-6">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>Desgloce de Efectivo</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:GridView ID="grdBilletes" runat="server" AutoGenerateColumns="False" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodigo" Enabled="false" runat="server"
                                                Text='<%# Eval("codigo_desglose") %>' Width="53px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' Height="22px" Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="txtCantidad_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidad" FilterType="Numbers">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTotal0" Enabled="false" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                            <asp:Label ID="Label1" runat="server" Text="Total:" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            <asp:TextBox ID="txtTotalEfectivoT" runat="server" CssClass="txt-big txt-align-right col-2" Style="margin-left: 45px" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <input id="btnOkay" value="Aceptar" type="button" class="col-10 bg-high-blue" />
                            </div>
                            <div class="col-2 caja">
                                <input id="btnCancel" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

