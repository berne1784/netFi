<%@ Page Title="Definición de Usuarios del Sistema" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="UsuariosSistema.aspx.cs" Inherits="Mantenimiento_UsuariosSistema" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 flex">

                <!--BOTONES OPCIONES-->
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Enabled="false" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnActivaUsuario" runat="server" Text="Habilita Usu." OnClick="btnActivaUsuario_Click" Enabled="False" CssClass="col-10 txt-small" />
                    </div>
                    <div class="col-10 caja">

                        <asp:Button ID="btnReset" runat="server" CssClass="col-10" Enabled="False" OnClick="btnReset_Click" Text="Resetear" />
                    </div>
                </div>

                <!--INGRESO DE INFORMACION DEL USUARIO-->
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label1" runat="server" Text="Cod. Usuario B.D.:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodUsuarioBD" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlUsuarioBD" runat="server" OnSelectedIndexChanged="ddlUsuarioBD_SelectedIndexChanged" AutoPostBack="True" CssClass="col-7"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Código Usuario:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodUsuario" runat="server" Enabled="False" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Usuario Directorio Activo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtUsuarioDirectorioActivo" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Apellidos:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Nombres:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombres" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Número  de Cédula:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNumCedula" runat="server" CssClass="col-6"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label12" runat="server" Text="Cargo que Desempeña:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCopCargo" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlCargo" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlCargo_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label13" runat="server" Text="Departamento: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodDep" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label18" runat="server" Text="Institución: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlInstitucion" runat="server" CssClass="col-9"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Dirección del Domicilio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDirDomi" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Teléfono del Domicilio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtTelDomi" runat="server" CssClass="col-6"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="E-Mail:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="Fecha de Ingreso:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFecIngre" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label11" runat="server" Text="Fecha de Expiración:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFecExpira" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:Label ID="Label17" runat="server" Text="dd/MM/yyyy"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label16" runat="server" Text="Nombre Sucursal:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodSucursal" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                        </div>
                    </div>
                </div>

                <!--LISTADO DE SOCIOS-->
                <div class="col-5 caja">
                    <div id="divUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 440px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdUsuarios" runat="server" CssClass="table" EmptyDataText="No hay Datos..." AutoGenerateColumns="False"
                            Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Usuario B.D.">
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

                                <asp:TemplateField HeaderText="Usr.Direc.Activo" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioDirecActivoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USER_DIRECTORIO_ACTIVO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div style="display: none">
                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblActivaElimina" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblActiva" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
