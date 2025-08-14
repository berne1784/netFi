<%@ Page Language="C#" Title="Generar Archivo SRP" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ArchivosSRP.aspx.cs" Inherits="SRP_ArchivosSRP" UICulture="es" Culture="es-MX" %>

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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="GENERAR ARCHIVOS SRP" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap flex-just-center">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Recaudación Inicial:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="TxtFechaRecaudacion" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="TxtFechaRecaudacion_CalendarExtender" runat="server" BehaviorID="TxtFechaRecaudacion_CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="ImgPopUp11" TargetControlID="TxtFechaRecaudacion">
                            </asp:CalendarExtender>
                            <asp:ImageButton ID="ImgPopUp11" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Recaudación Final:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" runat="server" BehaviorID="txtFechaFinal_CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="ImageButton1" TargetControlID="txtFechaFinal">
                            </asp:CalendarExtender>
                            <asp:ImageButton ID="ImageButton1" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Número Referencia BCE:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="TxtNumRefBCE" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGeneraSRP1" runat="server" CssClass="col-10" OnClick="btnGeneraSRP1_Click" Text="GENERAR SRP1" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGeneraSRP2" runat="server" CssClass="col-10" OnClick="btnGeneraSRP2_Click" Text="GENERAR SRP2" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGeneraSRP3" runat="server" CssClass="col-10" OnClick="btnGeneraSRP3_Click" Text="GENERAR SRP3" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGeneraSRP4" runat="server" CssClass="col-10" OnClick="btnGeneraSRP4_Click" Text="GENERAR SRP4" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
