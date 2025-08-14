<%@ Page Language="C#" Title="Definición Usuarios B.D." MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="UsuariosBD.aspx.cs" Inherits="Seguridades_UsuariosBD" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosUsuarios();
        }

        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divUsuarios").scrollTop =
                   document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">

                <!--BOTONES OPCIONES-->
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" Enabled="false" />
                    </div>
                    </tr>
                    </table>
                </div>

                <!--INGRESO DE DATOS-->
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label1" runat="server" Text="Cod. Usuario B.D."></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodUsuarioBD" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Apellidos:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Nombres:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombres" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Clave:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtClave" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div id="divUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 440px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdUsuariosBD" runat="server" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos..."
                            AutoGenerateColumns="False" OnSelectedIndexChanged="grdUsuariosBD_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Apellidos">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApellidoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "APELLIDOS")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Clave" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblClaveGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CLAVE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div style="display: none">
                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblActivaElimina" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
