<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SINOMessageBoxPopup.ascx.cs"
    Inherits="UserControls_SINOMessageBoxPopup" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:ModalPopupExtender ID="mpext" runat="server" BackgroundCssClass="modalBackground"
    TargetControlID="pnlPopup" PopupControlID="pnlPopup">
    
</asp:ModalPopupExtender>
<asp:Panel ID="pnlPopup" runat="server" BackColor="#577295" CssClass="modalPopup" Style="display: none;"
    DefaultButton="btnSI">
    <table width="100%">
        <tr class="topHandle">
            <td colspan="2" align="left" runat="server" id="tdCaption">
                &nbsp; <asp:Label ID="lblCaption" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 60px" valign="middle" align="center">
                <asp:Image ID="imgInfo" runat="server" ImageUrl="~/Images/Info-48x48.png" />
            </td>
            <td valign="middle" align="left">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="right">
                <asp:Button ID="btnSI" runat="server" Text="SI" OnClick="btnSI_Click" />
                <asp:Button ID="btnNO" runat="server" Text="NO" OnClick="btnNO_Click"/>
            </td>
        </tr>
    </table>
</asp:Panel>

<script type="text/javascript">
    function fnClickSINO(sender, e) {
            __doPostBack(sender,e);
        }
</script>

