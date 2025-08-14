<%@ Page Language="C#" Title="Administrador de usuarios bandeja" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredAdministradorUsuariosBandeja.aspx.cs" Inherits="Credito_CredAdministradorUsuariosBandeja" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <script type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
     </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Administrador de Usuarios Bandeja" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div>
                <div style="display: none">
                    <asp:TextBox ID="txtNumeroRegistro" runat="server"></asp:TextBox>
                    <input id="sNumeroRegistro" type="hidden" />
                    <asp:Label ID="lblCodigoEstado" runat="server"></asp:Label>
                    <asp:Label ID="lblDescripcionEstado" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoUsuarioBandeja" runat="server"></asp:Label>
                </div>
                <asp:GridView ID="grdUsuariosBandeja" runat="server" AutoGenerateColumns="false" CssClass="table" Width="100%" OnRowCommand="grdUsuariosBandeja_RowCommand"
                    EmptyDataText="No se ha encontrado ningun registro." HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowDataBound="grdUsuariosBandeja_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Código Usuario">
                            <ItemTemplate>
                                <asp:Label ID="lblCodigoUsuarioGRDUSUBAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nombres">
                            <ItemTemplate>
                                <asp:Label ID="lblNombresGRDUSUBAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Monto Incial">
                            <ItemTemplate>
                                <asp:Label ID="lblMontoIncialGRDUSUBAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MONTO_INICIAL")%> '></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Monto Final">
                            <ItemTemplate>
                                <asp:Label ID="lblMontoFinalGRDUSUBAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MONTO_FINAL")%> '></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Número Crédito">
                            <ItemTemplate>
                                <asp:Label ID="lblNumeroCreditoGRDUSUBAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITOS")%> '></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:Label ID="lblEstadoGRDUSUBAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlEstadoGRDCC" Text='<%# Eval ("ESTADO") %>' OnSelectedIndexChanged="ddlEstadoGRDCC_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                    <asp:ListItem Value="A">ACTIVAR</asp:ListItem>
                                    <asp:ListItem Value="I">INACTIVAR</asp:ListItem>
                                    <asp:ListItem Value="E">ELIMINAR</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:ButtonField CommandName="reasignar" Text="Reasignar" ControlStyle-ForeColor="#000066" />
                        
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
