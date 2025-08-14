<%@ Page Language="C#" Title="Contabiliza Depreciaciones" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ActContabilizaDepreciaciones.aspx.cs" Inherits="ActivosFijos_ActContabilizaDepreciaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <div class="col-4 caja">
                    <asp:Label ID="Label1" runat="server" Text="Contabiliza Depreciación" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10 txt-align-center"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3 txt-align-center">
                            <asp:Label ID="Label2" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnContabilizar" runat="server" Text="Contabilizar" CssClass="col-10" OnClick="btnContabilizar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
