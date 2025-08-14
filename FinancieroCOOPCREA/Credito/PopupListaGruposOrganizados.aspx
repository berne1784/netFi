<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupListaGruposOrganizados.aspx.cs" Inherits="Credito_PopupListaGruposOrganizados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkayGO').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelGO').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container">
                <div class="modal-header">
                    <div>
                        <div>
                            <h2>GRUPOS ORGANIZADOS</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div>
                            <asp:Label ID="Label25" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True">
                                <asp:ListItem Selected="True" Value="D">Por Descripción: </asp:ListItem>
                                <asp:ListItem Value="C">Por Código: </asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div>
                            <asp:TextBox ID="txtBusqueda" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBuscaGrupOrg" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="botonesFormularios" Height="30px" Width="100px" OnClick="btnBuscaGrupOrg_Click" />
                        </div>
                    </div>

                    <div class="col-10">
                        <div id="divScroll" onscroll="saveScrollPos();" style="height: 200px; width: 500px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay datos..." OnRowCommand="grdBusqueda_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA_GRUPORG") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Dirección">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDireccionGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIRECCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Grupo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoGrupoGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_GRUPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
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
