<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupPlazoFijoPDF.aspx.cs" Inherits="Caja_PopupPlazoFijoPDF" %>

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
                        <h2>JUSTIFICATIVO CERTIFICADO PLAZO FIJO</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-1">
                            <asp:Label ID="Label1" runat="server" Text="Socio:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:Label ID="lblNombreSocio" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código Plazo:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblCodigoPlazo" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                        </div>
                        <div style="display:none">
                            <asp:Label ID="lblCodigoOpcion" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoSubopcion" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoGrupo" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoDucumento" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroImagen" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoAdicional" runat="server"></asp:Label>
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
