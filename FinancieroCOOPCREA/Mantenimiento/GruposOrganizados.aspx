<%@ Page Language="C#" Title="Grupos Organizados" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="GruposOrganizados.aspx.cs" Inherits="Mantenimiento_GruposOrganizados" UICulture="es" Culture="es-MX" %>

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

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosGruposOrg();
        }

        function saveScrollPosGruposOrg() {
            try {
                document.getElementById("<%=scrollPosGruposOrg.ClientID%>").value = document.getElementById("divScrollGruposOrg").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosGruposOrg() {
            try {
                document.getElementById("divScrollGruposOrg").scrollTop = document.getElementById("<%=scrollPosGruposOrg.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosGruposOrg" name="scrollPosGruposOrg" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="GRUPOS ORGANIZADOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja flex flex-wrap">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Cod. Empresa Grup. Org.:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodGrupoOrganizado" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Nombre Empresa Grup. Org.: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombreGrupoOrganizado" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Dirección: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Teléfono: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="E-Mail: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Observaciones: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtObservaciones" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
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


                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small">
                                <asp:ListItem Selected="True" Value="N">Por Nombre: </asp:ListItem>
                                <asp:ListItem Value="C">Por Código: </asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10">
                        <div id="divScrollGruposOrg" onscroll="saveScrollPosGruposOrg();" class="tablaFija" style="height: 230px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdGruposOrganizados" runat="server" AutoGenerateColumns="False" Width="100%"
                                CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                OnRowCommand="grdGruposOrganizados_RowCommand" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDGRUPORG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_empresa_gruporg")%> '></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreGRDGRUPORG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_empresa_gruporg")%> '></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Dirección" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDireccionGRDGRUPORG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "direccion")%> '></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Teléfono" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTelefonoGRDGRUPORG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "telefono")%> '></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="E-mail" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblmailGRDGRUPORG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "e_mail")%> '></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDGRUPORG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observacion")%> '></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
