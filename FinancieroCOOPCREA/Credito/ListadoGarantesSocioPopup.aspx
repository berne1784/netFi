<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoGarantesSocioPopup.aspx.cs" Inherits="Credito_ListadoGarantesSocioPopup" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('hidCodigoGarante').value = me;
            window.parent.document.getElementById('btnOkayDGS').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelDGS').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container">
                <div class="modal-header">
                    <div>
                        <div>BUSCAR GARANTES</div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close"></span>
                        </div>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <asp:Label ID="Label1" runat="server" Text="Ingrese Filtro Nombre:"></asp:Label>
                        <asp:TextBox ID="txtFiltro" runat="server" Width="128px"></asp:TextBox>
                        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar.." />
                    </div>
                    <div class="col-10 flex flex-wrap">
                        <div style="width: 100%; height: 300px; overflow: scroll;">
                            <asp:GridView ID="grdSeleccionarGara" runat="server" AutoGenerateColumns="False" Font-Size="11px" Width="100%"
                                OnRowCommand="grdSeleccionarGara_RowCommand" CssClass="table" EmptyDataText="No se ha encontrado ningun socio..."
                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="Numero ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("CODIGO_NUMERO_ID") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle Width="100px" />
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="NOMBRES" HeaderText="Nombres" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar">
                                        <ItemStyle Width="150px" />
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

