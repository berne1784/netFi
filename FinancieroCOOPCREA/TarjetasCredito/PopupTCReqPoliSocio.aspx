<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupTCReqPoliSocio.aspx.cs" Inherits="TarjetasCredito_PopupTCReqPoliSocio" Culture="es-ES" UICulture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        
        function cancel() {
            window.parent.document.getElementById('btnCancelAN').click();
        }
        function mostrarMensaje(codigosocio, validacion) {            
            window.parent.document.getElementById('txtCodigoSocioOculto').value = codigosocio;
            window.parent.document.getElementById('txtTModalValidacion').value = validacion;
            

            window.parent.document.getElementById('btnOkayAN').click();
        }        
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal col-8">
                <div class="modal-container col-6">
                    <div class="modal-header">
                        <h2>CONDICIONES MODELO TARJETA CRÉDITO</h2>                        
                    </div>

                    <div class="modal-content">                        

                          <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="lblcodigoSocio" runat="server" Visible="false"></asp:Label>
                                </div>
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label28" runat="server" Text="Condiciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex" style="margin-top: 5px">

                            <div style="width: 100%">
                                <asp:Panel ID="Panel2" runat="server" Width="100%" Height="300px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdRequisitos"
                                        Style="border-collapse: inherit;"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        GridLines="None" Width="100%" OnRowDataBound="grdRequisitos_RowDataBound"
                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" CssClass="table"
                                        EmptyDataText="No se ha encontrado ningun crédito con el tipo de busqueda seleccionado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Requisito" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldescripcionReglaGRD" Text='<%# Eval("descripcion_regla") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Numero Solicitud" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCumpleReglaGRD" Text='<%# Eval("CUMPLE_REGLA") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Condición" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Image ID="Image1" runat="server" Height="20px" Width="20px"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                                                                          
                                            
                                        </Columns>
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>

                         <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label1" runat="server" Text="Politicas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex" style="margin-top: 5px">

                            <div style="width: 100%">
                                <asp:Panel ID="Panel3" runat="server" Width="100%" Height="300px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdPoliticas"
                                        Style="border-collapse: inherit;"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        GridLines="None" Width="100%" OnRowDataBound="grdPoliticas_RowDataBound"
                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" CssClass="table"
                                        EmptyDataText="No se ha encontrado ningun crédito con el tipo de busqueda seleccionado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Requisito" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldescripcionReglaGRD" Text='<%# Eval("descripcion_regla") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Numero Solicitud" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCumpleReglaGRD" Text='<%# Eval("CUMPLE_REGLA") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Condición" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Image ID="Image1" runat="server" Height="20px" Width="20px"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                                                                          
                                            
                                        </Columns>
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="col-10 caja">
                                    <asp:Button ID="btnCerrar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="CERRAR" CssClass="bg-high-blue color-white col-10" OnClick="cmdCerrar_Click" />
                        </div>

                        <div class="popup_Buttons" style="display: none">
                            <input id="btnOkay" value="Done" type="button" />
                            <input id="btnCancel" value="Cancel" type="button" />
                        </div>
                        
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
