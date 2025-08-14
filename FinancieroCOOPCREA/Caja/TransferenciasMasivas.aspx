<%@ Page Language="C#" Title="Transferencias Masivas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="TransferenciasMasivas.aspx.cs" Inherits="Caja_TransferenciasMasivas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCabecera();
            setScrollPosDetalle();
        }

        function saveScrollPosCabecera() {
            try {
                document.getElementById("<%=scrollPosCabecera.ClientID%>").value = document.getElementById("divScrollCabecera").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCabecera() {
            try {
                document.getElementById("divScrollCabecera").scrollTop = document.getElementById("<%=scrollPosCabecera.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosCabecera" name="scrollPosCabecera" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Transferencias Masivas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Número de Carga:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblNumeroCarga" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Cuenta:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNumeroCuentaOrigen" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlProductos" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProductos_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Código Producto Origen:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblCodigoProductoOrigen" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Saldo Disponible:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblSaldoDisponible" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Total Carga:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblTotalCarga" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Seleccionar Archivo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:FileUpload ID="FileUploadArchivo" CssClass="col-9" runat="server" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nueva Carga" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnCargarArchivo" CssClass="col-10" runat="server" Text="Cargar Archivo" OnClick="btnCargarArchivo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnConfirma" CssClass="col-10" runat="server" Text="Gen. Transferencia" OnClick="btnConfirma_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollCabecera" onscroll="saveScrollPosCabecera();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top:5px">
                        <asp:GridView ID="grdCabecera" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado ninguna carga..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdCabecera_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="# Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCargaGRDCAB" Text='<%# Bind ("NUMERO_CARGA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDCAB" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCargaGRDCAB" Text='<%# Bind ("FECHA_CARGA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Débito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaDebitoGRDCAB" Text='<%# Bind ("FECHA_DEBITO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Prod.Origen">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProdOrigenGRDCAB" Text='<%# Bind ("COD_PROD_ORIGEN") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta Origen">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaOrigenGRDCAB" Text='<%# Bind ("CUENTA_ORIGEN") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Tran.Débito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTransaDebitoGRDCAB" Text='<%# Bind ("CODIGO_TRAN_DEB") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Concepto.Débito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoConceptoDebitoGRDCAB" Text='<%# Bind ("CODIGO_CONCEP_DEB") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalCargaGRDCAB" Text='<%# Bind ("TOTAL_CARGA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDCAB" Text='<%# Bind ("ESTADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar_carga" Text="" ControlStyle-CssClass="txt-small fa fa-eye txt-big color-blue-horizon"></asp:ButtonField>

                                <asp:ButtonField CommandName="eliminar_carga" ButtonType="Link" Text="" ItemStyle-ForeColor="#cc0000" ControlStyle-CssClass="txt-small fa fa-trash-o txt-big"></asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div style="display:none">
                    <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoTransaccion" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoConcepto" runat="server"></asp:Label>

                    <asp:Label ID="lblNumeroRegistroCab" runat="server"></asp:Label>
                    <asp:Label ID="lblNumeroRegistroDet" runat="server"></asp:Label>

                    <asp:Label ID="lblNumeroCargaDet" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoSocioOrigenDet" runat="server"></asp:Label>
                    <asp:Label ID="lblNumeroCuentaOrigenDet" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoSocioDestinoDet" runat="server"></asp:Label>
                    <asp:Label ID="lblCuenNroCtaDestinoDet" runat="server"></asp:Label>
                    <asp:Label ID="lblCuentaOrigenAUX" runat="server"></asp:Label>
                    
                </div>

                <div class="col-10" style="margin-top: 5px">
                    <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top:5px">
                        <asp:GridView ID="grdDetalle" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado el detalle de la carga seleccionada..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDetalle_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="# Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCargaGRDDET" Text='<%# Bind ("NUMERO_CARGA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Socio Ori.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioOrigenGRDDET" Text='<%# Bind ("CODIGO_SOCIO_ORIGEN") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Secuencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroSecuenciaGRDDET" Text='<%# Bind ("NUM_SEC") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Cta.Ori.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCuentaOrigenGRDDET" Text='<%# Bind ("CUEN_NRO_CTA_ORIGEN") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDDET" Text='<%# Bind ("VALOR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDDET" Text='<%# Bind ("ESTADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuen.Nro.Cta.Destino">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaNumeroCtaDestinoGRDDET" Text='<%# Bind ("CUEN_NRO_CTA_DESTINO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Concepto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblConceptoGRDDET" Text='<%# Bind ("CONCEPTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoGRDDET" Text='<%# Bind ("TIPO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Transa">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaTransaGRDDET" Text='<%# Bind ("FECHA_TRANSA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCargaGRDDET" Text='<%# Bind ("FECHA_CARGA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Prod.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProductoGRDDET" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Transa.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTransaccionGRDDET" Text='<%# Bind ("CODIGO_TRANSACCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Concepto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoConceptoGRDDET" Text='<%# Bind ("CODIGO_CONCEPTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Socio.Destino">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioDestinoGRDDET" Text='<%# Bind ("CODIGO_SOCIO_DESTINO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="eliminar_carga_det" ButtonType="Link" Text="" ItemStyle-ForeColor="#cc0000" ControlStyle-CssClass="txt-small fa fa-trash-o txt-big"></asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnCargarArchivo"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
