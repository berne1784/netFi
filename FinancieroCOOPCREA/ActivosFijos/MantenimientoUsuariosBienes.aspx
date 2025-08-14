<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoUsuariosBienes.aspx.cs" Inherits="ActivosFijos_MantenimientoUsuariosBienes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .EstiloLabel1 {
            Font-Size: 13pt;
            color: #000066;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO DE USUARIOS Y BIENES" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label2" runat="server" Text="Codigo "></asp:Label>

                                </td>
                                <td>

                                    <asp:Label ID="lblCodUsuBienes" runat="server"></asp:Label>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label3" runat="server" Text="ID: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtID" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label5" runat="server" Text="Nombres: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtNombres" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label6" runat="server" Text="Dirección: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label7" runat="server" Text="Telefono: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label8" runat="server" Text="Cargo: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtCodCargo" runat="server" Width="50px"></asp:TextBox>
                                    <asp:DropDownList ID="ddlCargo" runat="server" Width="150px"></asp:DropDownList>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label9" runat="server" Text="Departamento: "></asp:Label>
                                </td>
                                <td>

                                    <asp:TextBox ID="txtCodDep" runat="server" Width="50px"></asp:TextBox>

                                    <asp:DropDownList ID="ddlDepartamento" runat="server" Width="150px">
                                    </asp:DropDownList>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label10" runat="server" Text="Fecha Inicial: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtFechaIni" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label11" runat="server" Text="Fecha Final: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtFechaFin" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label12" runat="server" Text="Sucursal:"></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtCodSucursal" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label13" runat="server" Text="Email: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <fieldset style="width:700px">
                            <legend class="etiquetaCabeceraFormulario">Lista de Usuarios</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="200px">
                                <asp:GridView ID="grdUsuariosBienes" runat="server" CssClass="mGrid"></asp:GridView>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
