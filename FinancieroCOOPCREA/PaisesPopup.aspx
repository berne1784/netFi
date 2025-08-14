<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PaisesPopup.aspx.cs" Inherits="PaisesPopup" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('HiddenResidF').value = me;
            window.parent.document.getElementById('btnOkay3').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel2').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>Paises</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Busca" OnClientClick="this.disabled=true; this.value='Buscando...'" UseSubmitBehavior="false" CssClass="bg-high-blue" />
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="tablaFija" style="overflow-y: scroll; height: 300px">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                OnRowCommand="GridView1_RowCommand" EmptyDataText="No se ha encontrado ningun lugar con el nombre ingresado..."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Pais">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodigoPais" runat="server" Height="25px" ReadOnly="true"
                                                Text='<%# Eval("Codigo_pais") %>' Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
