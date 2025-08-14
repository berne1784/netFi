<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupContaRMLCalificacion.aspx.cs" Inherits="Contabilidad_PopupContaRMLCalificacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            <uc1:OKMessageBox ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBoxPopup1" runat="server" />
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
                    <div class="col-10" style="margin-top: 5px">
                        <div class="tablaFija" style="overflow: scroll; height: 300px">
                            <asp:GridView ID="grdcalificacion" runat="server" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table tableHeader color-white bg-high-blue" OnRowCommand="grdcalificacion_RowCommand"
                                Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPlazoGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PLAZO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Vencimiento">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVencimientoGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VENCIMIENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CÓDIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="S_P">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCS_PGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "S_P")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Moody">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMoodyPGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MOODY")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fitch">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCFitchGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FITCH")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sbys">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSbysGRDCALI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SBYS")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>