<%@ Page Language="C#" Title="Mantenimiento código suministros" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumMantenimientoCodSumi.aspx.cs" Inherits="Suministros_SumMantenimientoCodSumi" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento códigos suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10">
                        <asp:Label ID="Label2" runat="server" Text="Ingreso de información" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Codigo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigo" CssClass="col-4" MaxLength="3" runat="server"></asp:TextBox>
                            <asp:Label ID="lblNumeroRegistro" Visible="false" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Descripción"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Estado:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlEstado" runat="server">
                                <asp:ListItem Selected="True" Value="A">Activo</asp:ListItem>
                                <asp:ListItem Value="I">Inactivo</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10">
                        <asp:Label ID="Label6" runat="server" Text="Lista códigos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="DES">Descripción</asp:ListItem>
                                <asp:ListItem Value="COD">Código</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtReferencia" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div clas="col-1 caja">
                            <asp:Button ID="btnBuscar" CssClass="col-10" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="300px">
                            <asp:GridView ID="grdListaCodigo" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdListaCodigo_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDLSTCOD" Text='<%# Bind ("sum_ini_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDLSTCOD" Text='<%# Bind ("sum_ini_descripcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDLSTCOD" Text='<%# Bind ("sum_ini_estado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumRegistroGRDLSTCOD" Text='<%# Bind ("num_registro") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#990033" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
