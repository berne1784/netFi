<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopUpDocCred.aspx.cs" Inherits="Credito_PopUpDocCred" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCodDOCUPDF').value = codigo;
            window.parent.document.getElementById('btnOkayDOCUPDF').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelDOCUPDF').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>

            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>DOCUMENTO DE CREDITO PDF</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="# Crédito:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblNumeroCredito" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Codigo de Socio:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblCodigoSocio" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblTipoDocumento" runat="server"></asp:Label>
                            <asp:Label ID="lblRutasArchivos" runat="server"></asp:Label>
                            <asp:Label ID="lblNombreOficial" runat="server"></asp:Label>
                            <asp:Label ID="lblProducto" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10" style="margin-top:5px">
                        <iframe id="IframePDF" runat="server" style="height: 450px;" class="col-10"></iframe>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

