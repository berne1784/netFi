<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupAprobacionTCModelo.aspx.cs" Inherits="TarjetasCredito_PopupAprobacionTCModelo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkayTC').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelTC').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <div class="col-2 caja" style="width: 540px;height: 750px;background-image: url('../Images/backTC.png');background-size: cover;">

                <div class="col-10" style="text-align: center;margin-top: 90px;">
                    <asp:Label ID="Label1" runat="server" ForeColor="#f0f7f7" Font-Size="15pt" Font-Names="sans-serif" Text="Aprobado Tarjeta de crédito" CssClass="texto-estilo" />                    
                </div>
                <div class="col-10" style="text-align: center;">
                    <asp:Label ID="Label2" runat="server" ForeColor="#f0f7f7" Font-Bold="True" Font-Names="sans-serif" Font-Size="25pt" Text="CREA MASTERCARD" CssClass="texto-estilo" />
                </div>

                <div class="col-10" style="text-align: center;">
                    <asp:Label ID="Label3" runat="server" ForeColor="#f0f7f7" Font-Size="12pt" Font-Names="sans-serif" Text="Cupo:" CssClass="texto-estilo"/>
                    <asp:Label ID="lblTexto" runat="server" ForeColor="#f0f7f7" Font-Bold="True" Font-Size="15pt" Text="Este es el texto que deseas mostrar." CssClass="texto-estilo" />
                </div>

            <%--     <div class="col-10" style="text-align: center;">
                    <asp:Image ID="imgImagen" runat="server" ImageUrl="~/Images/TarjetaCredito.png" style="height: 180px;" />
                 </div>                
                     --%>
                <div class="col-10" style="text-align: center; margin-top: 75%;">                   
                    <asp:Button ID="cmdContinuar" runat="server" Text="Continuar" Font-Names="sans-serif" Font-Size="15pt" OnClick="Cerrar_Click" style="width: 40%;"/>                  
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>