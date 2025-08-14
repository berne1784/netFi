<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupPlanCuentas.aspx.cs" Inherits="Contabilidad_PopupPlanCuentas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkayTRX').click();
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelTRX').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBoxPopup ID="OKMessageBox1" runat="server" />

            <div class="modal-container">
                <div id="PopupHeader1" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>PLAN DE CUENTAS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <table width="100%">
                        <tr>
                            <td>
                                <div style="width: 100%; height: 300px; overflow: scroll;">
                                    <asp:GridView ID="grdPlanCuentas" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPlanCuentas_RowCommand" CssClass="mGrid">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Num Cuenta" ItemStyle-Width="100px">
                                                <ItemTemplate>
                                                    <asp:Label ID="txtNumCuenta" runat="server" ReadOnly="true"
                                                        Text='<%# Eval("cue_codigo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="txtNomCuenta" runat="server" ReadOnly="true"
                                                        Text='<%# Eval("cue_descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="cue_grup_mov" HeaderText="Tipo" ItemStyle-Width="100px" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-Width="100px" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%;">
                                    <tr>
                                        <td style="width: 150px">Numero Cuenta</td>
                                        <td style="width: 200px">
                                            <asp:TextBox ID="txtNumCuentaBus" runat="server" Width="150px"></asp:TextBox>
                                        </td>
                                        <td rowspan="2" style="width: 230px">
                                            <asp:RadioButtonList ID="optOpciones" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="M" Selected="True">Movimiento</asp:ListItem>
                                                <asp:ListItem Value="G">Grupo</asp:ListItem>
                                                <asp:ListItem Value="T">Todos</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td rowspan="2">
                                            <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" Style="height: 26px" CssClass="botonesFormularios" Width="100px" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 150px">Nombre Cuenta</td>
                                        <td style="width: 200px">
                                            <asp:TextBox ID="txtNombreCuentaBus" runat="server" Width="150px"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
