<%@ Page Language="C#" Title="Consulta de Caja Chica" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ConsultaCajaChica.aspx.cs" Inherits="Compras_ConsultaCajaChica" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob.length != 0 && sNumComprob != "0") {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('../Contabilidad/Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
                }
                else {
                    alert("No se puede recuperar el comprobante contable: " + sNumComprob + "de la Sucursal: " + sCodigoSucursal);
                }
            }
            else {
                alert("No se puede cargar el comprobante contable por que no se encuentra contabilizada.");
            }
        }

        function NuevaPestanaCompras(sNumeroCompra) {
            if (sNumeroCompra.length != 0 && sNumeroCompra != "0") {
                if (sNumeroCompra.length != 0) {
                    window.open('../Compras/Compras.aspx?sCargaCompra=1&sCodigoCompra=' + (sNumeroCompra), '_ blank');
                }
                else {
                    alert("No se puede recuperar la compra Nro: " + sNumeroCompra);
                }
            }
            else {
                alert("No se puede cargar la compra porque no existe el número...");
            }
        }

        function NuevaPestanaConprobantesCC(sNumeroCajaChica, sCodigoCajaChica, sDescripcionCaja, sCodigoSucursal, sCodigoAgencia, sValorAcredita) {
            if (sNumeroCajaChica.length != 0 && sCodigoCajaChica.length != 0 && sDescripcionCaja.length != 0 && sCodigoSucursal.length != 0 && sCodigoAgencia.length != 0) {
                window.open('../Contabilidad/Comprobantes.aspx?sCajaChica=1&sNumeroCajaChica=' + (sNumeroCajaChica) + '&sCodigoCajaChica=' + (sCodigoCajaChica) +
                                                                          '&sDescripcionCaja=' + (sDescripcionCaja) + '&sCodigoSucursal=' + (sCodigoSucursal) +
                                                                          '&sCodigoAgencia=' + (sCodigoAgencia) + '&sValorCredita=' + (sValorAcredita), '_ blank');

            }
            else {
                alert("No se puede realizar el cierre de la caja chica debido a que la información no esta completa.");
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
            setScrollPosCajaChica();
            setScrollPosDetCajaChica();
        }

        //************************************************************************************
        function saveScrollPosCajaChica() {
            try {
                document.getElementById("<%=scrollPosCajaChica.ClientID%>").value = document.getElementById("divCajaChica").scrollTop;
                }
                catch (ex) { };
            }
            function setScrollPosCajaChica() {
                try {
                    document.getElementById("divCajaChica").scrollTop = document.getElementById("<%=scrollPosCajaChica.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************************************
        function saveScrollPosDetCajaChica() {
            try {
                document.getElementById("<%=scrollPosDetCajaChica.ClientID%>").value = document.getElementById("divDetCajaChica").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetCajaChica() {
            try {
                document.getElementById("divDetCajaChica").scrollTop = document.getElementById("<%=scrollPosDetCajaChica.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosCajaChica" name="scrollPosCajaChica" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetCajaChica" name="scrollPosDetCajaChica" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="CONSULTA CAJA CHICA" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-wrap">
                    <div class="col-2 caja">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4">
                                <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                            </div>
                        </div>
                        <div class="col-10 flex flex-wrap" style="margin-top:5px">
                            <div class="col-4">
                                <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Estado:"></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoEstado" Enabled="false" CssClass="col-3" runat="server"></asp:TextBox>
                                <asp:DropDownList ID="ddlEstado" CssClass="col-6" AutoPostBack="true" OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged" runat="server">
                                    <asp:ListItem Value="A">ACTIVA</asp:ListItem>
                                    <asp:ListItem Value="C">CERRADA</asp:ListItem>
                                    <asp:ListItem Value="E">ELIMINADA</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 caja flex flex-just-center" style="margin-top: 5px">
                            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizar_Click" />
                        </div>

                        <div class="col-10 caja flex flex-just-center" style="margin-top: 5px">
                            <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                        </div>
                    </div>

                    <div class="col-8 caja">
                        <div class="col-10">
                            <div style="display: none">
                                <asp:Label ID="lblNumRegistroCC" runat="server" Text="0"></asp:Label>
                            </div>
                            <div id="divCajaChica" onscroll="saveScrollPosCajaChica();" class="col-10 tablaFija" style="overflow-y: scroll; height: 150px">
                                <asp:GridView ID="grdDatosCajaChica" Width="100%" CssClass="table" AutoGenerateColumns="false" EmptyDataText="No hay datos..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDatosCajaChica_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod.Empresa" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoEmpresaGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Sucursal" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Agencia" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoAgenciaGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Caja" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoCajaGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAJA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_CAJA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Caja.Chica">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCajaChicaGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUM_CAJA_CHICA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Apertura">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaAperturaGRDDATCAJACHICA" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_APERTURA")).ToString("dd/MM/yyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CAJA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cuenta Acredita" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                <asp:Label ID="lblCuentaAcreditaGRDDATCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUENTA_ACREDITA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                            <ItemStyle CssClass="txt-small" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="cerrar" Text="Cerrar Caja">
                                            <ItemStyle CssClass="txt-small" ForeColor="#33cc33" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-10 caja">
                    <div style="display: none">
                        <asp:Label ID="lblNumRegDetCajaChica" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="col-10">
                        <div id="divDetCajaChica" onscroll="saveScrollPosDetCajaChica();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                            <asp:GridView ID="grdDetCajaChica" Width="100%" CssClass="table" AutoGenerateColumns="false" EmptyDataText="La caja chica que ha seleccionado no tiene detalle..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDetCajaChica_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Caja" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoCajaGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAJA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CAJA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Reg." Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaRegGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_REGISTRO").ToString().Length > 0 ? Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_REGISTRO")).ToString("dd/MM/yyyy") :  DataBinder.Eval(Container.DataItem,"FECHA_REGISTRO")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodProveedorGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                            <asp:Label ID="lblNomProveedorGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROVEEDOR") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Compra" Visible="true">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkBtnNumCompraGRDDETCAJACHICA" CommandName="compra" runat="server" Text='<%# Eval("NUMERO_COMPRA") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Comprob.Conta." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumContabCompraGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUM_CONTAB_COMPRA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Asiento Conta." Visible="true">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkBtnAsientoContaGRDDETCAJACHICA" CommandName="contable" runat="server" Text='<%# Eval("ASIENTO_CONTABLE") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Periodo" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PERIODO_CONTABLE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Est.Compra">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoCompraGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_COMPRA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Retenciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRetencionesGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RETENCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Saldo Prov." Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorContabilizarGRDDETCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SALDO_PROVEEDOR") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="eliminar" Text="" ItemStyle-ForeColor="#cc0000" ControlStyle-CssClass="txt-small fa fa-trash-o txt-big">
                                        <ItemStyle ForeColor="#cc0000" CssClass="txt-small" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <div class="col-3 caja flex flex-wrap flex-just-center">
                            <asp:Label ID="Label6" runat="server" Text="Total Acreditar" CssClass="txt-medium col-10 flex flex-just-center color-blue-horizon" Font-Bold="true"></asp:Label>
                            <asp:Label ID="lblTotalAcreditar" runat="server" ForeColor="#000066" CssClass="txt-medium col-10 flex flex-just-center" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-3 caja flex flex-wrap flex-just-center">
                            <asp:Label ID="Label3" runat="server" Text="Saldo Proveedores por compra" CssClass="txt-medium col-10 flex flex-just-center color-blue-horizon" Font-Bold="true"></asp:Label>
                            <asp:Label ID="lblTotalContaCompras" runat="server" ForeColor="#000066" CssClass="txt-medium col-10 flex flex-just-center" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-3 caja">
                            <asp:Label ID="Label4" runat="server" Text="Saldo Proveedores Comprob.Conta." CssClass="txt-medium col-10 flex flex-just-center color-blue-horizon" Font-Bold="true"></asp:Label>
                            <asp:Label ID="lblTotalContaComprob" runat="server" ForeColor="#000066" CssClass="txt-medium flex flex-just-center" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-3 caja flex flex-wrap flex-just-center">
                            <asp:Label ID="Label5" runat="server" Text="Total Retenciones" CssClass="txt-medium col-10 flex flex-just-center color-blue-horizon" Font-Bold="true"></asp:Label>
                            <asp:Label ID="lblTotalRetenciones" runat="server" ForeColor="#000066" CssClass="txt-medium col-10 flex flex-just-center" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblCodigoSucursal" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoAgencia" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoCajaChica" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroCajaChica" runat="server"></asp:Label>
                <asp:Label ID="lblDescripcionCaja" runat="server"></asp:Label>
                <asp:Label ID="lblEstadoCaja" runat="server"></asp:Label>

                <asp:Label ID="lblCodigoCajaChicaEli" runat="server"></asp:Label>
                <asp:Label ID="lblTipoEli" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroCompraEli" runat="server"></asp:Label>
                <asp:Label ID="lblAsientoContableEli" runat="server"></asp:Label>
                <asp:Label ID="lblPeriodoEli" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
