<%@ Page Language="C#" MasterPageFile="~/principal.master"  AutoEventWireup="true" CodeFile="IngresoCompras.aspx.cs" Inherits="Compras_IngresoCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script language="javascript" type="text/javascript">
        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayProd() {
            document.getElementById('<%=txtCodProv.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= txtCodProv.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCod.ClientID %>').value = window.parent.document.getElementById('hddNumero').value;
            __doPostBack("<%= cmbBuscar.UniqueID %>", "");
        }
        function Cancelar() {
            /*document.getElementById('<=txtCod.ClientID %>').value = "";
            __doPostBack("<= cmbBuscar.UniqueID %>", "");*/
        }

        function NewExpanseOkay1() {
        }
        function Cancelar1() {
            __doPostBack("<%= cmbBuscar.UniqueID %>", "");
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelXML').click();
        }


        function cancelBF() {
            window.parent.document.getElementById('btnCancelDOCUPDF').click();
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

                //alert(options);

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
            alert("No hay impresoras instaladas");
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

        function NuevaPestanaProveedor(sRazonSocio, sRepresentante, sCallePrincipal, sTelefono, sNumeroID, Email, sNumeroAutorizacion, sActiva) {
            window.open('../Compras/mantenimientoProveedores.aspx?sRazonSocio=' + (sRazonSocio) + '&sRepresentante=' + (sRepresentante) +
                                                                  '&sCallePrincipal=' + (sCallePrincipal) + '&sTelefono=' + (sTelefono) +
                                                                  '&sNumeroID=' + (sNumeroID) + '&Email=' + (Email) +
                                                                  '&sNumeroAutorizacion=' + (sNumeroAutorizacion) + '&sActiva=' + (sActiva), '_ blank');
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="Server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalleFact();
            setScrollPosImpuestos();
        }

        //************************************************************************************
        function saveScrollPosDetalleFact() {
            try {
                document.getElementById("<%=scrollPosDetalleFact.ClientID%>").value = document.getElementById("divDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleFact() {
            try {
                document.getElementById("divDetalle").scrollTop = document.getElementById("<%=scrollPosDetalleFact.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //*************************************************************************************
        function saveScrollPosImpuestos() {
            try {
                document.getElementById("<%=scrollPosImpuestos.ClientID%>").value = document.getElementById("divImpuestos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosImpuestos() {
            try {
                document.getElementById("divImpuestos").scrollTop = document.getElementById("<%=scrollPosImpuestos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDetalleFact" name="scrollPosDetalleFact" value="0" runat="server" />
    <input type="hidden" id="scrollPosImpuestos" name="scrollPosImpuestos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTiposCajaChica" name="scrollPosTiposCajaChica" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Ingreso de Compras" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja"></div>
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label1ET" runat="server" Text="Cód. Compra:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCod" runat="server" CssClass="color-blue-horizon col-4" Font-Bold="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label1TD" runat="server" Text="Tipo de Documento:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodTipDoc" runat="server" AutoPostBack="True" Font-Bold="True" OnTextChanged="txtCodTipDoc_TextChanged" TabIndex="1" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipDoc" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipDoc_SelectedIndexChanged" CssClass="col-7">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label1NF" runat="server" Text="Número Factura:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNFac1" runat="server" CssClass="col-2" Font-Bold="True" MaxLength="3"></asp:TextBox>
                            <asp:TextBox ID="txtNFac2" runat="server" CssClass="col-2" Font-Bold="True" MaxLength="3"></asp:TextBox>
                            <asp:TextBox ID="txtNFac3" runat="server" CssClass="col-5" Font-Bold="True" MaxLength="9" AutoPostBack="True" OnTextChanged="txtNFac3_TextChanged"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label1FF" runat="server" Text="Fecha Fact.:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <cc1:DatePicker Width="85px" ID="txtFechaFact" runat="server" />
                        </div>
                    </div>
                </div>
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-10">
                            <asp:Label ID="Label1EP" runat="server" Text="Proveedor"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodProv" runat="server" AutoPostBack="True" CssClass="col-2" Font-Bold="True" OnTextChanged="txtCodProv_TextChanged"></asp:TextBox>
                            <asp:DropDownList ID="ddlNomProv1" runat="server" AutoPostBack="True" Enabled="false" CssClass="col-7" OnSelectedIndexChanged="ddlNomProv1_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-10">
                            <asp:TextBox ID="txtNomProv2" runat="server" CssClass="col-7"></asp:TextBox>
                            <asp:Button ID="btnBuscaProveedor" runat="server" Text="..." Visible="true" />
                            <asp:LinkButton ID="lnkCargarXML" runat="server" Text=" X M L " Font-Bold="true" CssClass="txt-medium" OnClick="lnkCargarXML_Click"></asp:LinkButton>
                            <input id="hidCodigoProv" type="hidden" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" CancelControlID="btnCancel"
                                Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkayProd();"
                                PopupControlID="Panel123" TargetControlID="btnBuscaProveedor">
                            </asp:ModalPopupExtender>
                            <input id="Hidden12" type="hidden" />
                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkay" value="Done" type="button" />
                                <input id="btnCancel" value="Cancel" type="button" />
                            </div>
                            <div id="Panel123" style="display: none;">
                                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1ED" runat="server" Text="Dirección:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDirProv" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Teléfono:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtTelfProv" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Num. Casa:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtNumProvCasa" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="CI/RUC:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtCIRUCProv" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Tipo RISE:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtRISEProv" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-10">
                            <asp:Label ID="Label7" runat="server" Text="Autorización SRI#"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtSRIProv" runat="server" CssClass="col-10" MaxLength="49"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-3 caja"></div>
            </div>

            <div class="col-10 flex flex-just-s-between">
                <div class="col-3">
                    <div class="col-10 flex flex-just-s-between flex-align-items-center">
                        <div style="width: calc(50% - 15px);">
                            <table class="table col-10">
                                <tr>
                                    <td class="table-header color-white bg-blue-horizon"><b class="txt-medium">ESTADO COMPRA</b></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblContabilizado" runat="server" Font-Bold="True" class="txt-big" ForeColor="#000099"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblNumCompra" runat="server" Font-Bold="True" class="txt-medium" ForeColor="#000099"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblEstado" runat="server" Font-Bold="True" class="txt-big" ForeColor="#000099"></asp:Label></td>
                                </tr>
                            </table>
                        </div>

                        <div class="col-5">
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Contabilización" OnClientClick="this.disabled=true; this.value='Contabilizando...'" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" Style="margin-bottom: 8px;" />
                            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Revisión Contabilización" CssClass="col-10" />
                        </div>
                    </div>
                </div>

                <div class="col-3">
                    <div class="col-10 flex flex-just-s-between flex-align-items-center">
                        <asp:Label ID="lblCodCompras" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoItem" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNumLineaDetalle" runat="server" Visible="False" Style="margin-bottom: 8px;"></asp:Label>
                    </div>

                </div>

                <div class="col-3">
                    <div class="col-10 flex flex-just-s-between flex-align-items-center">
                        <asp:Label ID="lblEtiquetaNotCred" runat="server" Font-Size="10pt" Text="Nota de Credito a la Factura : " Font-Bold="True"></asp:Label>
                        <asp:Label ID="lblCodCompraNotCred" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#0000CC" Style="margin-bottom: 8px;"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-s-between flex-align-items-center">
                        <asp:Label ID="lblA" runat="server" Visible="False" Style="margin-bottom: 8px;"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 8px;">
                        <p class="txt-small">Fecha Registro:</p>
                        <cc1:DatePicker ID="txtFecReg" runat="server" Width="90" />
                    </div>

                    <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 8px;">
                        <p class="txt-small">Tipo Doc. Comp.</p>
                        <div>
                            <asp:TextBox ID="txtTipoDocCod" runat="server" AutoPostBack="True" CssClass="configuracionControles" Font-Bold="True" OnTextChanged="txtTipoDocCod_TextChanged" Width="30px"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoDocComp" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="ddlTipoDocComp_SelectedIndexChanged" Width="150px">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 8px;">
                        <p class="txt-small">Cod. Sustento:</p>
                        <div>
                            <asp:TextBox ID="txtCodSust" runat="server" AutoPostBack="True" CssClass="configuracionControles" Font-Bold="True" OnTextChanged="txtCodSust_TextChanged" Width="30px"></asp:TextBox>
                            <asp:DropDownList ID="ddlDescSust" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="ddlDescSust_SelectedIndexChanged" Width="180px">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 8px;">
                        <asp:CheckBox ID="chkAfectaInv" runat="server" Text="Afecta Inventario" />
                    </div>

                    <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 8px;">
                        <p class="txt-small">Bodega:</p>
                        <div>
                            <asp:TextBox ID="txtCodBodega" runat="server" AutoPostBack="True" CssClass="configuracionControles" Font-Bold="True" OnTextChanged="txtCodBodega_TextChanged" TabIndex="1" Width="30px"></asp:TextBox>
                            <asp:DropDownList ID="ddlDesBodega" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="ddlDesBodega_SelectedIndexChanged" Width="150px">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-just-s-around flex-align-items-center" style="margin: 15px 0;">
                <div class="col-1 caja">
                    <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                    <asp:Button ID="btnRegresar" runat="server" Text="Regresar" CssClass="col-10 bg-blue-horizon" OnClick="btnRegresar_Click" />
                </div>
                <div class="col-1 caja">
                    <asp:Button ID="btnCajaChica" runat="server" Text="Caja Chica" CssClass="col-10" OnClick="btnCajaChica_Click" />
                </div>
                <div class="col-1 caja">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                </div>
                <div class="col-1 caja">
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                </div>
                <div class="col-1 caja">
                    <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                </div>
                <div class="col-1 caja">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                </div>
                <div class="col-1">
                    <asp:ImageButton ID="imgBtnRide" ImageUrl="~/icon/ver_ride.png" OnClick="imgBtnRide_Click" runat="server" Width="60px" />
                </div>
            </div>

            <p class="col-10" style="margin-bottom: 15px;">
                <asp:Label ID="elmensaje" runat="server" Text="Ingrese datos de Cabecera de Compras" CssClass="col-10 txt-big color-blue-horizon txt-align-center"></asp:Label>
            </p>

            <table style="margin-bottom: 15px;" class="col-10">
                <tr>
                    <td class="txt-small">Tipo Item</td>
                    <td class="txt-small">Iva</td>
                    <td class="txt-small">Retencion</td>
                    <td class="txt-small">SubTotal</td>
                    <td class="txt-small">Ing Gasto</td>
                    <td rowspan="2" style="width: 80px">
                        <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" CssClass="botonesFormularios" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:DropDownList ID="cmbTipo" AutoPostBack="true" OnSelectedIndexChanged="cmbTipo_SelectedIndexChanged" runat="server" Width="100%">
                            <asp:ListItem Selected="True" Value="1">Activos</asp:ListItem>
                            <asp:ListItem Value="2">Suministros</asp:ListItem>
                            <asp:ListItem Value="3">Gastos</asp:ListItem>
                            <asp:ListItem Value="4">Otros</asp:ListItem>
                            <asp:ListItem Value="5">Inventario</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkIva" runat="server" AutoPostBack="True" OnCheckedChanged="chkIva_CheckedChanged" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chkRet" runat="server" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotalCosto" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkIngGasto" runat="server" />
                    </td>
                </tr>
            </table>

            <div class="col-10">
                <asp:GridView ID="grdDetCompra" runat="server" Width="100%" AutoGenerateColumns="false" OnRowCommand="grdDetCompra_RowCommand1" CssClass="table col-10" Style="margin-bottom: 15px;">
                    <Columns>
                        <asp:TemplateField HeaderText="#">
                            <ItemTemplate>
                                <asp:Label ID="lblNumero" Text='<%# Eval("numero") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo Item">
                            <ItemTemplate>
                                <asp:Label ID="lblTipoItem" Text='<%# Eval("nombreitem") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iva">
                            <ItemTemplate>
                                <asp:Label ID="lblIva" Text='<%# Eval("iva") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ret">
                            <ItemTemplate>
                                <asp:Label ID="lblRet" Text='<%# Eval("ret") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="SubTotal">
                            <ItemTemplate>
                                <asp:Label ID="lblCostoTotal" Text='<%# Eval("costototal") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iva Gast">
                            <ItemTemplate>
                                <asp:Label ID="lblIvaGasto" Text='<%# Eval("ivagasto") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Detalle">
                            <ItemTemplate>
                                <asp:Label ID="lblDetalle" Text='<%# Eval("detalle") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-Width="100px">
                            <ItemStyle Width="100px" CssClass="txt-medium" />
                        </asp:ButtonField>
                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-Width="100px">
                            <ItemStyle Width="100px" CssClass="color-desire txt-medium" />
                        </asp:ButtonField>
                    </Columns>
                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                </asp:GridView>
            </div>

            <div class="flex flex-just-s-between col-10" style="margin-bottom: 15px; margin-top: 10px;">
                <div class="col-2">
                    <asp:Button ID="cmdElaborarRetencion" runat="server" CssClass="col-10" Text="Elaborar Retencion" OnClick="cmdElaborarRetencion_Click" Style="margin-bottom: 10px;" />
                    <asp:Button ID="cmdFormasPagos" runat="server" CssClass="col-10" OnClick="cmdFormasPagos_Click" Text="Formas de Pagos" Style="margin-bottom: 10px;" Visible="false" />

                    <table class="table col-10" style="margin-bottom: 15px;">
                        <tr class="table-header color-white bg-blue-horizon">
                            <td><b class="txt-medium color-white">Porcentaje IVA</b></td>
                        </tr>
                        <tr>
                            <td>
                                <span class="txt-medium">
                                    <asp:CheckBox ID="chkPagaIvaTransp" runat="server" Text="Paga IVA Transporte" CssClass="txt-medium" Style="font-size: 15px !important;" /></span>
                            </td>
                        </tr>
                    </table>

                    <table class="table col-10">
                        <tr class="table-header color-white bg-blue-horizon">
                            <td><span class="txt-medium color-white">Datos Transporte</span></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>Valor Transporte:</td>
                            <td>
                                <asp:TextBox ID="sn_ccom_valor_trans" runat="server" Font-Bold="True" Width="50px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Porcentaje Transporte</td>
                            <td>
                                <asp:TextBox ID="sn_ccom_porc_trans" runat="server" Font-Bold="True" Width="50px">0</asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </div>

                <div class="col-2">
                    <table class="table col-10" style="margin-bottom: 15px;">
                        <tr>
                            <td>Retención Iva. </td>
                            <td>
                                <asp:TextBox ID="txtRetIva" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="50px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="etiquetaFormulario">Retención Fte. </td>
                            <td>
                                <asp:TextBox ID="txtRetFte" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="50px">0</asp:TextBox>
                            </td>
                        </tr>
                    </table>

                    <table class="table col-10">
                        <tr>
                            <td class="table-header color-white bg-blue-horizon" colspan="2">Datos ICE</td>
                        </tr>
                        <tr>
                            <td>Base Imp. ICE: </td>
                            <td>
                                <asp:TextBox ID="sn_ccom_baseimponibleice" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Código ICE: </td>
                            <td>
                                <asp:TextBox ID="sn_cod_porcentaje_ice" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="30px">1</asp:TextBox>
                                <asp:TextBox ID="sn_ccom_porcentajeice" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="60px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Porcentaje ICE: </td>
                            <td>
                                <asp:TextBox ID="sn_ccom_valorice" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Valor del ICE:</td>
                            <td>
                                <asp:TextBox ID="sn_ccom_valorice0" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </div>

                <div class="col-2">
                    <table class="table col-10">
                        <tr>
                            <td class="table-header color-white bg-blue-horizon" colspan="2">TOTALES CON IVA</td>
                        </tr>
                        <tr>
                            <td>Neto Con Iva: </td>
                            <td>
                                <asp:TextBox ID="txtnetIVA" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Desc.Porc.IVA: </td>
                            <td>
                                <asp:TextBox ID="txtDesPIVA" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Desc.Valor.IVA: </td>
                            <td>
                                <asp:TextBox ID="txtDesVIVA" runat="server" CssClass="configuracionControles" Enabled="false" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Valor IVA: </td>
                            <td class="estilo2">
                                <asp:DropDownList ID="cmbPorctajeIva" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbPorctajeIva_SelectedIndexChanged"
                                    Width="80px" CssClass="configuracionControles">
                                </asp:DropDownList>
                                <asp:TextBox ID="txtValIVA2" runat="server" CssClass="configuracionControles" Enabled="false" Font-Bold="True" Width="60px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Subtotal con IVA: </td>
                            <td>
                                <asp:TextBox ID="txtSubTIVA" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                            <td>
                                <asp:TextBox ID="txtCodPorcentaje" runat="server" Style="display: none" Width="30px"></asp:TextBox>
                                <asp:TextBox ID="txtCcomPorcIva" runat="server" Style="display: none" Width="30px"></asp:TextBox>
                                <asp:TextBox ID="txtValIVA1" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="30px"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </div>

                <div class="col-2">
                    <table class="table col-10">
                        <tr>
                            <td class="table-header color-white bg-blue-horizon" colspan="2">TOTALES SIN IVA</td>
                        </tr>
                        <tr>
                            <td>Neto sin Iva: </td>
                            <td>
                                <asp:TextBox ID="txtNetSinIVA" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Desc.Porc. sin IVA: </td>
                            <td>
                                <asp:TextBox ID="txtDesPSinIVA" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Desc.Valor.IVA: </td>
                            <td>
                                <asp:TextBox ID="txtDesVSinIVA" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;&nbsp;</td>
                            <td>&nbsp;&nbsp;</td>
                        </tr>
                        <tr>
                            <td>Subtotal sin IVA: </td>
                            <td>
                                <asp:TextBox ID="txtSubTSinIva" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px">0</asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblCodigoActiva" runat="server"></asp:Label>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" CssClass="botonesAbrePopUp" Text="..." Style="display: none" />
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2"
                OkControlID="btnOkay2" OnOkScript="" PopupControlID="DivCheques"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>

            <div id="DivCheques" class="modal">
                <div class="modal-container" id="Div2">
                    <div class="modal-title">
                        <h3>Desgloce de Cheques</h3>
                    </div>
                    <div class="modal-content">
                        <table style="width: 100%;">
                            <tr>
                                <td>Pago Local o del Exterior</td>
                                <td>
                                    <asp:DropDownList ID="cmbElejirLocalExterior" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbElejirLocalExterior_SelectedIndexChanged" Width="200px">
                                        <asp:ListItem Value="01">Local</asp:ListItem>
                                        <asp:ListItem Value="02" Selected="True">Exterior</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Panel ID="Panel2" runat="server">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>Pais al que se efectua el Pago</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoPais" runat="server" Width="30px" AutoPostBack="True" OnTextChanged="txtCodigoPais_TextChanged"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbPais" runat="server" Width="160px" AutoPostBack="True" OnSelectedIndexChanged="cmbPais_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Aplica convenio de doble tributacion?</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optAplicaTrib" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="NA">NO</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Pago sujeto a retencion en aplicacion de la normal Legal</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optPagoSujRet" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="NA">NO</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                    <asp:Panel ID="Panel3" runat="server" Visible="false">
                                        <table width="100%">
                                            <tr>
                                                <td>

                                                    <asp:Label ID="Label1" runat="server" Text="Forma de Pago : "></asp:Label>
                                                    <asp:TextBox ID="txtCodFormaPago" runat="server" Width="30px" ReadOnly="True"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlFormaPago" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlFormaPago_SelectedIndexChanged">
                                                    </asp:DropDownList>

                                                </td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                        </table>

                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                        <input id="btnOkay2" value="Aceptar" type="button" class="botonesFormularios" style="display: none" />
                        <input id="btnCancel2" value="Cancelar" type="button" class="botonesFormularios" style="display: none" />
                        <table>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="ibGuarda0" runat="server" CssClass="itemMenuSelec" Height="50px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda0_Click" Width="50px" />
                                </td>
                                <td>

                                    <asp:Button ID="Button8" runat="server" CssClass="botonesFormularios" Text="Salir" />

                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="hddNumero" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel1" Drag="true" OkControlID="btnOkay1" OnCancelScript="Cancelar();"
                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="" runat="server"
                    class="col-10" style="height: 100vh; position: fixed; top: 0; left: 0; z-index: 100;"></iframe>
            </div>
            <asp:Button ID="cmbBuscar" runat="server" Text="Button" OnClick="cmbBuscar_Click" />

            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="Hidden1" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel11" Drag="true" OkControlID="btnOkay11" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="Panel11" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay11" value="Done" type="button" />
                <input id="btnCancel11" value="Cancel" type="button" />
            </div>
            <input id="hddCod" type="hidden" />
            <div id="Panel11" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <table style="width: 100%;">
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <label class="checkbox">
                                        <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                        <strong>Impresora por defecto</strong>
                                    </label>
                                </td>
                                <td>
                                    <div id="loadPrinters">
                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();"
                                            value="Cargar impresoras..." style="width: 122px"
                                            cssclass="botonesFormularios" />
                                        <br />
                                    </div>
                                </td>
                                <td>
                                    <div id="installedPrinters" style="visibility: hidden">
                                        <br />
                                        <label for="installedPrinterName">
                                            Seleccione una impresora instalada:</label>
                                        <select id="installedPrinterName" name="installedPrinterName">
                                        </select>
                                    </div>
                                    <br />
                                    <br />
                                    <input id="Button7" type="button" style="font-size: 1px; width: 1px;"
                                        runat="server"
                                        onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());"
                                        value="Imprime Bloque de texto..." visible="false" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-5">
                    <div class="modal-header" id="Div3">
                        <div class="TitlebarLeft">
                            <h2>Comprobantes Contables</h2>
                        </div>
                        <%--<div class="TitlebarRight" onclick="cancelB();">
                        </div>--%>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <div style="overflow: auto; width: 636px; top: 48px; height: 130px">
                                <asp:GridView ID="grdComprobantesCon" runat="server" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                    OnSelectedIndexChanged="grdComprobantesCon_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo Sucursal">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRD" runat="server" ReadOnly="true" Text='<%# Eval("codigo_sucursal") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Comprobante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumComprobanteGRD" runat="server" ReadOnly="true" Text='<%# Eval("com_numero") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Concepto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConceptoGRD" runat="server" ReadOnly="true" Text='<%# Eval("com_concepto") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechasGRD" runat="server" ReadOnly="true" Text='<%# Eval("com_fecha") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblestadoGRD" runat="server" ReadOnly="true" Text='<%# Eval("com_estado") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <input id="btnOkpnlBuscar" value="SALIR" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblCodSucComCon" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblNumCom" runat="server" Visible="False"></asp:Label>
                        </div>

                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton6" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton6"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnSalirXML"
                CancelControlID="btnCancelXML"
                PopupControlID="Panel4" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="Panel4" runat="server" CssClass="modal">
                <div id="Div4" style="" class="modal-container col-8">
                    <div class="modal-header" id="Div5">
                        <div class="TitlebarLeft">
                            <h2>Facturas XML</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">

                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                            <div class="col-5 caja">
                                <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label13" runat="server" Text="Datos de la Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Carga de Archivos XML:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:FileUpload ID="fUpCargaArchivoXML" runat="server" CssClass="col-10" />
                                    </div>
                                    <div class="col-1">
                                        <asp:Button ID="btnCargarArchivoXML" runat="server" CssClass="col-10" Text="Cargar" OnClick="btnCargarArchivoXML_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label26" CssClass="color-blue-horizon" runat="server" Text="Nombre Archivo:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNombreArchivo" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label28" CssClass="color-blue-horizon" runat="server" Text="Clave de Acceso:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblClaveAcceso" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label12" CssClass="color-blue-horizon" runat="server" Text="Número de Factura:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblCodigoFactura" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label15" CssClass="color-blue-horizon" runat="server" Text="Fecha de Emisión:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblFechaEmision" runat="server"></asp:Label>
                                    </div>

                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label17" CssClass="color-blue-horizon" runat="server" Text="Dirección:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblDireccionEsta" runat="server"></asp:Label>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label16" CssClass="color-blue-horizon" runat="server" Text="Razon Social:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblRazonSocialCompra" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label18" CssClass="color-blue-horizon" runat="server" Text="ID Comprador:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblRUCProveedor" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label19" CssClass="color-blue-horizon" runat="server" Text="Dirección del Comprador:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblDireccionComprador" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label24" CssClass="color-blue-horizon" runat="server" Text="Email:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label25" CssClass="color-blue-horizon" runat="server" Text="Teléfono:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblTelefono" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                                    <div class="col-2 txt-align-center">
                                        <asp:Label ID="Label20" CssClass="color-blue-horizon" runat="server" Text="Total sin Impuestos:"></asp:Label>
                                        <br />
                                        <asp:Label ID="lblTotalSinImpuestos" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2 txt-align-center">
                                        <asp:Label ID="Label21" CssClass="color-blue-horizon" runat="server" Text="Total Descuentos:"></asp:Label>
                                        <br />
                                        <asp:Label ID="lblTotalDescuentos" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2 txt-align-center">
                                        <asp:Label ID="Label22" CssClass="color-blue-horizon" runat="server" Text="Propina:"></asp:Label>
                                        <br />
                                        <asp:Label ID="lblPropina" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2 txt-align-center">
                                        <asp:Label ID="Label23" CssClass="color-blue-horizon" runat="server" Text="Importe Total:"></asp:Label>
                                        <br />
                                        <asp:Label ID="lblImporteTotal" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnSalirXML" runat="server" Text="Salir" CssClass="col-10" Style="display: none" />
                                        <asp:Button ID="btnCargarProveedor" runat="server" Text="Cargar Proveedor" OnClick="btnCargarProveedor_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label14" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divDetalle" onscroll="saveScrollPosDetalleFact();" class="col-10 tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <div class="tablaFija col-10">
                                        <asp:GridView ID="grdDetalle" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                            Width="100%" EmptyDataText="No exist el de detalle de la Factura..." AutoGenerateColumns="false" runat="server">
                                            <Columns>
                                                <%--<asp:TemplateField HeaderText="Cod.Principal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoPrincipalGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigoPrincipal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cantidad">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCantidadGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cantidad") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Pre.Unitario">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreUnitarioGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"precioUnitario") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descuento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescuentoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descuento") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Pre.Tot.Sin Impuesto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPrecioTotSinImpuestoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"precioTotalSinImpuesto") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                    <asp:Label ID="Label27" runat="server" Text="Impuestos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divImpuestos" onscroll="saveScrollPosImpuestos();" class="col-10 tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <asp:GridView ID="grdImpuestos" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun detalle de impuestos..."
                                        HeaderStyle-CssClass="table tableHeader color-white bg-high-blue"
                                        AutoGenerateColumns="false" runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoImpGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.% IVA">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoPorceIVAGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigoPorcentaje") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tarifa IVA">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTarifaIVAGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tarifa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Base Impo.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBaseImponibleGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"baseImponible") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div>
                            <input id="btnCancelXML" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenCDOC" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderCOMP" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelCDOC" Drag="true" OkControlID="btnOkayCDOC" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelDOC" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCDOC" value="Done" type="button" />
                <input id="btnCancelCDOC" value="Cancel" type="button" />
            </div>
            <input id="hddCodCDOC1" type="hidden" />

            <div id="PanelDOC" style="display: none;" class="modalPopup">
                <iframe id="IframeCOMP" frameborder="0" src="" runat="server" scrolling="auto" class="modal-itemPopup"></iframe>
            </div>

            <asp:LinkButton ID="LinkButtonDOCUPDF" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUPDF" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUPDF" Drag="true"
                OkControlID="btnOkayDOCUPDF" PopupControlID="PanelDOCUPDF"
                TargetControlID="LinkButtonDOCUPDF">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUPDF" value="Done" type="button" />
                <input id="btnCancelDOCUPDF" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUPDF" type="hidden" />
            <div id="PanelDOCUPDF" style="display: none">
                <iframe id="IframeDOCUPDF" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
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
            <asp:PostBackTrigger ControlID="btnCargarArchivoXML" />
            <asp:PostBackTrigger ControlID="btnSalirXML" />
        </Triggers>

    </asp:UpdatePanel>
</asp:Content>