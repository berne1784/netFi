<%@ Page Language="C#" Title="Ingreso de Rubros para Rol de Pagos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="IngresoRubRolPagos.aspx.cs" Inherits="Nomina_IngresoRubRolPagos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function Cancelari() {
            __doPostBack("<%= btnValores.UniqueID %>", "");
        }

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
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="INGRESO DE RUBROS PARA ROL DE PAGOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex" style="margin-top: 5px">
                <asp:Label ID="Label2" runat="server" Text="Secuencia: " Font-Size="Large" Font-Bold="true" CssClass="txt-big"></asp:Label>
                <asp:Label ID="lblSecuencianUni" runat="server" Font-Size="Large" Font-Bold="true" CssClass="txt-big" ForeColor="#000066"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Lista Roles" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="150px">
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
                        </asp:Panel>
                        <asp:Label ID="lblTipoRol" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblFecUltRol" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>

                <div class="col-3 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Lista Tipo Empleados" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="150px">
                            <asp:GridView ID="grdTipoEmpleado" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%" OnRowCommand="grdTipoEmpleado_RowCommand">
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

                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                        <asp:Label ID="lblCodTipoEmpl" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
                <div class="col-3 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Lista Rubros" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                    </div>

                    <div id="divScroll" onscroll="saveScrollPos();" style="height: 150px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdRubros" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%" OnRowCommand="grdRubros_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodRubroGRDRubros" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="T. Rub">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoGRDRubros" Text='<%# Eval("rub_tipo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDRubros" Text='<%# Eval("rub_descripcion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />

                            </Columns>
                        </asp:GridView>
                    </div>

                    <asp:Label ID="lblCodRub" runat="server" Text="" Visible="false"></asp:Label>
                    <asp:Label ID="lblNombreRubro" runat="server" Visible="False"></asp:Label>
                </div>
            </div>

            <div class="col-10">
                <asp:TabContainer ID="TabContenedor1" CssClass="tabs col-10 flex flex-wrap" runat="server" ActiveTabIndex="0" Height="100%" Width="1170px">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INGRESO VALORES" Font-Size="10px">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-2 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label7" runat="server" Text="Valor" CssClass="col-10"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtValor" runat="server" CssClass="col-10 txt-align-right"></asp:TextBox>
                                        <asp:CheckBox ID="chkVal" runat="server" AutoPostBack="True" OnCheckedChanged="chkVal_CheckedChanged" CssClass="txt-small" Text="Agregar a Todos" />
                                    </div>

                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                        <asp:Label ID="Label3" runat="server" Text="Observaciones"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtObservacionesValores" runat="server" Height="50px" CssClass="col-10" TextMode="MultiLine"></asp:TextBox>
                                        <br />
                                        <asp:CheckBox ID="chkObservaciones" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkObservaciones_CheckedChanged" Text="Agregar a Todos" />
                                    </div>

                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                        <asp:Label ID="Label8" runat="server" Text="Fecha"></asp:Label>
                                        <br />
                                        <cc1:DatePicker ID="txtFechaTodos" runat="server" CalendarDate="" Width="85px" TextCssClass="" />
                                        <br />
                                        <asp:CheckBox ID="chkFecha" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkFecha_CheckedChanged" Text="Agregar a Todos" />
                                    </div>

                                    <div class="col-10 caja" style="margin-top: 5px">
                                        <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="col-10" OnClick="btnGrabar_Click" />
                                    </div>
                                </div>
                                <div class="col-8 caja">
                                    <asp:Panel ID="Panel3" runat="server" Height="270px" CssClass="tablaFija" ScrollBars="Vertical">
                                        <asp:GridView ID="grdEmpleados" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay datos para mostrar..." ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Num. Linea">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumLinEmpGRDEMPL" Text='<%# Eval("numero_linea") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoEmpGRDEMPL" Text='<%# Eval("codigo_empleado") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreEmpGRDEMPL" Text='<%# Eval("nombres") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtValorEmpGRDEMPL" Width="90px" Text='<%# Eval("valor") %>' runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtObservacionesEmpGRDEMPL" Text='<%# Eval("observaciones") %>' runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <%--<cc1:DatePicker ID="lblFechaEmpGRDEMPL" runat="server" CalendarDate="" Text='<%# Eval("fecha") %>' />--%>
                                                        <%--<asp:Label ID="lblFechaEmpGRDEMPL" Text='<%# Eval("fecha") %>' runat="server"></asp:Label>--%>
                                                        <asp:TextBox ID="lblFechaEmpGRDEMPL" runat="server" Text='<%# Convert.ToDateTime(Eval("fecha")).ToString("dd/MM/yyyy") %>' placeholder="dd/MM/yyyy"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Credito">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoCreditoEmpGRDEMPL" Text='<%# Eval("codigo_credito") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CONSULTA VALORES" Font-Size="10px">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-2 caja">
                                    <div class="col-10 caja">
                                        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizar_Click" />
                                    </div>
                                </div>
                                <div class="col-8 caja">
                                    <asp:Panel ID="Panel5" runat="server" ScrollBars="Vertical" CssClass="tablaFija" Height="200px">
                                        <asp:GridView ID="grdConsultaEmpleados" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay datos para mostrar..." OnRowCommand="grdConsultaEmpleados_RowCommand" ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoEmpGRDCONSEMPL" Text='<%# Eval("codigo_empleado") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreEmpGRDCONSEMPL" Text='<%# Eval("nombres") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkValorEmpGRDCONSEMPL" runat="server" Text='<%# Eval("valor") %>'
                                                            CommandName="ver" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaEmpGRDCONSEMPL" Text='<%# Convert.ToDateTime(Eval("fecha")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                    <br />
                                    <asp:Label ID="lblCodEmpl" runat="server" Visible="False"></asp:Label>
                                    <asp:Button ID="btnValores" runat="server" Style="display: none" Text="Button" OnClick="btnValores_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="CONSULTA INGRESO DE DATOS" Font-Size="10px">
                        <ContentTemplate>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-2 caja">
                                            <div class="col-10">
                                                <asp:Label ID="Label9" runat="server" Text="Cod. Ingreso"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodIngre" runat="server" CssClass="col-10"></asp:TextBox>
                                            </div>

                                            <div class="col-10 caja">
                                                <asp:Button ID="btnConsultar" runat="server" Text="Buscar" OnClick="btnConsultar_Click" CssClass="col-10" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImprimir" runat="server" Text="IMPRIMIR" CssClass="col-10" OnClick="btnImprimir_Click" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnEliminarCarga" runat="server" Text="Eliminar Cargas" CssClass="col-10" OnClick="btnEliminarCarga_Click" />
                                                <asp:Label ID="lblCodIngreso" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-8 caja">
                                            <asp:Panel ID="Panel6" runat="server" CssClass="tablaFija" ScrollBars="Vertical" Height="200px">
                                                <asp:GridView ID="grdConsIngreDatos" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                                    EmptyDataText="No hay datos para mostrar..." ShowHeaderWhenEmpty="True" OnRowCommand="grdConsIngreDatos_RowCommand">
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="Cod. Ingreso">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodIng" Text='<%# Eval("codigo_ingreso") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Fila">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodFila" Text='<%# Eval("codigo_fila") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="T. Rol">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoRol" Text='<%# Eval("tipo_rol") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Rub">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodRub" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Empl">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodEmp" runat="server" Text='<%# Eval("codigo_empleado") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Nombre">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombre" Text='<%# Eval("nombres") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFecha" Text='<%# Convert.ToDateTime(Eval("fecha")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValor" Text='<%# Eval("valor") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Observaciones">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblObs" Text='<%# Eval("observaciones") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                            <ControlStyle ForeColor="Red" />
                                                            <HeaderStyle ForeColor="Red" />
                                                        </asp:ButtonField>

                                                    </Columns>
                                                    <RowStyle CssClass="grdConsIngreDatosGV" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnImprimir" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>

                </asp:TabContainer>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
