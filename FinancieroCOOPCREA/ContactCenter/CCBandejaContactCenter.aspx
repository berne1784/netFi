<%@ Page Language="C#" Title="Bandeja Contact Center" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CCBandejaContactCenter.aspx.cs" Inherits="ContactCenter_CCBandejaContactCenter" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function Cancelar() {
            __doPostBack("<%= btnCargaCreditos.UniqueID %>", "");
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

    </script>

    <style>
        .table-custom tr td:last-child {
            width: 200px !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCreditos();
        }

        function saveScrollPosCreditos() {
            try {
                document.getElementById("<%=scrollPosCreditos.ClientID%>").value = document.getElementById("divScrollCreditos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCreditos() {
            try {
                document.getElementById("divScrollCreditos").scrollTop = document.getElementById("<%=scrollPosCreditos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>

    <input type="hidden" id="scrollPosCreditos" name="scrollPosCreditos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div style="width: 100%; text-align: center;">
                <asp:Label ID="Label1" runat="server" Text="BANDEJA CONTACT CENTER" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>

            </div>


            <div style="display: none">
                <asp:Button ID="btnCargaCreditos" runat="server" Text="Button" OnClick="btnCargaCreditos_Click" Style="display: none" />
                <asp:Label ID="lblNumeroCredito" runat="server"></asp:Label>
                <asp:Label ID="lblTotalVencido" runat="server"></asp:Label>
            </div>


            <div class="col-10 flex flex-wrap">
                <div class="col-9 caja">
                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollCreditos" onscroll="saveScrollPosCreditos();" class="tablaFija" style="height: 550px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdCreditosCobranzas" AutoGenerateColumns="false" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                CssClass="table table-custom" EmptyDataText="No existe ningun registro." OnRowCommand="grdCreditosCobranzas_RowCommand">
                                <Columns>

                                    <asp:TemplateField HeaderText="Número de Crédito">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkBtnNumeroCreditoGRDCREDALIQ" CommandName="numeroCredito" runat="server" Text='<%# Eval ("NUMERO_CREDITO") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Asignado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAsignasoGRDCC" Text='<%# Eval ("USUARIO_ASIGNADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSucursalGRDCC" Text='<%# Eval ("SUCURSAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDCC" Text='<%# Eval ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIndentificacionGRDCC" Text='<%# Eval ("MCLI_NUMERO_ID") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSocioGRDCC" Text='<%# Eval ("NOMBRE_SOCIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Vencido">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasVencidoGRDCC" Text='<%# Eval ("DIAS_VENCIDO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Vence">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaIniCalGRDCC" Text='<%# Convert.ToDateTime(Eval ("FECFINCAL")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Vencido">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalVencidoGRDCC" Text='<%# Eval ("TOTAL_VENCIDO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Compromiso Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCompromisoPagoGRDCC" Text='<%# Eval ("FECHA_COMPRO_PAGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDCC" Text='<%# Eval ("OBSERVACIONES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button CssClass="col-10" ID="btnGenerateExcel" runat="server" Text="GEN. EXCEL" OnClick="btnGenerateExcel_Click"/>
                    </div>
                </div>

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
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGenerateExcel" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
