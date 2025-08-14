<%@ Page Title="Cierre Anual" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="cierreanual.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCtaPerdida.ClientID %>').value = window.parent.document.getElementById('hdP').value;
            CargarDatosCTAP();
        }
        function Cancelar() {
            document.getElementById('<%=txtCtaPerdida.ClientID %>').value = "";
                __doPostBack("<%= cmdCTAP.UniqueID %>", "");
            }

            function NewExpanseOkay1() {
                document.getElementById('<%=txtCtaUtilidad.ClientID %>').value = window.parent.document.getElementById('hdU').value;
            CargarDatosCTAU();
        }
        function Cancelar1() {
            document.getElementById('<%=txtCtaUtilidad.ClientID %>').value = "";
            __doPostBack("<%= cmdCTAU.UniqueID %>", "");
        }

        function CargarDatosCTAP() {
            if (document.getElementById('<%=txtCtaPerdida.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAP.UniqueID %>", "");
        }

        function CargarDatosCTAU() {
            if (document.getElementById('<%=txtCtaUtilidad.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAU.UniqueID %>", "");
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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-just-center caja">
                    <asp:Label ID="Label1" runat="server" Text="Cierre Anual" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-wrap caja flex flex-just-center">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Moneda:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" CssClass="col-7">
                            </asp:DropDownList>
                            <asp:Label ID="lblMensajeMoneda" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Documento:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtTipoDoc" runat="server" AutoPostBack="True" OnTextChanged="txtTipoDoc_TextChanged" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="cmbTipoDoc" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged" CssClass="col-7">
                            </asp:DropDownList>
                            <asp:Label ID="lblMensajeTipoDoc" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Num. Cuenta Perdida:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCtaPerdida" CssClass="col-2" runat="server" OnBlur="CargarDatosCTAP()"></asp:TextBox>                            
                            <asp:Button ID="btnCtaP" runat="server" Text="..." OnClick="btnCtaP_Click" />
                            <input id="hdP" type="hidden" />
                            <asp:Label ID="lblNomCuentaPlanP" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Num. Cuenta Utilidad:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCtaUtilidad" CssClass="col-2" runat="server" OnBlur="CargarDatosCTAU()"></asp:TextBox>
                            <asp:Button ID="btnCtaU" runat="server" Text="..." OnClick="btnCtaU_Click" />
                            <input id="hdU" type="hidden" />
                            <asp:Label ID="lblNomCuentaPlanU" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="cmdProcesar" runat="server" OnClientClick="this.disabled = true ; this.value='Procesando...';" UseSubmitBehavior="false" OnClick="cmdProcesar_Click" Text="Procesar" CssClass="col-10 bg-high-blue" />
                        </div>
                    </div>
                </div>
            </div>

            <asp:Button ID="cmdCTAP" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAP_Click" />
            <asp:Button ID="cmdCTAU" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAU_Click" />
            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlPlanCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlPlanCuentas" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

