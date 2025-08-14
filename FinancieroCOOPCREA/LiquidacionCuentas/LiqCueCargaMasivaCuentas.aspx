<%@ Page Language="C#" Title="Carga Masiva de Cuentas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="LiqCueCargaMasivaCuentas.aspx.cs" Inherits="LiquidacionCuentas_LiqCueCargaMasivaCuentas" UICulture="es" Culture="es-MX" %>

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
            setScrollPosPend();
            setScrollPosPendDet();
        }

        function saveScrollPostPend() {
            try {
                document.getElementById("<%=scrollPosPend.ClientID%>").value = document.getElementById("divPendientes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPend() {
            try {
                document.getElementById("divPendientes").scrollTop = document.getElementById("<%=scrollPosPend.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************

        //*************************
        function saveScrollPostPendDet() {
            try {
                document.getElementById("<%=scrollPosPendDet.ClientID%>").value = document.getElementById("divPendientesDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPendDet() {
            try {
                document.getElementById("divPendientesDet").scrollTop = document.getElementById("<%=scrollPosPendDet.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosPend" name="scrollPosPend" value="0" runat="server" />
    <input type="hidden" id="scrollPosPendDet" name="scrollPosPendDet" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Carga Masiva de Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top:5px">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Archivo:"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:FileUpload ID="FileUpload1" CssClass="col-9" runat="server" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnCargar" runat="server" Text="Cargar" CssClass="col-10" OnClick="btnCargar_Click" />
                        </div>
                    </div>

                    <div id="divPendientes" onscroll="saveScrollPostPend();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top:5px">
                        <asp:GridView ID="grdCargasPendientesCab" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros..."
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            OnRowCommand="grdCargasPendientesCab_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Nro.Act.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNroActConcejoGRDPENCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NRO_ACTA_CONCEJOADM") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Aprob.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaAprobacionGRDPENCAB" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_APROBACION")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDPENCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CARGA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Ver Detalle" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divPendientesDet" onscroll="saveScrollPostPendDet();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top:5px">
                        <asp:GridView ID="grdCargasPendientesDet" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros..."
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Nro.Act.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNroActConcejoGRDPENDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NRO_ACTA_CONCEJOADM") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDPENCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Motivo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoMotivoGRDPENCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOTIVO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDPENCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnCargar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
