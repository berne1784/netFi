<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ReporteEstructuraDepositos.aspx.cs" Inherits="EstructuraDeDatos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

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
                        <h2>REPORTES DE ESTRUCTURA DE DEPÓSITOS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-just-center caja">
                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                             <div class="col-6 flex flex-wrap flex-just-s-between">
                            <asp:RadioButtonList ID="radbutopciones" runat="server" RepeatDirection="Horizontal" CssClass="col-10">
                                <asp:ListItem Value="V1" Text="V. 1"></asp:ListItem>
                                <asp:ListItem Value="V3" Selected="True" Text="V. 3"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                            <div class="col-5">
                                <asp:Label ID="Label2" runat="server" Text="FECHA INICIAL: "></asp:Label>
                            </div>

                            <div class="col-5">
                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-4" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 30px">
                            <div class="col-5">
                                <asp:Label ID="Label3" runat="server" Text="FECHA FINAL : "></asp:Label>
                            </div>

                            <div class="col-5">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 30px">
                            <div class="col-5 caja">
                                <asp:Button ID="btnGenerarZIP" runat="server" CssClass="col-10" Font-Bold="True" Font-Names="Calibri" OnClick="btnGenerarZIP_Click" Text="GENERAR ZIP" />
                            </div>
                            <div class="col-5 caja">
                                <asp:Button ID="btnExcel" runat="server" CssClass="col-10" Font-Bold="True" Font-Names="Calibri" OnClick="btnExcel_Click" Text="GENERAR EXCEL" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 30px">
                            <div class="col-10 txt-align-center flex flex-just-center">
                                <asp:Label ID="Label1" runat="server" Text="Cierre de Estructura"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center">
                            <div class="caja col-4">
                                <asp:Button ID="btnCerrarStruc" runat="server" Text="CERRAR" CssClass="col-10" OnClick="btnCerrarStruc_Click" />
                            </div>
                        </div>

                        <div class="col-10" style="display: none">
                            <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblNumIns" runat="server" Visible="False"></asp:Label>

                            <asp:Label ID="Label4" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="Label5" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="Label6" runat="server" Visible="False"></asp:Label>

                            <asp:Label ID="lblar1" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr2" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr3" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr4" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr5" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr6" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
