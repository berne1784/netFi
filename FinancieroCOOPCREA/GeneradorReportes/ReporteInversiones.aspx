<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ReporteInversiones.aspx.cs" Inherits="ReporteInversiones" UICulture="es" Culture="es-MX" %>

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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="modal-container col-5">

                <div class="modal-header">
                    <div id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>REPORTE DE INVERSIONES</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja">
                            <div class="col-10">
                                <asp:CheckBox ID="chkI01" runat="server" OnCheckedChanged="chkI01_CheckedChanged" Text="Portafolio de Inversiones y Fondos Disponobles I01" CssClass="col-10" AutoPostBack="True" />
                            </div>

                            <div class="col-10" style="margin-top: 10px">
                                <asp:CheckBox ID="chkI02" runat="server" OnCheckedChanged="chkI02_CheckedChanged" Text="Saldos de Inversiones y Fondos Disponibles I02" CssClass="col-10" AutoPostBack="True" />
                            </div>
                        </div>
                        <div class="col-5 caja flex flex-wrap flex-just-center">
                            <div class="col-10 flex flex-wrap flex-just-center">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" Text="FECHA INICIAL:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True" CssClass="col-4" Font-Bold="True"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                    <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                    </asp:MaskedEditExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 10px">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="FECHA FINAL:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="True" CssClass="col-4" Font-Bold="True"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                    <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                    </asp:MaskedEditExtender>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 10px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnGenerarZip" runat="server" Text="GENERAR ZIP" CssClass="col-10" OnClick="btnGenerarZip_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGenerarExcel" runat="server" Text="GENERAR EXCEL" CssClass="col-10" OnClick="btnGenerarExcel_Click" />
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
