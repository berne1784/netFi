<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="generaxml.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaInicio" CssClass="col-8" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" SelectedDate="<%# DateTime.Now %>" TargetControlID="txtFechaInicio">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaFinal" CssClass="col-8" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4" SelectedDate="<%# DateTime.Now %>" TargetControlID="txtFechaFinal">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 10px">
                        <div class="col-2 caja">
                            <asp:Button ID="cmdProcesar" runat="server" OnClick="cmdProcesar_Click" Text="Procesar" CssClass="col-10" />
                        </div>
                    </div>
                </div>
                <div class="col-10">
                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

