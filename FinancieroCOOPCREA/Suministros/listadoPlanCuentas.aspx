<%@ Page Language="C#" AutoEventWireup="true" CodeFile="listadoPlanCuentas.aspx.cs" Inherits="listados_listadoPlanCuentas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>

    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo,textoretorno) {
            window.parent.document.getElementById(textoretorno).value = codigo;
            window.parent.document.getElementById('btnOkaySumi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        $(document).ready(function () {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;

                var topH = this.scrollTop;
                var translate2;

                if (topH >= 30) {
                    translate2 = "translate(0," + (this.scrollTop - 30) + "px)";
                } else {
                    translate2 = "translate(0," + this.scrollTop + "px)";
                }

                this.querySelector(".tableHeaderPer").style.transform = translate2;
            });
        });

        function pageLoad() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;

                var topH = this.scrollTop;
                var translate2;

                if (topH >= 30) {
                    translate2 = "translate(0," + (this.scrollTop - 30) + "px)";
                } else {
                    translate2 = "translate(0," + this.scrollTop + "px)";
                }

                this.querySelector(".tableHeaderPer").style.transform = translate2;
            });
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div style="height: 420px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="modal">
                        <div class="modal-container" style="width: 650px;">
                            <div class="modal-header">
                                <h3>Plan Cuentas</h3>
                                <span class="fa fa-times-circle color-desire txt-big modal-close" onclick="cancel();"></span>
                            </div>

                            <div class="modal-content">
                                <div style="max-height: 300px;" class="col-10 scroll-y tablaFija">
                                    <asp:GridView ID="grdPlanCuentas" CssClass="table col-10" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPlanCuentas_RowCommand">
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
                                            <asp:BoundField DataField="cue_grup_mov" HeaderText="Tipo"  ItemStyle-Width="100px" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar"  ItemStyle-Width="100px"/>
                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-s-between flex-align-items-center">
                                    <div>
                                        <div class="flex flex-align-items-center" style="margin-bottom: 8px;">
                                            <p style="margin-right: 5px;">Numero Cuenta</p>
                                            <asp:TextBox ID="txtNumCuentaBus" runat="server" Width="150px"></asp:TextBox>
                                        </div>

                                        <div class="flex flex-align-items-center">
                                            <p style="margin-right: 5px;">Nombre Cuenta</p>
                                            <asp:TextBox ID="txtNombreCuentaBus" runat="server" Width="150px"></asp:TextBox>
                                        </div>
                                    </div>
                                    

                                    <div class="flex flex-align-items-center">
                                        <asp:RadioButtonList ID="optOpciones" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="M" Selected="True">Movimiento</asp:ListItem>
                                            <asp:ListItem Value="G">Grupo</asp:ListItem>
                                            <asp:ListItem Value="T">Todos</asp:ListItem>
                                        </asp:RadioButtonList>

                                        <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" style="margin-left: 10px;" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
