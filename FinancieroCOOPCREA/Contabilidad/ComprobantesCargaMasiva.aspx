<%@ Page Language="C#" Title="Carga Masiva de Comprobantes por Sucursal" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ComprobantesCargaMasiva.aspx.cs" Inherits="Contabilidad_ComprobantesCargaMasiva" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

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


        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%: txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%: txtNumCuentaPlan.ClientID %>').value = "";
              __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
          }
          function NewExpanseOkay1() {
              document.getElementById('<%: txtNumComprobantes.ClientID %>').value = window.parent.document.getElementById('Hidden2').value;
            if (document.getElementById('<%: txtNumComprobantes.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarComprobantes.UniqueID %>", "");
        }
        function Cancelar1() {
            document.getElementById('<%: txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%: cmdCargarCuenta.UniqueID %>", "");
        }
        function NewExpanseOkay2() {
        }
        function Cancelar2() {
        }

        function botonok() {
        }
        function CargarDatos() {
            if (document.getElementById('<%: txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%: cmdCargarCuenta.UniqueID %>", "");
        }

    </script>
    <style type="text/css">
        .auto-style40 {
            height: 24px;
        }
    </style>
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
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
                document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 flex flex-just-center" style="background-color: #FDFD95">
                <asp:Label ID="Label3" runat="server" Text="Carga Masiva de Comprobantes por Sucursal" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10">
                        <asp:Label ID="Label4" runat="server" Text="Moneda"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtMoneda_TextChanged"></asp:TextBox>
                        <asp:DropDownList ID="cmbMoneda" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Label ID="Label5" runat="server" Text="Tipo Documento"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtTipoDoc" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTipoDoc_TextChanged"></asp:TextBox>
                        <asp:DropDownList ID="cmbTipoDoc" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Label ID="Label6" runat="server" Text="Fecha"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="col-4" Style="margin-right: 3px;"></asp:TextBox>
                        <asp:MaskedEditExtender ID="MaskeFecha" TargetControlID="txtFecha" runat="server" Mask="99/99/9999"
                            MessageValidatorTip="true"
                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True">
                        </asp:MaskedEditExtender>
                        <asp:CalendarExtender
                            ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                            PopupButtonID="Image3" TargetControlID="txtFecha">
                        </asp:CalendarExtender>
                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px; background-color: #FDFD95">
                        <asp:Label ID="Label38" runat="server" Text="Sucursal Destino" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtCodigoSucursalDestino" CssClass="col-2" runat="server" Font-Bold="true"></asp:TextBox>
                        <asp:DropDownList ID="ddlSucursalDestino" CssClass="col-7" runat="server" Font-Bold="true" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalDestino_SelectedIndexChanged"></asp:DropDownList>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div>
                            <label class="checkbox">
                                <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                <strong class="col-10 txt-small">Impresora por defecto</strong>
                            </label>
                            <div id="loadPrinters" class="col-10">
                                <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="bg-high-blue color-white col-10" />
                            </div>
                            <asp:CheckBox ID="chkImpD" runat="server" CssClass="txt-small" Text="Impresión Directa" Checked="True" Enabled="False" />
                        </div>
                        <div class="col-10">
                            <div id="installedPrinters" style="visibility: hidden" class="col-10">
                                <br />
                                <label for="installedPrinterName" class="col-10 txt-small">Seleccione una impresora instalada:</label>
                                <select name="installedPrinterName" id="installedPrinterName" class="col-10"></select>
                            </div>
                            <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-5">
                            <asp:Label ID="Label1No" runat="server" Text="No:"></asp:Label>
                            <br />
                            <asp:Label ID="lblNumComprobante" runat="server" Font-Bold="True" CssClass="txt-big" ForeColor="#000099"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:Label ID="Label2Es" runat="server" Text="Estado"></asp:Label>
                            <br />
                            <asp:Label ID="lblEstado" runat="server" Font-Bold="True" CssClass="txt-big" Style="color: #CC0000;"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label7" runat="server" Text="Concepto:"></asp:Label>
                        </div>
                        <div class="col-9">
                            <asp:TextBox ID="txtConceptoCabecera" runat="server" Height="40px" TextMode="MultiLine" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtConceptoCabecera_TextChanged"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label8" runat="server" Text="Fuente:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtFuente" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-5">
                            <asp:Panel ID="Panel1" runat="server" CssClass="flex flex-wrap">
                                <div class="col-9">
                                    <asp:Label ID="lblBeneficiarioDeudor" runat="server"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtBeneficiarioDeudor" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="Panel2" runat="server">
                                <div class="col-5">
                                    <asp:Label ID="lblNumFactura" Text="# Factura" runat="server"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtNumFactura" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>

                                <div class="col-5">
                                    <asp:Label ID="lblClienteProveedor" runat="server"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtClienteProveedor" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label39" runat="server" Text="Gasto no deducible:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:CheckBox ID="chkGastoNoDeducible" runat="server" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label29" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 caja flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-1">
                                <asp:Label ID="Label1" runat="server" Text="Archivo Excel:"></asp:Label>
                            </div>
                            <div class="col-4">
                                <asp:FileUpload ID="fuLoadExcelDetalle" runat="server" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="brnCargarDocumentoDetalle" runat="server" Text="Cargar" CssClass="col-10" OnClick="brnCargarDocumentoDetalle_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px">
                            <div class="col-1" style="width: 3%">
                                <asp:Label ID="Label9" runat="server" Text="R"></asp:Label>
                                <br />
                                <asp:CheckBox ID="chkR" CssClass="txt-small" runat="server" AutoPostBack="True" OnCheckedChanged="chkR_CheckedChanged" />
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label10" runat="server" Text="Tipo Cuenta"></asp:Label>
                                <br />
                                <asp:DropDownList ID="cmbTipoCuenta" runat="server" CssClass="col-9" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoCuenta_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:Label ID="lblCodigoTipoCuenta" runat="server" Visible="False"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Número Cuenta"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" CssClass="col-5"></asp:TextBox>
                                <asp:Button ID="btnBuscaCuentas" runat="server" Text="..." />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                    TargetControlID="btnBuscaCuentas">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Concepto"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtConcepto" runat="server" Height="35px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label13" runat="server" Text="D/C"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="optDC" runat="server" CssClass="txt-small" RepeatDirection="Horizontal">
                                    <asp:ListItem Selected="True">D</asp:ListItem>
                                    <asp:ListItem>C</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label14" runat="server" Text="Valor"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtValor" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtValor_FilteredTextBoxExtender" TargetControlID="txtValor"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server">
                                </asp:FilteredTextBoxExtender>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="lblOpciones" runat="server" Text="Opciones"></asp:Label>
                                <br />
                                <asp:Panel ID="Panel4" runat="server">
                                    <div>
                                        <asp:CheckBox ID="chkC" runat="server" Text="C" />
                                    </div>
                                    <div>
                                        <asp:CheckBox ID="chkDG" runat="server" Text="DG" />
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="Panel5" runat="server">
                                    <asp:RadioButton ID="optDI" runat="server" Checked="True" Text="DI" />
                                </asp:Panel>
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" CssClass="col-10" />
                            </div>

                            <div style="display: none">
                                <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
                                <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblC" runat="server" Visible="False"></asp:Label>
                                <br />
                                <asp:Label ID="lblCodSucursal" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblPeriodoCOM" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 scroll-y" style="max-height: 130px; margin-bottom: 20px;">
                        <div id="divScroll" onscroll="saveScrollPos();" class="col-10">
                            <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" CssClass="table col-10"
                                Width="100%" OnRowDeleting="grdDetalle_RowDeleting" OnRowEditing="grdDetalle_RowEditing"
                                OnRowCancelingEdit="grdDetalle_RowCancelingEdit" OnRowUpdating="grdDetalle_RowUpdating">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="R">
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? false : true %>' Checked='<%# DataBinder.Eval(Container.DataItem, "R").Equals("S") ? true : false %>' runat="server" />
                                            <asp:Label ID="lblR" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? true : false %>' Text='<%# Bind("R") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label2" Text='<%# Bind("R") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod Tipo Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCodTipCuenta" Text='<%# Bind("CodigoTipoCuenta") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label15" Text='<%# Bind("CodigoTipoCuenta") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nom Tipo Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNomTipCuenta" Text='<%# Bind("NombreTipoCuenta") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label16" Text='<%# Bind("NombreTipoCuenta") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Num Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNumCuenta" Text='<%# Bind("NumeroCuentaPlan") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label17" Text='<%# Bind("NumeroCuentaPlan") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCuenta" Text='<%# Bind("NombreCuentaPlan") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label18" Text='<%# Bind("NombreCuentaPlan") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" Text='<%# Bind("Concepto") %>' runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblConcepto" Text='<%# Bind("Concepto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DC">
                                        <EditItemTemplate>
                                            <asp:RadioButtonList ID="RadioButtonList1" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? true : false %>' SelectedValue='<%# Bind("DC") %>' runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="D">D</asp:ListItem>
                                                <asp:ListItem Value="C">C</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:Label ID="lblDC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? false : true %>' Text='<%# Bind("DC") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label19" Text='<%# Bind("DC") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Valor">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox2" Text='<%# Bind("Valor") %>' Width="50px" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Bind("Valor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="C">
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="CheckBox2" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? true : false %>'
                                                Checked='<%# DataBinder.Eval(Container.DataItem, "C").Equals("S") ? true : false %>' runat="server" />
                                            <asp:Label ID="Label20" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? false : true %>'
                                                Text='<%# Bind("C") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label21" Text='<%# Bind("C") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DG">
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="CheckBox3" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? true : false %>'
                                                Checked='<%# DataBinder.Eval(Container.DataItem, "DG").Equals("S") ? true : false %>' runat="server" />
                                            <asp:Label ID="lblDG" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? false : true %>'
                                                Text='<%# Bind("DG") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label22" Text='<%# Bind("DG") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DI">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblDI" Text='<%# Bind("DI") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label23" Text='<%# Bind("DI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update" Text="Update"><i class="fa fa-check txt-big color-algal-fuel" style="margin-right: 8px;"></i></asp:LinkButton>
                                            <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel"><i class="fa fa-ban txt-big color-desire"></i></asp:LinkButton>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit"><i class="txt-big color-orange-hibiscus fa fa-pencil"></i></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ControlStyle-CssClass="txt-small txt-big color-desire" ShowHeader="True" />
                                </Columns>
                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Panel ID="Panel3" CssClass="col-10" runat="server">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label24" runat="server" Text="Banco:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodigoBanco" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                        <asp:TextBox ID="txtNombreBanco" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label25" runat="server" Text="Num.Cheque:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumCheque" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label26" runat="server" Text="Num.Cuenta:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="Num.Trans.:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumTransferencia" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:Panel>

                            <div style="margin-top: 5px; border-bottom: 1px solid #c2c2c2"></div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label28" runat="server" Text="Contabilizado:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoContabilizado" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreContabilizado" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label30" runat="server" Text="Revisado:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoRevisado" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodigoRevisado_TextChanged"></asp:TextBox>
                                    <asp:DropDownList ID="cmbRevisado" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbRevisado_SelectedIndexChanged" CssClass="col-7" Enabled="False"></asp:DropDownList>
                                    <asp:Label ID="lblMensajeRevisado" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-3">
                            <div class="col-10 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label31" runat="server" Text="Gastos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label32" runat="server" Text="Comprometido:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtComprometivo" runat="server" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label33" runat="server" Text="Devengado:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtDevengadoG" runat="server" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label1GASTOS" runat="server" Text="Gastos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label34" runat="server" Text="Devengado:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtDevengadoI" runat="server" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-3 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-4">
                                    <asp:Label ID="Label35" runat="server" Text="Débito:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtDebito" runat="server" ReadOnly="True" CssClass="col-6 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label36" runat="server" Text="Crédito:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtCredito" runat="server" CssClass="col-6 txt-align-right" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label37" runat="server" Text="Diferencia:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtDiferencia" runat="server" CssClass="col-6 txt-align-right" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" Text="Nuevo" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabar" OnClientClick="this.disabled = true" UseSubmitBehavior="false" runat="server" Text="Grabar" CssClass="col-10 bg-high-blue" OnClick="cmdGrabar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprimir" runat="server" OnClick="cmdImprimir1_Click" Text="Imprimir PDF" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprimir0" runat="server" OnClick="cmdImprimir0_Click" Text="Imprimir TXT" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerRetencion" runat="server" OnClick="cmdVerRetencion_Click" Text="Ver Retención" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImpCheq" runat="server" OnClick="cmdImpCheq_Click" Text="Imprimir cheque" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnRegresarCompra" runat="server" Text="Reg. Compras" BorderColor="#000099" BorderStyle="Double" CssClass="col-10" OnClick="btnRegresarCompra_Click" Visible="False" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Label ID="lblNumReteComp" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=<%= lblCodigoTipoCuenta.Text %>&codigomoneda=<%= txtMoneda.Text %>&textoretorno=Hidden1"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
                OkControlID="btnOkay1" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="pnlBusComprobantes"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <input id="Hidden2" type="hidden" />

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="pnlBusComprobantes" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="PopupListadoComprobantesMasivos.aspx?codigomoneda=<%: txtMoneda.Text %>"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2" Drag="true"
                OkControlID="btnOkay2" OnCancelScript="Cancelar2();"
                PopupControlID="pnlRetencion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>
            <div id="pnlRetencion" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton3" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel3" Drag="true"
                OkControlID="btnOkay3" PopupControlID="pnlImpComprobantes"
                TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay3" value="Done" type="button" />
                <input id="btnCancel3" value="Cancel" type="button" />
            </div>
            <div id="pnlImpComprobantes" style="display: none;">
                <iframe id="Iframe3" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                Style="display: none;" OnClick="cmdCargarCuenta_Click" />
            <asp:Button ID="cmdCargarComprobantes" runat="server" Text="Cargar Comprobantes"
                Style="display: none;" OnClick="cmdCargarComprobantes_Click" />

            <asp:TextBox ID="txtNumComprobantes" runat="server" Style="display: none;"></asp:TextBox>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="brnCargarDocumentoDetalle"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>