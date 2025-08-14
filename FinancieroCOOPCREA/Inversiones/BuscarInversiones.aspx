<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="BuscarInversiones.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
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
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Busqueda de Inversiones</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div style="width: 100%; height: 300px; overflow: scroll;" class="tablaFija">
                        <asp:GridView ID="grdBuscaInversiones" runat="server"
                            AutoGenerateColumns="False" OnRowCommand="grdBuscaInversiones_RowCommand" Width="100%" 
                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                            <Columns>
                                <asp:BoundField HeaderText="Secuencia Inversion" DataField="SECUENCIA_INVERSION" />
                                <asp:BoundField HeaderText="Inst Origen" DataField="INSTITUCION_COMPRA_CODIGO" />
                                <asp:BoundField HeaderText="Inst Compra" DataField="INSTITUCION_COMPRA_NOMBRE" />
                                <asp:BoundField HeaderText="Comprobante Invers" DataField="COMPROBANTE_INVERSION" />
                                <asp:BoundField HeaderText="Fecha Emision" DataField="FECHA_EMISION" />
                                <asp:BoundField DataField="FECHA_VENCIMIENTO" HeaderText="Fecha Vencimiento" />
                                <asp:BoundField DataField="VALOR_INVERSION" HeaderText="Valor Inversion" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
