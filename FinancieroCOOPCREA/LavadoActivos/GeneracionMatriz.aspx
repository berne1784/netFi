<%@ Page Language="C#" Title="Generación de la Matriz" AutoEventWireup="true" EnableEventValidation="false" MasterPageFile="~/principal.master" CodeFile="GeneracionMatriz.aspx.cs" Inherits="LavadoActivos_GeneracionMatriz" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="MATRIZ DE PREVENCIÓN DE LAVADO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center" style="margin-top: 10px">
                <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="200px" Width="40%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DESCARGAR MATRIZ">
                        <ContentTemplate>
                            <div class="col-10 flex flex-just-center">
                                <div class="col-3 caja">
                                    <asp:Button ID="btnImprimir" runat="server" CssClass="col-10" Text="DESCARGAR EXCEL" OnClick="btnImprimir_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="GENERACIÓN DE LA MATRIZ">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="Fecha Inicial:" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtFechaIncial" runat="server" CssClass="col-6 txt-medium" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFechaI" runat="server" TargetControlID="txtFechaIncial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaIncial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIncial" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label3" runat="server" Text="Fecha Final:" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6 txt-medium" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                <div class="col-3 caja">
                                    <asp:Button ID="btnGenerar" runat="server" Text="GENERAR" CssClass="col-10" OnClick="btnGenerar_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
