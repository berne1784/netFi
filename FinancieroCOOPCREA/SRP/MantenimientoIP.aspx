<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="MantenimientoIP.aspx.cs" Inherits="SRP_MantenimientoIP" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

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
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBoxPopup1" runat="server" />
            <div class="modal-container col-5">

                <div class="modal-header">
                    <div id="PopupHeader">
                        <div>
                            <h2>MANTENIMIENTO DE INSTITUCIONES PÚBLICAS</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label3" runat="server" Text="Ingreso de Datos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label1" runat="server" Text="Código: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-2"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Descripción: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-8"></asp:TextBox>
                                </div>
                            </div>
                            <div id="TabControl" class="col-10 flex flex-just-center" runat="server" style="margin-top: 5px">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                </div>

                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                </div>

                                <div class="col-2 caja">
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja" style="margin-top:5px">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label4" runat="server" Text="Lista de Instituciones Públicas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10" style="margin-top:5px">
                                <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdIP" Width="100%" runat="server" CssClass="table"
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        AutoGenerateColumns="False" OnSelectedIndexChanged="grdIP_SelectedIndexChanged" EmptyDataText="No encuentra ningun registro de Instituciones Públicas...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoIPGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_IP")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDesIPGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_IP")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />

                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblElimina" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
