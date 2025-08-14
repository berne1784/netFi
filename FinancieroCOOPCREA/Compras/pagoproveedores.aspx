<%@ Page Title="Pago Proveedores" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="pagoproveedores.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = "";
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function NewExpanseOkay1() {
            document.getElementById('<%=txtCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }
        function Cancelar1() {
            document.getElementById('<%=txtCuenta.ClientID %>').value = "";
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

        function CargarDatos1() {
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

        function NewExpanseOkayPC() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('HiddenPC').value;
            CargarDatosPC();
        }

        function CargarDatosPC() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtCodigoPago.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodigoPago.UniqueID %>", "");
        }

        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob.length != 0) {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('../Contabilidad/Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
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
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server"/>
            <div class="col-10 caja flex flex-wrap flex-align-items-center">
                <div class="col-2">
                    <asp:Label ID="Label4" runat="server" Text="Proveedor:"></asp:Label>

                    <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-5"></asp:TextBox>
                    <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel" Drag="true"
                        OkControlID="btnOkay" OnCancelScript="Cancelar();"
                        OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                    </asp:ModalPopupExtender>
                    <input id="hidCodigoProv" type="hidden" />
                </div>

                <div class="col-2">
                    <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" ForeColor="#000066" CssClass="txt-small"></asp:Label>
                    <br />
                    <asp:Label ID="lblRucProveedor" runat="server"></asp:Label>
                </div>

                <div class="col-3">
                    <asp:CheckBox ID="chkBeneficiario" runat="server" AutoPostBack="True" OnCheckedChanged="chkBeneficiario_CheckedChanged" Text="Beneficiario" CssClass="txt-small" />
                    <asp:TextBox ID="txtBeneficiario" runat="server" CssClass="col-6"></asp:TextBox>
                </div>

                <div class="col-2" style="width: 15%">
                    <asp:Label ID="Label3" runat="server" Text="Estado: " Font-Size="12pt"></asp:Label>
                    <asp:Label ID="lblEstadoPago" runat="server" Font-Size="12pt" Font-Bold="true"></asp:Label>
                </div>

                <div class="col-2" style="width: 15%">
                    <asp:Label ID="Label1" runat="server" Text="Nro. Pago: " Font-Bold="True" Font-Size="12pt"></asp:Label>
                    <asp:Label ID="lblNumeroPago" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                </div>
            </div>

            <div class="col-10 caja">
                <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                    <asp:GridView ID="grdPagoProveedores" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4"
                        ForeColor="#333333" GridLines="None" EmptyDataText="No existen facturas para el Proveedor seleccionado..."
                        CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                        <AlternatingRowStyle BackColor="White" />
                        <Columns>
                            <asp:BoundField DataField="CCOM_DOCUMENTO" HeaderText="Documento" />
                            <asp:BoundField DataField="FACTURA" HeaderText="Factura" />
                            <asp:BoundField DataField="SUBTOTAL_IVA" HeaderText="Subtotal Iva">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SUBTOTAL_SIN_IVA" HeaderText="Subtotal Sin Iva">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="VALOR_IVA" HeaderText="Valor Iva">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="TOTAL_FACTURA" HeaderText="Total Iva">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="VALOR_TOTAL_RETENCION" HeaderText="Total Retencion">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Valor Pagar" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblSaldo" Text='<%# Eval("VALOR_A_PAGAR") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor Pagar" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblSaldoPagarGRD" Text='<%# Eval("SALDO_A_PAGAR") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="S/N">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSn" Checked='<%# DataBinder.Eval(Container.DataItem, "Ln_valorCancela") == "0" ? true : false %> ' runat="server" AutoPostBack="True" OnCheckedChanged="chkSn_CheckedChanged" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>


                    <asp:GridView ID="grdListaPagos" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                        <Columns>
                            <asp:TemplateField HeaderText="Nro.Compra">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCompraGRDLSTPAG" Text='<%# Eval("CCOM_DOCUMENTO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Sucursal">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursalGRDLSTPAG" Text='<%# Eval("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Pago">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaPagoGRDLSTPAG" Text='<%# Eval("FECHA_PAGO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nro.Pago">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroPagoGRDLSTPAG" Text='<%# Eval("SECUENCIA_PAGO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Factura">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroFacturaGRDLSTPAG" Text='<%# Eval("FACTURA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor Pagado" ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorPagadoGRDLSTPAG" Text='<%# Eval("VALOR_PAGADO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="col-10 txt-align-right">
                    <asp:Label ID="Label2" runat="server" Text="Total: " Font-Size="12pt" Font-Bold="true"></asp:Label>
                    <asp:Label ID="lblTotal" runat="server" Font-Size="12pt" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">

                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Forma de Pago:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="cmbFormaCancelar" runat="server" CssClass="col-9" AutoPostBack="True" OnSelectedIndexChanged="cmbFormaCancelar_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="lblEtiSucursal" runat="server" Text="Sucursal: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSucursal" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaPlancuenta" runat="server" Text="Nro. Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatosPC()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscaPlanCuentas" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2" Drag="true"
                                OkControlID="btnOkay2" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkayPC();" PopupControlID="pnlListado"
                                TargetControlID="btnBuscaPlanCuentas">
                            </asp:ModalPopupExtender>
                            <input id="HiddenPC" type="hidden" />
                            <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server" Font-Size="9pt" Font-Names="Adobe Fan Heiti Std B"></asp:Label>
                        </div>
                    </div>

                    <asp:Panel ID="pnlForma1" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Banco:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="cmbBanco" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbBanco_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                <asp:Label ID="lblCueCodigo" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="10pt" ForeColor="#000099"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Num. Cta. Bco.:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNumCuenta" runat="server" CssClass="col-4" ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Num Doc:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNumCheq" runat="server" CssClass="col-4"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Valor:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValor1" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValor1"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValor1">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Observación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObservacion1" runat="server" CssClass="col-9" Height="50px" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlForma2" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Valor:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValor2" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValor2"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValor2">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Observación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObservacion2" runat="server" CssClass="col-9" Height="50px" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlForma3" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label13" runat="server" Text="Cuenta Acredita:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCuenta" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:Button ID="btnBuscarCuenta" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel1" Drag="true"
                                    OkControlID="btnOkay1" OnCancelScript="Cancelar1();"
                                    OnOkScript="NewExpanseOkay1();" PopupControlID="Panel11" TargetControlID="btnBuscarCuenta">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />

                                <asp:Label ID="lblNombreSocio" runat="server" Font-Names="Adobe Fan Heiti Std B" Font-Size="10pt" ForeColor="#000099"></asp:Label>
                                <asp:Label ID="lblSocio" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label14" runat="server" Text="Valor:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValor3" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtValor3"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValor3">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label15" runat="server" Text="Observación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObservacion3" runat="server" CssClass="col-9" Height="50px" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlForma4" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label16" runat="server" Text="Valor:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValor4" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtValor4"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValor4">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label17" runat="server" Text="Observaciones:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObservacion4" runat="server" CssClass="col-9" Height="50px" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlSPI" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <asp:Label ID="Label18" CssClass="col-2" runat="server" Text="Tipo Ins.Finan.:"></asp:Label>
                            <div class="col-8 flex flex-align-content-start">
                                <asp:TextBox ID="txtCodigoTipoInsFinan" CssClass="col-2" runat="server" Font-Bold="false" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlTipoInsFinan" CssClass="col-7" runat="server" Font-Bold="false" OnSelectedIndexChanged="ddlTipoInsFinan_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <div class="col-2">
                                <asp:Label ID="Label19" runat="server" Text="Ins. Financiera:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodInstitucion" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlInstitucion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged" CssClass="col-6" Enabled="False">
                                </asp:DropDownList>
                                <asp:Button ID="btnBuscaIns" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaIns_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <div class="col-2">
                                <asp:Label ID="Label20" runat="server" Text="Tipo Cuenta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodTipCuenta" runat="server" Enabled="false" CssClass="col-1"></asp:TextBox>
                                <asp:DropDownList ID="ddlTipCuentas" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipCuentas_SelectedIndexChanged" CssClass="col-8">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <asp:Label ID="Label28" CssClass="col-2" runat="server" Text="Cuenta Proveedor:"></asp:Label>
                            <div class="col-8 flex flex-align-content-start">
                                <asp:TextBox ID="txtCuentaProveedor" CssClass="col-3" Font-Bold="false" Enabled="false" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <asp:Label ID="Label21" CssClass="col-2" runat="server" Text="Cuenta:"></asp:Label>
                            <div class="col-8 flex flex-align-content-start">
                                <asp:TextBox ID="txtNumeroCuentaSPI" CssClass="col-3" Font-Bold="false" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <div class="col-2">
                                <asp:Label ID="Label22" runat="server" Text="Nombre Dueño Cta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNombreDuenoCtaInsFinan" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <div class="col-2">
                                <asp:Label ID="Label23" runat="server" Text="Nro. Cédula:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNroCedulaDueno" CssClass="col-5" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <div class="col-2">
                                <asp:Label ID="Label26" runat="server" Text="Valor:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValorSPI" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                            <div class="col-2">
                                <asp:Label ID="Label27" runat="server" Text="Observaciones:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObsevacionesSPI" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                            </div>
                        </div>

                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                            <input id="Hiddeni" type="hidden" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="cmdGrabar" runat="server" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" OnClick="cmdGrabar_Click" Text="Guardar" CssClass="col-10 bg-high-blue" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnAnular" runat="server" Text="Anular" CssClass="col-10" OnClick="btnAnular_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="ImpComProv" runat="server" CssClass="col-10" Text="Imprimir" OnClick="ImpComProv_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="display: none">
                        <asp:TextBox ID="txtCodigoPago" runat="server" Style="display: none" AutoPostBack="True" OnTextChanged="txtCodigoPago_TextChanged"></asp:TextBox>
                        <asp:Label ID="lblFechaPago" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoUsuario" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNombreUsuario" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblEstadoAUX" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-2">
                            <asp:Label ID="Label25" runat="server" Text="Fecha Contable:"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtFechaContable" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaContable" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaContable_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaContable" />
                        </div>
                    </div>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="lblTituloGRD" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlGrdOfiAdministracion" runat="server">
                        <div class="col-10">
                            <asp:GridView ID="grdOficinaAdministracion" runat="server" CssClass="table" AutoGenerateColumns="False" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaCodigoGRDOFIADMINISTRA" Text='<%# Eval("CUE_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDOFIADMINISTRA" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Concepto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblConceptoGRDOFIADMINISTRA" Text='<%# Eval("COM_CONCEPTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="D/C">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDebCredGRDOFIADMINISTRA" Text='<%# Eval("DEB_CRE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="lblTituloGRDOFI" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlOfiPago" runat="server">
                        <asp:GridView ID="grdOficinaPago" runat="server" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False"
                            EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaCodigoGRDOFIPAGO" Text='<%# Eval("CUE_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDOFIPAGO" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Concepto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblConceptoGRDOFIPAGO" Text='<%# Eval("COM_CONCEPTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="D/C">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDebCredGRDOFIPAGO" Text='<%# Eval("DEB_CRE") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="lblEtiquetaAsientoContable" runat="server" Text="Asientos Contables" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlAsientosContables" runat="server">
                        <asp:GridView ID="grdAsientosContables" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdAsientosContables_RowCommand" EmptyDataText="No se ha encontrado ningun Asiento Contable...">
                            <Columns>
                                <asp:TemplateField HeaderText="Asiento Contable" HeaderStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkBtnAsientoContableGRDASICONTA" CommandName="AsientoContable" runat="server" Text='<%# Eval("ASIENTO_CONTABLE") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="Desmayorizar" Text="Desmayorizar" ItemStyle-ForeColor="#990000" />

                                <asp:TemplateField HeaderText="Cod.Sucursal" HeaderStyle-Width="70px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDASICONTA" Text='<%# Eval("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal" HeaderStyle-Width="330px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucursalGRDASICONTA" Text='<%# Eval("DESCRIPCION_SUCURSAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Periodo" HeaderStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPerCodigoGRDASICONTA" Text='<%# Eval("PER_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

            <div style="display:none">
                <asp:Label ID="lblAsientoContableAnula" runat="server"></asp:Label>
            </div>

            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                Style="display: none;" OnClick="cmdCargarCuenta_Click" />

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="cmdBuscarSocio" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarSocio_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="Panel11" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="ListadoSociosPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>
            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpansePC" frameborder="0" src="listadoPlanCuentas1.aspx?tipoCuenta=3&codigomoneda=1&textoretorno=HiddenPC"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenCDOC" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelCDOC" Drag="true" OkControlID="btnOkayCDOC" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelDOC" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCDOC" value="Done" type="button" />
                <input id="btnCancelCDOC" value="Cancel" type="button" />
            </div>
            <input id="hddCodCDOC1" type="hidden" />
            <div id="PanelDOC" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <asp:LinkButton ID="LinkButton1" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton1"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                PopupControlID="pnlBuscaInstituciones" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlBuscaInstituciones" CssClass="modal" runat="server">
                <div id="Div1" style="" class="modal-container">
                    <div class="modal-header" id="Div2">
                        <h3>Busqueda de Instituciones</h3>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 20px;">
                            <asp:Label ID="Label24" Style="margin-right: 10px;" CssClass="txt-medium" runat="server" Text="Nombre de la Institución: "></asp:Label>
                            <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" Width="300px" Style="margin-right: 10px;"></asp:TextBox>
                            <asp:Button ID="btnBuscaInsSPI" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon" Height="30px" OnClick="btnBuscaInsSPI_Click" Text="Buscar" Width="100px" />
                        </div>
                        <asp:Panel ID="Panel6" runat="server" CssClass="col-10" Style="max-height: 250px;" ScrollBars="Vertical">
                            <asp:GridView ID="grdBusquedaInsituciones"
                                runat="server"
                                Width="100%"
                                AutoGenerateColumns="False"
                                GridLines="None"
                                CssClass="table"
                                Style="border-collapse: inherit;"
                                HeaderStyle-CssClass="table-header color-white"
                                OnRowCommand="grdBusquedaInsituciones_RowCommand" EmptyDataText="No Hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cuenta Corriente" HeaderStyle-CssClass="table-header color-white">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCtaCorrienteGRDINS" Text='<%# Eval("CTA_CORRIENTE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Ins.Financiera" HeaderStyle-CssClass="table-header color-white">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMovNumComGRD" Text='<%#Eval("NOMBRE_FINANCIERA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>

                                </Columns>
                                <HeaderStyle CssClass="table-header color-white" />
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="modal-footer">
                        <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" />
                    </div>
                </div>
            </asp:Panel>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ImpComProv" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

