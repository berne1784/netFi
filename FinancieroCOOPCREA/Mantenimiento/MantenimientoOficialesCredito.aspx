<%@ Page Language="C#" Title="Mantenimiento Oficiales del Crédito" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoOficialesCredito.aspx.cs" Inherits="Mantenimiento_UsuariosPolizasCambiaTasa" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label4" runat="server" Text="USUARIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="400px" CssClass="tablaFija col-10">
                        <asp:GridView ID="grdUsuarios" runat="server" AutoGenerateColumns="False" GridLines="Vertical" Width="100%"
                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="CODIGO_USUARIO" HeaderText="CODIGO">
                                    <HeaderStyle HorizontalAlign="Justify" Height="10px" Width="25PX" />
                                    <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField DataField="NOMBRES" HeaderText="NOMBRES">
                                    <HeaderStyle HorizontalAlign="Justify" />
                                    <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar"></asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Código: "></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="lblCodUsuario" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Nombre: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNombres" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Sucursales: "></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtCodSurculsa" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label1" runat="server" Text="Oficial de Credito para Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="240px" CssClass="tablaFija">
                            <asp:GridView ID="grdUsuariosAsignados" runat="server" CssClass="table" AutoGenerateColumns="False"
                                Width="100%" OnSelectedIndexChanged="grdUsuariosAsignados_SelectedIndexChanged"
                                EmptyDataText="No hay Datos..." HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="CODIGO SUCURSAL">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SUCURSAL">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SUCURSAL")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CODIGO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usuario")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="NOMBRES">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
            <div class="col-10" style="display: none">
                <asp:Label ID="lblGrdEstado" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblGrilla" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodSucursal" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
