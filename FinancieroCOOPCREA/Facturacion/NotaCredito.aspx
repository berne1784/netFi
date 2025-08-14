<%@ Page Title="Nota de Crédito" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="NotaCredito.aspx.cs" Inherits="Facturacion_NotaCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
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
        document.onkeypress = KeyPressed;


        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtProducto.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnBuscaprod.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtProducto.ClientID %>').value = "";
        }

        function NewExpanseOkay3() {

            document.getElementById('<%=txtCodCliente.ClientID %>').value = window.parent.document.getElementById('Hidden').value;
            __doPostBack("<%= btnBuscaCliente.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%= txtCodCliente.ClientID %>').value = "";
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Nota de Crédito" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-9">
                    <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="1" Height="450px"
                        Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INFORMACIÓN DE LA NOTA DE CRÉDITO">
                            <ContentTemplate>
                                <div class="col-10 caja">
                                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label3" runat="server" Text="Datos del Emisor" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="lblRuc" runat="server" Text="RUC: "></asp:Label>
                                            </div>

                                            <div class="col-8">
                                                <asp:Label ID="lblRucCoop" runat="server" Font-Size="11pt" Font-Bold="true" ForeColor="#FF3300" Enabled="False"></asp:Label>
                                            </div>

                                            <div class="col-2" style="margin-top: 5px">
                                                <asp:Label ID="lblNombComer" runat="server" Text="Nombre Comercial: "></asp:Label>
                                            </div>
                                            <div class="col-8" style="margin-top: 5px">
                                                <asp:TextBox ID="txtNombComercial" runat="server" Enabled="False" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-3">
                                                <asp:Label ID="lblRazSocial" runat="server" Text="Razón Social :"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtRazSocial" runat="server" Enabled="False" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-3" style="margin-top: 5px">
                                                <asp:Label ID="lblContribEsp" runat="server" Text="Contribuyente Especial: "></asp:Label>
                                            </div>
                                            <div class="col-7" style="margin-top: 5px">
                                                <asp:TextBox ID="txtContribEsp" runat="server" CssClass="col-9" Enabled="False"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-4 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-5">
                                                <asp:Label ID="lblObliConta" runat="server" Text="OBLIGADO A LLEVAR CONTABILIDAD :"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblObligadoConta" runat="server" Font-Size="9pt" ForeColor="#FF3300" Enabled="False" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-3" style="margin-top: 5px">
                                                <asp:Label ID="lblDirecMatriz" runat="server" Text="Dirección Matriz: "></asp:Label>
                                            </div>
                                            <div class="col-7" style="margin-top: 5px">
                                                <asp:TextBox ID="txtDirMatriz" runat="server" Enabled="False" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-3" style="margin-top: 5px">
                                                <asp:Label ID="lblDirecEstab" runat="server" Text="Dirección Establecimiento: "></asp:Label>
                                            </div>
                                            <div class="col-7" style="margin-top: 5px">
                                                <asp:TextBox ID="txtDirSucursal" runat="server" Enabled="False" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-3 caja flex flex-wrap">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label6" runat="server" Text="Identificación del Comprobante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblDocumento" runat="server" Text="Documento :  "></asp:Label>
                                            </div>
                                            <div class="col-7 flex flex-wrap">
                                                <div class="col-2">
                                                    <asp:TextBox ID="txtNumDocumento" runat="server" BackColor="#FFFF66" CssClass="col-9 txt-align-right" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" AutoPostBack="True" ToolTip="Nro. Documento" Enabled="False">04</asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <asp:TextBox ID="txtEstablecimiento" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Establecimiento" Enabled="False"></asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <asp:TextBox ID="txtPuntoEmision" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Punto de Emision" Enabled="False"></asp:TextBox>
                                                </div>

                                                <div class="col-4">
                                                    <asp:TextBox ID="txtSecuencial" runat="server" CssClass="col-10 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Secuencial" Enabled="False"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label1" runat="server" Text="Fecha de Emisión:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtfechaEmision" runat="server" ForeColor="#0000CC" CssClass="col-4"></asp:TextBox>

                                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFechaEmision">
                                                </asp:CalendarExtender>
                                                <asp:CalendarExtender ID="txtFechaEmision_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFechaEmision">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label8" runat="server" Text="Ambiente:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:DropDownList ID="ddlAmbiente" runat="server" CssClass="col-6">
                                                    <asp:ListItem Value="2">PRODUCCION</asp:ListItem>
                                                    <asp:ListItem Value="1">PRUEBAS</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-7 caja flex flex-wrap">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label5" runat="server" Text="Datos del Comprador" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="lblConsumidorFinal" runat="server" Text="Consumidor Final:"></asp:Label>
                                                </div>

                                                <div class="col-7">
                                                    <asp:CheckBox ID="chkConFinal" runat="server" AutoPostBack="True" OnCheckedChanged="chkConFinal_CheckedChanged" />
                                                </div>
                                            </div>
                                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="lblDirCliente" runat="server" Text="Direcc. Cliente:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-10" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="lblCiRucPas" runat="server" Text="C.I./RUC/PASS :"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodCliente" runat="server" CssClass="col-1" OnTextChanged="txtCodCliente_TextChanged"></asp:TextBox>
                                                    <asp:TextBox ID="txtCiRucNotCred" CssClass="col-6" runat="server"></asp:TextBox>
                                                    <asp:TextBox ID="txtTipoIdentificacion" runat="server" CssClass="col-1"></asp:TextBox>
                                                    <asp:Button ID="btnClientes" runat="server" Text="..." />
                                                    <asp:Button ID="btnBuscaCliente" runat="server" Text="Button" Style="display: none" OnClick="btnBuscaCliente_Click" />
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel" OkControlID="btnOkay"
                                                        PopupControlID="pnListadoCliente" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay3();"
                                                        TargetControlID="btnClientes">
                                                    </asp:ModalPopupExtender>
                                                </div>
                                            </div>

                                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="lblTlfnoCliente" runat="server" Text="Telf. Cliente :"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtTelefonos" runat="server" ForeColor="#0000CC" CssClass="col-6"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="lblRazSocialNombre" runat="server" Text="Nombre/Razón Social:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Button ID="btnBuscarFactura" runat="server" Text="Button" Style="display: none" />
                                                    <asp:Label ID="Label7" runat="server" Text="Correo Elctronico : "></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtEmail" runat="server" ForeColor="#0000CC" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="INFORMACIÓN DE LA FACTURA">
                            <ContentTemplate>
                                <div class="col-10">
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-3 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label9" runat="server" Text="Comprobante de Venta que se Modifica" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label4" runat="server" Text="Tipo de Documento:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodTipoDocMod" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlDesTipoDocMod" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlDesTipoDocMod_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label10" runat="server" Text="Fecha de Emisión:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtfechaEmisionMod" runat="server" ForeColor="#0000CC" CssClass="col-4"></asp:TextBox>

                                                    <asp:CalendarExtender ID="txtfechaEmisionMod_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image12" TargetControlID="txtfechaEmisionMod">
                                                    </asp:CalendarExtender>
                                                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image12" TargetControlID="txtFechaEmisionMod">
                                                    </asp:CalendarExtender>

                                                    <asp:Image ID="Image12" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label11" runat="server" Text="Nro.Comprob.:"></asp:Label>
                                                </div>
                                                <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtEstablecimientoMod" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" AutoPostBack="true" OnTextChanged="txtEstablecimientoMod_TextChanged" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ToolTip="Establecimiento"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtEstablecimientoMod_FilteredTextBoxExtender" runat="server" TargetControlID="txtEstablecimientoMod" FilterType="Numbers">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtPuntoEmisionMod" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" AutoPostBack="true" OnTextChanged="txtPuntoEmisionMod_TextChanged" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ToolTip="Punto de Emision"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtPuntoEmisionMod_FilteredTextBoxExtender1" runat="server" TargetControlID="txtPuntoEmisionMod" FilterType="Numbers">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>

                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtSecuencialMod" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" AutoPostBack="true" OnTextChanged="txtSecuencialMod_TextChanged" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ToolTip="Secuencial"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtSecuencialMod_FilteredTextBoxExtender1" runat="server" TargetControlID="txtSecuencialMod" FilterType="Numbers">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label12" runat="server" Text="Motivo:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtMotivo" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                                </div>
                                                <div style="display: none">
                                                    <asp:Button ID="btnBuscaprod" runat="server" OnClick="btnBuscaprod_Click" Style="display: none" Text="Button" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-7 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label13" runat="server" Text="Detalle de la Nota de Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="Label14" runat="server" Text="Producto"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtProducto" runat="server" OnBlur="CargarDatos()" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtProducto_TextChanged"></asp:TextBox>

                                                    <asp:Button ID="btnProducto" runat="server" Text="..." />

                                                    <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-6"></asp:TextBox>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                                        PopupControlID="pnlListado" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                                        TargetControlID="btnProducto">
                                                    </asp:ModalPopupExtender>
                                                </div>

                                                <div class="col-1">
                                                    <asp:Label ID="Label15" runat="server" Text="Cantidad"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCantidad" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCantidad"
                                                            FilterType="Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCantidad">
                                                        </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-1">
                                                    <div class="col-10 flex flex-just-center">
                                                        <asp:Label ID="Label16" CssClass="col-10" runat="server" Text="Iva"></asp:Label>
                                                    </div>
                                                    <div class="col-10 flex flex-just-center">
                                                        <asp:CheckBox ID="chkIva" CssClass="col-10" runat="server" />
                                                    </div>
                                                </div>

                                                <div class="col-1">
                                                    <asp:Label ID="Label17" runat="server" Text="Costo Uni."></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCostoUnitario" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtCostoUnitario"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCostoUnitario">
                                                        </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-1">
                                                    <asp:Label ID="Label18" runat="server" Text="Descuento"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtDescuento" runat="server" CssClass="col-9" ForeColor="#0000CC" AutoPostBack="True" OnTextChanged="txtDescuento_TextChanged"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtDescuento"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtDescuento">
                                                        </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-1">
                                                    <asp:Label ID="Label19" runat="server" Text="Costo Total"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCostoTotal" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" Enabled="False"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtCostoTotal"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCostoTotal">
                                                        </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-1 caja">
                                                    <asp:Button ID="cmdAgregar" runat="server" CssClass="col-10" Text="Agregar" OnClick="cmdAgregar_Click" />
                                                </div>
                                            </div>

                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:GridView ID="grdDetalleFact" runat="server" AutoGenerateColumns="False" Width="100%"
                                                    OnRowCancelingEdit="grdDetalleFact_RowCancelingEdit" OnRowDeleting="grdDetalleFact_RowDeleting"
                                                    OnRowEditing="grdDetalleFact_RowEditing" OnRowUpdating="grdDetalleFact_RowUpdating" ToolTip="Detalle de Items"
                                                    OnRowCommand="grdDetalleFact_RowCommand" CssClass="table"
                                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Producto">
                                                            <EditItemTemplate>
                                                                <asp:Label ID="txtCodigoProd" Text='<%# Bind("CODIGOPRINCIPAL") %>' runat="server"></asp:Label>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoProd" Text='<%# Bind("CODIGOPRINCIPAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Descripcion">
                                                            <EditItemTemplate>
                                                                <asp:Label ID="txtDescripcion" Text='<%# Bind("DESCRIPCION") %>' runat="server"></asp:Label>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripcion" Text='<%# Bind("DESCRIPCION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Cantidad">
                                                            <EditItemTemplate>
                                                                <asp:Label ID="txtCantidad" Text='<%# Bind("CANTIDAD") %>' runat="server"></asp:Label>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCantidad" Text='<%# Bind("CANTIDAD") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Iva">
                                                            <EditItemTemplate>

                                                                <asp:Label ID="txtIva" Text='<%# Bind("TARIFAIVA") %>' runat="server"></asp:Label>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblIva" Text='<%# Bind("TARIFAIVA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Precio">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="txtValor" Text='<%# Bind("PRECIO") %>' Width="50px" runat="server"></asp:TextBox>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValor" Text='<%# Bind("PRECIO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Descuento">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="txtDescuento" runat="server" Text='<%# Bind("DESCUENTO") %>'></asp:TextBox>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescuento" Text='<%# Bind("DESCUENTO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Costo Total">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="txtCostoTotal" runat="server" Text='<%# Bind("COSTO") %>'></asp:TextBox>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCostoTotal" Text='<%# Bind("COSTO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                                        <asp:CommandField HeaderText="Delete" ShowDeleteButton="True"
                                                            ShowHeader="True" EditImageUrl="~/icon/edit-undo.png" />
                                                    </Columns>
                                                </asp:GridView>
                                                <asp:Label ID="lblGrilla" runat="server" Style="display: none"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label20" runat="server" Text="Datos Adicionales" ForeColor="#000066" CssClass="txt-medium" Font-Bold></asp:Label>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label22" runat="server" Text="No. Items:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtNoItems" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtNoItems"
                                                            FilterType="Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNoItems">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label23" runat="server" Text="SubTotal Desc. Liquido Sin IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtSubtotLiqSinIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtSubtotLiqSinIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtSubtotLiqSinIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label24" runat="server" Text="SubTotal Desc. Liquido con IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtSubtotLiqConIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" TargetControlID="txtSubtotLiqConIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtSubtotLiqConIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label25" runat="server" Text="Valor Total Descuentos:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtTotDescuentos" runat="server" Font-Bold="True" CssClass="col-9 txt-align-right">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" TargetControlID="txtTotDescuentos"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTotDescuentos">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label26" runat="server" Text="Valor Trans.:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtTransporte" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtTransporte_TextChanged">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" TargetControlID="txtTransporte"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTransporte">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>
                                                    <div style="display: none">
                                                        <asp:TextBox ID="txtCodPorcentaje" runat="server" Width="30px" Style="display: none"></asp:TextBox>
                                                        <asp:Label ID="lblGrillaEstado" runat="server" Style="display: none"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-5 caja">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label21" runat="server" Text="TOTALES" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label27" runat="server" Text="SubTotal Con IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtSubTotConIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" TargetControlID="txtSubTotConIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtSubTotConIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label28" runat="server" Text="SubTotal Sin IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtSubTotSinIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" TargetControlID="txtSubTotSinIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtSubTotSinIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label29" runat="server" Text="Desc.Adic con IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtDesAdConIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtDesAdConIva_TextChanged">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" TargetControlID="txtDesAdConIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtDesAdConIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label30" runat="server" Text="Desc.Adic sin IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtDesAdSinIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtDesAdSinIva_TextChanged">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" TargetControlID="txtDesAdSinIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtDesAdSinIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label31" runat="server" Text="Valor IVA:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:DropDownList ID="cmbPorctajeIva" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbPorctajeIva_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                                            <asp:TextBox ID="txtValorIva" runat="server" CssClass="col-9 txt-align-right" Enabled="false" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" TargetControlID="txtValorIva"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorIva">
                                                        </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-6">
                                                            <asp:Label ID="Label32" runat="server" Text="Total Factura:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtTotalFactura" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" TargetControlID="txtTotalFactura"
                                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTotalFactura">
                                                        </asp:FilteredTextBoxExtender>
                                                            <asp:TextBox ID="txtIvaValor" runat="server" CssClass="col-9" Font-Bold="True" Style="display: none"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel3">
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:ImageButton ID="cmdModifica" runat="server" CssClass="itemMenuSelec"
                            Height="29px" ImageUrl="~/icon/3floppy_unmount.png"
                            Width="26px" OnClick="cmdModifica_Click" ToolTip="Modificar Factura"
                            Visible="False" />
                        <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnSri" runat="server" CssClass="col-10" Text="Enviar SRI" OnClick="btnSri_Click" />
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay" value="Cancel" type="button" />
            </div>

            <div id="pnListadoCliente" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="ListadoClientes.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <input id="Hidden" type="hidden" />

            <div class="popup_Buttons" style="display: none">
                <input id="Button1" value="Cancel" type="button" />
                <input id="Button2" value="Cancel" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
                <input id="btnOkayi" value="Cancel" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
                <input id="btnOkay1" value="Cancel" type="button" />

            </div>
            <div id="Div1" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="ListadoClientes.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>
            <input id="Hidden1" type="hidden" />

            <div id="pnlListado" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="listadoProductos.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>
            <input id="Hiddeni" type="hidden" />

            <div id="pnListadoFacturas" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="ListFacturas.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>
            <input id="txtNumDocumento1" type="hidden" />
            <input id="txtEstablecimiento1" type="hidden" />
            <input id="txtPuntoEmision1" type="hidden" />
            <input id="txtSecuencial1" type="hidden" />
            <input id="txtRucEmp1" type="hidden" />

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
