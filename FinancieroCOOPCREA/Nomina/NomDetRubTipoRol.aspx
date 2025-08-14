<%@ Page Language="C#" Title="Detalle de Rubros por Tipos de Roles" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="NomDetRubTipoRol.aspx.cs" Inherits="Nomina_NomDetRubTipoRol" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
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
            setScrollPosRubros();
            setScrollPosRubDetalle();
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
        function saveScrollPosRubros() {
            try {
                document.getElementById("<%=scrollPosRubros.ClientID%>").value = document.getElementById("divScrollRubros").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosRubros() {
            try {
                document.getElementById("divScrollRubros").scrollTop = document.getElementById("<%=scrollPosRubros.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //**********************


        //**********************
        function saveScrollPosRubDetalle() {
            try {
                document.getElementById("<%=scrollPosRubDetalle.ClientID%>").value = document.getElementById("divScrollRubDetalle").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosRubDetalle() {
            try {
                document.getElementById("divScrollRubDetalle").scrollTop = document.getElementById("<%=scrollPosRubDetalle.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosRubros" name="scrollPosRubros" value="0" runat="server" />
    <input type="hidden" id="scrollPosRubDetalle" name="scrollPosRubDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label5" runat="server" Text="Detalle de Rubros por Tipos de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label6" runat="server" Text="Lista de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label1" runat="server" Text="Lista de Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div class="col-10 flex flex-just-end">
                                <asp:CheckBox ID="chkSeleccionarTodos" runat="server" Text="Seleccionar Todo" CssClass="txt-small" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" />
                            </div>
                            
                            <div id="divScrollRubros" class="tablaFija" onscroll="saveScrollPosRubros();" style="height: 150px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                                <asp:GridView ID="grdRubros" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRubGRDRUBROS" Text='<%# Eval("RUB_CODIGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripcion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDRUBROS" Text='<%# Eval("RUB_DESCRIPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Abre.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAbreviadoGRDRUBROS" Text='<%# Eval("RUB_ABREVIADO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tie.For.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTieneFormulaGRDRUBROS" Text='<%# Eval("RUB_TIENE_FORMULA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Orden Cal." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtOrdenCalculoGRDRUBROS" Width="40" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Imp." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlImprimeGRDRUBROS" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles">
                                                    <asp:ListItem Value="S">SI</asp:ListItem>
                                                    <asp:ListItem Value="N">NO</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Orden Imp." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtOrdenImprimeGRDRUBROS" Width="40" runat="server"></asp:TextBox>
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
                                <asp:Button ID="btnGuardarDatos" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarDatos_Click" />
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoTipoRol" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblMensajeError" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblMensaje" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-just-s-between">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="ORDENADO POR: "></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:DropDownList ID="ddlOrdenar" runat="server" AutoPostBack="True" CssClass="col-10" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                                <asp:ListItem Value="rub_codigo">Codigo Rubro</asp:ListItem>
                                <asp:ListItem Value="orden_calculo">Orden Calculo</asp:ListItem>
                                <asp:ListItem Value="orden_imprime">Orden Imprime</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-4 txt-align-right">
                            <asp:CheckBox ID="chkSeleccionaTodosEli" runat="server" AutoPostBack="True" OnCheckedChanged="chkSeleccionaTodosEli_CheckedChanged" CssClass="txt-small" Text="Seleccionar Todo" TextAlign="Left" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollTipoRubDetalle" class="tablaFija" onscroll="saveScrollPosRubDetalle();" style="height: 355px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdNomDetalleRubTipRol" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Existen Registros...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Tipo Rol">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoRolGRDNOMDETRUBTIPROL" Text='<%# Eval("tipo_rol") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripTipoRolGRDNOMDETRUBTIPROL" Text='<%# Eval("descripcion_rol") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rub.Cod.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRubroCodigoGRDNOMDETRUBTIPROL" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRubroDescripcionGRDNOMDETRUBTIPROL" Text='<%# Eval("descripcion_rubro") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Orden Cal." ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOrdenCalculoGRDNOMDETRUBTIPROL" Width="70px" Text='<%# Eval("orden_calculo") %>' runat="server" Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Imp." ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtImprimeGRDNOMDETRUBTIPROL" Width="70px" Text='<%# Eval("imprime") %>' runat="server" Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Orden Imp." ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOrdenImprimeGRDNOMDETRUBTIPROL" Width="70px" Text='<%# Eval("orden_imprime") %>' runat="server" Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="E" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSeleccionaTR" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaTR_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkEdita" runat="server" AutoPostBack="true" OnCheckedChanged="chkEdita_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
