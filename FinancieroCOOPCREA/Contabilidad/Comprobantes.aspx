<%@ Page Title="Comprobantes Distribuidos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="comprobantes.aspx.cs" Inherits="Default2" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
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
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
        function NewExpanseOkay1() {
            document.getElementById('<%=txtNumComprobantes.ClientID %>').value = window.parent.document.getElementById('Hidden2').value;
            if (document.getElementById('<%=txtNumComprobantes.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarComprobantes.UniqueID %>", "");
        }
        function Cancelar1() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
              __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
          }
          function NewExpanseOkay2() {
          }
          function Cancelar2() {
          }

          function botonok() {
          }
          function CargarDatos() {
              if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob.length != 0) {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
                }
                else {
                    alert("No se puede recuperar el comprobante contable: " + sNumComprob + "de la Sucursal: " + sCodigoSucursal);
                }
            }
            else {
                alert("No se puede cargar el comprobante contable de la susursal seleccionada por que no se encuentra contabilizada.");
            }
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

            <div class="col-10 flex flex-just-center" style="background-color: #f9f9a9">
                <asp:Label ID="Label1" runat="server" Text="Comprobantes Distribuidos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10">
                        <asp:Label ID="Label2" runat="server" Text="Moneda"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtMoneda_TextChanged"></asp:TextBox>
                        <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Label ID="Label3" runat="server" Text="Tipo Documento"></asp:Label>
                        <br />
                        <asp:TextBox Style="margin-right: 4px;" ID="txtTipoDoc" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTipoDoc_TextChanged"></asp:TextBox>
                        <asp:DropDownList ID="cmbTipoDoc" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Label ID="Label4" runat="server" Text="Fecha"></asp:Label>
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

                    <div class="col-10" style="margin-top: 5px">
                        <div>
                            <label class="checkbox txt-small col-10">
                                <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                <strong class="col-10 txt-small">Impresora por defecto</strong>
                            </label>
                            <div id="loadPrinters" class="col-10">
                                <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="bg-high-blue color-white col-10" />
                            </div>
                            <br />
                            <asp:CheckBox ID="chkImpD" CssClass="txt-small" runat="server" Text="Impresión Directa" Checked="True" Enabled="False" />
                        </div>
                        <div class="col-10">
                            <div id="installedPrinters" style="visibility: hidden" class="col-10">
                                <br />
                                <label for="installedPrinterName" class="col-10 txt-small">Seleccione una impresora instalada:</label>
                                <select name="installedPrinterName" id="installedPrinterName" class="col-10"></select>
                            </div>
                            <input id="Button1" class="col-10 txt-small" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                        </div>
                    </div>
                </div>

                <div class="col-7 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-5">
                            <asp:Label ID="Label5" runat="server" Text="No:"></asp:Label>
                            <br />
                            <asp:Label ID="lblNumComprobante" runat="server" Font-Bold="True" CssClass="txt-big" ForeColor="#000099"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:Label ID="Label6" runat="server" Text="Estado"></asp:Label>
                            <br />
                            <asp:Label ID="lblEstado" runat="server" Font-Bold="True" CssClass="txt-big" Style="color: #CC0000;"></asp:Label>
                        </div>

                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label7" runat="server" Text="Concepto:"></asp:Label>
                        </div>
                        <div class="col-9">
                            <asp:TextBox ID="txtConceptoCabecera" runat="server" CssClass="col-9" Height="40px" TextMode="MultiLine" AutoPostBack="True" OnTextChanged="txtConceptoCabecera_TextChanged"></asp:TextBox>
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

                            <asp:Panel ID="Panel2" CssClass="col-10 flex flex-just-s-between flex-align-items-center" runat="server">
                                <div class="col-5">
                                    <asp:Label ID="lblNumFactura" runat="server" Text="# Factura:"></asp:Label>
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
                            <asp:Label ID="Label30" runat="server" Text="Gasto no deducible:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:CheckBox ID="chkGastoNoDeducible" runat="server" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                            <asp:Label ID="Label29" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-1" style="width: 3%">
                                <asp:Label ID="Label9" runat="server" Text="R"></asp:Label>
                                <br />
                                <asp:CheckBox ID="chkR" runat="server" CssClass="txt-small" AutoPostBack="True" OnCheckedChanged="chkR_CheckedChanged" />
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
                                <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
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
                                <asp:Panel ID="Panel4" runat="server" CssClass="flex flex-wrap">
                                    <div>
                                        <asp:CheckBox ID="chkC" runat="server" Text="C" CssClass="txt-small" />
                                    </div>
                                    <div>
                                        <asp:CheckBox ID="chkDG" runat="server" Text="DG" CssClass="txt-small" />
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="Panel5" runat="server">
                                    <asp:RadioButton ID="optDI" runat="server" CssClass="txt-small" Checked="True" Text="DI" />
                                </asp:Panel>
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" CssClass="col-10" />
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblC" runat="server" Visible="False"></asp:Label>
                                <br />
                                <asp:Label ID="lblCodSucursal" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblPeriodoCOM" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblSecuencia" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblSecuenciaAux" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblCodigoProveedor" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblNumeroFactura" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 scroll-y" style="max-height: 130px; margin-bottom: 20px;">
                        <div id="divScroll" onscroll="saveScrollPos();" class="col-10">
                            <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="table col-10"
                                Width="100%" OnRowDeleting="grdDetalle_RowDeleting" OnRowEditing="grdDetalle_RowEditing"
                                OnRowCancelingEdit="grdDetalle_RowCancelingEdit" OnRowUpdating="grdDetalle_RowUpdating" OnRowCommand="grdDetalle_RowCommand">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>

                                    <asp:TemplateField HeaderText="#">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroLineaGRDDET" Text='<%# Bind("NUMERO_LINEA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="R">
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="chkR" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? false : true %>' Checked='<%# DataBinder.Eval(Container.DataItem, "R").Equals("S") ? true : false %>' runat="server" />
                                            <asp:Label ID="lblR" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? true : false %>' Text='<%# Bind("R") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblR" Text='<%# Bind("R") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod Tipo Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCodTipCuenta" Text='<%# Bind("CodigoTipoCuenta") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodTipCuenta" Text='<%# Bind("CodigoTipoCuenta") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nom Tipo Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNomTipCuenta" Text='<%# Bind("NombreTipoCuenta") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomTipCuenta" Text='<%# Bind("NombreTipoCuenta") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Num Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNumCuenta" Text='<%# Bind("NumeroCuentaPlan") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuenta" Text='<%# Bind("NumeroCuentaPlan") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cuenta">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCuenta" Text='<%# Bind("NombreCuentaPlan") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuenta" Text='<%# Bind("NombreCuentaPlan") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtConcepto" Text='<%# Bind("Concepto") %>' runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblConcepto" Text='<%# Bind("Concepto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DC">
                                        <EditItemTemplate>
                                            <asp:RadioButtonList ID="optDC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? true : false %>' SelectedValue='<%# Bind("DC") %>' runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="D">D</asp:ListItem>
                                                <asp:ListItem Value="C">C</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:Label ID="lblDC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? false : true %>' Text='<%# Bind("DC") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDC" Text='<%# Bind("DC") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Valor">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtValor" Text='<%# Bind("Valor") %>' Width="50px" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Bind("Valor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="C">
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="chkC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? true : false %>'
                                                Checked='<%# DataBinder.Eval(Container.DataItem, "C").Equals("S") ? true : false %>' runat="server" />
                                            <asp:Label ID="lblC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? false : true %>'
                                                Text='<%# Bind("C") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblC" Text='<%# Bind("C") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DG">
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="chkDG" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? true : false %>'
                                                Checked='<%# DataBinder.Eval(Container.DataItem, "DG").Equals("S") ? true : false %>' runat="server" />
                                            <asp:Label ID="lblDG" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? false : true %>'
                                                Text='<%# Bind("DG") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDG" Text='<%# Bind("DG") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DI">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblDI" Text='<%# Bind("DI") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDI" Text='<%# Bind("DI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"><i class="fa fa-check txt-big color-algal-fuel" style="margin-right: 8px;"></i></asp:LinkButton>
                                            <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"><i class="fa fa-ban txt-big color-desire"></i></asp:LinkButton>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"><i class="txt-big color-orange-hibiscus fa fa-pencil"></i></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:CommandField HeaderText="Eliminar" ShowDeleteButton="True" ShowHeader="True">

                                        <ItemStyle />
                                    </asp:CommandField>

                                    <asp:ButtonField CommandName="detalle" Text="Det.Ofi.">

                                        <ItemStyle ForeColor="#003300" />
                                    </asp:ButtonField>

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
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="Label15" runat="server" Text="Banco:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoBanco" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreBanco" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label16" runat="server" Text="Num.Cheque:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumCheque" runat="server" CssClass="col-5"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label17" runat="server" Text="Num.Cuenta:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label18" runat="server" Text="Num.Trans.:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumTransferencia" runat="server" CssClass="col-5"></asp:TextBox>
                                </div>
                            </div>

                            <div style="margin-top: 5px; border-bottom: 1px solid #c2c2c2"></div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label19" runat="server" Text="Contabilizado:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoContabilizado" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreContabilizado" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label20" runat="server" Text="Revisado:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoRevisado" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodigoRevisado_TextChanged"></asp:TextBox>
                                    <asp:DropDownList ID="cmbRevisado" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbRevisado_SelectedIndexChanged" CssClass="col-7" Enabled="False">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblMensajeRevisado" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="col-10 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label21" runat="server" Text="Gastos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label22" runat="server" Text="Comprometido:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtComprometivo" runat="server" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label23" runat="server" Text="Devengado:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtDevengadoG" runat="server" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label24" runat="server" Text="Ingresos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label25" runat="server" Text="Devengado:"></asp:Label>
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
                                    <asp:Label ID="Label26" runat="server" Text="Débito:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtDebito" runat="server" Width="90px" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label27" runat="server" Text="Crédito:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtCredito" runat="server" Width="90px" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label28" runat="server" Text="Diferencia:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtDiferencia" runat="server" Width="90px" ReadOnly="True" CssClass="col-5 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <asp:Panel ID="Panel3" runat="server"></asp:Panel>
                            <div style="display: none">
                                <asp:Label ID="lblCodigoSucursal" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoAgencia" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoCajaChica" runat="server"></asp:Label>
                                <asp:Label ID="lblNumeroCajaChica" runat="server"></asp:Label>
                                <asp:Label ID="lblDescripcionCaja" runat="server"></asp:Label>
                                <asp:Label ID="lblValorAcredita" runat="server"></asp:Label>
                                <asp:Label ID="lblValidaCajaChica" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" Text="Nuevo" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabar" OnClientClick="this.disabled = true" UseSubmitBehavior="false" CssClass="col-10" runat="server" Text="Grabar" OnClick="cmdGrabar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" CssClass="col-10" Text="Buscar" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprimir" runat="server" CssClass="col-10" OnClick="cmdImprimir1_Click" Text="Imprimir PDF" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprimir0" runat="server" OnClick="cmdImprimir0_Click" CssClass="col-10" Text="Imprimir TXT" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerRetencion" runat="server" OnClick="cmdVerRetencion_Click" CssClass="col-10" Text="Ver Retención" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImpCheq" runat="server" OnClick="cmdImpCheq_Click" CssClass="col-10" Text="Imprimir cheque" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnRegresarCompra" runat="server" Text="Reg. Compras" CssClass="col-10" BorderColor="#000099" Height="30px" OnClick="btnRegresarCompra_Click" Visible="False" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnCajaChica" CssClass="col-10" runat="server" Text="Caja Chica" OnClick="btnCajaChica_Click" />
                    </div>
                    <div class="col-10">
                        <asp:Label ID="lblNumReteComp" runat="server"></asp:Label>
                    </div>

                </div>
            </div>

            <div id="divSerie" class="modal">
                <div id="Div1Serie" style="width: 500px" class="modal-container col-4">
                    <div class="modal-header" id="Div3Serie">
                        <div class="TitlebarLeft">
                            <h2>Distribución</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="lblMensajeDistribucion" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="10pt"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblCuentaCodigo" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblNombreCuenta" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblNumeroRegistro" runat="server" Visible="False"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel6" runat="server" Height="200px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdSucursalesDistribucion" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdSucursalesDistribucion_RowCommand">
                                            <Columns>

                                                <asp:TemplateField HeaderText="# Reg.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroRegistroGRDSUCDIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_LINEA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Suc.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodSucursalesGRDSUCDIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.Suc.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionSucGRDTIPGRUP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaGRDTIPGRUP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_CODIGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta Descrip.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaDEscripcionGRDTIPGRUP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Documento">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkAsientoContableGRDTIPGRUP" CommandName="selectDOCINT" runat="server" Text='<%# Eval("COM_NUMERO") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtValorGRDTIPGRUP" CssClass="TextoRight" Width="60px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR") %>'></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtValorGRDTIPGRUP"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                        </asp:FilteredTextBoxExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td class="col-10 flex flex-just-center">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" CssClass="col-10" OnClick="btnAceptar_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnCancelarDistiribucion" runat="server" Text="Cancelar" OnClick="btnCancelarDistiribucion_Click" CssClass="bg-desire col-10" />
                                    </div>


                                    <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;</td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>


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
                <iframe id="Iframe1" frameborder="0" src="listadoComprobantes.aspx?codigomoneda=<%= txtMoneda.Text %>" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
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
                    style="height: 550px; width: 1000px;"></iframe>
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
                    style="height: 400px; width: 900px;"></iframe>
            </div>

            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                Style="display: none;" OnClick="cmdCargarCuenta_Click" />
            <asp:Button ID="cmdCargarComprobantes" runat="server" Text="Cargar Comprobantes"
                Style="display: none;" OnClick="cmdCargarComprobantes_Click" />

            <asp:TextBox ID="txtNumComprobantes" runat="server" Style="display: none;"></asp:TextBox>


            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton4" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenCDOC" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelCDOC" Drag="true" OkControlID="btnOkayCDOC" OnCancelScript="Cancelar2();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelDOC" TargetControlID="LinkButton4">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCDOC" value="Done" type="button" />
                <input id="btnCancelCDOC" value="Cancel" type="button" />
            </div>
            <input id="hddCodCDOC1" type="hidden" />
            <div id="PanelDOC" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="" runat="server"
                    height="650px" width="1150px" scrolling="auto"></iframe>
            </div>


            <!--FORMAS CAJA CHICA-->
            <asp:LinkButton ID="LinkButtonCC" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderCC" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelCC" Drag="true"
                OkControlID="btnOkayCC" PopupControlID="PanelCC"
                TargetControlID="LinkButtonCC">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCC" value="Done" type="button" />
                <input id="btnCancelCC" value="Cancel" type="button" />
            </div>
            <input id="hddCodCC" type="hidden" />
            <div id="PanelCC" style="display: none">
                <iframe id="IframeCC" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImprimir" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

