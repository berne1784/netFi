<%@ Page Language="C#" Title="Control de Especie Monetaria" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ControlEspecie.aspx.cs" Inherits="EspecieMonetaria_ControlEspecie" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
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
            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <!--INGRESO DE INFORMACION DEL USUARIO-->
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="TIPO:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtTipoEspecie" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoEspecie" runat="server" CssClass="col-5" OnTextChanged="ddlTipoEspecie_TextChanged" AutoPostBack="True">
                                <asp:ListItem Value="1">Billete</asp:ListItem>
                                <asp:ListItem Value="2">Moneda</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div id="divSerie" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="SERIE:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtASerieBillete" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="DENOMINACIÓN:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDenominacion" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="OBSERVACIÓN:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservacion" runat="server" CssClass="col-8"></asp:TextBox>
                        </div>
                    </div>

                    <!--BOTONES OPCIONES-->
                    <div class="col-10 caja flex flex-wrap flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <!--LISTADO ESPECIE-->
                    <div class="col-10 caja">
                        <div id="divEspecieM" onscroll="saveScrollEspecieM();" class="tablaFija" style="height: 440px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdEspecieM" runat="server" CssClass="table" EmptyDataText="No hay Datos..." AutoGenerateColumns="False"
                                Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="FECHA">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodUsuBDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_SISTEMA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="USUARIO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombresUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="CARGO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedulaUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CARGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="OBSERVACIONES">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TIPO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDepCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SERIE">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SERIE")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="DENOMINACION">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DENOMINACION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="AGENCIA">
                                        <ItemTemplate>
                                            <asp:Label ID="lblApellidoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AGENCIA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
