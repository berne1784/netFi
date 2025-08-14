<%@ Control Language="C#" AutoEventWireup="true" CodeFile="OKMessageBox.ascx.cs"
    Inherits="UserControls_OKMessageBox" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:ModalPopupExtender ID="mpext" runat="server" BackgroundCssClass="modalBackground"
    TargetControlID="divPopup" PopupControlID="divPopup">
</asp:ModalPopupExtender>

<div id="divPopup" runat="server" class="modal" style="display:none">
    <div class="modal-container">
        <%--<span class="modal-close fa fa-times-circle">
        </span>--%>

        <div class="modal-header" id="tdCaption" runat="server">
            <h3>
                <asp:Label ID="lblCaption" runat="server" Font-Size="15px"></asp:Label></h3>
        </div>
        <div class="modal-content">
            <asp:Label ID="lblMessage" runat="server" Font-Size="15px"></asp:Label>
        </div>
        <div style="text-align:center;" class="modal-footer txt-align-center">
            <asp:Button ID="btnOk" CssClass="btn-small bg-blue-horizon !important" runat="server" Text="OK" OnClick="btnOk_Click" />
        </div>
    </div>
</div>

<script type="text/javascript">
    function fnClickOK(sender, e) {
        __doPostBack(sender, e);
    }
</script>

