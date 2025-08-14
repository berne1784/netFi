<%@ Page Language="C#" Title="Cintas de Impresión" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdminCintasImpresion.aspx.cs" Inherits="AdministracionTarjetas_AdminCintasImpresion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            CargarDatos();
        }

        function CargarDatos() {
            __doPostBack("<%= btnCargaDatsoProv.UniqueID %>", "");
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
            setScrollPosFacturas();
        }

        function saveScrollPostFacturas() {
            try {
                document.getElementById("<%=scrollPosFacturas.ClientID%>").value = document.getElementById("divFacturas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosFacturas() {
            try {
                document.getElementById("divFacturas").scrollTop = document.getElementById("<%=scrollPosFacturas.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosFacturas" name="scrollPosFactPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Cintas de Impresión" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="500px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INVENTARIO INICIAL">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-3 caja">
                                <div class="col-10">
                                    <asp:Label ID="Label2" runat="server" Text="Tipo Busqueda"></asp:Label>
                                    <br />
                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="true" CssClass="txt-small col-10" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Value="NF">Por Nro Factura</asp:ListItem>
                                        <asp:ListItem Value="PR">Por Proveedor</asp:ListItem>
                                        <asp:ListItem Value="FE">Por Fechas</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>

                                <div id="divNumFact" runat="server" class="col-10" style="margin-top: 5px">
                                    <asp:Label ID="Label3" runat="server" Text="Nro. Factura: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtEstablecimiento" runat="server" CssClass="col-1" MaxLength="3"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtCodSocio_FilteredTextBoxExtender" runat="server" TargetControlID="txtEstablecimiento" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    -
                                <asp:TextBox ID="txtPuntoEmision" runat="server" CssClass="col-1" MaxLength="3"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtPuntoEmision" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    -
                                <asp:TextBox ID="txtSecuencias" runat="server" CssClass="col-2" AutoPostBack="true" OnTextChanged="txtSecuencias_TextChanged" MaxLength="9"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtSecuencias" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </div>

                                <div id="divProveedor" runat="server" class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="pnlProveedor" runat="server">
                                        <asp:Label ID="Label32" runat="server" Text="Proveedor:"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                        <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                        <asp:Button ID="btnCargaDatsoProv" runat="server" Text="Button" Style="display: none" OnClick="btnCargaDatsoProv_Click" />
                                        <asp:Label ID="lblNombreProveedor" runat="server" ForeColor="#000066" Font-Bold="True" CssClass="txt-medium"></asp:Label>
                                        <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel" Drag="True"
                                            OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                            OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor" DynamicServicePath="" Enabled="True">
                                        </asp:ModalPopupExtender>
                                        <input id="hidCodigoProv" type="hidden" />
                                    </asp:Panel>
                                </div>

                                <div id="divFechas" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="Label9" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="ImgFecInicial" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="txtFechaInicial_CalendarExtender1"
                                                PopupButtonID="ImgFecInicial" runat="server" Format="dd/MM/yyyy"
                                                TargetControlID="txtFechaInicial" Enabled="True" />
                                    </div>
                                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="Label10" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="ImgFecFinal" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1"
                                                PopupButtonID="ImgFecFinal" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-7 caja">
                                <div id="divFacturas" onscroll="saveScrollPostFacturas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                                    <asp:GridView ID="grdListaFacturas" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros." OnRowCommand="grdListaFacturas_RowCommand"
                                        AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AllowPaging="true">
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProveedorGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Prov.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreProveedorGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_NOMBRES_RAZON_SOC") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Factura">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroFacturaGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_FACTURA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Fact.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaFacturaGRDFACT" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FACTURA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Total">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorTotalGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CANTIDAD") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Sum.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProdCodigoGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROD_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Producto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProdDescripcionGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROD_DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Factura" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoFacturaGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_FACTURA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="ver_ride" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DISTRIBUCIÓN DE CINTAS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-3 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label4" runat="server" Text="Ingreso de Información" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Sucursales: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoSucursal" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSucursales" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Usuario Destino: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblCodigoUsuDestino" runat="server" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                                <asp:Label ID="lblNombreUsuDestino" runat="server" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Tipo de Cinta:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoCinta" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoCinta" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoCinta_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Stock:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblStockCinta" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label11" runat="server" Text="Cantidad a entregar:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCantidadEntregar" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCantidadEntregar"
                                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCantidadEntregar" Enabled="True">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label12" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                            </div>
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-7 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label13" runat="server" Text="Consultas" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label14" runat="server" Text="Tipo Busqueda"></asp:Label>
                                                <br />
                                                <asp:RadioButtonList ID="rblTipoBusquedaBus" runat="server" AutoPostBack="true" CssClass="txt-small col-10" OnSelectedIndexChanged="rblTipoBusquedaBus_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                                    <asp:ListItem Value="SU">Por Sucursales</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <asp:Panel ID="pnlFechasBus" CssClass="col-4 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server">
                                                <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <asp:Label ID="Label15" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                                    <asp:TextBox ID="txtFechaIniBus" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaIniBus" Mask="99/99/9999" MaskType="Date"
                                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                                        CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                                        CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                                    <asp:ImageButton ID="ImgFecIniBus" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                                        Height="25px" /><asp:CalendarExtender ID="CalendarExtender1"
                                                            PopupButtonID="ImgFecIniBus" runat="server" Format="dd/MM/yyyy"
                                                            TargetControlID="txtFechaIniBus" Enabled="True" />
                                                </div>

                                                <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <asp:Label ID="Label16" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                                    <asp:TextBox ID="txtFechaFinBus" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaFinBus" Mask="99/99/9999" MaskType="Date"
                                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                                        CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                                        CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                                    <asp:ImageButton ID="ImgFecFinBus" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                                        Height="25px" /><asp:CalendarExtender ID="CalendarExtender2"
                                                            PopupButtonID="ImgFecFinBus" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinBus" Enabled="True" />
                                                </div>
                                            </asp:Panel>

                                            <div class="col-2 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:Label ID="Label17" runat="server" Text="Sucursales:"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlSucursalesBus" CssClass="col-9" runat="server"></asp:DropDownList>

                                            </div>

                                            <div class="col-2 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnBuscarConsultas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarConsultas_Click" />
                                                </div>
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnGeneraExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnGeneraExcel_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label18" runat="server" Text="Detalle" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div style="margin-top: 5px">
                                            <asp:Panel ID="Panel2" runat="server" Height="200px" ScrollBars="Vertical">
                                                <asp:GridView ID="grdDetalleSoliCintas" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                                                    AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AllowPaging="true">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Fecha Solicitud">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaSolicitudGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_solicitud") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Recepción">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaRecepcionGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_recepcion") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cantidad">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCantidadGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cantidad") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoSucDestinoGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_suc_destino") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sucursal">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripcionSucursalGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"agencia") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigioProductoGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"prod_codigo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Producto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripProductoGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"prod_descripcion") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Estado">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEstadoGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Observaciones">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblObservacionesGRDSOLCIN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"observaciones") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label19" runat="server" Text="TOTAL" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" runat="server" Height="100px" ScrollBars="Vertical">
                                                <asp:GridView ID="grdTotales" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                                                    AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AllowPaging="true">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigioProductoGRDTOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"prod_codigo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Producto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripProductoGRDTOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"prod_descripcion") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cantidad">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCantidadGRDTOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cantidad") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnGeneraExcel"/>
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="INVENTARIO FINAL">
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center">
                            <div class="col-5 caja">
                                <asp:Panel ID="Panel4" CssClass="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server">
                                    <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="Label23" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaIniInv" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender5" runat="server" TargetControlID="txtFechaIniInv" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="ImgFecIniInv" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="CalendarExtender3"
                                                PopupButtonID="ImgFecIniInv" runat="server" Format="dd/MM/yyyy"
                                                TargetControlID="txtFechaIniInv" Enabled="True" />
                                    </div>

                                    <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="Label24" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaFinInv" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender6" runat="server" TargetControlID="txtFechaFinInv" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="ImgFecFinInv" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="CalendarExtender4"
                                                PopupButtonID="ImgFecFinInv" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinInv" Enabled="True" />
                                    </div>
                                    <div class="col-2 caja flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Button ID="btnBuscaInventario" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscaInventario_Click" />
                                    </div>
                                </asp:Panel>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label20" runat="server" Text="Nro. Cintas Distribuidas: "></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTotCintas" ForeColor="#000066" Font-Bold="true" CssClass="col-2 txt-big txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label21" runat="server" Text="Nro. Cintas Compradas: "></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTotCintasCompras" ForeColor="#000066" Font-Bold="true" CssClass="col-2 txt-big txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label22" runat="server" Text="Nro. Cintas en Stock: "></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTotNumCintasStock" ForeColor="#000066" Font-Bold="true" CssClass="col-2 txt-big txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../Compras/ListadoProveedorPopup.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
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

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
