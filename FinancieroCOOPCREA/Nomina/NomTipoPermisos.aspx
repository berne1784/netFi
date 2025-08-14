<%@ Page Language="C#" Title="Mantenimiento de Tipos de Permisos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="NomTipoPermisos.aspx.cs" Inherits="Nomina_NomTipoPermisos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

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

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetallePermiso();
        }

        function saveScrollPosDetallePermiso() {
            try {
                document.getElementById("<%=scrollPosDetallePermiso.ClientID%>").value = document.getElementById("divDetallePermiso").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetallePermiso() {
            try {
                document.getElementById("divDetallePermiso").scrollTop = document.getElementById("<%=scrollPosDetallePermiso.ClientID%>").value;
            }
            catch (ex1) { };
        }
        
    </script>
    <input type="hidden" id="scrollPosDetallePermiso" name="scrollPosDetallePermiso" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Tipos de Permisos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblCodigo" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" CssClass="col-10" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Adjunta Documento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:RadioButtonList ID="rblAdjuntaDocumento" CssClass="txt-small" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                <asp:ListItem Value="N">NO</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>


                    <div class="col-10" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Lista de Permisos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Tipo de Busqeda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server">
                                <asp:ListItem Selected="True" Value="DES">Por Descripción</asp:ListItem>
                                <asp:ListItem Value="COD">Por Código</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtFiltro" CssClass="col-10" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divDetallePermiso" onscroll="saveScrollPosPermiso();" class="tablaFija" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdPermisos" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                EmptyDataText="No existen registros..." Width="100%" runat="server" OnRowCommand="grdPermisos_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPermisoGRDPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOM_CODIGO_PERMISO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionPermisoGRDPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOM_PERMISO_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Adj.Docu.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAdjuntaDocumentoGRDPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ADJUNTA_DOCUMENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#cc0000" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div style="display:none">
                            <asp:Label ID="lblNumRegGRD" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
