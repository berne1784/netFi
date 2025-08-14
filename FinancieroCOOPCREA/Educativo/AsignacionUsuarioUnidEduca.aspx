<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AsignacionUsuarioUnidEduca.aspx.cs" Inherits="Educativo_AsignacionUsuarioUnidEduca" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="Asignación de Usuarios Unidades Educativas" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td>
                                    <fieldset>
                                        <legend class="etiquetaCabeceraFormulario">Usuarios</legend>
                                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Width="600px" Height="262px">
                                            <asp:GridView ID="grdUsuarios" runat="server" CssClass="mGrid" EmptyDataText="No hay Datos..." AutoGenerateColumns="False" OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod. Usuario B.D." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodUsuBDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_BD")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="C.U.">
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


                                                    <asp:TemplateField HeaderText="Estado" Visible="false">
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

                                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </fieldset>
                                </td>
                                <td valign="top">
                                    <table>
                                        <tr>
                                            <td>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label3" runat="server" Text="Usuario: "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblCodigoUsuario" runat="server"></asp:Label>
                                                            <asp:Label ID="lblNomUsuario" runat="server"></asp:Label>
                                                        </td>
                                                        <td rowspan="2">
                                                            <table>
                                                                <tr>
                                                                    <td align="center">
                                                                        <asp:ImageButton ID="imgBtnNuevo" runat="server" ImageUrl="~/icon/new.png" Width="40px" OnClick="imgBtnNuevo_Click" />
                                                                        <br />
                                                                        <asp:Label ID="Label4" runat="server" Text="Nuevo"></asp:Label>
                                                                    </td>
                                                                    <td align="center">
                                                                        <asp:ImageButton ID="imgBtnGuardar" runat="server" ImageUrl="~/icon/Save.png" Width="40px" OnClick="imgBtnGuardar_Click" />
                                                                        <br />
                                                                        <asp:Label ID="Label5" runat="server" Text="Grabar"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label2" runat="server" Text="Unidad Educativa: "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlInstitucion" runat="server" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged"></asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Panel ID="Panel2" runat="server" Height="200px" ScrollBars="Vertical">
                                                    <asp:GridView ID="grdUsuUnidEduca" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdUsuUnidEduca_RowCommand" EmptyDataText="No existen registros...">
                                                        <Columns>
                                                             <asp:TemplateField HeaderText="Cod.Ins." Visible="true">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodUnidEducaGRDUSUUNIDEDUCA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_unid_educa")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nom.Ins." >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNomUnidEducaGRDUSUUNIDEDUCA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_unid_educa")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Usu.Cod." >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblUsuCodigoGRDUSUUNIDEDUCA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usuario")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nom.Usu." >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNomUsuarioGRDUSUUNIDEDUCA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_usuario")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tip.Usu." >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoUsuarioGRDUSUUNIDEDUCA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "super_usuario")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" >

                                                             <ItemStyle ForeColor="#990000" />
                                                             </asp:ButtonField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
