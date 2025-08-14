<%@ Page Language="C#" Title="Bandeja Flujo Facturas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaFlujoFacturas.aspx.cs" Inherits="Compras_BandejaFlujoFacturas" UICulture="es" Culture="es-MX" %>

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
            setScrollPosFactPend();
            setScrollPosFactAuto();
            setScrollPosFactNegadas();
        }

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
        //****************************************************

        //****************************************************
        function saveScrollPostFactAuto() {
            try {
                document.getElementById("<%=scrollPosFactAuto.ClientID%>").value = document.getElementById("divFactAutorizaciones").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosFactAuto() {
            try {
                document.getElementById("divFactAutorizaciones").scrollTop = document.getElementById("<%=scrollPosFactAuto.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //****************************************************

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
    <input type="hidden" id="scrollPosFactPend" name="scrollPosFactPend" value="0" runat="server" />
    <input type="hidden" id="scrollPosFactAuto" name="scrollPosFactAuto" value="0" runat="server" />
    <input type="hidden" id="scrollPosFactNegadas" name="scrollPosFactNegadas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="Facturas en Tramites y por Autorizar" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="440px"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Facturas en Tramite de Pago">
                        <ContentTemplate>
                            <div id="divFactPendientes" onscroll="saveScrollPostFactPend();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                                <asp:GridView ID="grdListaFactPendientes" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe facturas en tramite..."
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                    OnRowDataBound="grdListaFactPendientes_RowDataBound" OnRowCommand="grdListaFactPendientes_RowCommand"
                                    PageIndex="0" allowpaging="true" PageSize="50" OnPageIndexChanging="grdListaFactPendientes_PageIndexChanging">
                                    <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
                                    <PagerStyle BackColor="LightBlue" Height="30px" VerticalAlign="Bottom" HorizontalAlign="Center" BorderStyle="Groove" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaPend" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaPend_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cambiar Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" AppendDataBoundItems="true" Enabled="false" ID="ddlEstadoEnviaGRDFACTPENDLST" OnSelectedIndexChanged="ddlEstadoEnviaGRDFACTPENDLST_SelectedIndexChanged" runat="server" >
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
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" AppendDataBoundItems="true" ID="ddlCriterio" runat="server"  Selected="True" >
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDFACTPENDLST" TextMode="MultiLine" Enabled="false" Height="40px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proceso">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepCodigoGRDFACTPENDLST"  Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepCodigoGRDFACTPENDLST_SelectedIndexChanged"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dep.Cod.Origen" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDepOrigenCodigoGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Usu.Transferido" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioTransferidoGRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_TRANSFERIDO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUsuariosGRDFACTPENDLST" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlUsuariosGRDFACTPENDLST_SelectedIndexChanged"></asp:DropDownList>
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
                                                <asp:Label ID="lblTipoFacturaRDFACTPENDLST" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_FACTURA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="documentos_add" ButtonType="Image" ImageUrl="~/icon/Add.png" ControlStyle-Height="60px" Text="DOC">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_ride" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_proforma" ControlStyle-Height="60px" Text="PROFORMA">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Autorizaciones">
                        <ContentTemplate>
                            <div class="col-10 tablaFija" id="divFactAutorizaciones" onscroll="saveScrollPostFactAuto()" style="overflow-y: scroll; height: 370px">
                                <asp:GridView ID="grdFacturasAutorizaciones" CssClass="table" EmptyDataText="No hay facturas por autorizar..."
									HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
									AutoGenerateColumns="false" runat="server" Width="100%" OnRowDataBound="grdFacturasAutorizaciones_RowDataBound" OnRowCommand="grdFacturasAutorizaciones_RowCommand"
									PageIndex="0" AllowPaging="true" PageSize="50" OnPageIndexChanging="grdFacturasAutorizaciones_PageIndexChanging">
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
                                                <asp:DropDownList AutoPostBack="true" AppendDataBoundItems="true" Enabled="false" ID="ddlEstadoEnviaGRDFACTAUTO" OnSelectedIndexChanged="ddlEstadoEnviaGRDFACTAUTO_SelectedIndexChanged" runat="server">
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

                                        <asp:TemplateField HeaderText="Proceso">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepCodigoGRDFACTAUTO" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepCodigoGRDFACTAUTO_SelectedIndexChanged"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUsuariosGRDFACTAUTO" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True"></asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="Dep.Origen" ItemStyle-BackColor="#00cc66">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDepOrigenCodigoGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_CODIGO_DUENIO_PROC") %>'></asp:Label>
                                                <asp:Label ID="lblDepartamentoOrigenGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_DESCRIP_DUENIO_PROC") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Usu.Transferido" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioTransferidoGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_TRANSFERIDO") %>'></asp:Label>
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

                                        <asp:TemplateField HeaderText="Valor Total" ItemStyle-BackColor="#F7FE2E">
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

                                        <asp:ButtonField CommandName="documentos_add_auto" ButtonType="Image" ImageUrl="~/icon/Add.png" ControlStyle-Height="60px" Text="DOC">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_ride_au" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>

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

                                        <asp:TemplateField HeaderText="Fecha Carga" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCargaGRDFACTAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardarFactAuto" runat="server" Text="Guardar" OnClick="btnGuardarFactAuto_Click" CssClass="col-10" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Facturas Negadas">
                        <ContentTemplate>
                            <div class="col-10 tablaFija" id="divFactNegadas" onscroll="saveScrollPosFactNegadas()" style="overflow-y: scroll; height: 370px">
                                <asp:GridView ID="grdFactNegadas" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" 
                                    EmptyDataText="No existen facturas negadas..." runat="server" AutoGenerateColumns="false" Width="100%"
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
                                                <asp:DropDownList AutoPostBack="true" AppendDataBoundItems="true" Enabled="false" ID="ddlEstadoEnviaGRDFACTNEG" OnSelectedIndexChanged="ddlEstadoEnviaGRDFACTNEG_SelectedIndexChanged" runat="server">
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
                                                <asp:TextBox ID="txtObservacionesGRDFACTNEG" TextMode="MultiLine" Enabled="false" Height="40px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proceso">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepCodigoGRDFACTNEG" CssClass="col-9" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepCodigoGRDFACTAUTO_SelectedIndexChanged"></asp:DropDownList>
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

                                        <asp:ButtonField CommandName="documentos_add_neg" ButtonType="Image" ImageUrl="~/icon/Add.png" ControlStyle-Height="60px" Text="DOC">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="ver_ride_neg" ButtonType="Image" ImageUrl="~/icon/ver_ride.png" ControlStyle-Height="60px" Text="RIDE">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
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

            <!--CARGA LA DOCUMENTOLOGIA-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
