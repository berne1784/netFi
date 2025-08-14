<%@ Page Language="C#" Title="Usuarios Permisos Campos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="UsuariosPermisosCampos.aspx.cs" Inherits="Seguridades_UsuariosPermisosCampos" %>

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
        function CargarDatos() {
            if (document.getElementById('<%=txtCodigoUsuarioIni.ClientID %>').value != '') { 
                __doPostBack("<%= Button1.UniqueID %>", "");
            }
         }
        function CargarDatos1() {
            if (document.getElementById('<%=txtCodigoUsuarioFin.ClientID %>').value != '') {
                __doPostBack("<%= Button2.UniqueID %>", "");
            }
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

            <div class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Style="min-height: calc(100% - 30px); height: auto; overflow: hidden;"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="USUARIOS PERMISOS CAMPOS">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <fieldset style="width: calc(100% - 12px); margin-bottom: 15px;">
                                    <legend class="etiquetaCabeceraFormulario">USUARIOS PERMISOS CAMPOS</legend>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5 caja">
                                            <div class="col-10">
                                                <asp:Label ID="Label12" runat="server" Text="Usuarios" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div id="divScrollUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 230px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                <asp:GridView ID="grdUsuarios" Width="100%" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Usuarios que Mostrar" AutoGenerateColumns="False" OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Cod. Usuario B.D." Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodUsuBDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_BD")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Usu.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Nombres Usuario">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombresUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Ced. Usuario" Visible="true">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCedulaUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CEDULA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Estado" Visible="true">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Nom. Usuario" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Ape. Usuario" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblApellidoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_APELLIDOS")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cargo Usuario" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCargoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CARGO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Dir. Usuario" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDirUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_DIRECCION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Telef. Usuario" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTelefUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_TELEFONO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Email" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblUsuEmailGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "EMAIL")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Creación" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaCreacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_FECHA_CREACION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Expiración" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaExpiracionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_FECHA_EXPIRACION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Sucursal" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                    </Columns>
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
                                        <div class="col-10 caja flex flex-wrap flex-align-items-center flex-just-center">
                                            <div class="col-1 txt-align-center" style="max-width: 5%">
                                                <asp:Label ID="Label2" runat="server" Text="Usuario"></asp:Label>
                                                <br />
                                                <asp:Label ID="lblCodigoUsuario" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-1 txt-align-center">
                                                <asp:Label ID="Label3" runat="server" Text="Codigo Opcion"></asp:Label>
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
                                        <div id="divScrollUsuPermisos" onscroll="saveScrollPosUsuPermisos();" class="tablaFija" style="max-height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdUsuariosPermisos" Width="100%" runat="server" CssClass="table"
                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False"
                                                EmptyDataText="El usuario seleccionado no Tiene permisos Asignados..." OnRowCommand="grdUsuariosPermisos_RowCommand">
                                                <Columns>

                                                    <asp:TemplateField HeaderText="Cod.Usu." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoUsuarioGRDUSUPERMISOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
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
                                   
                                </fieldset>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="COPIAR PERMISOS">
                        <ContentTemplate>
                            <fieldset>
                                <legend class="etiquetaCabeceraFormulario">USUARIOS</legend>
                                <asp:Panel ID="Panel7" runat="server" ScrollBars="Vertical" Width="100%" Height="400px">
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5 caja">
                                            <asp:Label ID="Label17" runat="server" Text="Permisos del Usuario"></asp:Label>
                                            <asp:TextBox ID="txtCodigoUsuarioIni" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                            <asp:TextBox ID="txtNombreUsuIni" runat="server" Enabled="False" CssClass="col-6"></asp:TextBox>
                                             <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none; height: 26px" />
           

                                        </div>
                                        <div class="col-5 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label14" runat="server" Text="Copiar a"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoUsuarioFin" runat="server" OnBlur="CargarDatos1()"   CssClass="col-2"></asp:TextBox>
                                                     <asp:Button ID="Button2" runat="server" Text="Button" OnClick="Button2_Click" Style="display: none; height: 26px" />
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:TextBox ID="txtNombreUsuFin" runat="server" Enabled="False" CssClass="col-6"></asp:TextBox>
                                                
                                            </div>
                                        </div>
                                        <div class="col-1 caja">
                                                <asp:Button ID="btncopiarpermisos" runat="server" Text="Guardar" CssClass="col-10" OnClick="btncopiarpermisos_Click" />
                                            </div>
                                    </div>
                                </asp:Panel>
                            </fieldset>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>




            <div style="display: none">
                <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
            </div>
           
        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
