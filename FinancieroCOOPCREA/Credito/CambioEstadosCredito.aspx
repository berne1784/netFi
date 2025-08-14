<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="CambioEstadosCredito.aspx.cs" Inherits="Credito_CambioEstadosCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkay3() {
            document.getElementById('<%=txtNumeroCredito.ClientID %>').value = window.parent.document.getElementById('txtNumCreditoOculto').value;
            document.getElementById('<%=txtCodigoProducto.ClientID %>').value = window.parent.document.getElementById('txtCodigoProdOculto').value;
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('txtCodigoSocioOculto').value;
            __doPostBack("<%= txtNumeroCredito.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="CAMBIO DE ESTADOS DE CRÉDITOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top:10px">
                <div class="col-3">
                    <asp:Label ID="Label2" runat="server" Text="Número de Crédito: " Font-Size="11px"></asp:Label>
                    <asp:TextBox ID="txtNumeroCredito" runat="server" Enabled="false" CssClass="col-3" AutoPostBack="True" OnTextChanged="txtNumeroCredito_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBuscarCreditos" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscarCreditos_Click" />
                    <asp:TextBox ID="txtCodigoProducto" runat="server" Style="display: none"></asp:TextBox>
                    <asp:TextBox ID="txtCodigoSocio" runat="server" Style="display: none"></asp:TextBox>
                    <input id="txtNumCreditoOculto" type="hidden" />
                    <input id="txtCodigoProdOculto" type="hidden" />
                    <input id="txtCodigoSocioOculto" type="hidden" />
                </div>

                <div class="col-2">
                    <asp:Label ID="Label5" runat="server" Text="Estado Actual: "></asp:Label>
                    <asp:DropDownList ID="ddlEstadoActualCred" runat="server" CssClass="col-6" Enabled="False">
                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                        <asp:ListItem Value="C">Cancelado</asp:ListItem>
                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                        <asp:ListItem Value="L">Liquidado</asp:ListItem>
                        <asp:ListItem Value="T">Tecnico Aprobado</asp:ListItem>
                        <asp:ListItem Value="R">Revision</asp:ListItem>
                        <asp:ListItem Value="N">Negado</asp:ListItem>
                        <asp:ListItem Value="E">Eliminado</asp:ListItem>
                        <asp:ListItem Value="X">Excepcion</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top:10px">
                <div class="col-4">
                    <asp:Label ID="Label3" runat="server" Text="Socio: "></asp:Label>
                    <asp:Label ID="lblCodigoSocio" runat="server" Font-Bold="True" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                    <asp:Label ID="lblNombreSocio" runat="server" Font-Bold="True" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                </div>
                <div class="col-2">
                    <asp:Label ID="Label4" runat="server" Text="Cédula: "></asp:Label>
                    <asp:Label ID="lblCedulaSocio" runat="server" Font-Bold="True" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top:10px">
                <div class="col-2">
                    <asp:Label ID="Label6" runat="server" Text="Estado Nuevo"></asp:Label>
                    <br />
                    <asp:DropDownList ID="ddlNuevoEstadoCredito" runat="server" CssClass="col-10" AutoPostBack="true" OnSelectedIndexChanged="ddlNuevoEstadoCredito_SelectedIndexChanged">
                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                        <asp:ListItem Value="C">Cancelado</asp:ListItem>
                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                        <asp:ListItem Value="L">Liquidado</asp:ListItem>
                        <asp:ListItem Value="T">Tecnico Aprobado</asp:ListItem>
                        <asp:ListItem Value="R">Revision</asp:ListItem>
                        <asp:ListItem Value="N">Negado</asp:ListItem>
                        <asp:ListItem Value="E">Eliminado</asp:ListItem>
                        <asp:ListItem Value="X">Excepcion</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div id="divObservaciones" runat="server" class="col-10 flex flex-just-center flex-align-items-center" style="margin-top:10px">
                <div class="col-2">
                    <asp:Label ID="Label7" runat="server" Text="Observaciones"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtObservaciones" CssClass="col-10" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                </div>
            </div>
            <div class="col-10 flex flex-just-center" style="margin-top:10px">
                <div class="col-2 caja">
                    <asp:Button ID="btnCambioEstado" CssClass="bg-high-blue col-10" runat="server" Text="Cambiar Estado" OnClientClick="this.disabled = true ; this.value='Procesando Cambio...';" UseSubmitBehavior="false" OnClick="btnCambioEstado_Click" />
                </div>
            </div>

            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel3" Drag="true" OkControlID="btnOkay3" OnCancelScript="Cancelar3();"
                OnOkScript="NewExpanseOkay3();" PopupControlID="Panel33" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay3" value="Done" type="button" />
                <input id="btnCancel3" value="Cancel" type="button" />
            </div>
            <div id="Panel33" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="ListadoCreditoSocio.aspx?producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
