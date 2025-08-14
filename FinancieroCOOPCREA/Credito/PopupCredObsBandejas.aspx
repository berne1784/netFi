<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupCredObsBandejas.aspx.cs" Inherits="Credito_PopupCredObsBandejas" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelOBS').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-4">
                <div class="modal-header">
                    <div><h2>OBSERVACIONES CRÉDITOS BANDEJA</h2></div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div style="display:none">
                        <asp:Label ID="lblNumeroCredito" runat="server"></asp:Label>
                    </div>
                    <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                        <asp:GridView ID="grdObservaciones" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodCredBandejaGRDOBS" Text='<%# Eval("cod_cred_bandeja") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro.Crédito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCreditoGRDOBD" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoBandejaGRDOBD" Text='<%# Eval("codigo_bandeja") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Bandeja">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionBandejaGRDOBD" Text='<%# Eval("descrip_bandeja") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoCredBandejaGRDOBD" Text='<%# Eval("estado_cred_bandeja") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDOBD" Text='<%# Eval("observaciones") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaGRDOBD" Text='<%# Eval("fecha_registro") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
