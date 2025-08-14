<%@ Page Language="C#" Title="Generar Token" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="RiesgoGenerarToken.aspx.cs" Inherits="Riesgos_RiesgoGenerarToken" UICulture="es" Culture="es-MX" %>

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
                <asp:Label ID="Label1" runat="server" Text="Genetar Token" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small">
                                <asp:ListItem Selected="True" Value="NOM">Por Nombre:</asp:ListItem>
                                <asp:ListItem Value="CED">Por Cédula:</asp:ListItem>
                                <asp:ListItem Value="COD">Por Código:</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-6">
                            <asp:TextBox ID="txtBusqueda" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscarSocio" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarSocio_Click"/>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Width="100%" Height="200px">
                            <asp:GridView ID="grdDatosSocio" CssClass="table" AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" 
                                Width="100%" runat="server" EmptyDataText="No se ha encontrado ninguna registro...." OnRowCommand="grdDatosSocio_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDDATSO" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cédula">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedulaSocioGRDDATSO" Text='<%# Eval("cedula_empleado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSocioGRDDATSO" Text='<%# Eval("nombre_empleado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="E-Mail">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmailSocioGRDDATSO" Text='<%# Eval("email") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                        <div style="display:none">
                            <asp:Label ID="lblNumREGGRD" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-1">
                            <asp:Label ID="lblCodigoSocio" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblNombreSocio" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" Height="50px" TextMode="MultiLine" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top:5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGenerar" runat="server" CssClass="col-10" Text="Generar" OnClick="btnGenerar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
