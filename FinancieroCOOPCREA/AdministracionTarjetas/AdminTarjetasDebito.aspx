<%@ Page Language="C#" Title="Tarjetas Débito" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdminTarjetasDebito.aspx.cs" Inherits="AdministracionTarjetas_AdminTarjetasDebito" UICulture="es" Culture="es-MX" %>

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

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Tarjetas de Débito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="500px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Inventario Inicial">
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
                                        <asp:Button ID="btnCargaDatsoProv" runat="server" Text="Button" style="display:none" OnClick="btnCargaDatsoProv_Click" />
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

                                <div class="col-10" style="margin-top:10px; border-bottom:1px solid #c2c2c2">
                                    <asp:Label ID="Label4" runat="server" Text="Tarjetas fisicas almacenadas CREA" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="150px" CssClass="col-10 tablaFija">
                                        <asp:GridView ID="grdTarFisicasCREA" CssClass="table" Width="100%" EmptyDataText="No existe registros." 
                                            OnRowDataBound="grdTarFisicasCREA_RowDataBound"
                                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                            runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="LOTE">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLoteGRDTARFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"lote") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro. Tarjetas">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroTarGRDTARFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_tarjetas") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Nro. Tarjetas: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNumeroTarjetas" Enabled="false" ForeColor="#000066" Font-Bold="true" CssClass="txt-big txt-align-right col-5" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top:10px; border-bottom:1px solid #c2c2c2">
                                    <asp:Label ID="Label7" runat="server" Text="Tarjetas fisicas almacenadas LOGIKARD" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label8" runat="server" Text="Nro. Tarjetas: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNumTarjetasLOGIKARD" Enabled="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-big txt-align-right col-5" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-7 caja">
                                <div id="divFacturas" onscroll="saveScrollPostFacturas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                                    <asp:GridView ID="grdListaFacturas" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros." 
                                        OnRowCommand="grdListaFacturas_RowCommand" OnRowDataBound="grdListaFacturas_RowDataBound"
                                        AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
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

                                            <%--<asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProdCodigoGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROD_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Producto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProdDescripcionGRDFACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROD_DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>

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

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Transferencia de Tarjetas a las agencias">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-3 caja">
                                <div style="margin-top:5px; border-bottom:1px solid #c2c2c2">
                                    <asp:Label ID="Label13" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div id="div1" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5 flex flex-wrap flex-align-content-center">
                                        <asp:Label ID="Label11" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaIniTranTar" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaIniTranTar" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="imgFecIni" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="CalendarExtender1"
                                                PopupButtonID="imgFecIni" runat="server" Format="dd/MM/yyyy"
                                                TargetControlID="txtFechaIniTranTar" Enabled="True" />
                                    </div>
                                    <div class="col-5 flex flex-wrap flex-align-content-center">
                                        <asp:Label ID="Label12" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaFinTranTar" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaFinTranTar" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="imgFecFin" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="CalendarExtender2"
                                                PopupButtonID="imgFecFin" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinTranTar" Enabled="True" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label14" runat="server" Text="Sucursales:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSucursal" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursales" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top:5px">
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnBuscarTransTar" runat="server" Text="Buscar" OnClick="btnBuscarTransTar_Click" CssClass="col-10" />
                                    </div>
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnExcel" runat="server" Text="Descargar Excel" OnClick="btnExcel_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-7 flex flex-wrap">
                                <div class="col-5 caja">
                                    <div style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label5" runat="server" Text="Listado lotes por Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Height="150px" CssClass="col-10 tablaFija">
                                        <asp:GridView ID="grdLotesSucursales" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                            runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Oficina Destino">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOfiDestinoGRDLOTDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OficinaDestino") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="LOTE">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLoteGRDLOTDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"lote") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro. Tarjetas">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroTarGRDLOTDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_tarjetas") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-5 caja">
                                    <div style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label21" runat="server" Text="Total Tarjetas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <asp:Panel ID="Panel4" runat="server" ScrollBars="Vertical" Height="150px" CssClass="col-10 tablaFija">
                                        <asp:GridView ID="grdTotalLotesSuc" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                            runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Oficina Destino">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOfiDestinoGRDTOTLOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OficinaDestino") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro. Tarjetas">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroTarGRDTOTLOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_tarjetas") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Inventario Final">
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-4 flex flex-wrap flex-align-content-center">
                                        <asp:Label ID="Label15" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaIniInvFinal" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender5" runat="server" TargetControlID="txtFechaIniInvFinal" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="imgFecIniInvFin" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="CalendarExtender3"
                                                PopupButtonID="imgFecIniInvFin" runat="server" Format="dd/MM/yyyy"
                                                TargetControlID="txtFechaIniInvFinal" Enabled="True" />
                                    </div>
                                    <div class="col-4 flex flex-wrap flex-align-content-center">
                                        <asp:Label ID="Label16" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaFinInvFinal" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender6" runat="server" TargetControlID="txtFechaFinInvFinal" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="imgFecFinInvFin" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                            Height="25px" /><asp:CalendarExtender ID="CalendarExtender4"
                                                PopupButtonID="imgFecFinInvFin" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinInvFinal" Enabled="True" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscarInvFinal" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarInvFinal_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label17" runat="server" Text="Nro. Tarjetas Compradas: "></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtNumTarCompradas" CssClass="col-4 txt-big txt-align-right" ForeColor="#000066" Font-Bold="true" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label18" runat="server" Text="Nro. Tarjetas en Financiero: "></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtNumTarFinanciero" CssClass="col-4 txt-big txt-align-right" ForeColor="#000066" Font-Bold="true" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label19" runat="server" Text="Nro. Tarjetas Trans. Oficinas: "></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtNumTarTransOficina" CssClass="col-4 txt-big txt-align-right" ForeColor="#000066" Font-Bold="true" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                    <div class="col-4">
                                        <asp:Label ID="Label20" runat="server" Text="Saldo de Tarjetas:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtSaldoTarjetas" CssClass="col-4 txt-big txt-align-right" ForeColor="#000066" Font-Bold="true" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="Stock Tarjetas en Agencias">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-3 caja">
                                        <div style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label22" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                        <div id="div2" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-5 flex flex-wrap flex-align-content-center">
                                                <asp:Label ID="Label23" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                                <asp:TextBox ID="txtFechaIniStockAg" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender7" runat="server" TargetControlID="txtFechaIniStockAg" Mask="99/99/9999" MaskType="Date"
                                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                                    CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                                <asp:ImageButton ID="imgFecIniStock" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                                    Height="25px" /><asp:CalendarExtender ID="CalendarExtender5"
                                                        PopupButtonID="imgFecIniStock" runat="server" Format="dd/MM/yyyy"
                                                        TargetControlID="txtFechaIniStockAg" Enabled="True" />
                                            </div>
                                            <div class="col-5 flex flex-wrap flex-align-content-center">
                                                <asp:Label ID="Label24" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                                <asp:TextBox ID="txtFechaFinStockAg" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender8" runat="server" TargetControlID="txtFechaFinStockAg" Mask="99/99/9999" MaskType="Date"
                                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                                    CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                                <asp:ImageButton ID="imgFecFinStock" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                                    Height="25px" /><asp:CalendarExtender ID="CalendarExtender6"
                                                        PopupButtonID="imgFecFinStock" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinStockAg" Enabled="True" />
                                            </div>
                                        </div>

                                        <div id="div3" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label25" runat="server" Text="Sucursales:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoSucStock" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSucursalesStock" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalesStock_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-4 caja">
                                                <asp:Button ID="btnBuscarStock" runat="server" Text="Buscar" OnClick="btnBuscarStock_Click" CssClass="col-10" />
                                            </div>
                                            <div class="col-4 caja">
                                                <asp:Button ID="btnImpPDFStockSucursales" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImpPDFStockSucursales_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-7 caja">
                                        <asp:Panel ID="Panel5" runat="server" ScrollBars="Vertical" Height="400px" CssClass="col-10 tablaFija">
                                            <asp:GridView ID="grdStockSucursales" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                                                AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                                runat="server">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Agencias">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAgenciasGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SUCURSALES") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Stock">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStockGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"STOCK") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Solicitadas con Impresión">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSolicitdasGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOLICITADAS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Entregadas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEntregadasGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ENTREGADAS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nro. Tarjetas<br>Pendientes por Entregar">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPendEntregaGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PEND_ENTREGAR") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Anuladas sin Entrega">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAnuladasSinEntregaGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ANU_SIN_ENTREGAR") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Inv. Final" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInventarioFinalGRDSTOCK" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"INV_FINAL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImpPDFStockSucursales"/>
                            </Triggers>
                        </asp:UpdatePanel>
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
