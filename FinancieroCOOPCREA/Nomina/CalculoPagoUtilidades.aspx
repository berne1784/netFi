<%@ Page Title="Calculo y Pago de Utilidades" Language="C#" AutoEventWireup="true" CodeFile="CalculoPagoUtilidades.aspx.cs" MasterPageFile="~/principal.master" Inherits="Nomina_CalculoPagoUtilidades" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server"></asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label1" runat="server" Text="Calculo y Pago de Utilidades" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap flex flex-just-center" style="margin-top: 10px;">
                    <div class="col-4 caja flex flex-wrap flex-align-content-start" style="height: 210px;">
                        <div class="col-10 flex flex-wrap" style="max-height: 25px !important;">
                            <asp:Label ID="Label4" runat="server" Text="Valor General Utilidades:" CssClass="col-3 txt-small"></asp:Label>
                            <asp:TextBox ID="txtValGeneralUtilidades" runat="server" CssClass="txt-align-right" Width="100px" Height="25px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValGeneralUtilidades"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtValGeneralUtilidades" Enabled="True">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 5px; max-height:25px;">
                            <asp:Label ID="Label2" runat="server" Text="Periodo de Calculo:" CssClass="col-3 txt-small"></asp:Label>
                            <asp:DropDownList ID="cmbPeriodo" runat="server" Height="25px"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-2 caja flex flex-wrap flex-just-center">
                        <div class="col-10 flex flex-wrap" style="margin-right: 5px; max-height: 80px;">
                            <div class="caja col-10">
                                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="col-10" OnClick="btnLimpiar_Click" />
                            </div>
                            
                            <div class="caja col-10">
                                <asp:Button ID="btnCalcular" runat="server" Text="Calcular" CssClass="col-10" OnClick="btnCalcular_Click" />
                            </div>

                            <div class="caja col-10">
                                <asp:Button ID="btnRevisionReporte" runat="server" Text="Revision Reporte" CssClass="col-10" Enabled="false" OnClick="btnRevisionReporte_Click" />
                            </div>

                            <div class="caja col-10">
                                <asp:Button ID="btnAcreditar" runat="server" Text="Acreditar" CssClass="col-10" Enabled="false" OnClick="btnAcreditar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
