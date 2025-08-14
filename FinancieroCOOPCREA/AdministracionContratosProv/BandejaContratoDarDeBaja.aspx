<%@ Page Language="C#" Title="Bandeja de Baja de Contratos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaContratoDarDeBaja.aspx.cs" Inherits="AdministracionContratosProv_BandejaContratoDarDeBaja" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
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
            setScrollPosContratosAnu();
        }

        /******************************************/

        function saveScrollPosContratosAnu() {
            try {
                document.getElementById("<%=scrollPosContratosAnu.ClientID%>").value = document.getElementById("divScrollContratosAnu").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosAnu() {
            try {
                document.getElementById("divScrollContratosAnu").scrollTop = document.getElementById("<%=scrollPosContratosAnu.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosContratosAnu" name="scrollPosContratosAnu" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Contratos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DAR DE BAJA CONTRATOS">
                    <ContentTemplate>
                        <div id="divScrollContratosAnu" onscroll="saveScrollPosContratosAnu();" class="tablaFija" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdContratosBaja" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSeleccionaGRDCONBAJA" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDCONBAJA_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesGRDCONBAJA" TextMode="MultiLine" Height="50px" Enabled="false" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoSecuenciaGRDCONBAJA" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorSecGRDCONBAJA" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorSecGRDCONBAJA" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionContratoGRDCONBAJA" Text='<%# Eval("DESCRIPCION_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ter.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTerContratodGRDCONBAJA" Text='<%# Convert.ToDateTime(Eval("FECHA_TERMINACION_CONTRATO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorTotalGRDCONBAJA" Text='<%# Eval("VALOR_TOTAL_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCONBAJA" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estados">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlEstadosGRDCONPEN" AppendDataBoundItems="true" runat="server">
                                                <asp:ListItem Value="-1" Selected="True">---</asp:ListItem>
                                                <asp:ListItem Value="R">Renovación con Adeundum</asp:ListItem>
                                                <asp:ListItem Value="S">Renovación sin Adeundum</asp:ListItem>
                                                <asp:ListItem Value="T">Precancelación</asp:ListItem>
                                                <asp:ListItem Value="C">Cancelación</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardaBajaContratos" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardaBajaContratos_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div style="display: none">
                <asp:Label ID="lblNUMRegContratosPend" runat="server" Text="0"></asp:Label>
                <asp:Label ID="lblCodigoSecuenciaContrato" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoProveedor" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>