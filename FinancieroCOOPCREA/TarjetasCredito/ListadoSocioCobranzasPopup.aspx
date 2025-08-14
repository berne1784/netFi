<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoSocioCobranzasPopup.aspx.cs" Inherits="ListadoSocioCobranzas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('hidIdTarjeta').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
    </script>
</asp:Content>
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Búsqueda de Socios</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:RadioButton ID="rnom" runat="server" Text="Por Nombre   " CssClass="txt-small" Checked="True" GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rced" runat="server" Text="Por Cédula   " CssClass="txt-small" GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rcod" runat="server" Text="Por Código   " CssClass="txt-small" GroupName="ban" />
                        </div>
                        <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="Button1" runat="server" CssClass="col-10" OnClick="Button1_Click" Text="Encontrar" />
                            </div>
                        </div>
                    </div>

                    <div class="col-10">
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                                    OnRowCommand="GridView1_RowCommand" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Id Tarjeta">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtIdTarjeta" runat="server" Height="25px" ReadOnly="true"
                                                    Text='<%# Eval("id_numero_tarjeta") %>' Width="130px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                        <asp:BoundField DataField="mcli_numero_id" HeaderText="Cédula" />
                                        <asp:BoundField DataField="nombres" HeaderText="Socio" />
                                        <asp:BoundField DataField="cupo" HeaderText="Cupo Aprobado" />

                                        <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
