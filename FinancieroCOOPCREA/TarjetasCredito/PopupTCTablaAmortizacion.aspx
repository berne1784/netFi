<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupTCTablaAmortizacion.aspx.cs" Inherits="TarjetasCredito_PopupTCTablaAmortizacion" Culture="es-ES" UICulture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal col-8">
                <div class="modal-container col-6">
                    <div class="modal-header">
                        <h2>TABLA DE AMORTIZACIÓN</h2>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div style="display: none">
                            <asp:Label ID="lblNumeroAutorizacion" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroTarjeta" runat="server"></asp:Label>
                            <asp:Label ID="lblModulo" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex">
                            <div style="width: 100%">
                                <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" ScrollBars="Vertical" Height="300px">
                                    <asp:GridView ID="grdTablaAmortizacion" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Nro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroCuotaGRDTABAMOR" Text='<%# Bind ("NUM_CUOTA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Cuota">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorCuotaGRDTABAMOR" Text='<%# Bind ("VALOR_CUOTA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Interes">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInteresGRDTABAMOR" Text='<%# Bind ("INTERES") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Capital">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCapitalGRDTABAMOR" Text='<%# Bind ("CAPITAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Saldo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSaldoGRDTABAMOR" Text='<%# Bind ("SALDO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
