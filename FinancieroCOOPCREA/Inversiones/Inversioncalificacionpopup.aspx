<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="Inversioncalificacionpopup.aspx.cs" Inherits="Inversion_Inventariocalificacionpopup" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" src="../jquery/jquery-1.8.2.js"></script>
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }

        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        if (IsPostBack) {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBoxPopup ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBoxPopup ID="SINOMessageBoxPopup1" runat="server" />
            <div class="modal-container col-4">
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>CALIFICACIÓN</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10" style="margin-top:5px">
                        <div class="tablaFija" style="overflow:scroll; height:300px">
                            <asp:GridView ID="grdcalificacion" runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table tableHeader color-white bg-high-blue" OnRowCommand="grdcalificacion_RowCommand"
                                Width="100%">
                                <Columns>
                                    <asp:BoundField DataField="CE_CODIGO" HeaderText="Codigo" />
                                    <asp:BoundField DataField="CE_SYP" HeaderText="CE_SYP" />
                                    <asp:BoundField DataField="CE_MOODYS" HeaderText="CE_MOODYS" />
                                    <asp:BoundField DataField="CE_FIRCH" HeaderText="CE_FIRCH" />
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle Width="30px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
