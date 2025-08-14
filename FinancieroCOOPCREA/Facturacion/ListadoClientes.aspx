<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoClientes.aspx.cs" Inherits="Facturacion_ListadoClientes" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hidden').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        Buscar Socio
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:RadioButton ID="rnom" runat="server" Text="por Nombre   " Checked="True" GroupName="ban" CssClass="txt-small" />
                            <br />
                            <asp:RadioButton ID="rced" runat="server" Text="por Código   " GroupName="ban" CssClass="txt-small" />
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Button ID="Button1" CssClass="col-10 bg-high-blue" runat="server" OnClick="Button1_Click" Text="Buscar" OnClientClick="this.disabled=true; this.value='Buscando...'" UseSubmitBehavior="false" />
                        </div>
                    </div>

                    <asp:MultiView ID="MultiView1" runat="server">
                        <asp:View ID="View1" runat="server">
                            <div style="overflow-y: scroll; height: 300px" class="tablaFija">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    EmptyDataText="No se ha encontrado ningun cliente con tipo de busqueda seleccionado..."
                                    OnRowCommand="GridView1_RowCommand" Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo Cliente">
                                            <ItemTemplate>
                                                <asp:Label ID="txtCodCliente" runat="server" Height="25px" ReadOnly="true"
                                                    Text='<%# Eval("codigo_cliente") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="razon_social" HeaderText="Nombre Razón Social" />
                                        <asp:BoundField DataField="numero_id" HeaderText="Num. ID" />
                                        <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:View>
                    </asp:MultiView>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
