<%@ Page Title="Pagos Automaticos Proveedores" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="procesosgenerales.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = document.getElementById('Hidden1').value;
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }


        function Cancelar() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = "";
                 __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
             }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Pagos Automaticos Proveedores" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-10 flex flex-just-center">
                <div class="col-5 caja">
                    <asp:Panel ID="Panel11" runat="server" CssClass="col-10 flex flex-wrap">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Código Socio:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoSocio" OnBlur="CargarDatos()" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                                </asp:ModalPopupExtender>
                                <input id="hidCodigoSocio" type="hidden" />
                                <input id="Hidden1" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Nombre:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblNombres" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-5 flex flex-just-center">
                            <asp:RadioButton ID="optPorSocio" runat="server" AutoPostBack="True" CssClass="txt-small" Text="Por Socio" GroupName="a" OnCheckedChanged="optPorSocio_CheckedChanged" />
                        </div>

                        <div class="col-5 flex flex-just-center">
                            <asp:RadioButton ID="optGeneral" runat="server" AutoPostBack="True" CssClass="txt-small" Text="General" Checked="True" GroupName="a" OnCheckedChanged="optGeneral_CheckedChanged" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-5 caja">
                            <asp:Button ID="cmdPagosAutomaticos" runat="server" Text="Pagos Automaticos" CssClass="col-10" OnClick="cmdPagosAutomaticos_Click" />
                        </div>
                        <div class="col-5 caja">
                            <asp:Button ID="cmdDebitoCtas" runat="server" Text="Debito De Cuentas X Cobrar" CssClass="col-10" OnClick="cmdDebitoCtas_Click" />
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupC.aspx?tipo=1&producto=1&moneda=1&tipopersona=1"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="cmdBuscarSocio" runat="server" Text="buscar socio" Style="display: none;" OnClick="cmdBuscarSocio_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

