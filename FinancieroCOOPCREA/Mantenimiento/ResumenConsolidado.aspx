<%@ Page Title="Resumen Consolidado" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ResumenConsolidado.aspx.cs" Inherits="Credito_ResumenConsolidado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery-1.8.2.js"></script>

    <script language="javascript" type="text/javascript">

        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNroSocio.ClientID %>').value != '')
                __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
            else {
                document.getElementById('<%=txtNroSocio.ClientID %>').value = "";
                document.getElementById('<%=txtNorIdentificacion.ClientID %>').value = "Cuenta no Existe";
                document.getElementById('<%=txtNombreSocio.ClientID %>').value = "";
            }
        }
        function Cancelar() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = "";
            __doPostBack("<%=cmdBuscarSocio.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <asp:Button ID="cmdBuscarSocio" runat="server" Text="Button" OnClick="cmdBuscarSocio_Click"
                Style="display: none;" />

            <contenttemplate>
                <div class="col-10 flex flex-just-center">
                    <div class="col-4">
                        <fieldset>
                            <legend>Resumen Consolidado</legend>
                            <div class="col-10 flex flex-just-center caja">
                                <div class="col-7 txt-align-center">
                                    <div class="col-7 txt-align-center">

                                        <div class="col-10 flex flex-just-s-between">
                                            <div>
                                                <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                                            </div>
                                            <div>
                                                <asp:TextBox ID="txtNroSocio" runat="server" Width="120px" OnBlur="CargarDatos()" CssClass="configuracionControles" OnTextChanged="txtNroSocio_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Numbers"
                                                    runat="server" TargetControlID="txtNroSocio">
                                                </asp:FilteredTextBoxExtender>

                                                <asp:Button ID="btnBuscarSocio" runat="server" Text="..." />

                                                <asp:Button ID="btnGenerarPdf" runat="server" OnClick="GenerarYDescargarPDF_Click" Text="Descargar PDF" AutoPostBack="false" />


                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                    OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarSocio">
                                                </asp:ModalPopupExtender>
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblURL" runat="server"></asp:Label>
                                                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-s-between" style="margin-top: 3%">
                                            <div>
                                                <asp:Label ID="Label2" runat="server" Text="Nombre: "></asp:Label>
                                            </div>
                                            <div>
                                                <asp:Label ID="txtNombreSocio" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-s-between" style="margin-top: 3%">
                                            <div>
                                                <asp:Label ID="Label9" runat="server" Text="Identificación: "></asp:Label>
                                            </div>
                                            <div>
                                                <asp:Label ID="txtNorIdentificacion" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="popup_Buttons" style="display: none">
                                    <input id="btnOkay" value="Done" type="button" />
                                    <input id="btnCancel" value="Cancel" type="button" />

                                </div>
                                <div id="Panel1" style="display: none;" class="modal">
                                    <iframe id="frameeditexpanse" frameborder="0"
                                        src='<%= ResolveUrl("~/credito/ListadoSocioPopup.aspx") %>?tipo=1&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1'
                                        scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                </div>

                                <asp:Label ID="Label3" runat="server" Text="Moneda" Visible="false"></asp:Label><br />
                                <asp:TextBox ID="txtMoneda" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px">1</asp:TextBox>
                                <asp:TextBox ID="txtProducto" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="30px">1</asp:TextBox>
                                <input id="hidCodigoSocio" type="hidden" />
                            </div>
                        </fieldset>
                    </div>
                </div>
            </contenttemplate>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGenerarPdf" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

