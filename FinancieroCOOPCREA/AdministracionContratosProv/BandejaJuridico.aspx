<%@ Page Language="C#" Title="Bandeja Juridico" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaJuridico.aspx.cs" Inherits="AdministracionContratosProv_BandejaJuridico" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NuevaPestana(sCodigoContrato) {
            if (sCodigoContrato.length != 0) {
                window.open('MantenimientoIngresoContrato.aspx?sCodigoContrato=' + (sCodigoContrato), '_ blank');
            }
            else {
                alert("No se puede recuperar el contrato debido a que no exite el código...")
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
            setScrollPosContratosPend();
        }

        function saveScrollPosContratosPend() {
            try {
                document.getElementById("<%=scrollPosContratosPend.ClientID%>").value = document.getElementById("divScrollContratosPend").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosPend() {
            try {
                document.getElementById("divScrollContratosPend").scrollTop = document.getElementById("<%=scrollPosContratosPend.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosContratosPend" name="scrollPosContratosPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja Juridico" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="PENDIENTES">
                    <ContentTemplate>
                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollContratosPend" onscroll="saveScrollPosContratosPend();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdContratosPendientes" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowCommand="grdContratosPendientes_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Contrato">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoContratoSecuenciaGRDCONPEN" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Solicitante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSolicitanteGRDCONPEN" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreSolicitanteGRDCONPEN" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proveedor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProveedorSecGRDCONPEN" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreProveedorSecGRDCONPEN" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Ingreso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaIngresoGRDCONPEN" Text='<%# Convert.ToDateTime(Eval("FECHA_INGRESO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estados">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlEstadosGRDCONPEN" AppendDataBoundItems="true" runat="server">
                                                    <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                                    <asp:ListItem Value="E">Anulado</asp:ListItem>
                                                    <asp:ListItem Value="R">Realizado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Detalle" />

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="APROBADOS">
                    <ContentTemplate>
                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollContratosAprob" onscroll="saveScrollPosContratoAprob();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdContratosAprobados" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowCommand="grdContratosAprobados_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Contrato">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoContratoSecuenciaGRDCONAPROB" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Solicitante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSolicitanteGRDCONPROB" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreSolicitanteGRDCONPROB" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proveedor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProveedorSecGRDCONPROB" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreProveedorSecGRDCONPROB" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Ingreso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaIngresoGRDCONPROB" Text='<%# Convert.ToDateTime(Eval("FECHA_INGRESO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Detalle" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizar_Click" />
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblNUMRegContratosPend" runat="server" Text="0"></asp:Label>
                <asp:Label ID="lblNUMRegContratosAprob" runat="server" Text="0"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
