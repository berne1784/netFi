<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoSocioPopupIngre.aspx.cs" Inherits="ListadoSocio" %>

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

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });

        function mostrarMensaje(me) {
            window.parent.document.getElementById('hidCodigoSocio').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>Buscar Socios</h2>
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
                            <asp:RadioButton ID="rcod" runat="server" Text="por Código   " GroupName="ban" CssClass="txt-small"/>
                            <br />
                            <asp:RadioButton ID="rced" runat="server" Text="por Cédula   " GroupName="ban" CssClass="txt-small" />
                        </div>

                        <div class="col-2 txt-align-center">
                            <asp:Label ID="Label1" runat="server" Text="Tipo: "></asp:Label>
                            
                            <asp:DropDownList ID="ddlTipo" runat="server">
                                <asp:ListItem Value="1">Natural</asp:ListItem>
                                <asp:ListItem Value="2">Juridica</asp:ListItem>
                                <asp:ListItem Value="3">Informal</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar" OnClientClick="this.disabled=true; this.value='Buscando...'" UseSubmitBehavior="false" CssClass="bg-high-blue col-9" />
                        </div>
                        <div class="col-1">
                            <asp:Label ID="lblmensa" runat="server" Text=""></asp:Label>
                        </div>
                    </div>

                    <div class="col-10">
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <div style="overflow-y: scroll; height: 300px" class="tablaFija">
                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnRowCommand="GridView1_RowCommand" EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Socio">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true"
                                                        Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombre" HeaderText="Nombre" />

                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </asp:View>
                            <asp:View ID="View2" runat="server">
                                <div style="overflow-y: scroll; height: 300px" class="tablaFija">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnRowCommand="GridView2_RowCommand" EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cuenta">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumCuenta0" runat="server" Height="25px" ReadOnly="true"
                                                        Text='<%# Eval("cuen_numero_cuenta") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                            <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </asp:View>

                            <asp:View ID="View3" runat="server">
                                <div style="overflow-y: scroll; height: 300px" class="tablaFija">
                                    <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnRowCommand="GridView3_RowCommand" EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado...">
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
                                </div>
                            </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
