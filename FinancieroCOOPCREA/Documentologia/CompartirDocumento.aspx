<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="CompartirDocumento.aspx.cs" Inherits="Documentologia_CompartirDocumento" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function cancel() {
            window.parent.document.getElementById('btnCancelDOCU').click();
        }

        function cerrarVentana() {
            window.parent.document.getElementById('btnOkayDOCU').click();
        }

    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosPrin" name="scrollPosPrin" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-10" style="width: 60%;">
                 <div class="modal-header">                        
                        <%--<div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>--%>
                    </div>
                <asp:Label ID="lblRutaArchivo" runat="server" Font-Size="9pt" Visible="false"></asp:Label>
                <asp:Label ID="lblcodigoSocio" runat="server" Font-Size="9pt" Visible="false"></asp:Label>
                <asp:Label ID="lblcodigoDocumento" runat="server" Font-Size="9pt" Visible="false"></asp:Label>
 
                <div class="modal-content">
                        <div class="col-10 caja" id="div_IMG_PDF" runat="server">                            

                            <div class="col-10">
                                <div style="height: 480px" id="td_ImgDoc" runat="server" class="col-10">
                                    <div style="background: url('../Images/bg-pdfarchive.png'); height: 480px; background-size: cover;" class="col-10">
                                        <iframe id="IframePDF" runat="server" style="height: 520px;" class="col-10"></iframe>
                                    </div>
                                </div>
                            </div>
                        </div>

                    <div id="divCompartir" runat="server" class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top:5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnEnviar" runat="server" Text="Enviar Correo" CssClass="col-10" OnClick="btnEnviar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEnviarWhats" runat="server" Text="Enviar WhatsApp" CssClass="col-10" OnClick="btnEnviarWhats_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top:5px">
                         <div class="col-2 caja">
                            <asp:Button ID="btnCerrar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="CERRAR" CssClass="bg-high-blue color-white col-10" OnClick="cmdCerrar_Click" />
                         </div>
                    </div>

                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
