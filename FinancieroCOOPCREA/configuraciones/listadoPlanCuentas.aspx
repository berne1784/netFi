<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="listadoPlanCuentas.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo, textoretorno) {
            window.parent.document.getElementById(textoretorno).value = codigo;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <div class="modal-container col-6">
                <div class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>Plan de Cuentas</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">

                    <div style="width: 100%; height: 300px; overflow: scroll;" class="tablaFija">
                        <asp:GridView ID="grdPlanCuentas" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPlanCuentas_RowCommand" EmptyDataText="No hay Datos...">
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
                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 flex flex-wrap flex-align-content-center flex-align-items-center caja">
                            <div class="col-4">
                                <asp:Label ID="Label1" runat="server" Text="Número Cuenta:"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtNumCuentaBus" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-4">
                                <asp:Label ID="Label2" runat="server" Text="Nombre Cuenta:"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtNombreCuentaBus" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-3 caja">
                            <asp:RadioButtonList ID="optOpciones" CssClass="col-10 txt-small" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Value="M" Selected="True">Movimiento</asp:ListItem>
                                <asp:ListItem Value="G">Grupo</asp:ListItem>
                                <asp:ListItem Value="T">Todos</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-3 flex flex-just-center flex-align-content-center flex-align-items-center caja">
                            <div class="col-5 caja">
                                <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" CssClass="col-10" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
