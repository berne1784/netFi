<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SolicitudAnticipos.aspx.cs" Inherits="SolicitudAnticipos" MasterPageFile="~/principal.master" Title="" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server"></asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>    

    <asp:UpdatePanel ID="UpdatePanel" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Grabar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <%--<div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click"/>
                    </div>--%>
                </div>

                <div class="col-9 caja">
                    <div class="col-10 caja flex flex-wrap" style="margin-bottom: 15px;">
                        <asp:Label ID="Label1" runat="server" Text="Label" Visible="False"></asp:Label>
                        <table class="col-4">
                            <tr>
                                <td><asp:Label ID="Label5" runat="server" Text="Empleado:" Style="margin-right: 5px;"></asp:Label></td>
                                <td>
                                    <asp:TextBox ID="txtCodEmpleado" runat="server" CssClass="col-1 txt-align-right" Enabled="False"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreEmpleado" runat="server" CssClass="col-7" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Label ID="Label2" runat="server" Text="Tipo Anticipo:" Style="margin-right: 5px;"></asp:Label></td>
                                <td>
                                    <asp:TextBox ID="txtCodTipoAnticipo" runat="server" CssClass="col-1 txt-align-right" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlTipoAnticipo" Font-Bold="true" runat="server" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="ddlTipoAnticipo_SelectedIndexChanged"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Label ID="Label6" runat="server" Text="Valor anticipo: " Style="margin-right: 5px;"></asp:Label></td>
                                <td>
                                    <asp:TextBox ID="txtMontoAnticipo" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>                                    
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Label ID="Label7" runat="server" Text="Observaciones: " Style="margin-right: 5px;"></asp:Label></td>
                                <td>
                                    <textarea id="txtObservaciones" rows="5" cols="6" class="col-8" runat="server"></textarea>
                                </td>
                            </tr>
                        </table>

                        <table class="col-6" style="display:none">
                            <tr>
                                <td><asp:Label ID="Label3" runat="server" Text="Buscar:" Style="margin-right: 5px;"></asp:Label></td>
                                <td>                                    
                                    <asp:TextBox ID="txtFiltroBusquedaEmpleado" runat="server" CssClass="txt-align-right"></asp:TextBox>
                                    <asp:DropDownList ID="ddlTipoBusquedaEmpleado" runat="server">
                                        <asp:ListItem Text="Por Apellido" Value="APE"></asp:ListItem>
                                        <asp:ListItem Text="Por Codigo" Value="COD"></asp:ListItem>
                                        <asp:ListItem Text="Por Identificacion" Value="CED"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:Button ID="btnBuscarEmpleado" runat="server" Text="Buscar Empleado" OnClick="btnBuscarEmpleado_Click"  />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <div style="max-height: 330px;" class="caja scroll-y">
                                        <asp:GridView ID="grdEmpleados" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdEmpleados_RowCommand" EmptyDataText="No existe registro de Empleados...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Apellido Paterno">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApePatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_PAT") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Apellido Materno">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApeMatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_MAT") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreGRD" runat="server" Text='<%# Eval("MCLI_NOMBRES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num. Identificacion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdGRD" runat="server" Text='<%# Eval("NUMERO_IDENTIFICACION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Codigo Empleado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    
</asp:Content>