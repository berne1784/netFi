<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupPlanCuentas.aspx.cs" Inherits="Contabilidad_PopupPlanCuentas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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

        $(document).ready(function () {
            tablaFija();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBoxPopup ID="OKMessageBox1" runat="server" />

            <div class="modal-container col-5">
                <div id="PopupHeader1" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>PLAN DE CUENTAS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10">
                        <td>
                            <div style="width: 100%; height: 300px; overflow: scroll;" class="tablaFija">
                                <asp:GridView ID="grdPlanCuentas" runat="server" AutoGenerateColumns="False" Width="100%"
                                    OnRowCommand="grdPlanCuentas_RowCommand" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-high-blue bg-high-blue">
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
                    </div>

                    <div class="col-10 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                        <div class="col-2">
                            <div class="col-10">
                                <asp:Label ID="Label1" runat="server" Text="Numero Cuenta" CssClass="col-10"></asp:Label>
                                <asp:TextBox ID="txtNumCuentaBus" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-10">
                                <asp:Label ID="Label2" runat="server" Text="Nombre Cuenta" CssClass="col-10"></asp:Label>
                                <asp:TextBox ID="txtNombreCuentaBus" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-2">
                            <asp:RadioButtonList ID="optOpciones" CssClass="txt-small" runat="server" RepeatDirection="Vertical">
                                <asp:ListItem Value="M" Selected="True">Movimiento</asp:ListItem>
                                <asp:ListItem Value="G">Grupo</asp:ListItem>
                                <asp:ListItem Value="T">Todos</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
