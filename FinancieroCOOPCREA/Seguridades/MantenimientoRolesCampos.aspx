<%@ Page Language="C#" Title="Roles Permisos Campos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoRolesCampos.aspx.cs" Inherits="Seguridades_MantenimientoRolesCampos" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
            setScrollPosOpcionesSis();
            setScrollPosUsuPermisos();
        }

        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divScrollUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divScrollUsuarios").scrollTop = document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosOpcionesSis() {
            try {
                document.getElementById("<%=scrollPosOpcionesSis.ClientID%>").value = document.getElementById("divScrollOpcionesSis").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpcionesSis() {
            try {
                document.getElementById("divScrollOpcionesSis").scrollTop = document.getElementById("<%=scrollPosOpcionesSis.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosUsuPermisos() {
            try {
                document.getElementById("<%=scrollPosUsuPermisos.ClientID%>").value = document.getElementById("divScrollUsuPermisos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuPermisos() {
            try {
                document.getElementById("divScrollUsuPermisos").scrollTop = document.getElementById("<%=scrollPosUsuPermisos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpcionesSis" name="scrollPosOpcionesSis" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuPermisos" name="scrollPosUsuPermisos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO ROLES PERMISOS CAMPOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10">
                        <asp:Label ID="Label12" runat="server" Text="Roles" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div id="divScrollUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 230px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                         <asp:GridView ID="grdRoles" runat="server" CssClass="table col-10" AutoGenerateColumns="False" EmptyDataText="No hay Registro de Roles..." OnSelectedIndexChanged="grdRoles_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. ROL">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Decripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Abreviatura">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAbreROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ABREVIATURA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Opciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOpcionesROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TODAS_LAS_OPCIONES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Incial">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaIniROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_INICIAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Final">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaFinROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_FINAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Mod">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodModROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MODULO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Des. Mod">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesModROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MODULO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Hora Ini.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHoraIniROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"HORA_INICIAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Hora Final">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHoraFinalROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"HORA_FINAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="true" />
                            </Columns>
                            <SelectedRowStyle BackColor="Yellow" />
                            <HeaderStyle CssClass="color-white table-header tableHeader bg-high-blue" />
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10">
                        <asp:Label ID="Label13" runat="server" Text="Opciones Sistema" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div id="divScrollOpcionesSis" onscroll="saveScrollPosOpcionesSis();" class="tablaFija" style="height: 230px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdOpciones" runat="server" AutoGenerateColumns="False" CssClass="table"
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Opciones..."
                            OnRowCommand="grdOpciones_RowCommand">
                            <Columns>

                                <asp:TemplateField HeaderText="Grupo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGrupoPrinGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GRUPO_PRINCIPAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Opción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodOpGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Pertenece" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPerteneceGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PERTENECE_A") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Orden" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrdenGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDEN") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-10 caja flex flex-wrap flex-align-items-center flex-align-content-center">
                    <div class="col-1 txt-align-center" style="max-width: 20%">
                        
                            <asp:Label ID="Label2" runat="server" Text="Código Rol"></asp:Label>
                        <br />
                       
                            <asp:Label ID="lblCodigoRol" runat="server"></asp:Label>
                       
                    </div>
                    <div class="col-1 txt-align-center">
                        <asp:Label ID="Label3" runat="server" Text="Código Opción"></asp:Label>
                        <br />
                        <asp:Label ID="lblCodigoOpcion" runat="server"></asp:Label>
                    </div>
                    <div class="col-1 txt-align-center" style="max-width: 7%">
                        <asp:Label ID="Label4" runat="server" Text="Grabar"></asp:Label>
                        <br />

                        <asp:DropDownList ID="ddlGrabar" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-1 txt-align-center" style="max-width: 7%">
                        <asp:Label ID="Label5" runat="server" Text="Eliminar"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlEliminar" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="col-1 txt-align-center" style="max-width: 7%">
                        <asp:Label ID="Label6" runat="server" Text="Nuevo"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlNuevo" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="col-1 txt-align-center" style="max-width: 7%">
                        <asp:Label ID="Label7" runat="server" Text="Imprimir"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlImprimir" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="col-1 txt-align-center" style="max-width: 7%">

                        <asp:Label ID="Label8" runat="server" Text="Editar"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlEditar" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-1 txt-align-center" style="max-width: 7%">
                        <asp:Label ID="Label9" runat="server" Text="Buscar"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlBuscar" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-1 txt-align-center">
                        <asp:Label ID="Label10" runat="server" Text="Habilitar Campo Especial"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlHabilitar" runat="server" AutoPostBack="True">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-1 txt-align-center">
                        <asp:Label ID="Label11" runat="server" Text="Modifica Causal de Vinculación"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlCausalVinculacion" runat="server">
                            <asp:ListItem Value="N">NO</asp:ListItem>
                            <asp:ListItem Value="S">SI</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-1 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                </div>
            </div>

            <div class="col-10 caja">
                <div id="divScrollRolPermisos" onscroll="saveScrollPosRolPermisos();" class="tablaFija" style="max-height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdUsuariosPermisos" Width="100%" runat="server" CssClass="table"
                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False"
                        EmptyDataText="El usuario seleccionado no Tiene permisos Asignados..." OnRowCommand="grdUsuariosPermisos_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="Cod.Rol." Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoRolGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Op.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoOpGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_opcion") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Descrip.Op.">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripOpGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Grabar">
                                <ItemTemplate>
                                    <asp:Label ID="lblGrabarGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"grabar") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Eliminar">
                                <ItemTemplate>
                                    <asp:Label ID="lblElimiarGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"eliminar") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nuevo">
                                <ItemTemplate>
                                    <asp:Label ID="lblNuevoGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nuevo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Imprimir">
                                <ItemTemplate>
                                    <asp:Label ID="lblImprimirGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"imprimir") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Editar">
                                <ItemTemplate>
                                    <asp:Label ID="lblEditarGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Editar") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Buscar">
                                <ItemTemplate>
                                    <asp:Label ID="lblBuscarGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"buscar") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Habilitar">
                                <ItemTemplate>
                                    <asp:Label ID="lblHabilitarGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"habilitar") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Mod.Causal Vin.">
                                <ItemTemplate>
                                    <asp:Label ID="lblModCausalVinGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"mod_causal_vin") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                            <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                <ItemStyle ForeColor="#CC0000" />
                            </asp:ButtonField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

