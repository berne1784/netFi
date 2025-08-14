<%@ Page Language="C#" Title="Asignación de Permisos de Acciones a Usuarios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SegUsuariosPermisosEspeciales.aspx.cs" Inherits="Seguridades_SegUsuariosPermisosEspeciales" UICulture="es" Culture="es-MX" %>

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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosUsuarios();
            setScrollPosUsuPermisos();
        }

        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divScrollUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divScrollUsuarios").scrollTop = document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosUsuPermisos() {
            try {
                document.getElementById("<%=scrollPosUsuPermisos.ClientID%>").value = document.getElementById("divScrollUsuPermisos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuPermisos() {
            try {
                document.getElementById("divScrollUsuPermisos").scrollTop = document.getElementById("<%=scrollPosUsuPermisos.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuPermisos" name="scrollPosUsuPermisos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Asignación de Permisos de Acciones a Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-just-center">
                <div class="col-5">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Opciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlAciones" OnSelectedIndexChanged="ddlAciones_SelectedIndexChanged" AutoPostBack="true" CssClass="col-9" runat="server"></asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-10 flex flex-wrap" style="margin-top:5px">
                <div class="col-5 caja">
                    <div id="divScrollUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdUsuarios" Width="100%" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            EmptyDataText="No hay Usuarios que Mostrar" AutoGenerateColumns="False" OnRowCommand="grdUsuarios_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Usuario B.D." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuBDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_BD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Usu.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Ced. Usuario" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CEDULA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Estado" Visible="true">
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

                                <asp:ButtonField CommandName="agregar" Text="Agregar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div id="divScrollUsuPermisos" onscroll="saveScrollPosUsuPermisos();" class="tablaFija" style="max-height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdUsuariosPermisos" Width="100%" runat="server" CssClass="table"
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False"
                            EmptyDataText="No se ha encontrado ningun registro." OnRowCommand="grdUsuariosPermisos_RowCommand">
                            <Columns>

                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoPermisoGRDUSUPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_permiso") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Opción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoOpcionGRDUSUPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_opcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción Opción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripOpcionGRDUSUPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcio_opcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRDUSUPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_usuario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuarioGRDUSUPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoAccionGRDUSUPER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_accion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción Acción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionAccionGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_accion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                    <ItemStyle ForeColor="#CC0000" />
                                </asp:ButtonField>

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
