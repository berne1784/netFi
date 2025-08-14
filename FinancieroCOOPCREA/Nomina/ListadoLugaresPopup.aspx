<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListadoLugaresPopup.aspx.cs" Inherits="ListadoLugaresPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="https://fonts.googleapis.com/css?family=Open+Sans:300,400,600,700" rel="stylesheet" />
    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />
    <link href="../Styles/colors.css" rel="stylesheet" />

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo,me,codigo,texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>

</head>
<body style="height: 319px">
    <form id="form1" runat="server">
        <div style="height: 315px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <div class="modal">
                        <div class="modal-container" style="width: 750px;">
                            <div class="modal-header">
                                <h3>LUGARES</h3>
                                <span class="fa fa-times-circle color-desire modal-close txt-big" onclick="cancel();"></span>
                            </div>

                            <div class="modal-content">
                                <div class="col-10 flex flex-align-items-center">
                                    <p style="margin-right: 6px;">Ingrese Filtro Nombre:</p>
                                    <asp:TextBox ID="txtFiltro" runat="server" Width="200px" style="margin-right: 20px;"></asp:TextBox>
                                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar" />
                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                </div>

                                <div class="col-10 tablaFija scroll-y" style="margin-top: 15px; max-height: 350px;">
                                    <asp:MultiView ID="MultiView1" runat="server">
                                        <asp:View ID="View1" runat="server">
                                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" GridLines="None" OnRowCommand="GridView1_RowCommand" Width="100%" CssClass="table col-10">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoLugar" runat="server" ReadOnly="true"
                                                                Text='<%# Eval("codigo") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ControlStyle Width="200px" />
                                                        <FooterStyle Width="200px" />
                                                        <HeaderStyle Width="200px" />
                                                        <ItemStyle Width="200px" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nombre">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreLugar" runat="server" ReadOnly="true"
                                                                Text='<%# Eval("descripcion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" >
                                                    <ControlStyle Width="100px" />
                                                    <FooterStyle Width="100px" />
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            </asp:GridView>
                                        </asp:View>



                                    </asp:MultiView>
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
