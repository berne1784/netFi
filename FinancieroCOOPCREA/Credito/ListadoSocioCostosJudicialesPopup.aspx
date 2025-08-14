<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoSocioCostosJudicialesPopup.aspx.cs" Inherits="ListadoSocio" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('hidCodigoSocio').value = me;
            window.parent.document.getElementById('btnOkay1').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel1').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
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
                            <asp:Label ID="Label1" runat="server" Text="Socio: "></asp:Label>
                        </div>
                        <div>
                            <asp:TextBox ID="txtFiltro" runat="server" Width="128px"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar" CssClass="bg-high-blue" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" />
                        </div>
                    </div>
                    <div class="col-10">
                        <div style="width: 100%; height: 300px; overflow: scroll;">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" ForeColor="#333333" 
                                GridLines="None" OnRowCommand="GridView1_RowCommand" 
                                Style="font-size: small" Width="100%" CssClass="table" 
                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true" Text='<%# Eval("CODIGO_SOCIO") %>' Width="87px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="NOMBRES" HeaderText="Nombre" />
                                    <asp:BoundField DataField="MCLI_NUMERO_ID" HeaderText="Num. ID" />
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
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
