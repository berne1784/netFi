<%@ Page Language="C#" Title="Bandeja de Precancelaciones de Crédito" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="CredAprobacionSoliPrecan.aspx.cs" Inherits="Credito_CredAprobacionSoliPrecan" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function Cancelar() {
            __doPostBack("<%= btnCargaSolicitudes.UniqueID %>", "");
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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCREDCOSJU();
        }
        //*******************************

        function saveScrollPosCREDCOSJU() {
            try {
                document.getElementById("<%=scrollPosCREDCOSJU.ClientID%>").value = document.getElementById("divScrollCREDCOSJU").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCREDCOSJU() {
            try {
                document.getElementById("divScrollCREDCOSJU").scrollTop =
                   document.getElementById("<%=scrollPosCREDCOSJU.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    
    <input type="hidden" id="scrollPosCREDCOSJU" name="scrollPosCREDCOSJU" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Precancelaciones de Crédito" ForeColor="#333399" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-10 caja">
                    <div id="divScrollCREDCOSJU" class="tablaFija" onscroll="saveScrollPosCREDCOSJU();" style="height: 450px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdSolicitudes" runat="server" Width="100%" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" AutoGenerateColumns="False"
                            EmptyDataText="No existen registros" OnRowCommand="grdSolicitudes_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Número Crédito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCreditoGRDSOLI" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDSOLI" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal Solicita">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucursalSoliGRDSOLI" Text='<%# Bind ("nombre_suc_solicita") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDSOLI" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDSOLI" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Saldo Pendiente" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaldoPendienteGRDSOLI" Text='<%# Convert.ToDecimal(Eval ("saldo_pendiente")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaSolicitudGRDSOLI" Text='<%# Bind ("fecha_sistema") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Teléfono">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTelefonoGRDSOLI" Text='<%# Eval ("telefono") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Celular">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCelularGRDSOLI" Text='<%# Bind ("celular") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoPrecancelaGRDSOLI" Text='<%# Bind ("cod_concep_precancela") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Concepto Precancela">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionPrecancelaGRDSOLI" Text='<%# Bind ("concepto_precancelacion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSubConceptoPrecanGRDSOLI" Text='<%# Eval ("codigo_subconce_pre") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SubConcepto Precan.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSubConceptoPrecanGRDSOLI" Text='<%# Bind ("descrip_subconce_precancela") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDSOLI" Text='<%# Bind ("estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionEstadoGRDSOLI" Text='<%# Bind ("descrip_estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDSOLI" Text='<%# Bind ("observaciones") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="editar" Text="editar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div style="display:none">
                <asp:Button ID="btnCargaSolicitudes" runat="server" Text="Button" OnClick="btnCargaSolicitudes_Click" Style="display: none" />
            </div>

            <!--CARGA NOTIFICACIONES-->
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenEx" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderNoti" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelNoti" Drag="true" OkControlID="btnOkayNoti" OnCancelScript="Cancelar();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelNoti" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayNoti" value="Done" type="button" />
                <input id="btnCancelNoti" value="Cancel" type="button" />
            </div>
            <input id="hddCodNoti" type="hidden" />
            <div id="PanelNoti" style="display: none;">
                <iframe id="IframeNoti" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
