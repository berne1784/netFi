<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" Title="Administración Usuarios Cobranza" CodeFile="CCAdministraUsuariosCobranza.aspx.cs" Inherits="ContactCenter_CCAdministraUsuariosCobranza" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosAdmin();
        }

        function saveScrollPosAdmin() {
            try {
                document.getElementById("<%=scrollPosAdmin.ClientID%>").value = document.getElementById("divScrollAdmin").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosAdmin() {
            try {
                document.getElementById("divScrollAdmin").scrollTop = document.getElementById("<%=scrollPosAdmin.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosAdmin" name="scrollPosAdmin" value="0" runat="server" />
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="ADMINISTRACIÓN USUARIOS COBRANZA" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>


            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                    <div class="col-2">
                        <asp:Label ID="Label2" runat="server" Text="Bandejas:"></asp:Label>
                    </div>
                    <div class="col-6">
                        <asp:TextBox ID="txtCodigoBandeja" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                        <asp:DropDownList ID="ddlBandejas" runat="server" CssClass="col-4" AutoPostBack="true" OnSelectedIndexChanged="ddlBandejas_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-2 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                    </div>
                </div>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScrollAdmin" onscroll="saveScrollPosAdmin();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdUsuariosAdmin" AutoGenerateColumns="false" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                        CssClass="table table-custom" EmptyDataText="No existe ningun registro.">
                        <Columns>
                            <asp:TemplateField HeaderText="Secuencia">
                                <ItemTemplate>
                                    <asp:Label ID="lblSecuenciaGRDADMIN" Text='<%# Eval ("SECUENCIA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoUsuarioGRDADMIN" Text='<%# Eval ("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usuario">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreGRDADMIN" Text='<%# Eval ("nombre_usuario") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            

                            <asp:TemplateField HeaderText="Bandeja">
                                <ItemTemplate>
                                    <asp:Label ID="lblBandejaGRDADMIN" Text='<%# Eval ("BANDEJA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstadoGRDADMIN" Text='<%# Eval ("ESTADO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlEstadoGRDCC" Text='<%# Eval ("ESTADO") %>' AutoPostBack="true" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles">
                                        <asp:ListItem Value="A">ACTIVO</asp:ListItem>
                                        <asp:ListItem Value="I">INACTIVO</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>