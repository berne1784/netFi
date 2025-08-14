<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupPruebas.aspx.cs" Inherits="Compras_PopupPruebas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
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
    <asp:UpdatePanel ID="UpdatePanel1" class="modal" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>DOCUMENTOS DE LA FACTURA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja">
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label5" runat="server" Text="Carga de Archivos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" Text="Número de Factura:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblNumeroFactura" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 15px">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="Proveedor:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblCodigoProveedor" runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreProveedor" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 15px">
                                <div class="col-3">
                                    <asp:Label ID="Label6" runat="server" Text="Estado de Factura: "></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblCodigoEstadoFact" runat="server"></asp:Label>
                                    <asp:Label ID="lblDescripEstadoFact" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-5 caja">
                        </div>
                    </div>
                    <div>
                        <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
                    </div>
                </div>
            </div>
            <div class="col-10" style="display: none">
                <asp:Label ID="lblNumRegisAcrhi" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoArchivoEli" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoProvEli" runat="server"></asp:Label>
                <asp:Label ID="lblNumFacturaEli" runat="server"></asp:Label>
                <asp:Label ID="lblActivaEdicion" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="Button1" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
