<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoSocioPopup.aspx.cs" Inherits="ListadoSocio" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hidden1').value = me;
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

        function EliminarCookie() {
            document.cookie = 'IdAcordeon=0';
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
                    <div class="TitlebarLeft">
                        Buscar Socio por Nombre - Transacciones<br />
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div>
                            <asp:RadioButton ID="rnom" runat="server" Text="por Nombre   " Checked="True"
                                GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rced" runat="server" Text="por Identificación   "
                                GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rcod" runat="server" Text="por Código   "
                                GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rmen" runat="server" Text="menor edad   "
                                GroupName="ban" visible="false"/>
                        </div>
                        <div>
                            <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" CssClass="bg-high-blue" />
                        </div>
                    </div>

                    <div class="col-10">
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <asp:Panel ID="Panel1" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 400px">
                                    <asp:GridView ID="GridView1" Width="100%" runat="server" AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table tablaFija"
                                        OnRowCommand="GridView1_RowCommand" EmptyDataText="No se ha encontrado ningun socio con certificados..">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Socio">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true"
                                                        Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                            <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                            <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />


                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </asp:View>
                            <asp:View ID="View2" runat="server">
                                <asp:Panel ID="Panel2" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 400px">
                                    <asp:GridView ID="GridView2" runat="server" Width="100%" AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table tablaFija"
                                        OnRowCommand="GridView2_RowCommand" EmptyDataText="No se ha encontrado ninguna cuenta..">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cuenta">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumCuenta0" runat="server" Height="25px" ReadOnly="true"
                                                        Text='<%# Eval("cuen_numero_cuenta") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="tipo_cuenta" HeaderText="Tipo de Cuenta" />
                                            <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                            <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                            <asp:BoundField DataField="canal" HeaderText="Canal" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </asp:View>

                            <asp:View ID="View3" runat="server">
                                <asp:Panel ID="Panel12" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 400px">
                                    <asp:GridView ID="GridView3" Width="100%" runat="server" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table tablaFija" AutoGenerateColumns="False"
                                        OnRowCommand="GridView3_RowCommand" EmptyDataText="No se ha encontrado ningun socio con ahorro programado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Socio">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumCuenta1" runat="server" Height="25px" ReadOnly="true"
                                                        Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                            <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
