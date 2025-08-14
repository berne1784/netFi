<%@ Page Language="C#" Title="Notas de Crédito Servicios Financiero" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="FactNotasCreditoTransa.aspx.cs" Inherits="Facturacion_FactNotasCreditoTransa" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayS() {
            document.getElementById('<%=txtParametros.ClientID %>').value = window.parent.document.getElementById('HiddenS').value;
            __doPostBack("<%= btnCargaDatos.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= btnDatosCuenta.UniqueID %>", "");
        }

        function DatosCuenta() {
            __doPostBack("<%= btnDatosCuenta.UniqueID %>", "");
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
            <div class="col-10 flex flex-wrap flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Notas de Crédito Servicios Financiero" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div style="display: none">
                    <asp:TextBox ID="txtParametros" runat="server"></asp:TextBox>
                    <asp:Label ID="lblDocumento" runat="server"></asp:Label>
                    <asp:Button ID="btnCargaDatos" runat="server" Text="Button" Style="display: none" OnClick="btnCargaDatos_Click" />
                </div>
                <div class="col-6 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label20" runat="server" Text="Datos de la Factura" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Número Factura:"></asp:Label>
                            </div>
                            <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-2">
                                    <asp:TextBox ID="txtEstFactura" Enabled="false" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtPuntoEmiFactura" Enabled="false" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtSecuencialFactura" Enabled="false" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:Button ID="btnBuscaFacturas" OnClick="btnBuscaFacturas_Click" runat="server" Text="..." />
                                    <input id="HiddenS" type="hidden" />
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Cliente:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNomRazonSocial" Enabled="false" runat="server" ForeColor="#0000CC" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label13" runat="server" Text="Direc.Cliente:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDireccion" Enabled="false" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label14" runat="server" Text="Telf.Cliente:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTelefonos" Enabled="false" runat="server" ForeColor="#0000CC" CssClass="col-4"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label15" runat="server" Text="CI / RUC :"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTipoIdentificacion" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txtCedRuc" Enabled="false" runat="server" CssClass="col-5" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label16" runat="server" Text="Correo Electrónico:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtEmail" Enabled="false" runat="server" ForeColor="#0000CC" CssClass="col-7"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="col-5 caja">
                        <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label21" runat="server" Text="Datos de la Nota de Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label22" runat="server" Text="Nro. Nota Credito:"></asp:Label>
                            </div>
                            <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-3">
                                    <asp:TextBox ID="txtEstaNotaCred" Enabled="false" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtPuntoEmiCred" Enabled="false" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtSecuencialNotaCred" Enabled="false" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label19" runat="server" Text="Fecha Emisión:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtFechaEmision" Enabled="false" CssClass="col-3" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-4">
                                <asp:Label ID="Label17" runat="server" Text="Total Nota Credito:" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtTotalNotaCredito" Enabled="false" CssClass="col-5 txt-medium txt-align-right" runat="server" Font-Bold="true" ForeColor="#000066"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label24" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDetalleFact" EmptyDataText="No existe detalle."
                                runat="server" AutoGenerateColumns="False" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                Width="100%" CssClass="table">
                                <Columns>
                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProd" Text='<%# Bind("CODIGOPRINCIPAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcion" Text='<%# Bind("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidad" Text='<%# Bind("CANTIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Iva">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIva" Text='<%# Bind("TARIFAIVA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Precio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Bind("PRECIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Descuento">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescuento" Text='<%# Bind("DESCUENTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Costo Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCostoTotal" Text='<%# Bind("COSTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <asp:Label ID="lblGrilla" runat="server" Style="display: none"></asp:Label>
                        <asp:Label ID="lblGrillaEstado" runat="server" Style="display: none"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja">
                            <div class="col-10">
                                <div class="col-10 flex" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label39" runat="server" Text="Datos Adicionales" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label28" runat="server" Text="No. Items:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtNoItems" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label27" runat="server" Text="SubTot.Desc.Liq.sin IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubtotLiqSinIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label29" runat="server" Text="SubTot.Desc.Liq.con IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <!--ELIMINAR-->
                                        <asp:TextBox ID="txtSubtotLiqConIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label30" runat="server" Text="Valor Total Descuentos:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtTotDescuentos" Enabled="false" runat="server" Font-Bold="True" CssClass="col-9 txt-align-right">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label31" runat="server" Text="Valor Trans:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtTransporte" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <asp:TextBox ID="txtCodPorcentaje" runat="server" Width="30px" Style="display: none"></asp:TextBox>

                            </div>
                        </div>

                        <div class="col-5 caja">
                            <div class="col-10">

                                <div class="col-10 flex" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label32" runat="server" Text="TOTALES" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label33" runat="server" Text="SubTotal Con IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubTotConIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label34" runat="server" Text="SubTotal Sin IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubTotSinIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label35" runat="server" Text="Desc.Adic con IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtDesAdConIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label36" runat="server" Text="Desc.Adic sin IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtDesAdSinIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label37" runat="server" Text="Valor IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:DropDownList ID="cmbPorctajeIva" Enabled="false" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="cmbPorctajeIva_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:TextBox ID="txtValorIva" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label38" runat="server" Text="Total Factura:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtTotalFactura" Enabled="false" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                        <asp:TextBox ID="txtIvaValor" Enabled="false" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="30px" Height="16px" Style="display: none"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label23" runat="server" Text="Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo Transacción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:RadioButtonList ID="rblTipoTransaccion" AutoPostBack="true" OnSelectedIndexChanged="rblTipoTransaccion_SelectedIndexChanged" CssClass="col-10 txt-small" TextAlign="Right" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Selected="True" Value="TN">Transacción Nomal</asp:ListItem>
                                <asp:ListItem Value="OT">Otras transacciones</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px" id="divTransacciones" runat="server">
                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="lblDescripcionTransaccion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Producto:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoProducto" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:DropDownList ID="ddlProducto" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlProducto_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Transacción:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoTransaccion" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:DropDownList ID="ddlTransaccion" AutoPostBack="true" OnSelectedIndexChanged="ddlTransaccion_SelectedIndexChanged" CssClass="col-5" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Concepto:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoConcepto" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:DropDownList ID="ddlConcepto" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlConcepto_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="col-10" id="divDatosSocio" runat="server" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label8" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Número Cuenta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNumeroCuenta" OnBlur=" DatosCuenta();" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:Button ID="btnBuscaNumeroCuenta" runat="server" Text="..." />
                                <asp:TextBox ID="txtNombreCuenta" CssClass="col-7" runat="server" Enabled="false"></asp:TextBox>
                                <asp:Button ID="btnDatosCuenta" runat="server" Text="Button" Style="display: none" OnClick="btnDatosCuenta_Click" />
                                <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" CancelControlID="btnCancel"
                                    Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                    PopupControlID="Panel1" TargetControlID="btnBuscaNumeroCuenta">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />
                                <div class="popup_Buttons" style="display: none">
                                    <input id="btnOkay" value="Done" type="button" />
                                    <input id="btnCancel" value="Cancel" type="button" />
                                </div>
                                <div id="Panel1" style="display: none;">
                                    <iframe id="frameeditexpanse" frameborder="0" src="../ListadoSocioPopup.aspx?tipo=0&producto=<%= txtCodigoProducto.Text %>&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Socio:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoSocio" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txtNombreSocio" Enabled="false" CssClass="col-7" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Saldo Disponible:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtSaldoDisponible" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Saldo Total:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtSaldoTotal" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label18" runat="server" Text="Motivo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMotivo" Height="50px" TextMode="MultiLine" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelS" Drag="true"
                OkControlID="btnOkayS" PopupControlID="pnlBuscarSoli"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayS" value="Done" type="button" />
                <input id="btnCancelS" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarSoli" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
