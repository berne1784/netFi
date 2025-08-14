<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopuPDFDOCSMART.aspx.cs" Inherits="Credito_PopuPDFDOCSMART" UICulture="es" Culture="es-MX" %>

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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>DOCUMENTO ELECTRÓNICOS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-just-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Numero de Crédito:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblNumeroCredito" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:LinkButton ID="lnkbtnPagare" runat="server" ForeColor="#c0c0c0" Font-Bold="true" OnClick="lnkbtnPagare_Click">PAGARE</asp:LinkButton>
                            <asp:Label ID="lblBotonActivo" runat="server" Visible="false"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:LinkButton ID="lnkbtnSolicitud" runat="server" ForeColor="#6693ef" Font-Bold="true" OnClick="lnkbtnSolicitud_Click">SOLICITUD</asp:LinkButton>
                        </div>
                        <div class="col-3">
                            <asp:LinkButton ID="lnkbtnTabAmortiza" runat="server" ForeColor="#6693ef" Font-Bold="true" OnClick="lnkbtnTabAmortiza_Click">TABLA DE AMORTIZACIÓN</asp:LinkButton>
                        </div>
                        <div class="col-2">
                            <asp:LinkButton ID="lnkbtnAutorizaion" runat="server" ForeColor="#6693ef" Font-Bold="true" OnClick="lnkbtnAutorizaion_Click">AUTORIZACIÓN</asp:LinkButton>
                        </div>
                        <div style="display: none">
                            <asp:LinkButton ID="lnkbtnSalir" runat="server" ForeColor="#cc0000" Font-Bold="true" OnClick="lnkbtnSalir_Click" OnClientClick="cancel();">SALIR</asp:LinkButton>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <iframe id="IframePDF" runat="server" style="height: 350px; width: 700px"></iframe>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
