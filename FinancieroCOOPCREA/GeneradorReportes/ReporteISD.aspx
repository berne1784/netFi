<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ReporteISD.aspx.cs" Inherits="GeneradorReportes_ReporteISD" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script languaje="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }
        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkayG').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelG').click();
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div id="PopupHeader" class="modal-header">
                    <div>
                        <h2>ESTRUCTURA ISD</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-just-center caja flex-align-items-center">
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 10px">

                            <div class="col-5">
                                <asp:Label ID="Label4" runat="server" Text="Código estructura: "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtCodEstructura" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True" Enabled="false">E02</asp:TextBox>
                            </div>

                            <div class="col-5" style="margin-top: 5px">
                                <asp:Label ID="Label2" runat="server" Text="Código IFI: "></asp:Label>
                            </div>
                            <div class="col-5" style="margin-top: 5px">
                                <asp:TextBox ID="txtCodIfi" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True" Enabled="false">1983</asp:TextBox>
                            </div>

                            <div class="col-5" style="margin-top: 5px">
                                <asp:Label ID="Label3" runat="server" Text="RUC IFI: "></asp:Label>
                            </div>
                            <div class="col-5" style="margin-top: 5px">
                                <asp:TextBox ID="txtRucIfi" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True" Enabled="false">0104426879001</asp:TextBox>
                            </div>

                            <div class="col-5" style="margin-top: 5px">
                                <asp:Label ID="lblAnio" runat="server" Text="Año: "></asp:Label>
                            </div>
                            <div class="col-5" style="margin-top: 5px">
                                <asp:DropDownList ID="ddlAnio" runat="server" CssClass="col-8" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="col-5" style="margin-top: 5px">
                                <asp:Label ID="lblMes" runat="server" Text="Mes: "></asp:Label>
                            </div>
                            <div class="col-5" style="margin-top: 5px">
                                <asp:DropDownList ID="ddlMes" runat="server" CssClass="col-8" AutoPostBack="true">
                                    <asp:ListItem Value="01">01</asp:ListItem>
                                    <asp:ListItem Value="02">02</asp:ListItem>
                                    <asp:ListItem Value="03">03</asp:ListItem>
                                    <asp:ListItem Value="04">04</asp:ListItem>
                                    <asp:ListItem Value="05">05</asp:ListItem>
                                    <asp:ListItem Value="06">06</asp:ListItem>
                                    <asp:ListItem Value="07">07</asp:ListItem>
                                    <asp:ListItem Value="08">08</asp:ListItem>
                                    <asp:ListItem Value="09">09</asp:ListItem>
                                    <asp:ListItem Value="10">10</asp:ListItem>
                                    <asp:ListItem Value="11">11</asp:ListItem>
                                    <asp:ListItem Value="12">12</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5 caja">
                                <asp:Button ID="btnGenerarExcel" runat="server" Text="GENERAR ESTRUCTURA" ClientIDMode="Static" OnClick="btnGenerarEstructura_Click" CssClass="col-10" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
