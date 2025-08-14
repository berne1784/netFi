<%@ Page Language="C#" Title="Mantenimiento Tipo Contratos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoTipoContratos.aspx.cs" Inherits="AdministracionContratosProv_MantenimientoTipoContratos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            setScrollPosTipoContratos();
        }

        function saveScrollPosTipoContratos() {
            try {
                document.getElementById("<%=scrollPosTipoContratos.ClientID%>").value = document.getElementById("divScrollTipoContratos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTipoContratos() {
            try {
                document.getElementById("divScrollTipoContratos").scrollTop = document.getElementById("<%=scrollPosTipoContratos.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosTipoContratos" name="scrollPosTipoContratos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label3" runat="server" Text="MANTENIMIENTO TIPO CONTRATOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigo" CssClass="col-2" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Abreviado:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtAbreviado" CssClass="col-2" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" CssClass="col-10" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" CssClass="col-10" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-6">
                    <div class="col-10 flex flex-wrap caja flex-align-items-center">
                        <div class="col-2">
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label4" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            </div>

                            <div class="col-10">
                                <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server">
                                    <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                    <asp:ListItem Value="C">Por Código</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtCodigoBusca" CssClass="col-10" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" CssClass="col-10" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                    <div class="col-10 caja">
                        <div style="display:none">
                            <asp:Label ID="lblNumeroRegistro" runat="server" Text="0"></asp:Label>
                        </div>
                        <div id="divScrollTipoContratos" onscroll="saveScrollPosTipoContratos();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdTipoContratos" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                Width="100%" AutoGenerateColumns="false" EmptyDataText="No existen registros..." runat="server" OnRowCommand="grdTipoContratos_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDTIPCON" Text='<%# Bind ("CODIGO_TIPO_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDTIPCON" Text='<%# Bind ("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Abreviado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAbreviadoGRDTIPCON" Text='<%# Bind ("ABREVIADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
