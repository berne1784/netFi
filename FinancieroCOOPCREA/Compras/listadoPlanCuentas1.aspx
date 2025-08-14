<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="listadoPlanCuentas1.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo, textoretorno) {
            window.parent.document.getElementById(textoretorno).value = codigo;
            window.parent.document.getElementById('btnOkay2').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel2').click();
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
            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Plan Cuentas</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div style="width: 100%; height: 300px; overflow: scroll;" class="tablaFija">
                        <asp:GridView ID="grdPlanCuentas" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdPlanCuentas_RowCommand" EmptyDataText="No hay Datos...">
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
                    <div class="col-10 flex flex-wrap" style="margin-top:5px">
                        <div class="col-3">
                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" Text="Número Cuenta:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumCuentaBus" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="Nombre Cuenta:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNombreCuentaBus" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-3">
                            <asp:RadioButtonList ID="optOpciones" runat="server" RepeatDirection="Horizontal" CssClass="txt-small col-9">
                                <asp:ListItem Value="M" Selected="True">Movimiento</asp:ListItem>
                                <asp:ListItem Value="G">Grupo</asp:ListItem>
                                <asp:ListItem Value="T">Todos</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
