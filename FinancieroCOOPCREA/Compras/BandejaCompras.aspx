<%@ Page Language="C#" Title="Bandeja de Compras" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="BandejaCompras.aspx.cs" Inherits="Compras_BandejaCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProv.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            CargarDatos();
        }

        function CargarDatos() {
            __doPostBack("<%= txtCodigoProv.UniqueID %>", "");
        }

        function NewExpanseOkayf() {
            if (document.getElementById('<%=txtAuxSoliCompra.ClientID%>').value == '1') {
                document.getElementById('<%=txtNumeroSolcitud.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                document.getElementById('<%=txtIDNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('Hiddenid').value;
                __doPostBack("<%= txtNumeroSolcitud.UniqueID %>", "");
            }

            if(document.getElementById('<%=txtAuxSoliCompra.ClientID%>').value == '2') {
                document.getElementById('<%=txtNumeroSolicitudFacManu.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                document.getElementById('<%=txtIDNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('Hiddenid').value;
                document.getElementById('<%=txtCodigoProv.ClientID %>').value = window.parent.document.getElementById('HiddenCodProv').value;
                __doPostBack("<%= txtNumeroSolicitudFacManu.UniqueID %>", "");
            }

            if (document.getElementById('<%=txtAuxSoliCompra.ClientID%>').value == '3') {
                document.getElementById('<%=txtNumeroSoliCompraSuministro.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                __doPostBack("<%= txtNumeroSoliCompraSuministro.UniqueID %>", "");
            }

            if (document.getElementById('<%=txtAuxSoliCompra.ClientID%>').value == '4') {
                document.getElementById('<%=txtNumeroSolicitudCompManual.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                document.getElementById('<%=txtCodigoProv.ClientID %>').value = window.parent.document.getElementById('HiddenCodProv').value;
                __doPostBack("<%= txtNumeroSolicitudCompManual.UniqueID %>", "");
            }
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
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

    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalleFact();
            setScrollPosFactPend();
            setScrollPosFactConsul();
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

        function saveScrollPostFactPend() {
            try {
                document.getElementById("<%=scrollPosFactPend.ClientID%>").value = document.getElementById("divFactPendientes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosFactPend() {
            try {
                document.getElementById("divFactPendientes").scrollTop = document.getElementById("<%=scrollPosFactPend.ClientID%>").value;
            }
            catch (ex1) { };
        }

        /*************************************************/
        function saveScrollPosFacturasConsul() {
            try {
                document.getElementById("<%=scrollPosFactConsul.ClientID%>").value = document.getElementById("divConsultaFacturas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosFactConsul() {
            try {
                document.getElementById("divConsultaFacturas").scrollTop = document.getElementById("<%=scrollPosFactConsul.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosDetalleFact" name="scrollPosDetalleFact" value="0" runat="server" />
    <input type="hidden" id="scrollPosCargaFact" name="scrollPosCargaFact" value="0" runat="server" />
    <input type="hidden" id="scrollPosFactPend" name="scrollPosFactPend" value="0" runat="server" />
    <input type="hidden" id="scrollPosFactConsul" name="scrollPosFactConsul" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Proveedores" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="440px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Bandeja de Facturas">
                    <ContentTemplate>
                        <div class="col-10">
                            <div id="divFactPendientes" onscroll="saveScrollPostFactPend();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                                <asp:GridView ID="grdListaFactPendientes" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe facturas pendientes..."
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                    OnRowDataBound="grdListaFactPendientes_RowDataBound" OnRowCommand="grdListaFactPendientes_RowCommand"
                                    PageIndex="0" allowpaging="true" PageSize="50" OnPageIndexChanging="grdListaFactPendientes_PageIndexChanging">
                                    <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
                                    <PagerStyle BackColor="LightBlue" Height="30px" VerticalAlign="Bottom" HorizontalAlign="Center" BorderStyle="Groove" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaPend" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaPend_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cambiar Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" AppendDataBoundItems="true" Enabled="false" ID="ddlEstadoEnviaGRDFACTPENDLST" OnSelectedIndexChanged="ddlEstadoEnviaGRDFACTPENDLST_SelectedIndexChanged" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Est.Fact.">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlEstadoVisualizaGRDFACTPENDLST" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Criterio">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlCriterio" runat="server" Selected="True">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" CssClass="col-10" Enabled="false" AppendDataBoundItems="true" ID="ddlConceptosGRDFACTPENDLST" OnSelectedIndexChanged="ddlConceptosGRDFACTPENDLST_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                <asp:TextBox ID="txtObservacionesGRDFACTPENDLST" TextMode="MultiLine" CssClass="col-10" Enabled="false" Height="40px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dep.Cod.">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepCodigoGRDFACTPENDLST" CssClass="col-9" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepCodigoGRDFACTPENDLST_SelectedIndexChanged"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUsuariosGRDFACTPENDLST" CssClass="col-9" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

										<asp:TemplateField HeaderText="Cod.Prov.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProveedorGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre Prov.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreProveedorGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_NOMBRES_RAZON_SOC") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Factura">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroFacturaGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Fact.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaFacturaGRDFACTPENDLST" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FACTURA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Carga">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCargaGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorTotalGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Autorización" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroAutorizacionGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_AUTORIZACION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Factura" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoFacturaGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="ver_ride" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnTransferir" CssClass="col-10" runat="server" Text="Transferir" OnClick="btnTransferir_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Cargar Facturas Electrónicas">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label13" runat="server" Text="Datos de la Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label33" runat="server" Text="# Solicitud:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtNumeroSolcitud" runat="server" CssClass="col-7"></asp:TextBox>
                                                <asp:TextBox ID="txtIDNumeroSolicitud" runat="server" style="display:none"></asp:TextBox>
                                                <asp:Button ID="btnBuscarSolcitudCompra" runat="server" Text="..." OnClick="btnBuscarSolcitudCompra_Click" />
                                                <input id="Hiddeni" type="hidden" />
                                                <input id="Hiddenid" type="hidden" />
                                                <input id="HiddenCodProv" type="hidden"/>
                                            </div>
                                           
                                            <div class="col-2">
                                                <asp:Label ID="Label35" runat="server" Text="# Compra Sumi.:"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:TextBox ID="txtNumeroSoliCompraSuministro" CssClass="col-7" runat="server"></asp:TextBox>
                                                <asp:Button ID="btnBuscaSoliSuministro" runat="server" Text="..." OnClick="btnBuscaSoliSuministro_Click" />
                                            </div>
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
                                            <div class="col-3">
                                                <asp:Label ID="Label29" runat="server" Text="Cargar RIDE:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:FileUpload ID="fUpCargarRIDE" runat="server" CssClass="col-10" />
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
                                                <asp:Label ID="Label17" CssClass="color-blue-horizon" runat="server" Text="Dirección Esta.:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblDireccionEsta" runat="server"></asp:Label>
                                            </div>
                                        </div>


                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label16" CssClass="color-blue-horizon" runat="server" Text="Razon Social Compra:"></asp:Label>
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
                                                <asp:Label ID="lblIDComprador" Visible="false" runat="server"></asp:Label>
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
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nueva Carga" OnClick="btnNuevo_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnCargarArchivos" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnCargarArchivos_Click" />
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
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnCargarArchivoXML" />
                                <asp:PostBackTrigger ControlID="btnCargarArchivos" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Ingreso Manual de Facturas">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-5 caja">

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label34" runat="server" Text="# Solicitud:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtNumeroSolicitudFacManu" CssClass="col-7" runat="server" AutoPostBack="true" OnTextChanged="txtNumeroSolicitudFacManu_TextChanged"></asp:TextBox>
                                                <asp:Button ID="btnBuscarComprasAutoFacManu" runat="server" Text="..." OnClick="btnBuscarComprasAutoFacManu_Click" />
                                                <asp:TextBox ID="txtAuxSoliCompra" runat="server" Style="display: none"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label36" runat="server" Text="# Compra Sumi.:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtNumeroSolicitudCompManual" AutoPostBack="true" OnTextChanged="txtNumeroSolicitudCompManual_TextChanged" CssClass="col-7" runat="server"></asp:TextBox>
                                                <asp:Button ID="btnBuscaCompraSumiManual" runat="server" Text="..." OnClick="btnBuscaCompraSumiManual_Click" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Proveedor:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoProv" runat="server" CssClass="col-2" OnTextChanged="txtCodigoProv_TextChanged" OnBlur="CargarDatos();"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreProveedor" runat="server" CssClass="col-6"></asp:TextBox>
                                                <asp:Button ID="btnBUscaProveedor" runat="server" Text="..." />
                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                    OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                                    PopupControlID="Panel1" TargetControlID="btnBUscaProveedor">
                                                </asp:ModalPopupExtender>
                                                <input id="hidCodigoProv" type="hidden" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="# Factura:" CssClass="col-10"></asp:Label>
                                            </div>
                                            <div class="col-8 flex flex-wrap">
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
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Fecha Factura:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtFechaFactura" runat="server" CssClass="col-2" Font-Bold="True"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaFactura_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFactura">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                <asp:MaskedEditExtender ID="txtFechaFactura_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFactura">
                                                </asp:MaskedEditExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Valor Total:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtValorTotal" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValorTotal"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server"
                                                    BehaviorID="_content_FilteredTextBoxExtender3_txtSubtotGastos">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label31" runat="server" Text="Clave de Acceso:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtClaveAccesoManual" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label30" runat="server" Text="RIDE:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:FileUpload ID="fUpRideManual" runat="server" CssClass="col-9" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 10px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardarFactPend" runat="server" Text="Guardar" OnClick="btnGuardarFactPend_Click" CssClass="col-10" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevoFactMan" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevoFactMan_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div style="display: none">
                                        <asp:Label ID="lblNewFact" runat="server" Text="NEW"></asp:Label>
                                        <asp:Label ID="lblRegANTFACT" runat="server" Text="0"></asp:Label>
                                        <asp:Label ID="lblFactRegistrado" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnGuardarFactPend" />
                            </Triggers>
                        </asp:UpdatePanel>

                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="Consultas">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-items-center">
                            <div class="col-1">
                                <asp:Label ID="Label7" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small" AutoPostBack="True" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="E">Por Estados</asp:ListItem>
                                    <asp:ListItem Value="N">Por Nro de Factura</asp:ListItem>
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
                                    <asp:TextBox ID="txtSecuencialBus" MaxLength="9" AutoPostBack="True" OnTextChanged="txtSecuencialBus_TextChanged" CssClass="col-4" runat="server"></asp:TextBox>
                                </asp:Panel>
                            </div>

                            <div class="col-2" id="divProveedor" runat="server">
                                <asp:Panel ID="pnlProveedor" runat="server">
                                    <asp:Label ID="Label32" runat="server" Text="Proveedor:"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                    <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                    <asp:Label ID="lblNombreProveedor" runat="server" ForeColor="#000066" Font-Bold="True" CssClass="txt-medium"></asp:Label>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                        BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCancel" Drag="True"
                                        OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                        OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor" DynamicServicePath="" Enabled="True">
                                    </asp:ModalPopupExtender>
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
                                <asp:GridView ID="grdConsultaFacturas" CssClass="table"
                                    AutoGenerateColumns="False" Width="100%" runat="server" EmptyDataText="No se ha encontrado ninguna factura con el tipo de busqueda seleccionado..."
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

                                        <asp:TemplateField HeaderText="Tipo Factura" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoFacturaGRDFACTCONSUL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="documentos_add_bus" ButtonType="Image" ImageUrl="~/icon/Add.png" Text="DOC">
                                            <ControlStyle Height="60px" />
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_ride_bus" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" Text="RIDE">
                                            <ControlStyle Height="60px" />
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                </asp:GridView>
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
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

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
