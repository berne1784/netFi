<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="UsuariosPermisos.aspx.cs" Inherits="Seguridades_UsuariosSistema" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }

    </script>

    <style type="text/css">
        .tablaOculta tr td, .tablaOculta tr th {
            display: none;
        }

        .tablaOculta tr .mostrarTabla {
            display: table-cell !important;
        }

        .sizeMod a {
            font-size: 13px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Style="min-height: calc(100% - 30px); height: auto; overflow: hidden;"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="USUARIOS ROLES">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <fieldset style="width: calc(50% - 12px); margin-bottom: 15px;">
                                    <legend class="etiquetaCabeceraFormulario">Usuarios</legend>
                                    <div class="tablaFija scroll-y" style="max-height: 250px;">
                                        <asp:GridView ID="grdUsuarios" runat="server" CssClass="table col-10" EmptyDataText="No hay Usuarios que Mostrar" AutoGenerateColumns="False" OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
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

                                                <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="True" />
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </fieldset>

                                <fieldset style="width: calc(50% - 12px);">
                                    <legend>Sucursales</legend>
                                    <div class="tablaFija scroll-y" style="max-height: 250px;">
                                        <asp:GridView ID="grdSucursales" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdSucursales_SelectedIndexChanged" EmptyDataText="No hay Sucursales que Mostrar">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Empresa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodEmpresaGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodSucursalGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSucursalGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SUCURSAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Agencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodAgenciaGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Agencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAgenciaGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"AGENCIA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="true" />

                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </fieldset>

                                <div class="col-10">
                                    <asp:Label ID="lblAccion" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False" Style="margin-bottom: 15px;"></asp:Label>
                                    <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                                </div>

                                <fieldset style="width: 100%">
                                    <legend>Roles de Usuario y dias Laborables</legend>
                                    <asp:Panel ID="Panel18" runat="server">
                                        <table>
                                            <tr>
                                                <td class="auto-style40" valign="top">
                                                    <fieldset>
                                                        <asp:Label ID="Label1" runat="server" Text="Usuario"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblCodUsuario" runat="server"></asp:Label>
                                                    </fieldset>
                                                </td>
                                                <td class="auto-style41" valign="top">
                                                    <fieldset>
                                                        <asp:Label ID="Label2" runat="server" Text="Nombre Usuario"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblNomUsuario" runat="server"></asp:Label>
                                                    </fieldset>
                                                </td>
                                                <td class="auto-style42" valign="top">
                                                    <fieldset>
                                                        <asp:Label ID="Label7" runat="server" Text="Empresa"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblCodEmpresa" runat="server"></asp:Label>
                                                    </fieldset>
                                                </td>
                                                <td class="auto-style43" valign="top">
                                                    <fieldset>
                                                        <asp:Label ID="Label6" runat="server" Text="Agencia"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblCodAgencia" runat="server"></asp:Label>
                                                    </fieldset>
                                                </td>
                                                <td class="auto-style44" valign="top">
                                                    <fieldset>
                                                        <asp:Label ID="Label8" runat="server" Text="Sucursal"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblCodSucursal" runat="server"></asp:Label>
                                                    </fieldset>
                                                </td>
                                                <td class="auto-style44" valign="top">
                                                    <asp:Panel ID="Panel_sucursal_nuevo" runat="server" Visible="true" Width="150px">
                                                        <fieldset>
                                                            <asp:Label ID="Label9" runat="server" Text="Desc. Sucursal"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lblDesSucursal" runat="server"></asp:Label>
                                                        </fieldset>
                                                    </asp:Panel>
                                                    <asp:Panel ID="Panel_sucursal_edicion" runat="server" Visible="false" Width="150px">
                                                        <fieldset>
                                                            <asp:Label ID="Label28" runat="server" Text="Desc. Sucursal"></asp:Label>
                                                            <asp:Label ID="lblCodSucursal_ant" runat="server" Visible="false"></asp:Label>
                                                            <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                                        </fieldset>
                                                    </asp:Panel>
                                                </td>
                                                <td class="auto-style45" valign="top">
                                                   
                                                </td>
                                                <td class="auto-style46" valign="top">
                                                    <asp:Panel ID="Panel_rol" runat="server"  Width="220px">
                                                        <fieldset>
                                                            <asp:Label ID="Label10" runat="server" Text="Cod. Rol"></asp:Label>
                                                            <br />
                                                            <asp:TextBox ID="txtCodRol" runat="server" Width="80px"></asp:TextBox>
                                                            <asp:Button ID="btnCargarRol" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnCargarRol_Click" />
                                                            <asp:Label ID="lblDesRol" runat="server" ForeColor="#006600"></asp:Label>
                                                        </fieldset>
                                                    </asp:Panel>
                                                </td>

                                                <td valign="top">
                                                    <fieldset>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="Label12" runat="server" Text="L"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkLunes" runat="server" AutoPostBack="True" />
                                                                </td>

                                                                <td>

                                                                    <asp:Label ID="Label13" runat="server" Text="M"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkMartes" runat="server" AutoPostBack="True" />

                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="Label14" runat="server" Text="M"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkMiercoles" runat="server" AutoPostBack="True" />
                                                                </td>
                                                                <td>

                                                                    <asp:Label ID="Label15" runat="server" Text="J"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkJueves" runat="server" AutoPostBack="True" />
                                                                </td>
                                                                <td>

                                                                    <asp:Label ID="Label16" runat="server" Text="V"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkViernes" runat="server" AutoPostBack="True" />
                                                                </td>
                                                                <td>

                                                                    <asp:Label ID="Label17" runat="server" Text="S"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkSabado" runat="server" AutoPostBack="True" />
                                                                </td>
                                                                <td>

                                                                    <asp:Label ID="Label18" runat="server" Text="D"></asp:Label>
                                                                    <br />
                                                                    <asp:CheckBox ID="chkDomingo" runat="server" AutoPostBack="True" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                </td>

                                                <td align="center" style="width: 100px">
                                                    <asp:ImageButton ID="ImgBtnAsignarRol" runat="server" Width="50px" ImageUrl="~/icon/Save.png" OnClick="ImgBtnAsignarRol_Click" />
                                                    <br />
                                                    <asp:Label ID="Label22" runat="server" Text="Guardar"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                    <div class="col-10 scroll-y tablaFija" style="max-height: 150px;">
                                        <asp:GridView ID="grdRol" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdRol_RowCommand" EmptyDataText="El Usuario Seleccionado no tiene ningun Rol Asignado..." Style="margin-top: 8px;">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Usuario" ItemStyle-Width="90px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodUsuarioGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="90px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Empresa" ItemStyle-Width="90px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodEmpresaGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="90px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Agencia" ItemStyle-Width="90px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodAgenciaGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="90px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Sucursal" ItemStyle-Width="90px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodSucurGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="90px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des. Sucursal" ItemStyle-Width="150px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesSucurGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SUCURSAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="150px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. ROL">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodRolGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desc. ROL">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbDescRolGRDROL" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DESCRIPCION_ROL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="L" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaLunesGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_ROL_DIA_LUNES") %> ' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="M" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaMartesGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_ROL_DIA_MARTES") %> ' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="M" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaMiercolesGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_ROL_DIA_MIERCOLES") %>' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="J" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaJuevesGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_ROL_DIA_JUEVES") %>' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="V" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaViernesGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_ROL_DIA_VIERNES") %>' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="S" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaSabadoGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_ROL_DIA_SABADO") %>' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="D" ItemStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiaDomingoGRDROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_ROL_DIA_DOMINGO") %>' />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="20px" />
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-CssClass="sizeMod" />

                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-CssClass="sizeMod color-desire" />
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="USUARIOS TRANSACCIONES">
                        <ContentTemplate>
                            <fieldset>
                                <legend class="etiquetaCabeceraFormulario">Moneda</legend>
                                <asp:Panel ID="Panel7" runat="server" ScrollBars="Vertical" Width="275px" Height="150px">
                                    <asp:GridView ID="grdMoneda" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdMoneda_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Moneda">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Desc.Moneda">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDesMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MONEDA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                        </Columns>
                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                    </asp:GridView>
                                </asp:Panel>
                            </fieldset>

                            <asp:Panel ID="Panel4" runat="server">
                                <table width="100%">
                                    <tr>
                                        <td valign="top">
                                            <fieldset>
                                                <legend class="etiquetaCabeceraFormulario">Producto</legend>
                                                <asp:Panel ID="Panel8" runat="server" ScrollBars="Vertical" Width="380px" Height="150px">
                                                    <asp:GridView ID="grdProductos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdProductos_SelectedIndexChanged">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Cod. Producto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Desc. Producto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDesProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </fieldset>
                                        </td>
                                        <td>
                                            <fieldset>
                                                <legend class="etiquetaCabeceraFormulario">Transacciones</legend>
                                                <asp:Panel ID="Panel9" runat="server" ScrollBars="Vertical" Width="310px" Height="150px">
                                                    <asp:GridView ID="grdTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Cod. Transa">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Desc. Transa">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDesTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="D/C">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDebCredGRDTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%">
                                    <tr>
                                        <td valign="top"></td>
                                        <td valign="top">
                                            <fieldset>
                                                <legend class="etiquetaCabeceraFormulario">Concepto</legend>
                                                <table>
                                                    <tr>
                                                        <td>

                                                            <asp:CheckBox ID="chkSelecTodos" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelecTodos_CheckedChanged" Text="Seleccionar todo" />

                                                        </td>
                                                    </tr>
                                                </table>
                                                <asp:Panel ID="Panel10" runat="server" ScrollBars="Vertical" Width="600px" Height="150px">
                                                    <asp:GridView ID="grdConcepto" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Datos...">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Concepto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodConceptoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Desc. Concepto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescConceptoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Visualiza">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblVisualizaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VISUALIZA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Afec. Caja">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblAfecCajaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Contabiliza">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblConatabilizaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </fieldset>
                                        </td>
                                        <td valign="top">
                                            <fieldset>
                                                <legend class="etiquetaCabeceraFormulario">Transacciones del Usuario</legend>
                                                <table>
                                                    <tr>
                                                        <td>

                                                            <asp:CheckBox ID="chkSelecElimina" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelecElimina_CheckedChanged" Text="Seleccionar todo" />

                                                        </td>
                                                    </tr>
                                                </table>
                                                <asp:Panel ID="Panel11" runat="server" ScrollBars="Vertical" Width="500px" Height="150px">
                                                    <asp:GridView ID="grdTransaAsignadas" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Transacciones para el Usuario y Producto Seleccionado...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelecciona1" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona1_CheckedChanged" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Moneda">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodMonedaAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Producto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodProductoAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Transa">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodTransaAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Desc. Transa.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescTransaAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_TRANSA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Concepto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodConcepAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Desc. Concepto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDesConcepAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DES_CONC_TRANSA") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Usuario">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodUsuarioAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </fieldset>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td align="center">
                                            <asp:Label ID="Label23" runat="server" Text="TOTAL: "></asp:Label>
                                            <asp:Label ID="lblTotalConcep" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                            <br />
                                            <asp:ImageButton ID="ImgBtnAgregarTransaUsu" runat="server" ImageUrl="~/icon/Agregar1.png" OnClick="ImgBtnAgregarTransaUsu_Click" Width="50px" />
                                            <br />
                                            <asp:Label ID="Label20" runat="server" Text="Agregar"></asp:Label>

                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label24" runat="server" Text="TOTAL ASIGNADAS: "></asp:Label>
                                            <asp:Label ID="lblTotTransaAsigUsu" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                            <br />
                                            <asp:ImageButton ID="ImgBtnEliminarTransa" runat="server" ImageUrl="~/icon/Eliminar1.png" OnClick="ImgBtnEliminarTransa_Click" Width="50px" />
                                            <br />
                                            <asp:Label ID="Label11" runat="server" Text="Eliminar"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%">
                                    <tr>
                                        <td>

                                            <asp:Label ID="lblAcccionTransa" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblCodMoneda" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblCodProducto" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblCodTransa" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblCodConcepto" runat="server" Visible="False"></asp:Label>

                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>

                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="USUARIOS OTRAS TRANSACCIONES">
                        <ContentTemplate>
                            <asp:Panel ID="Panel13" runat="server">
                                <table width="100%">
                                    <tr>
                                        <td valign="top" align="center">
                                            <fieldset>
                                                <legend class="estilo">Otras Transacciones Disponibles</legend><%--style="margin-left:266px"--%>
                                                <table>
                                                    <tr>
                                                        <td valign="top">
                                                            <fieldset>
                                                                <legend class="etiquetaCabeceraFormulario">Transacciones</legend>
                                                                <asp:Panel ID="Panel14" runat="server" ScrollBars="Vertical" Width="275px" Height="150px">
                                                                    <asp:GridView ID="grdOtrasTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdOtrasTransacciones_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Cod. Transac.">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCodOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSACCION") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Desc. Transac.">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDescOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="D/C">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDebCredGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                                                        </Columns>
                                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                                    </asp:GridView>
                                                                </asp:Panel>
                                                            </fieldset>
                                                        </td>
                                                        <td valign="top">
                                                            <fieldset>
                                                                <legend class="etiquetaCabeceraFormulario">Concepto</legend>
                                                                <table width="100%">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkSelectTodosOTR" runat="server" Text="Seleccionar todo" AutoPostBack="True" OnCheckedChanged="chkSelectTodosOTR_CheckedChanged" />
                                                                        </td>
                                                                        <td style="width: 300px"></td>
                                                                        <td></td>
                                                                        <td></td>
                                                                    </tr>
                                                                </table>
                                                                <asp:Panel ID="Panel15" runat="server" ScrollBars="Vertical" Width="485px" Height="150px">
                                                                    <asp:GridView ID="grdConceptoOtrTransac" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Datos...">
                                                                        <Columns>

                                                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="chkSeleccionaOTR" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaOTR_CheckedChanged" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Cod. Concepto">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCodOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_OT") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Desc. Concepto.">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDescOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Afecta Caja">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblAfecCajaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Contabiliza">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblContaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                        </Columns>
                                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                                    </asp:GridView>
                                                                </asp:Panel>
                                                            </fieldset>
                                                        </td>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="lblCodOtrTransa" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblCodOtrConcepto" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblAccionOTRTransa" runat="server" Visible="False"></asp:Label>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label25" runat="server" Text="TOTAL: "></asp:Label>
                                            <asp:Label ID="lblTotOTRTransa" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                            <br />
                                            <asp:ImageButton ID="ImgBtnAgregarOtrTransaUsu" runat="server" ImageUrl="~/icon/Agregar1.png" OnClick="ImgBtnAgregarOtrTransaUsu_Click" Width="50px" />
                                            <br />
                                            <asp:Label ID="Label21" runat="server" Text="Agregar"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%">
                                    <tr>
                                        <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                                            <asp:CheckBox ID="chkSelecTodoOTRAsigUsu" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelecTodoOTRAsigUsu_CheckedChanged" Text="Seleccionar todo" />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Panel ID="Panel16" runat="server" ScrollBars="Vertical" Width="560px" Height="150px">
                                                <asp:GridView ID="grdOtrasTransaAsignadasUsuario" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Datos...">
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSeleccionaOTRUSU" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaOTRUSU_CheckedChanged" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Moneda">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodMonTranGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Transa.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodTranGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSACCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Des. Transa.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesTransaGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_TRANSA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodConcepGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_OT") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Des. Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesConcepGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_CONEPTO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Usuario">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodUsuarioGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label27" runat="server" Text="TOTAL ASIGNADAS: "></asp:Label>
                                            <asp:Label ID="lblTotOTRTrasnsaAsig" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                            <br />
                                            <asp:ImageButton ID="ImgBtnEliminaOTRTransa" runat="server" ImageUrl="~/icon/Eliminar1.png" OnClick="ImgBtnEliminaOTRTransa_Click" Width="50px" />
                                            <br />
                                            <asp:Label ID="Label19" runat="server" Text="Eliminar"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>



                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>


            <!--USUARIOS TRANSACCIONES-->


            <!--USUARIOS OTRAS TRANSACCIONES-->

            <asp:Panel ID="pnlCargaBusqueda" CssClass="modal" runat="server">
                <div id="DivTabRol" class="modal-container" runat="server">

                    <div class="modal-header">
                        <h2>LISTADO DE ROLES</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel1();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>

                    </div>
                    <div class="modal-content">
                        <table width="100%">
                            <tr>
                                <td style="height: 3px"></td>
                            </tr>
                            <tr>
                                <td valign="middle">
                                    <asp:Panel ID="Panel17" runat="server" ScrollBars="Vertical" Width="570px" Height="200px">
                                        <asp:GridView ID="grdListadoRoles" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdListadoRoles_SelectedIndexChanged" EmptyDataText="No Existen Roles...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Rol">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodLisRolGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desc. Rol.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescLisRolGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Opciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOpcionesRolGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TODAS_LAS_OPCIONES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Modulo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblModuloRolGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MODULO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desc. Modulo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescModRolGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MODULO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <input id="btnCancel1" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5"
                TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel1"
                PopupControlID="pnlCargaBusqueda"
                runat="server">
            </asp:ModalPopupExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
