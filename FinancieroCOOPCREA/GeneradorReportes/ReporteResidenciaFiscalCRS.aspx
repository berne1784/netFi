<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" EnableEventValidation="false" AutoEventWireup="true"  CodeFile="ReporteResidenciaFiscalCRS.aspx.cs" Inherits="GeneradorReportes_ReporteResidenciaFiscalCRS" UICulture="es" Culture="es-MX" %>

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
                        <h2>ANEXO RESIDENCIA FISCAL - CRS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-just-center caja flex-align-items-center">
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 10px">
                            <div class="col-5">
                                <asp:Label ID="lblIdTipMsg" runat="server" Text="TIPO DE IDENTIFICADOR MSG: "></asp:Label>
                            </div>

                            <div class="col-5">
                                <asp:DropDownList ID="ddlIdTipoMenssg" runat="server" CssClass="col-8" AutoPostBack="true" OnSelectedIndexChanged="ddlIdTipoMenssg_SelectedIndexChanged">
                                    <asp:ListItem Value="1">CRS701</asp:ListItem>
                                    <asp:ListItem Value="2">CRS702</asp:ListItem>
                                    <asp:ListItem Value="3">CRS703</asp:ListItem>
                                    <asp:ListItem Value="4">CRS708</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-5">
                                <asp:Label ID="Label4" runat="server" Text="FECHA INICIAL : "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                </asp:MaskedEditExtender>

                            </div>

                        </div>
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="Label2" runat="server" Text="FECHA FINAL: "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                </asp:MaskedEditExtender>
                            </div>

                        </div>
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5 caja">
                                <asp:Button ID="btnGenerarZip" runat="server" Text="GENERAR ZIP" OnClick="btnGenerarZip_Click" CssClass="col-10" />
                            </div>
                            <div class="col-5 caja">
                                <asp:Button ID="btnGenerarExcel" runat="server" Text="GENERAR EXCEL" OnClick="btnGenerarExcel_Click" CssClass="col-10" />
                            </div>
                        </div>


                        <div class="col-10" style="display: none">
                            <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblDocTypeIndic" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                    <div>
                        <div class="col-5">
                            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
