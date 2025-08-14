<%@ Page Title="Cambio de Contraseña" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="cambiocontrasena.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <div class="col-4 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label1" runat="server" Text="Cambio de Contraseña" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Contraseña anterior:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtContraAnt" runat="server" TextMode="Password" CssClass="col-7"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Contraseña Actual:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtContraAct" runat="server" TextMode="Password" CssClass="col-7"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Confirmar Contraseña:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtContraConf" runat="server" TextMode="Password" CssClass="col-7"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="cmdCambio" runat="server" OnClick="cmdCambio_Click" OnClientClick="this.disabled = true" UseSubmitBehavior="false" Text="Cambio Contraseña" CssClass="col-10 bg-high-blue" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

