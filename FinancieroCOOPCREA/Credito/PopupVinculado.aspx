<%@ Page Title="Popup Zona Riesgo" Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupVinculado.aspx.cs" Inherits="Credito_PopupVinculado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function cancelar() {
            window.parent.document.getElementById('btnCancelModalVinculado').click();
            __doPostBack("<%= btnCerrarModal.ClientID %>", "");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container" style="width: 80%">
                <div class="modal-header" id="PopupHeader">
                    <div style="text-align: center">
                        <h2>Mensajería Socio Vinculado</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancelar();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-7 txt-align-center">
                        <div class="col-10 flex flex-just-s-between">
                            <div class="col-3">
                                <asp:Label ID="Label1" runat="server" Text="Identificación:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNroIdentificacion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-s-between" style="margin-top: 10px;">
                            <div class="col-3">
                                <asp:Label ID="Label4" runat="server" Text="Nombre:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNombreSocio" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <div style="margin-top: 3%; margin-bottom: 3%">
                            <%--<asp:Label ID="lblMensaje1" Text="text" runat="server" Font-Size="Medium"/>--%>
                            <h5 style="color: #4b6584" id="lblMensaje" runat="server"></h5>
                        </div>
                        </di>
                    </div>
                    <div class="col-10 txt-align-center">
                        <div>
                            <asp:Button Text="Cerrar" runat="server" ID="btnCerrar" OnClientClick="cancelar(); return false;" />
                            <asp:Button Text="Auto Cerrar" runat="server" ID="btnCerrarModal" Visible="false" OnClick="btnCerrarModal_Click" />
                        </div>
                    </div>
                </div>
                <div style="display: none">
                    <asp:Label ID="lblCodigoSocio" Text="text" runat="server" />
                    <asp:Label ID="lblNumeroCredito" Text="text" runat="server" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

