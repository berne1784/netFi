<%@ Page Language="C#" Title="Definición de Tipos de Empleados por Tipos de Roles" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="DefTipEmpleadoPorTipRol.aspx.cs" Inherits="Nomina_DefTipEmpleadoPorTipRol" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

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

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosTipoEmpleado();
            setScrollPosTipoEmplRol();
        }

        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //**********************

        //**********************
        function saveScrollPosTipoEmpleado() {
            try {
                document.getElementById("<%=scrollPosTipoEmpleado.ClientID%>").value = document.getElementById("divScrollTipoEmpleado").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosTipoEmpleado() {
            try {
                document.getElementById("divScrollTipoEmpleado").scrollTop = document.getElementById("<%=scrollPosTipoEmpleado.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //**********************


        //**********************
        function saveScrollPosTipoEmplRol() {
            try {
                document.getElementById("<%=scrollPosTipoEmplRol.ClientID%>").value = document.getElementById("divScrollTipoEmplRol").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosTipoEmplRol() {
            try {
                document.getElementById("divScrollTipoEmplRol").scrollTop = document.getElementById("<%=scrollPosTipoEmplRol.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTipoEmpleado" name="scrollPosTipoEmpleado" value="0" runat="server" />
    <input type="hidden" id="scrollPosTipoEmplRol" name="scrollPosTipoEmplRol" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Definición de Tipos de Empleados por Tipos de Roles" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Lista de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 150px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdTipoRol" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdTipoRol_RowCommand" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="T.Rol">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoRolGRDTIPOROL" Text='<%# Eval("TIPO_ROL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDTIPOROL" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="C.P.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodicidadGRDTIPOROL" Text='<%# Eval("CODIGO_PERIODICIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ultimo Rol">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDTIPOROL" Text='<%# Convert.ToDateTime(Eval("FECHA_ULTIMO_ROL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label5" runat="server" Text="Lista Tipo de Empleados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10 flex flex-just-end">
                            <asp:CheckBox ID="chkSeleccionarTodos" runat="server" Text="Seleccionar Todo" CssClass="txt-small" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" />
                        </div>

                        <div id="divScrollTipoEmpleado" class="tablaFija" onscroll="saveScrollPosTipoEmpleado();" style="height: 150px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdTipoEmpleado" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="T.Emp.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoEmpleasoGRDTIPOEMP" Text='<%# Eval("TIPO_EMPLEADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDTIPOEMP" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblCodigoTipoRol" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMensajeError" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMensaje" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-just-end">
                        <asp:CheckBox ID="chkSeleccionaTodosEli" runat="server" AutoPostBack="True" OnCheckedChanged="chkSeleccionaTodosEli_CheckedChanged" CssClass="txt-small" Text="Seleccionar Todo" TextAlign="Left" />
                    </div>

                    <div id="divScrollTipoEmplRol" class="tablaFija" onscroll="saveScrollPosTipoEmplRol();" style="height: 355px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdTipoEmpPorRol" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Existen Registros...">
                            <Columns>
                                <asp:TemplateField HeaderText="T.Rol.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoRolGRDTIPOEMPPORROL" Text='<%# Eval("tipo_rol") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionRolGRDTIPOEMPPORROL" Text='<%# Eval("descripcion_rol") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="T.Emp.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoEmpleadoGRDTIPOEMPPORROL" Text='<%# Eval("tipo_empleado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionEmpleadoGRDTIPOEMPPORROL" Text='<%# Eval("descripcion_tipo_empleado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSeleccionaTR" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaTR_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
