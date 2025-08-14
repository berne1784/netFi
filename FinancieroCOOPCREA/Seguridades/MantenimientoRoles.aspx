<%@ Page Language="C#" Title="Definición de Ingreso de Roles" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="MantenimientoRoles.aspx.cs" Inherits="Seguridades_MantenimientoRoles" UICulture="es" Culture="es-MX" %>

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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRoles();
            setScrollPosOpSis();
            setScrollPosOpAsig();
        }

        function saveScrollPosRoles() {
            try {
                document.getElementById("<%=scrollPosRoles.ClientID%>").value = document.getElementById("divRoles").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRoles() {
            try {
                document.getElementById("divRoles").scrollTop =
                   document.getElementById("<%=scrollPosRoles.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************
        function saveScrollPosOpSis() {
            try {
                document.getElementById("<%=scrollPosOpSis.ClientID%>").value = document.getElementById("divOpcionesSistema").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpSis() {
            try {
                document.getElementById("divOpcionesSistema").scrollTop =
                   document.getElementById("<%=scrollPosOpSis.ClientID%>").value;
            }
            catch (ex1) { };
        }


        //************************************************************
        function saveScrollPosOpAsig() {
            try {
                document.getElementById("<%=scrollPosOpAsig.ClientID%>").value = document.getElementById("divOpAsignadas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpAsig() {
            try {
                document.getElementById("divOpAsignadas").scrollTop =
                   document.getElementById("<%=scrollPosOpAsig.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosRoles" name="scrollPosRoles" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpSis" name="scrollPosOpSis" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpAsig" name="scrollPosOpAsig" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO ROLES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>

                <!--INGRESO DEL ROL-->
                <div class="col-3 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label13Et" runat="server" Text="Ingreso del Rol" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Código Rol:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodRol" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDesRol" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Abreviatura:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtAbreviaturaRol" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Todas las Opciones:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlOpciones" runat="server" AutoPostBack="True" CssClass="col-4" OnSelectedIndexChanged="ddlOpciones_SelectedIndexChanged">
                                <asp:ListItem Value="0">Seleccione...</asp:ListItem>
                                <asp:ListItem Value="S">SI</asp:ListItem>
                                <asp:ListItem Value="N">NO</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaIni" runat="server" CssClass="col-4"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaIni_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11"
                                TargetControlID="txtFechaIni">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Fecha Final: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaFin" runat="server" CssClass="col-4"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaFin_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy"
                                PopupButtonID="Image3" TargetControlID="txtFechaFin">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Código Modulo: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodMod" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlModulos" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlModulos_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Hora Inicial: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtHoraIni" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:Label ID="Label11" runat="server" Text="hh:mm"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="Hora Final: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtHoraFin" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:Label ID="Label12" runat="server" Text="hh:mm"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-5 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-5 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>

                <!--LISTADO DE ROLES-->
                <div class="col-7 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label19" runat="server" Text="Listado de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divRoles" onscroll="saveScrollPosRoles();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdListadoRoles" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdListadoRoles_RowCommand">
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

                                <asp:ButtonField CommandName="seleccionar" ControlStyle-CssClass="txt-small" Text="Seleccionar" />

                                <asp:ButtonField CommandName="eliminar" ControlStyle-CssClass="txt-small" Text="Eliminar">
                                    <ItemStyle ForeColor="Red" />
                                </asp:ButtonField>

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">

                <!--OPCIONES DEL SISTEMA-->
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label17" runat="server" Text="Opciones del Sistema" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 txt-align-left" style="margin-top: 5px">
                        <asp:CheckBox ID="chkTodasOpciones" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkTodasOpciones_CheckedChanged" Text="Seleccionar Todas las Opciones" />
                    </div>

                    <div id="divOpcionesSistema" onscroll="saveScrollPosOpSis();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdOpciones" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Opciones...">
                            <Columns>
                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Grupo" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGrupoPrinGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GRUPO_PRINCIPAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Opción" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodOpGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Pertenece" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPerteneceGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PERTENECE_A") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Orden" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrdenGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDEN") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Op. NET" ItemStyle-Width="100px" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOpNETGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OPCION_NET") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="Label13" runat="server" Text="Total Opciones: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        <asp:Label ID="lblNumOpciones" runat="server" CssClass="txt-medium" ForeColor="#000099" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                        </div>
                    </div>
                </div>

                <!--OPCIONES ASIGNADAS AL ROL-->
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label18" runat="server" Text="Opciones Asignadas al Rol" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 txt-align-left">
                        <asp:CheckBox ID="chkSelecELiminaTodas" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkSelecELiminaTodas_CheckedChanged" Text="Seleccionar todas la Opciones para la Eliminación" />
                    </div>

                    <div id="divOpAsignadas" onscroll="saveScrollPosOpAsig();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdOpcionesROL" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="El Rol Seleccionado no tiene Asignado Ninguna Opción...">
                            <Columns>
                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSeleccionaEli" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaEli_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Rol" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodRolGRDOPROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Op." ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodOpGRDOPROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Des. Op." ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesOpGRDOPROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Permiso" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPermisoGRDOPROL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIENE_PERMISO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="Label14" runat="server" Text="Total Opciones Asignadas: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        <asp:Label ID="lblNumOpAsigRol" runat="server" CssClass="txt-medium" ForeColor="#000099" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccionGrabarOp" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDesOpRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
