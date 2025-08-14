<%@ Page Language="C#" Title="Asignacion de premios por inversiones" EnableEventValidation="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumAsignacionPremiosInversiones.aspx.cs" Inherits="Suministros_SumAsignacionPremiosInversiones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="50000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosSocios();
            setScrollPosPremiosSucursales();
        }

        //************************************************************************************
        function saveScrollPostSocios() {
            try {
                document.getElementById("<%=scrollPosSocios.ClientID%>").value = document.getElementById("divSocios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSocios() {
            try {
                document.getElementById("divSocios").scrollTop = document.getElementById("<%=scrollPosSocios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //************************************************************************************

        //************************************************************************************
        function saveScrollPostPremiosSucursales() {
            try {
                document.getElementById("<%=scrollPosPremiosSucursales.ClientID%>").value = document.getElementById("divPremiosSucursales").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPremiosSucursales() {
            try {
                document.getElementById("divPremiosSucursales").scrollTop = document.getElementById("<%=scrollPosPremiosSucursales.ClientID%>").value;
            }
            catch (ex1) { };
        }
        
    </script>
    <input type="hidden" id="scrollPosSocios" name="scrollPosSocios" value="0" runat="server" />
    <input type="hidden" id="scrollPosPremiosSucursales" name="scrollPosPremiosSucursales" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnCalcularPoliza" runat="server" Text="Calcular Poliza" CssClass="col-10" OnClick="btnCalcularPoliza_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnGenerarAsignacion" runat="server" Text="Generar Asignación" CssClass="col-10" OnClick="btnGenerarAsignacion_Click" />
                    </div>
                </div>
                <div class="col-8 caja">
                    <div id="divSocios" onscroll="saveScrollPostSocios();" class="col-10 tablaFija" style="overflow-y: scroll; height: 300px">
                        <asp:GridView ID="grdSocios" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                            EmptyDataText="No se ha encontrado ningun registro..." runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDPP" Text='<%# Bind ("sucursal_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDPP" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Indetificación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIndetificacionGRDPP" Text='<%# Bind ("mcli_numero_id") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresGRDPP" Text='<%# Bind ("nombres") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCargaGRDPP" Text='<%# Convert.ToDateTime(Eval ("fecha_carga")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDPP" Text='<%# Bind ("estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Premio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoPremioGRDPP" Text='<%# Bind ("codigo_premio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TOTAL PLAZO FIJO">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalPlazoFijoGRDPP" Font-Bold="true" Text='<%# Bind ("total_plazos_fijos") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label1" runat="server" Text="Premios Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10" style="margin-top: 5px">
                        <div id="divPremiosSucursales" onscroll="saveScrollPostPremiosSucursales();" class="col-10 tablaFija" style="overflow-y: scroll; height: 300px">
                            <asp:GridView ID="grdPremiosSucursales" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se ha encontrado ningun registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDPS" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRDPS" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRDPS" Text='<%# Bind ("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad Solicitada">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadSolicitadaGRDPS" Text='<%# Bind ("CANTIDAD_SOLICITA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
