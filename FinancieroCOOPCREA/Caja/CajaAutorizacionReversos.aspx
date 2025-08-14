<%@ Page Language="C#" Title="Autorización de reversos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CajaAutorizacionReversos.aspx.cs" Inherits="Caja_CajaAutorizacionReversos" UICulture="es" Culture="es-MX" %>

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
            setScrollPosNuevas();

            function saveScrollPosNuevas() {
                try {
                    document.getElementById("<%=scrollPosNuevas.ClientID%>").value = document.getElementById("divScrollNuevas").scrollTop;
                }
                catch (ex1) { }

            }

            function setScrollPosNuevas() {
                try {
                    document.getElementById("divScrollNuevas").scrollTop = document.getElementById("<%=scrollPosNuevas.ClientID%>").value;
                }
                catch (ex2) { }
            }

    </script>
    <input type="hidden" id="scrollPosNuevas" name="scrollPosNuevas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Autorización de reversos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div id="divScrollNuevas" class="tablaFija col-10" onscroll="saveScrollPosNuevas();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                <asp:GridView ID="grdTransaccionesRev" runat="server" Font-Size="11px" Width="100%" AutoGenerateColumns="False" CssClass="table"
                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                    EmptyDataText="No existe ningun registro..." OnRowCommand="grdTransaccionesRev_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="Cajero">
                            <ItemTemplate>
                                <asp:Label ID="lblNombreCajeroGRDTRXREV" Text='<%# Bind ("nombres_cajero") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Descripción">
                            <ItemTemplate>
                                <asp:Label ID="lblDescripcionGRDTRXREV" Text='<%# Bind ("descripcion") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Total Transacción">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalTransaccionGRDTRXREV" Text='<%# Bind ("movi_total_transa") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Código Movimiento">
                            <ItemTemplate>
                                <asp:Label ID="lblCodigoMovimientoGRDTRXREV" Text='<%# Bind ("codigo_movimiento_ot") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Fecha">
                            <ItemTemplate>
                                <asp:Label ID="lblFechaTransaGRDTRXREV" Text='<%# Bind ("movi_fecha_transa") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Observaciones Reverso">
                            <ItemTemplate>
                                <asp:Label ID="lblObservacionesRevGRDTRXREV" Text='<%# Bind ("observacion_reversa") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Estados">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlEstadosGRDTRXREV" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstadosGRDTRXREV_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                    <asp:ListItem Value="A">APROBAR</asp:ListItem>
                                    <asp:ListItem Value="N">NEGAR</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
