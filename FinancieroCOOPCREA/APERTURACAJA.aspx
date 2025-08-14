<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="aperturaCaja.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>


<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>


    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumAper.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNumAper.ClientID %>').value = "";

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
                //retvalA.value = MyArgs[0].toString();
                //retvalB.value = MyArgs[1].toString();
                //retvalC.value = MyArgs[2].toString();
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

            //            total = total * 100;
            //            total = Math.floor(total);
            //            total = total / 100;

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
                            totalcol1 += parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);
                            col3.childNodes[j].value = parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value);

                            col3.childNodes[j].value = col3.childNodes[j].value * 100;
                            col3.childNodes[j].value = Math.floor(col3.childNodes[j].value);
                            col3.childNodes[j].value = col3.childNodes[j].value / 100;
                        }
                        else
                            col3.childNodes[j].value = "";
                    }
                }
            }
            //            totalcol1 = totalcol1 * 100;
            //            totalcol1 = Math.floor(totalcol1);
            //            totalcol1 = totalcol1 / 100;
            totalcol1 = totalcol1.toFixed(2);
            document.getElementById('<%=txtTotalEfectivoT.ClientID %>').value = totalcol1;
        }



        function botonok() {

            document.getElementById('<%=txtEfectivo.ClientID %>').value = document.getElementById('<%=txtTotalEfectivoT.ClientID %>').value
            CalculoTotal()
        }

        function botonok1() {
            document.getElementById('<%=txtCheques.ClientID %>').value = document.getElementById('<%=txtTotalCheques.ClientID %>').value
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

        //reportes

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

        function printContent(div_id) {
            var DocumentContainer = document.getElementById(div_id);
            var html = '<html><head>' +
            //'<link href="css/template.css" rel="stylesheet" type="text/css" />' +
                '</head><body style="background:#ffffff;">' +
                DocumentContainer.innerHTML +
                '</body></html>';
            var WindowObject = window.open("", "PrintWindow", "width=400,height=360,top=50,left=50,toolbars=no,scrollbars=yes,status=no,resizable=yes");
            WindowObject.document.writeln(html);
            WindowObject.document.close();
            WindowObject.focus();
            WindowObject.print();
            WindowObject.close();
            //            document.getElementById('print_link').style.display = 'block';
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

    </script>





</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>


            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10">
                <asp:Label ID="lblMenMoneda" runat="server" ForeColor="#FF6600"></asp:Label>
                <br />
                <asp:Label ID="lblmensaCheques" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lblmensaje" runat="server"></asp:Label>
            </div>
            <div class="col-10 flex flex-just-center">
                <div class="col-4">
                    <fieldset>
                        <legend>APERTURA DE CAJA</legend>
                        <div class="col-10 flex flex-just-center caja">
                            <div class="col-7 txt-align-center">
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Label ID="Label2" runat="server" Text="Fecha: "></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtFecha" runat="server" Width="155px" BackColor="#FFFF66" ForeColor="#0000CC" Font-Bold="true" ReadOnly="True" CssClass="configuracionControles"> </asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Label ID="Label3" runat="server" Text="Número de Apertura: "></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtNumAper" runat="server" Width="155px" Font-Bold="true" CssClass="configuracionControles" BackColor="#FFFF66" ForeColor="#0000CC"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Label ID="Label4" runat="server" Text="Moneda: "></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtMoneda0" runat="server" Width="45px" AutoPostBack="True" TabIndex="5" OnTextChanged="txtMoneda0_TextChanged" CssClass="configuracionControles"> </asp:TextBox>
                                        <asp:DropDownList ID="cmbMoneda" runat="server" Width="130px" AutoPostBack="True" TabIndex="5" OnTextChanged="cmbMoneda_TextChanged" CssClass="configuracionControles">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Label ID="Label5" runat="server" Text="Valor Efectivo: "></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtEfectivo" runat="server" ReadOnly="True" CssClass="configuracionControles">0.00</asp:TextBox>
                                        <asp:Button ID="LinkButton1" CssClass="botonesAbrePopUp" Text="..." runat="server" OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel"
                                            OkControlID="btnOkay"
                                            PopupControlID="DivEfectivo"
                                            TargetControlID="LinkButton1"
                                            OnOkScript="botonok()">
                                        </asp:ModalPopupExtender>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Label ID="Label6" runat="server" Text="Cheque: "></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtCheques" runat="server" ReadOnly="True" CssClass="configuracionControles">0.00</asp:TextBox>
                                        <asp:Button ID="LinkButton2" CssClass="botonesAbrePopUp" Text="..." runat="server" OnClientClick="document.getElementById('DivCheques').style.visibility = 'visible'" />
                                        <asp:ModalPopupExtender ID="ModalPopupExtender2"
                                            runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel1"
                                            OkControlID="btnOkay1"
                                            OnOkScript="botonok1()"
                                            PopupControlID="DivCheques"
                                            TargetControlID="LinkButton2">
                                        </asp:ModalPopupExtender>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Label ID="Label7" runat="server" Text="TOTAL: "></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txtTotal" runat="server" OnTextChanged="txtTotal_TextChanged" CssClass="configuracionControles">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div class="caja">
                                        <asp:Button ID="cmdAceptar"
                                            runat="server"
                                            Text="Aperturar" OnClientClick="this.disabled = true" UseSubmitBehavior="false"
                                            OnClick="cmdAceptar_Click"
                                            CssClass="bg-high-blue col-10" />
                                    </div>
                                    <div class="caja">
                                        <asp:Button ID="cmdBusca" runat="server" Text="Buscar" CssClass="col-10" />

                                        <asp:ModalPopupExtender ID="cmdBusca_ModalPopupExtender"
                                            runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel9"
                                            OkControlID="btnOkay9"
                                            PopupControlID="Panel1"
                                            OnOkScript="NewExpanseOkay();"
                                            TargetControlID="cmdBusca">
                                        </asp:ModalPopupExtender>
                                    </div>
                                    <div class="caja">
                                        <asp:Button ID="cmdReimprimir" runat="server" Text="Reimprimir" CssClass="col-10" OnClick="cmdReimprimir_Click" />
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between">
                                    <div>
                                        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />
                                        <input id="Hidden1" type="hidden" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-center caja">
                            <label class="checkbox">
                                <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                <strong>Impresora por defecto</strong>
                            </label>
                            <div id="loadPrinters">

                                <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />

                                <br />
                            </div>

                            <div id="installedPrinters" style="visibility: hidden">
                                <br />
                                <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                <select name="installedPrinterName" id="installedPrinterName"></select>
                            </div>

                            <br />
                            <br />
                            <input id="Button2" type="button" style="font-size: 1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="false" />
                        </div>

                    </fieldset>
                </div>
            </div>

            <div id="DivCheques" class="modal">
                <div class="modal-container col-8">
                    <div class="modal-header" id="Div2">
                        <div>
                            <h2>Desgloce de Cheques</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="modal-close fa fa-times-circle color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2">
                                <div class="col-10 flex flex-just-center">
                                    <div>
                                        <asp:Label ID="lbTotal" runat="server" Text="Total:" ForeColor="#000000" Font-Bold="true" Font-Size="12px" CssClass="etiquetaFormulario"></asp:Label>

                                        <asp:TextBox ID="txtTotalCheques" runat="server" CssClass="col-5 txt-align-right" ForeColor="#000066" Font-Bold="true" Font-Size="14px" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center">
                                    <div class="caja">
                                        <input id="btnOkay1" value="Aceptar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                    <div class="caja" style="display: none">
                                        <input id="btnCancel1" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8">
                                <div class="col-10 flex">
                                    <div class="col-10" style="overflow: scroll; height: 500px">
                                        <asp:GridView ID="grdChequesD"
                                            runat="server"
                                            AutoGenerateColumns="False"
                                            GridLines="None" Width="100%"
                                            CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                            <RowStyle CssClass="fila" />
                                            <AlternatingRowStyle CssClass="filaAlterna" />
                                            <Columns>
                                                <asp:BoundField HeaderText="Efec" DataField="PECH_CODIGO" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="Bco" DataField="CODIGO_BANCO" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="Nombre del Banco" DataField="BANCO" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="Nro. Cheque" DataField="NUMERO_CHEQUE" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="Nro. Cuenta" DataField="NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="Valor" DataField="VALOR" ItemStyle-HorizontalAlign="Center" />
                                                <asp:TemplateField HeaderText="" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ChkCheque"
                                                            AutoPostBack="true"
                                                            runat="server"
                                                            OnCheckedChanged="ChkCheque_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="pieTabla" />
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

            <div id="DivEfectivo" class="modal">
                <div class="modal-container col-8">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>Desgloce de Efectivo</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="modal-close fa fa-times-circle color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2">
                                <div class="col-10 txt-align-center">
                                    <div>
                                        <asp:Label ID="Label1" runat="server" Text="Total:" ForeColor="#000000" Font-Bold="true" Font-Size="12px" CssClass="etiquetaFormulario"></asp:Label>
                                        <asp:TextBox ID="txtTotalEfectivoT" CssClass="txt-align-right col-5" ForeColor="#000066" Font-Bold="true" Font-Size="14px" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center">
                                    <div class="caja">
                                        <input id="btnOkay" value="Aceptar" type="button" class="col-10 bg-high-blue" />

                                    </div>
                                    <div class="caja" style="display: none">
                                        <input id="btnCancel" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8">
                                <div>
                                    <asp:GridView ID="grdBilletes"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        Width="100%" Font-Size="13pt" CssClass="table"
                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <RowStyle CssClass="fila" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCodigo" Enabled="false" runat="server"
                                                        Text='<%# Eval("codigo_desglose") %>' Width="53px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="denominacion" HeaderText="Denominación" ItemStyle-HorizontalAlign="Center" />
                                            <asp:TemplateField HeaderText="Valor" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="cantidad" HeaderText="Cantidad" Visible="false" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="total" HeaderText="Total" Visible="false" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="orden" HeaderText="Orden" Visible="false" ItemStyle-HorizontalAlign="Center" />
                                            <asp:TemplateField HeaderText="Cantidad" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCantidad_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidad" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTotal0" Enabled="false" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="pieTabla" />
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

            <div id="Panel1" style="display: none;">

                <iframe id="Iframe1"
                    frameborder="0"
                    src="BuscaAperturas.aspx?moneda=<%= txtMoneda0.Text %>"
                    height="400px"
                    width="700px"
                    scrolling="auto"></iframe>

            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay9" value="Done" type="button" />
                <input id="btnCancel9" value="Cancel" type="button" />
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
                <iframe id="Iframe3" frameborder="0" runat="server"
                    style="height: 600px; width: 800px;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


