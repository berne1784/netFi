<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="LugaresPopup2.aspx.cs" Inherits="ListadoSocio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hidden11').value = me;
            window.parent.document.getElementById('btnOkLN').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelLN').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header">
                    <div>
                        <h2>Busqueda de Lugares</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div>
                            <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Button ID="Button1" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" CssClass="bg-high-blue" OnClick="Button1_Click" Text="Busca" />
                        </div>
                    </div>
                    <div class="col-10 flex">
                        <asp:GridView ID="GridView1" runat="server" Width="100%" CssClass="table txt-small"
                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                            AutoGenerateColumns="False"
                            OnRowCommand="GridView1_RowCommand" EmptyDataText="No existe ningun lugar con nombre ingresado...">
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo Lugar">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true"
                                            Text='<%# Eval("codigo") %>' Width="87px"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
