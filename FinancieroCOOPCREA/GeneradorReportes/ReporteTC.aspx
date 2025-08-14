<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" ValidateRequest="false" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ReporteTC.aspx.cs" Inherits="GeneradorReportes_ReporteTC" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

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
    <style type="text/css">
        .auto-style2 {
            width: 528px;
        }

        .auto-style4 {
            width: 313px;
            height: 50px;
        }

        .auto-style6 {
            height: 50px;
        }

        .auto-style7 {
            width: 150px;
        }

        .auto-style8 {
            height: 85px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server" ScriptMode="Release" EnablePageMethods="true" EnablePartialRendering="true"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="modal-container">
                <table width="100%">
                    <tr>
                        <td>
                            <div class="modal-header">
                                <div id="PopupHeader">
                                    <div class="TitlebarLeft"><h2>REPORTES TC</h2></div>
                                    <div class="TitlebarRight" onclick="cancel();">
                                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                    </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>

                <div class="modal-content">
                    <table width="100%" style="font-size: small">
                        <tr>
                            <td valign="top" class="auto-style2">
                                <fieldset style="width: 481px">
                                    <asp:Panel ID="PnlChk" runat="server">
                                        <table style="width: 108%">
                                            <tr>
                                                <td class="auto-style4">

                                                    <asp:CheckBox ID="ChkC05" runat="server" AutoPostBack="True" OnCheckedChanged="ChkC05_CheckedChanged" Text="C05 Apertura de Tarjetas de Crédito" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style4">

                                                    <asp:CheckBox ID="ChkC06" runat="server" AutoPostBack="True" OnCheckedChanged="ChkC06_CheckedChanged" Text="C06 Consumo de Tarjetas de Crédito" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style4">

                                                    <asp:CheckBox ID="ChkC07" runat="server" AutoPostBack="True" OnCheckedChanged="ChkC07_CheckedChanged" Text="C07 Provisiones de Tarjetas de Crédito" />

                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </fieldset>
                            </td>
                            <td valign="top">
                                <fieldset>
                                    
                                    <asp:Panel ID="pnlValores" runat="server">
                             
                                    </asp:Panel>
                                    <table width="100%">
                                        <tr>
                                            <td class="auto-style6">

                                                <asp:Label ID="Label1" runat="server" Text="FECHA CARGA: "></asp:Label>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFechaInicial" runat="server" Height="25px" Width="80px"></asp:TextBox>
                                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaInicial">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image2" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                </asp:MaskedEditExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>

                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label3" runat="server" Text="PROVISION"></asp:Label>
                                            <br />
                                            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
                                            <asp:Panel ID="Panelprovision" runat="server">
                                                <asp:FileUpload ID="flieUpArchivos" runat="server" />
                                                <asp:Button ID="cmdCargarArchivo" runat="server" OnClick="cmdCargarArchivo_Click" Text="Cargar El Archivo" />
                                                <asp:Label ID="lblMensajeError" runat="server"></asp:Label>
                                            </asp:Panel>
                                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                                                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                                                TargetControlID="Buttoni">
                                            </asp:ModalPopupExtender>
                                            <div id="pnlBuscar" style="display: none;">
                                                <iframe id="Iframe1" frameborder="0" runat="server"
                                                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <table width="100%">
                        <tr>
                            <td>

                                <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblar1" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblr2" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblr3" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblr4" runat="server" Visible="False"></asp:Label>

                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdCargarArchivo" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
