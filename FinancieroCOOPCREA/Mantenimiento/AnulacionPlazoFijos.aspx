<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AnulacionPlazoFijos.aspx.cs" Inherits="Caja_AnulacionPlazozFijos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" runat="server" Text="ANULACION DE POLIZA"></asp:Label>
            </div>
            <div class="col-10 flex flex-just-center">
                <div class="col-2">
                    <div class="col-10 flex flex-just-center">
                        <asp:RadioButtonList ID="rblClasePoliza" CssClass="txt-small col-10" RepeatDirection="Vertical" runat="server">
                            <asp:ListItem Selected="True" Value="N">Poliza Normal</asp:ListItem>
                            <asp:ListItem Value="D">Poliza Desmaterializada</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label2" runat="server" Text="Codigo de Plazo"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-just-center">
                        <asp:TextBox ID="txtCodigoPlazo" CssClass="col-10" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCodigoPlazo_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodigoPlazo" FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </div>
                    <div class="col-10 flex flex-just-center">
                        <asp:Button ID="btnProcesar" runat="server" Text="PROCESAR" CssClass="col-10" OnClick="btnProcesar_Click" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
