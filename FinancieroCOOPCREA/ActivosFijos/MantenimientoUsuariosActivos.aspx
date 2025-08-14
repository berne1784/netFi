<%@ Page Language="C#" Title="Asignacion de Usuarios para Solicitud de Compra" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoUsuariosActivos.aspx.cs" Inherits="ActivosFijos_MantenimientoUsuariosActivos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosUsuarios();
        }

        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divUsuarios").scrollTop =
                   document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" Text="Asignacion de Usuarios para Solicitud de Compra"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-6 caja">
                    <div id="divUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 440px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdUsuarios" runat="server" CssClass="table" EmptyDataText="No hay Datos..." AutoGenerateColumns="False"
                            Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Usuario B.D." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuBDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_BD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Ced. Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CEDULA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Cargo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CARGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Dep.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDepCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom. Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ape. Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApellidoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_APELLIDOS")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cargo Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCargoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CARGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dir. Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDirUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_DIRECCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Telef. Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTelefUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_TELEFONO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Email" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuEmailGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "EMAIL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Creación" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCreacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_FECHA_CREACION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Expiración" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaExpiracionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_FECHA_EXPIRACION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Sucursal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo.Usu." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoInstitucionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:CommandField SelectText="Agregar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Usuario:" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoUsuario" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            <asp:Label ID="lblNombreUsuario" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10" style="height:410px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top:5px">
                        <asp:GridView ID="grdUsuariosActivos" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            runat="server" Width="100%" EmptyDataText="No hay Datos..." OnRowCommand="grdUsuariosActivos_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuBDGRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usuario")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuBDGRDACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "usu_nombres")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                    <ItemStyle ForeColor="Red" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>