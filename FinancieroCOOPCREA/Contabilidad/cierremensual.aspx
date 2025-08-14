<%@ Page Title="Cierre Mensual" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="cierremensual.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-just-center caja">
                    <asp:Label ID="Label1" runat="server" Text="Cierre Mensual" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
            </div>
            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-wrap caja flex flex-just-center">
                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Fecha De Cierre:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-6"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" TargetControlID="txtFecha">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center">
                        <div class="col-5 caja" style="margin-top: 5px">
                            <asp:Button ID="cmdPRocesar" runat="server" OnClick="cmdPRocesar_Click" CssClass="col-10" Text="Procesar" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

