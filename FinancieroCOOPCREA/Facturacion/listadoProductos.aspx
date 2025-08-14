<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="listadoProductos.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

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
    <div style="height: 394px; width: 609px;">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
            <ContentTemplate>
                <div class="modal-container col-5">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>Productos</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <div class="tablaFija" style="width: 100%; height: 246px; overflow: scroll;">
                                <asp:GridView ID="grdProductos" runat="server" AutoGenerateColumns="False"
                                    Width="100%" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    OnRowCommand="grdProductos_RowCommand1">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod Producto" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="txtCodProd" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("prod_codigo") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="100px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion">
                                            <ItemTemplate>
                                                <asp:Label ID="txtDescripcion" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("prod_descripcion") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Referencia">
                                            <ItemTemplate>
                                                <asp:Label ID="txtReferencia" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("prod_codigo_ref") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha Ingreso">
                                            <ItemTemplate>
                                                <asp:Label ID="txtFechaIngreso" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("prod_fecha_ingreso") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="salir" Text="Seleccionar"
                                            ItemStyle-Width="100px">
                                            <ItemStyle Width="100px" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-5">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodProd" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="Descripción:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtDescProd" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-1">
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Style="height: 26px" Text="Buscar" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
