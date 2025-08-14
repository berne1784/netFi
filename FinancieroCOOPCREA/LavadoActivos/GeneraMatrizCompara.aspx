<%@ Page Language="C#" Title="Generación de la Matriz" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="GeneraMatrizCompara.aspx.cs" Inherits="LavadoActivos_GeneraMatrizCompara" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <script type="text/javascript">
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
            setScrollPosMatriz();
        }

        //************************************************************************************
        function saveScrollPosMatriz() {
            try {
                document.getElementById("<%=scrollPosMatriz.ClientID%>").value = document.getElementById("divMatriz").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosMatriz() {
            try {
                document.getElementById("divMatriz").scrollTop = document.getElementById("<%=scrollPosMatriz.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosMatriz" name="scrollPosMatriz" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="MATRIZ DE COMPARACIÓN" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnGeneraMatriz" runat="server" Text="GENERAR" CssClass="col-10" OnClick="btnGeneraMatriz_Click" />
                </div>
                <div class="col-2 caja">
                    <asp:Button ID="btnGenerarExcel" runat="server" Text="EXPORTAR EXCEL" CssClass="col-10" OnClick="btnGenerarExcel_Click" />
                </div>
            </div>

            <div class="col-10" style="margin-top:10px">
                <div id="divMatriz" onscroll="saveScrollPosMatriz();" class="col-10 tablaFija" style="overflow-y: scroll; height: 400px">
                    <asp:GridView ID="grdMatrizCompara" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        Width="100%" AutoGenerateColumns="false" runat="server">
                        <Columns>
                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRDMATCOM" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreSocioGRDMATCOM" Text='<%# Eval("NOMBRES") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Soc.Ant.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorSocioAntGRDMATCOM" Text='<%# Eval("FACTSOC_ANT") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Soc.Nue.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorSocioNueGRDMATCOM" Text='<%# Eval("FACTSOC_NUE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Prod.Ant">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorProdAntGRDMATCOM" Text='<%# Eval("FACTPROD_ANT") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Prod.Nue">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorProdNueGRDMATCOM" Text='<%# Eval("FACTPROD_NUE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Sit.Geo.Ant.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorSitGeoAntGRDMATCOM" Text='<%# Eval("FACTSITGEO_ANT") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Sit.Geo.Nue.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorSitGeoNueGRDMATCOM" Text='<%# Eval("FACTSITGEO_NUE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Canal.Ant">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorCanalAntGRDMATCOM" Text='<%# Eval("FACTCANAL_ANT") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fact.Canal.Nue">
                                <ItemTemplate>
                                    <asp:Label ID="lblFactorCanalNueGRDMATCOM" Text='<%# Eval("FACTCANAL_NUE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Ant.">
                                <ItemTemplate>
                                    <asp:Label ID="lblTotalAnteriorGRDMATCOM" Text='<%# Eval("TOTAL_ANT") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Nuevo">
                                <ItemTemplate>
                                    <asp:Label ID="lblTotalNuevoGRDMATCOM" Text='<%# Eval("TOTAL_NUE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nivel Rie.Ant.">
                                <ItemTemplate>
                                    <asp:Label ID="lblNivelRiesgoAntGRDMATCOM" Text='<%# Eval("NIVRIE_ANT") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nivel Rie.Nuevo.">
                                <ItemTemplate>
                                    <asp:Label ID="lblNivelRiesgoNuevoGRDMATCOM" Text='<%# Eval("NIVRIE_NUE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Genera">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGenraGRDMATCOM" Text='<%# Eval("FECHA_GENERA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
