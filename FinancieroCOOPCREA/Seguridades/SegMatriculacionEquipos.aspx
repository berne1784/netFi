<%@ Page Language="C#" Title="Matriculación de Equipos Vinculación de Socios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SegMatriculacionEquipos.aspx.cs" Inherits="Seguridades_SegMatriculacionEquipos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosEquipos();
        }

         function saveScrollPostEquipos() {
            try {
                document.getElementById("<%=scrollPosEquipos.ClientID%>").value = document.getElementById("divEquipos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosEquipos() {
            try {
                document.getElementById("divEquipos").scrollTop = document.getElementById("<%=scrollPosEquipos.ClientID%>").value;
            }
            catch (ex1) { };
        }

     </script>
    <input type="hidden" id="scrollPosEquipos" name="scrollPosEquipos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Matriculación de Equipos Vinculación de Socios" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Registro de Equipos" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Código Matriculación: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoMatriculacion" runat="server" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Sucursal: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSucursal" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursal" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Usuario: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoUsuario" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlUsuarios" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Proceso:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoProceso" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlProcesos" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlProcesos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Nombre Equipo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombreEquipo" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Dirección IP:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDireccionIP" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Mac: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMac" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Fecha Inicio:"></asp:Label>
                        </div>
                        <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Fecha Caduca:"></asp:Label>
                        </div>
                        <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:TextBox ID="txtFechaCaduca" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaCaduca" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                            <asp:CalendarExtender ID="txtFechaCaduca_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaCaduca" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Estado: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlEstado" runat="server">
                                <asp:ListItem Selected="True" Value="A">Activo</asp:ListItem>
                                <asp:ListItem Value="I">Inactivo</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10 bg-high-blue" OnClick="btnGuardar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" />
                        </div>

                        <div class="col-2 caja" style="display:none">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10 bg-desire" OnClick="btnEliminar_Click" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" />
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom:5px">
                        <asp:Label ID="Label12" runat="server" Text="Lista de Equipos Matriculados" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div id="divEquipos" onscroll="saveScrollPostEquipos();" class="col-10 tablaFija" style="overflow-y: scroll; height: 400px">
                        <asp:GridView ID="grdEquipos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existen registros..." OnRowCommand="grdEquipos_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuMaquinaGRDEQUI" Text='<%# Eval("codigo_usu_maquina") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuMaquinaGRDEQUI" Text='<%# Eval("nombre_usuario") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Equipo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreEquipoGRDEQUI" Text='<%# Eval("codigo_maquina") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dirección IP">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDirecionIPGRDEQUI" Text='<%# Eval("ipmaquina") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Mac">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMacGRDEQUI" Text='<%# Eval("mac") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDEQUI" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Oficina">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSucursalGRDEQUI" Text='<%# Eval("nombre_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoDepGRDEQUI" Text='<%# Eval("dep_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Proceso">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionDepGRDEQUI" Text='<%# Eval("dep_descripcion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Inicio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaInicioGRDEQUI" Text='<%# Eval("fecha_inicio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Caduca">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCaducaGRDEQUI" Text='<%# Eval("fecha_caduca") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDEQUI" Text='<%# Eval("estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo.Conf." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoConfPermisoGRDEQUI" Text='<%# Eval("codigo_conf_permiso") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
