<%@ Page Language="C#" AutoEventWireup="true" Title="Ingreso y Mantenimiento de Suministros" MasterPageFile="~/principal.master" CodeFile="SumMantenimientoSuministros.aspx.cs" Inherits="Suministros_SumMantenimientoProductos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            CargarDatos();
        }

        function NewExpanseOkay1() {
            document.getElementById('<%=txtCuentaPlanGasto.ClientID %>').value = window.parent.document.getElementById('HiddenGasto').value;
            CargarDatosGasto();
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function CargarDatosGasto() {
            if (document.getElementById('<%=txtCuentaPlanGasto.ClientID %>').value != '')
                __doPostBack("<%= btnCargarCuentaGasto.UniqueID %>", "");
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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosSuministros();
        }

        function saveScrollPosSuministros() {
            try {
                document.getElementById("<%=scrollPosSuministros.ClientID%>").value = document.getElementById("divSuministros").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosSuministros() {
            try {
                document.getElementById("divSuministros").scrollTop = document.getElementById("<%=scrollPosSuministros.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosSuministros" name="scrollPosSuministros" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Datos del Suministro" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Afecta Inventario:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlAfectaInventario" AutoPostBack="true" CssClass="col-3" OnSelectedIndexChanged="ddlAfectaInventario_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                <asp:ListItem Value="1">SI</asp:ListItem>
                                <asp:ListItem Value="0">NO</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:DropDownList ID="ddlIniCodigo" CssClass="col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlIniCodigo_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            <asp:Label ID="lblActualizar" runat="server" Visible="false"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:TextBox ID="txtCodigoSuministro" Enabled="false" CssClass="col-3" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcionSuministro" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Empleado Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlEmpleadoSocio" CssClass="col-3" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Proceso:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoDepartamento" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlDepartamentos" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentos_SelectedIndexChanged" CssClass="col-3" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Estado:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlEstado" CssClass="col-4" runat="server">
                                <asp:ListItem Value="A">Activo</asp:ListItem>
                                <asp:ListItem Value="I">Inactivo</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Cuenta Contable Inventario:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" CssClass="col-3"></asp:TextBox>
                            <asp:Button ID="btnBuscaCuentaContable" runat="server" Text="..." />
                            <asp:Label ID="lblNomCuentaPlan" runat="server"></asp:Label>
                            <asp:Label ID="lblTipoCuentaPlan" runat="server" Style="display: none"></asp:Label>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Cuenta Contable Gasto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCuentaPlanGasto" runat="server" OnBlur="CargarDatosGasto()" CssClass="col-3"></asp:TextBox>
                            <asp:Button ID="btnBuscaCuentaGasto" runat="server" Text="..." />
                            <asp:Label ID="lblNomCuentaPlanGasto" runat="server"></asp:Label>
                            <asp:Label ID="lblTipoCuentaPlanGasto" runat="server" Style="display: none"></asp:Label>
                            <input id="HiddenGasto" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>

                </div>
                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                    <asp:ListItem Selected="True" Value="DES">Por Descripción</asp:ListItem>
                                    <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                    <%--<asp:ListItem Value="FEC">Por Fechas</asp:ListItem>--%>
                                </asp:RadioButtonList>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="lblEtiquetaCodDescrip" runat="server"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>

                            <div class="col-4">
                                <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </asp:Panel>
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                            </div>
                        </div>

                        <div id="divSuministros" onscroll="saveScrollPosSuministros();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdSuministros" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdSuministros_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSuministroGRDSUM" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionSuministroGRDSUM" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta">
                                         <ItemTemplate>
                                            <asp:Label ID="lblCodigoCuentaGRDSUM" Text='<%# Bind ("CUE_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descrip.Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionCuentaGRDSUM" Text='<%# Bind ("CUE_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta Gasto">
                                         <ItemTemplate>
                                            <asp:Label ID="lblCodigoCuentaGastoGRDSUM" Text='<%# Bind ("CUE_CODIGO_GASTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Afec.Inv.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAfectaInventarioGRDSUM" Text='<%# Bind ("PROD_AFECTA_INVENTARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="E/S Cod." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmpleadoSocioCodigoGRDSUM" Text='<%# Bind ("empleado_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="E/S">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmpleadoSocioGRDSUM" Text='<%# Bind ("descrip_empleado_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proceso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoDepartamentoGRDSUM" Visible="false" Text='<%# Bind ("dep_codigo") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripcipcionDepProcesoGRDSUM" Text='<%# Bind ("dep_descripcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDSUM" Text='<%# Bind ("ESTADO_PRODUCTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="select" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
            <div style="display:none">
                <asp:Label ID="lblNumRegGRD" runat="server"></asp:Label>
            </div>

            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                TargetControlID="btnBuscaCuentaContable">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkaySumi" value="Done" type="button" />
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../Contabilidad/listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=1&textoretorno=Hidden1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <asp:Button ID="btnCargarCuentaGasto" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="btnCargarCuentaGasto_Click" />
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkaySumi" OnCancelScript="Cancelar();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="pnlListadoGasto"
                TargetControlID="btnBuscaCuentaGasto">
            </asp:ModalPopupExtender>

            <div id="pnlListadoGasto" style="display: none;">
                <iframe id="iframeeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=1&textoretorno=HiddenGasto" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

