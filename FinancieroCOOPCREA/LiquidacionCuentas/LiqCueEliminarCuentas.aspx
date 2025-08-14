<%@ Page Language="C#" Title="Eliminación y Aprobación Cuentas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="LiqCueEliminarCuentas.aspx.cs" Inherits="LiquidacionCuentas_LiqCueEliminarCuentas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager runat="server"></asp:ScriptManager>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Eliminación y Aprobación Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-4 caja">
                    <div id="divPendientes" onscroll="saveScrollPostPend();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top: 5px">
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
                                <asp:ButtonField CommandName="liquidaCuentas" Text="Confirmar<br>Cuentas" ControlStyle-ForeColor="#006600" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblNroActa" runat="server"></asp:Label>
                        <asp:Label ID="lblNumRegCtaLiq" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divPendientesDet" onscroll="saveScrollPostPendDet();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top: 5px">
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
    </asp:UpdatePanel>
</asp:Content>
