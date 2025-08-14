<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SINOMessageBox.ascx.cs"
    Inherits="UserControls_SINOMessageBox" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:ModalPopupExtender ID="mpext" runat="server" BackgroundCssClass="modalBackground"
    TargetControlID="divPopup" PopupControlID="divPopup">
</asp:ModalPopupExtender>

<div id="divPopup" class="modal" runat="server" style="display:none">
    <div class="modal-container">
        <div class="modal-header" runat="server" id="tdCaption">
            <h3>
                <asp:Label ID="lblCaption" runat="server" Font-Size="15px"></asp:Label>
            </h3>
        </div>
        <div class="modal-content">
            <asp:Label ID="lblMessage" runat="server" Font-Size="15px"></asp:Label>
        </div>

        <div class="modal-footer txt-align-center">
            <asp:Button ID="btnSI" runat="server" Style="width:40px" CssClass="btn-small bg-blue-horizon !important" Text="SI" OnClick="btnSI_Click" />
            <asp:Button ID="btnNO" runat="server" Style="width:40px" CssClass="btn-small bg-blue-horizon !important" Text="NO" OnClick="btnNO_Click" />
        </div>
    </div>
</div>

<script type="text/javascript">
    function fnClickSINO(sender, e) {
        __doPostBack(sender, e);
        $("body").removeClass("blur");
    }
</script>

