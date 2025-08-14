<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoSocioPopup.aspx.cs" Inherits="ListadoSocio" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header">
                    <div>
                        <h2>Buscar Socio</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div>
                            <asp:Label ID="Label1" runat="server" Text="Ingrese Filtro Nombre: "></asp:Label>
                        </div>
                        <div>
                            <asp:TextBox ID="txtFiltro" runat="server" Width="128px"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Button ID="Button1" CssClass="bg-high-blue" runat="server" OnClick="Button1_Click" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" Text="Buscar" />
                        </div>
                    </div>
                    <div class="col-10 flex">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                            ForeColor="#333333" GridLines="None"
                            Style="font-size: small" Width="100%"
                            OnRowCommand="GridView1_RowCommand" CssClass="table txt-small" 
                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No existe ningun socio con el nombre ingresado...">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo Socio">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true"
                                            Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                            <EditRowStyle BackColor="#2461BF" />
                            <FooterStyle BackColor="#0A246A" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#0A246A" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
