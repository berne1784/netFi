<%@ Page Language="C#" Title="Bandeja de Facturas Autorizadas" ValidateRequest="false" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="BandejaFacturasAutorizadas.aspx.cs" Inherits="Compras_BandejaContabilidad" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function NuevaPestanaContabilidad(sDescripcion, sTipoDocumento, sFuente, sCodigoProveedor, sNumeroFactura) {
            window.open('../Contabilidad/Comprobantes.aspx?data=1&sDescripcion=' + (sDescripcion) + '&sTipoDocumento=' + (sTipoDocumento) + '&sFuente=' + (sFuente) + '&sCodigoProveedor=' + (sCodigoProveedor) + '&sNumeroFactura=' + (sNumeroFactura), '_ blank');
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function CancelarCompra() {
            __doPostBack("<%= btnActualizaPagina.UniqueID %>", "");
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
            setScrollPosFactAuto();
            setScrollPosFactNegadas();
        }

        function saveScrollPostFactAuto() {
            try {
                document.getElementById("<%=scrollPosFactAuto.ClientID%>").value = document.getElementById("divFactAutorizadas").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosFactAuto() {
            try {
                document.getElementById("divFactAutorizadas").scrollTop = document.getElementById("<%=scrollPosFactAuto.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //****************************************************
        function saveScrollPosFactNegadas() {
            try {
                document.getElementById("<%=scrollPosFactNegadas.ClientID%>").value = document.getElementById("divFactNegadas").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosFactNegadas() {
            try {
                document.getElementById("divFactNegadas").scrollTop = document.getElementById("<%=scrollPosFactNegadas.ClientID%>").value;
            }
            catch (ex1) { };
        }


    </script>
    <input type="hidden" id="scrollPosFactAuto" name="scrollPosFactAuto" value="0" runat="server" />
    <input type="hidden" id="scrollPosFactNegadas" name="scrollPosFactNegadas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 txt-align-center" style="margin-bottom: 5px">
                <asp:Label ID="Label1" runat="server" Text="Listado de Facturas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10">
                <asp:TabContainer ID="TabContainer1" runat="server" Height="440px"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Facturas Autorizadas">
                        <ContentTemplate>
                            <div id="divFactAutorizadas" onscroll="saveScrollPostFactAuto();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                                <asp:GridView ID="grdFactAutorizadas" CssClass="table" AutoGenerateColumns="false" Width="100%" EmptyDataText="No existen registros de facturas..."
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server" OnRowDataBound="grdFactAutorizadas_RowDataBound" OnRowCommand="grdFactAutorizadas_RowCommand"
                                    PageIndex="0" allowpaging="true" PageSize="50" OnPageIndexChanging="grdFactAutorizadas_PageIndexChanging">
                                    <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
                                    <PagerStyle BackColor="LightBlue" Height="30px" VerticalAlign="Bottom" HorizontalAlign="Center" BorderStyle="Groove" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaAuto" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaAuto_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cambiar Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AppendDataBoundItems="true" Enabled="false" ID="ddlEstadoEnviaGRDFACTAUTO" AutoPostBack="true" OnSelectedIndexChanged="ddlEstadoEnviaGRDFACTAUTO_SelectedIndexChanged" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Est.Fact.">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlEstadoVisualizaGRDFACTAUTO" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Criterio">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlCriterioAutorizacion" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCriterioAutorizacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado_criterio_1") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDFACTAUTO" TextMode="MultiLine" Enabled="false" Height="40px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Departamento" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDepartamentoCodigoGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_CODIGO_DUENIO_PROC") %>'></asp:Label>
                                                <asp:Label ID="lblDepartamentoDescripcionGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_DESCRIP_DUENIO_PROC") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dep.Cod.">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepCodigoGRDFACTAUTO" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepCodigoGRDFACTAUTO_SelectedIndexChanged"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Usu.Transferido" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioTransferidoGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_TRANSFERIDO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUsuariosGRDFACTAUTO" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Usu.Autori." Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioAutorizaGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_AUTORIZA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nom.Usu.Autori." Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreUsuarioAutorizaGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_NOMBRES_AUTORIZA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Prov.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProveedorGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre Prov.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreProveedorGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_NOMBRES_RAZON_SOC") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Factura">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroFacturaGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Fact.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaFacturaGRDFACTAUTO" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FACTURA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Carga">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCargaGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorTotalGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Autorización" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroAutorizacionGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_AUTORIZACION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Factura" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoFacturaGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="ingreso_compras" Text="Compras">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ingreso_comprobante" Text="Comprobante">
                                            <ItemStyle ForeColor="#003366" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="documentos_add_auto" ButtonType="Image" ImageUrl="~/icon/Add.png" ControlStyle-Height="60px" Text="DOC">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_ride_au" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardarAutorizados" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarAutorizados_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Facturas Negadas">
                        <ContentTemplate>
                            <div class="col-10 tablaFija" id="divFactNegadas" onscroll="saveScrollPosFactNegadas()" style="overflow-y: scroll; height: 370px">
                                <asp:GridView ID="grdFactNegadas" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    EmptyDataText="No existen facturas negadas..." runat="server" AutoGenerateColumns="false" Width="100%" OnRowDataBound="grdFactNegadas_RowDataBound"
                                    PageIndex="0" allowpaging="true" PageSize="50" OnPageIndexChanging="grdFactNegadas_PageIndexChanging">
                                    <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
                                    <PagerStyle BackColor="LightBlue" Height="30px" VerticalAlign="Bottom" HorizontalAlign="Center" BorderStyle="Groove" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaFactNeg" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaFactNeg_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cambiar Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" AppendDataBoundItems="true" Enabled="true" ID="ddlEstadoEnviaGRDFACTNEG" OnSelectedIndexChanged="ddlEstadoEnviaGRDFACTNEG_SelectedIndexChanged" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Est.Fact.">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlEstadoVisualizaGRDFACTNEG" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDFACTNEG" TextMode="MultiLine" Enabled="true" Height="40px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dep.Cod.">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepCodigoGRDFACTNEG" CssClass="col-9" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepCodigoGRDFACTNEG_SelectedIndexChanged"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUsuariosGRDFACTNEG" CssClass="col-9" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Prov.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProveedorGRDFACTNEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre Prov.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreProveedorGRDFACTNEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_NOMBRES_RAZON_SOC") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Factura">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroFacturaGRDFACTNEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Fact.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaFacturaGRDFACTNEG" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FACTURA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Carga">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCargaGRDFACTNEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorTotalGRDFACTNEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Autorización" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroAutorizacionGRDFACTNEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_AUTORIZACION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="documentos_add_neg" ButtonType="Image" ImageUrl="~/icon/Add.png" ControlStyle-Height="60px" Text="DOC">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_ride_neg" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardarNegadas" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarNegadas_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Consultas">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-1">
                                    <asp:Label ID="Label7" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                    <br />
                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Value="E">Por Estados</asp:ListItem>
                                        <asp:ListItem Value="N">Por Nro.de Factura</asp:ListItem>
                                        <asp:ListItem Value="PROV">Por Proveedor</asp:ListItem>
                                        <asp:ListItem Value="F">Por Fechas</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-1" id="divEstados" runat="server">
                                    <asp:Panel ID="pnlEstados" runat="server" CssClass="col-10">
                                        <asp:Label ID="Label3" runat="server" Text="Estados"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlEstados" CssClass="col-9" runat="server"></asp:DropDownList>
                                    </asp:Panel>
                                </div>

                                <div class="col-2" id="divNumFact" runat="server">
                                    <asp:Panel ID="pnlNumFactura" runat="server" CssClass="col-10">
                                        <asp:Label ID="Label8" runat="server" Text="Número de Factura"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtEstablecimeintoBus" MaxLength="3" CssClass="col-2" runat="server"></asp:TextBox>
                                        -
                                    <asp:TextBox ID="txtPuntoEmisionBus" MaxLength="3" CssClass="col-2" runat="server"></asp:TextBox>
                                        -
                                    <asp:TextBox ID="txtSecuencialBus" MaxLength="9" AutoPostBack="true" OnTextChanged="txtSecuencialBus_TextChanged" CssClass="col-4" runat="server"></asp:TextBox>
                                    </asp:Panel>
                                </div>


                                <div class="col-2" id="divProveedor" runat="server">
                                    <asp:Panel ID="pnlProveedor" runat="server">
                                        <asp:Label ID="Label2" runat="server" Text="Proveedor:"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                        <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                        <asp:Label ID="lblNombreProveedor" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel" Drag="true"
                                            OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                            OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                                        </asp:ModalPopupExtender>
                                        <input id="hidCodigoProv" type="hidden" />
                                    </asp:Panel>
                                </div>

                                <div class="col-3 flex flex-wrap" id="divFechas" runat="server">
                                    <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                        <div class="col-5">
                                            <asp:Label ID="Label9" runat="server" Text="Fecha Inicial"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                                CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                                CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                            <asp:ImageButton ID="ImgFecInicial" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                                Height="16px" /><asp:CalendarExtender ID="txtFechaInicial_CalendarExtender1"
                                                    PopupButtonID="ImgFecInicial" runat="server" Format="dd/MM/yyyy"
                                                    TargetControlID="txtFechaInicial" Enabled="True" />
                                        </div>
                                        <div class="col-5">
                                            <asp:Label ID="Label10" runat="server" Text="Fecha Final"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                                CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                                CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                            <asp:ImageButton ID="ImgFecFinal" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                                Height="16px" /><asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1"
                                                    PopupButtonID="ImgFecFinal" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="col-1">
                                    <div class="col-10 caja">
                                        <asp:Button ID="brnBuscarFacturas" runat="server" CssClass="col-10 caja" Text="Buscar" OnClick="brnBuscarFacturas_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-10">
                                <div id="divConsultaFacturas" onscroll="saveScrollPosFacturasConsul();" class="col-10 tablaFija" style="height: 325px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdConsultaFacturas" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                        AutoGenerateColumns="false" Width="100%" runat="server" EmptyDataText="No se ha encontrado ninguna factura con el tipo de busqueda seleccionado..."
                                        OnRowDataBound="grdConsultaFacturas_RowDataBound" OnRowCommand="grdConsultaFacturas_RowCommand"
                                        PageIndex="0" allowpaging="true" PageSize="50" OnPageIndexChanging="grdConsultaFacturas_PageIndexChanging">
                                    <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
                                    <PagerStyle BackColor="LightBlue" Height="30px" VerticalAlign="Bottom" HorizontalAlign="Center" BorderStyle="Groove" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Prov.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProveedorGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Prov.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreProveedorGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_NOMBRES_RAZON_SOC") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Factura">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroFacturaGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_FACTURA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Fact.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaFacturaGRDFACTCONSUL" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FACTURA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Carga">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaCargaGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Total">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorTotalGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRDFACTCONSUL" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                                                    <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlEstadosGRDCONSULTFACT" runat="server"></asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Departamento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDepCodigoGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"dep_codigo") %>'></asp:Label>
                                                    <asp:Label ID="lblDepDescripcionGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"departamento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario Autoriza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuAutoGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"usuario_autoriza") %>'></asp:Label>
                                                    <asp:Label ID="lblUsuariosAutoGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"usu_nombres_autoriza") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Autoriza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaAutorizaGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_autoriza") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usu.Ingre.Compra">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuarioIngreCompraGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_INGRESA_COMPRA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Factura" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoFacturaGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_FACTURA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Compra">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkNumerComprasGRDFACTCONSUL" CommandName="numero_compra" runat="server" Text='<%# Eval ("NUMERO_COMPRA") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="documentos_add_bus" ButtonType="Image" ImageUrl="~/icon/Add.png" ControlStyle-Height="60px" Text="DOC">
                                                <ItemStyle ForeColor="#006600" />
                                            </asp:ButtonField>

                                            <asp:ButtonField CommandName="ver_ride_bus" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>
            <asp:Button ID="btnActualizaPagina" runat="server" Text="Button" OnClick="btnActualizaPagina_Click" style="display:none" />
            <asp:LinkButton ID="LinkButtonDOCUPDF" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUPDF" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUPDF" OnCancelScript="CancelarCompra()" Drag="true"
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

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../Compras/ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
