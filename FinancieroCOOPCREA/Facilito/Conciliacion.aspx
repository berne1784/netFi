<%@ Page Language="C#" Title="Conciliación" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="Conciliacion.aspx.cs" Inherits="Facilito_ConciliacionTransacciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="GENERAR ARCHIVO DE CONCILIACIÓN BANCARIA"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center flex">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Incial: "></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                            <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                            </asp:MaskedEditExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center  flex-just-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Final: "></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                            <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                            </asp:MaskedEditExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Button ID="btnGenerar" runat="server" Text="GENERAR ARCHIVO" CssClass="col-10" OnClick="btnGenerar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
