<%@ Page Language="C#" Title="Mantenimiento Tipo Garantias" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoTipoGarantias.aspx.cs" Inherits="AdministracionContratosProv_MantenimientoTipoGarantias" UICulture="es" Culture="es-MX" %>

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
            setScrollPosTipoGarantias();
        }

        function saveScrollPosTipoGarantias() {
            try {
                document.getElementById("<%=scrollPosTipoGarantias.ClientID%>").value = document.getElementById("divScrollTipoGarantias").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTipoGarantias() {
            try {
                document.getElementById("divScrollTipoGarantias").scrollTop = document.getElementById("<%=scrollPosTipoGarantias.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosTipoGarantias" name="scrollPosTipoGarantias" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label3" runat="server" Text="MANTENIMIENTO TIPO GARANTIAS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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
                        <div style="display: none">
                            <asp:Label ID="lblNumeroRegistro" runat="server" Text="0"></asp:Label>
                        </div>
                        <div id="divScrollTipoGarantias" onscroll="saveScrollPosTipoGarantias();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdTipoGarantias" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                Width="100%" AutoGenerateColumns="false" EmptyDataText="No existen registros..." runat="server" OnRowCommand="grdTipoGarantias_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDTIPGAR" Text='<%# Bind ("CODIGO_TIPO_GARANTIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDTIPGAR" Text='<%# Bind ("DESCRIPCION") %>' runat="server"></asp:Label>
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
