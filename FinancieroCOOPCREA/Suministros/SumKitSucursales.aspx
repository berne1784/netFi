<%@ Page Language="C#" Title="Premios Sucursales" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumKitSucursales.aspx.cs" Inherits="Suministros_SumKitSucursales" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Premios Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <asp:Panel ID="pnlKitsActivos" ScrollBars="Vertical" Height="200px" runat="server">
                        <asp:GridView ID="grdKitActivos" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                            EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdKitActivos_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Premio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoPremioGRDACT" Text='<%# Bind ("codigo_premio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDACT" Text='<%# Bind ("descripcion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Existencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExistenciaGRDACT" Text='<%# Bind ("existencia_premios_suc") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoKitGRDACT" Text='<%# Bind ("estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripEstKitGRDACT" Text='<%# Bind ("descripcion_estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Reg." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaRegKitGRDACT" Text='<%# Bind ("fecha_registro") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label2" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <asp:Panel ID="pnlDetalle" ScrollBars="Vertical" Height="200px" runat="server">
                            <asp:GridView ID="grdKitDetalle" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se he encontrado ningun registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRDSUM" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRDSUM" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadGRDSUM" Text='<%# Bind ("CANTIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="display: none">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="ID:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoKit" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblIDKitSucursal" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Premio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblDescripcionkit" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Sucursales:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSucursales" Enabled="false" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Cantidad:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCantidad" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCantidad"
                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCantidad">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Observaciones:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
