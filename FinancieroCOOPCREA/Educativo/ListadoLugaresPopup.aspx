<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoLugaresPopup.aspx.cs" Inherits="ListadoLugaresPopup" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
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
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Listado Lugares</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Ingrese Filtro Nombre:"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar" />
                        </div>
                    </div>

                    <div class="col-10">
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <div class="tablaFija" style="overflow-y: scroll; height: 300px">
                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table"
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="GridView1_RowCommand"
                                        Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoLugar" runat="server" ReadOnly="true"
                                                        Text='<%# Eval("codigo") %>' Width="87px"></asp:Label>
                                                </ItemTemplate>
                                                <ControlStyle Width="200px" />
                                                <FooterStyle Width="200px" />
                                                <HeaderStyle Width="200px" />
                                                <ItemStyle Width="200px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nombre">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreLugar" runat="server" ReadOnly="true"
                                                        Text='<%# Eval("descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar">
                                                <ControlStyle Width="100px" />
                                                <FooterStyle Width="100px" />
                                                <HeaderStyle Width="100px" />
                                                <ItemStyle Width="100px" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
