<%@ Page Language="C#" Title="Tarjetas de crédito" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdminTarjetasCredito.aspx.cs" Inherits="AdministracionTarjetas_AdminTarjetasCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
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
                <asp:Label ID="Label1" runat="server" Text="Distribución de tarjetas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Consultas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha: "></asp:Label>
                        </div>
                        <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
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

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Inv. Incial:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtInvIncial" Font-Bold="true" CssClass="txt-medium col-3 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Inv. Final:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtInvFinal" Font-Bold="true" CssClass="txt-medium col-3 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Modelo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtModelo" Font-Bold="true" CssClass="txt-medium col-4 txt-align-center" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnConsultas" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultas_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div id="divSolicitudes" onscroll="saveScrollPostSolicitudes();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top: 5px">
                        <asp:GridView ID="grdInventarioTC" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucursalGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_SUCURSAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Aprobadas">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSolicitudesAprobadasGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOLI_APROBADAS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Impresas con Exito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblImpresasExitoGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"IMPRESAS_OK") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Anuladas Error Impresión">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAnuErrorImpGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ANULADAS_IMP_ERROR") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Anuladas Fraude">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAnuladasFraudeGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ANULADAS_FRAUDE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Anuladas por Tar.Extraviada">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAnuladasTarjetaExtraviadaGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ANULADA_EXTRAVIADA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Anuladas por Tar.Robada">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAnuladasTarjetaRobadaGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ANULADA_ROBADA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Reposición Tarjetas">
                                    <ItemTemplate>
                                        <asp:Label ID="lblReposicionTarjetasGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"REPOSICION_TARJETAS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TOTAL UTILIZADAS">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalUtilizadasGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_UTILIZADAS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TOTAL ENVIADAS">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalEnviadasGRDINVTC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_ENVIADAS") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
