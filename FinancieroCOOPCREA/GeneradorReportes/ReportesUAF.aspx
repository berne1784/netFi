<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ReportesUAF.aspx.cs" EnableEventValidation="false" Inherits="ReportesUAF" UICulture="es" Culture="es-MX"%>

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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="66000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div id="PopupHeader" class="modal-header">
                    <div>
                        <h2>REPORTES UAF</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-just-center caja flex-align-items-center">
                        <div class="col-6 flex flex-wrap flex-just-s-between">
                            <asp:RadioButtonList ID="radbutopciones" runat="server" RepeatDirection="Horizontal" CssClass="col-10">
                                <asp:ListItem Value="V1" Text="UAFE V1"></asp:ListItem>
                                <asp:ListItem Value="V2" Selected="True" Text="UAFE V2"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="Label1" runat="server" Text="FECHA INICIAL : "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True" OnTextChanged="txtFechaInicial_TextChanged"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>

                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="Label2" runat="server" Text="FECHA FINAL : "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="True" CssClass="col-5" Font-Bold="True" OnTextChanged="txtFechaFinal_TextChanged"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>

                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="lblEtiFecArcDet" runat="server" Text="FECHA DEL ARCHIVO DETALLE : " Visible="False"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:Label ID="lblFecha" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>


                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="lblEtiClaEncr" runat="server" Text="CLAVE DE ENCRIPTACIÓN : " Visible="False"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtClave" runat="server" Font-Bold="True" Height="25px" Width="200px" Visible="False"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5 caja">
                                <asp:Button ID="btnGenerarZIP" runat="server" OnClick="btnGenerarZIP_Click" Text="GENERAR" CssClass="col-10" />
                            </div>
                            <div class="col-5 caja">
                                <asp:Button ID="btnExcel" runat="server" OnClick="btnExcel_Click" Text="GENERAR EXCEL" CssClass="col-10" />
                            </div>
                        </div>

                        <div class="col-6 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" CssClass="col-10" OnClick="btnNuevo_Click" Visible="False" />
                            </div>
                        </div>

                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <asp:Label ID="lblMensaje" runat="server" Font-Size="Small" ForeColor="#CB3201"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10" style="display: none">
                        <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblClaveEncrip" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblId" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNumCuenta" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblIdPro" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblIdTran" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblError" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblNumIns" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblRutaDetalle" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
