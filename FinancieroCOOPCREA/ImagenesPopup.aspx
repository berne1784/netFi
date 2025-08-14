<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPopup.master" CodeFile="ImagenesPopup.aspx.cs" Inherits="ImagenesPopup" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>


    <style type="text/css">
        .EstiloLabel1 {
            Font-Size: 13pt;
            color: #000066;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBoxPopup ID="OKMessageBoxPopup1" runat="server"/>
            <uc2:SINOMessageBoxPopup ID="SINOMessageBoxPopup1" runat="server"/>
            <table width="100%">
                <tr>
                    <td>
                        <div class="anchoPopup">
                            <div id="PopupHeader">
                                <div class="TitlebarLeft">IMAGENES DEL SOCIO</div>
                                <div class="TitlebarRight" onclick="cancel();">
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td style="width:400px; height:370px">
                        <asp:Image ID="imgFotosSocio" runat="server" Width="400px" Height="365px" />
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="imgBtnFoto" runat="server" Width="100px" OnClick="imgBtnFoto_Click" />
                                 </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="imgBtnFirma" runat="server" Width="100px" OnClick="imgBtnFirma_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="imgBtnCedula" runat="server" Width="100px" OnClick="imgBtnCedula_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center">

                        <asp:Label ID="lblNomSocio" runat="server" CssClass="EstiloLabel1"></asp:Label>

                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblNumIdSocio" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>