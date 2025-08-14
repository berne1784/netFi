<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupCreditosGarantizados.aspx.cs" Inherits="Credito_PopupCreditosGarantizados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascrip" type="text/jscript">
        function cancel() {
            window.parent.document.getElementById('btnCancelDG').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-10">
                <div class="modal-header">
                    <div><h2>CRÉDITOS GARANTES</h2></div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div>
                        <div class="col-10 flex modal-header">
                           <h2><asp:Label ID="Label1" runat="server" Text="Créditos Propios"></asp:Label></h2>
                        </div>
                        <div style="width: 100%; height: 180px; overflow: scroll">
                            <asp:GridView ID="grdCreditosPropios" Font-Size="11px" runat="server" AutoGenerateColumns="False" 
                                Width="100%" CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" 
                                EmptyDataText="No tiene créditos propios...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDCREDPRO" Text='<%# Eval("fecha_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreGRDCREDPRO" Text='<%# Eval("nombre") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cant.Sol." ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadSolicitadoGRDCREDPRO" Text='<%# Eval("cant_soli") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sal.Cap." ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoCapitalGRDCREDPRO" Text='<%# Eval("saldo_capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProductoGRDCREDPRO" Text='<%# Eval("producto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Cuotas Mora" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuotasMoraGRDCREDPRO" Text='<%# Eval("num_cuotas_en_mora") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Tot.Mora" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasTotalMoraGRDCREDPRO" Text='<%# Eval("TOTAL_DIAS_MORA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Crédito" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDCREDPRO" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCREDPRO" Text='<%# Eval("estado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoCreditoGRDCREDPRO" Text='<%# Eval("PG") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <asp:Label ID="Label3" runat="server" Style="margin-left: calc(100% - 760px)" Font-Bold="True" Font-Size="11pt">TOTAL DEUDA: </asp:Label>
                        <asp:Label ID="lblTotalSaldoCapitalPropio" runat="server" Font-Bold="True" Style="margin-left: 10px" Font-Size="11pt"></asp:Label>
                    </div>

                    <div class="col-10 flex modal-header">
                        <asp:Label ID="Label2" runat="server" Text="Créditos Garantizados"></asp:Label>
                    </div>
                    <div class="col-10 flex">
                        <div style="width: 100%; height: 180px; overflow: scroll">
                            <asp:GridView ID="grdCredGarantizados"
                                runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" 
                                Width="100%" Font-Size="11px" EmptyDataText="No tiene créedios garantizados..">
                                <AlternatingRowStyle CssClass="filaAlterna" />
                                <RowStyle CssClass="fila" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDGARAN" Text='<%# Eval("fecha_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreGRDGARAN" Text='<%# Eval("nombre") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cant.Sol." ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadSolicitadoGRDGARAN" Text='<%# Eval("cant_soli") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sal.Cap." ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoCapitalGRDGARAN" Text='<%# Eval("saldo_capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProductoGRDGARAN" Text='<%# Eval("producto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Cuotas Mora" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuotasMoraGRDGARAN" Text='<%# Eval("num_cuotas_en_mora") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Tot.Mora" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasTotalMoraGRDGARAN" Text='<%# Eval("TOTAL_DIAS_MORA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Crédito" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDGARAN" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDGARAN" Text='<%# Eval("estado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoCreditoGRDGARAN" Text='<%# Eval("PG") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap">
                        <asp:Label ID="Label4" runat="server" Style="margin-left: calc(100% - 760px)" Font-Bold="True" Font-Size="11pt">TOTAL DEUDA: </asp:Label>
                        <asp:Label ID="lblSaldoCapitalGarantizado" runat="server" Font-Bold="True" Style="margin-left: 10px" Font-Size="11pt"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
