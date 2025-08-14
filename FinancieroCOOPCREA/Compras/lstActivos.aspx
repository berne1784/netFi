<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="lstActivos.aspx.cs" Inherits="Compras_lstCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
        }
        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function CalcularValTotal() {
            __doPostBack("<%= btnCalcularValorItem.UniqueID %>", "");
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosActivos();
            setScrollPosActivosDetalle();
        }

        //************************************************************************************
        function saveScrollPostActivos() {
            try {
                document.getElementById("<%=scrollPosActivos.ClientID%>").value = document.getElementById("divActivos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosActivos() {
            try {
                document.getElementById("divActivos").scrollTop = document.getElementById("<%=scrollPosActivos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******

        //*******
        function saveScrollPostActivosDetalle() {
            try {
                document.getElementById("<%=scrollPosActivosDetalle.ClientID%>").value = document.getElementById("divActivosDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosActivosDetalle() {
            try {
                document.getElementById("divActivosDetalle").scrollTop = document.getElementById("<%=scrollPosActivosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosActivos" name="scrollPosActivos" value="0" runat="server" />
    <input type="hidden" id="scrollPosActivosDetalle" name="scrollPosActivosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-7">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>ACTIVOS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div id="cho" class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                <asp:Label ID="Label16" runat="server" Text="Detalle de la solicitud de compra" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10 caja" style="margin-top: 5px">
                                <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grDetalleSolicitud" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grDetalleSolicitud_RowCommand">
                                        <Columns>
                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                            <asp:TemplateField HeaderText="Departamento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoDepartamentoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionDepartamentoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_DESTINO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Bienes">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoBienServicioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_CODIGO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionBienServicioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Prioridad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrioridadGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionPrioridadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_PRIORIDAD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Categoria">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoCategoriadGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CATEGORIA")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionCategoriaGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_CATEGORIA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Software">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSoftwareGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOFTWARE")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionSoftwareGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_SOFTWARE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Amortización">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAmortizacionGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AMORTIZACION")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionAmortizacionGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_AMORTIZACION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label7" runat="server" Text="Lista de Activos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblTipoItem" runat="server"></asp:Label>
                                <asp:Label ID="lblAsumeIVA" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-10" style="margin-top: 5px">
                                <div id="divActivos" onscroll="saveScrollPostActivos();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                                    <asp:GridView ID="grdListaActivos" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                        Width="100%" EmptyDataText="No hay datos..." runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código Trami.Comp.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoTramiteCompraGRDACT" Text='<%# Eval("act_codigo_tramite_comp") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGrupoGRDACT" Text='<%# Eval("gb_codigo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripcion">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionProductoGRDSUM" Text='<%# Eval("gb_descripcion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadProductoGRDSUM" Text='<%# Eval("cantidad_realiza_compra") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div class="col-6 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label1" runat="server" Text="Datos del Activo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="Label11" runat="server" Text="Tipo Busqueda" Style="border-bottom: 1px solid #c2c2c2"></asp:Label>
                                    <br />
                                    <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server" Style="margin-top: 5px">
                                        <asp:ListItem Selected="True" Value="COD">Por Código</asp:ListItem>
                                        <asp:ListItem Value="DES">Por Descripción</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtCodigoDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-10">
                                    <asp:Panel ID="Panel1" CssClass="tablaFija" ScrollBars="Vertical" Height="100px" runat="server">
                                        <asp:GridView ID="grdCuentas" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCuentas_RowCommand" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cue. Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCueCodigoGRDCUE" Text='<%# Bind ("CUE_CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCueDescripcionGRDCUE" Text='<%# Bind ("GB_DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Vida Util">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGbVidaGRDCUE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VIDA_UTIL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tip.Vida Util">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoVidaUtilGRDCUE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_VIDA_UTIL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Número Cuenta:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNumCuentaPlan" Enabled="false" runat="server" OnBlur="CargarDatos()" CssClass="col-4"></asp:TextBox>
                                    <asp:Button ID="btnBuscaCuenta" runat="server" Text="..." Visible="false" />
                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                        OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                        OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                        TargetControlID="btnBuscaCuenta">
                                    </asp:ModalPopupExtender>
                                    <input id="Hidden1" type="hidden" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label3" runat="server" Text="Descripción:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
                                    <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label14" runat="server" Text="Subclasificación:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodigoSubclasificacion" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlSuclasificacion" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlSuclasificacion_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label12" runat="server" Text="Tipo Vida Util:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlTipoVidaUtil" CssClass="col-2" runat="server">
                                        <asp:ListItem Selected="True" Value="A" Text="Años"></asp:ListItem>
                                        <asp:ListItem Value="M" Text="Meses"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label13" runat="server" Text="Vida Util:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtVidaUtil" runat="server" CssClass="col-2"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Descripción Bien:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label10" runat="server" Text="Grupo:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodigoGrupo" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlGrupo" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlGrupo_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label5" runat="server" Text="Cantidad:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtCantidad" runat="server" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtCantidad"
                                        FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCantidad">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label15" runat="server" Text="SubTotal:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtSubtotal" OnBlur="CalcularValTotal();" runat="server" CssClass="col-5 txt-align-right"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtSubtotal"
                                        FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtSubtotal">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:Button ID="btnCalcularValorItem" Style="display: none" OnClick="btnCalcularValorItem_Click" runat="server" Text="Button" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label6" runat="server" Text="TOTAL:" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtValor" runat="server" Enabled="false" Font-Bold="true" CssClass="col-5 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2 caja">
                                    <asp:Button ID="cmdAgregar" runat="server" CssClass="col-10" Text="Agregar" OnClick="cmdAgregar_Click" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" CssClass="col-10" Text="Grabar" />
                                </div>
                            </div>
                        </div>
                        <div class="col-10" style="margin-top: 5px">
                            <div id="divActivosDetalle" onscroll="saveScrollPostActivosDetalle();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                                <asp:GridView ID="grdActivos" runat="server" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" OnRowCommand="grdActivos_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Ingre.Bod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIngresoBodegaGRDACT" Text='<%# Bind ("num_ing_bod") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Num.Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuentaGRDACT" Text='<%# Bind ("CODIGOCUENTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionCuentaGRDACT" Text='<%# Bind ("CUENTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Secuencial">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecuencialGRDACT" Text='<%# Bind ("SECUENCIAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDACT" Text='<%# Bind ("DESCRIPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadGRDACT" Text='<%# Bind ("CANTIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRDACT" Text='<%# Bind ("VALOR") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="E">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEGRDACT" Text='<%# Bind ("E") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoGrupoGRDACT" Text='<%# Bind ("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGrupoGRDACT" Text='<%# Bind ("DESCRIPCION_GRUPO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Vida Util">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVidaUtilGRDACT" Text='<%# Bind ("di_vidautil") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Vida Util">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoVidaUtilGRDACT" Text='<%# Bind ("tipo_vida_util") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSubclasificacionGRDACT" Text='<%# Bind ("CODIGO_SUBCLA_ACTIVOS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Subclasificación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionSubclasificacionGRDACT" Text='<%# Bind ("DESCRIP_SUBCLA_ACTIVOS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <asp:Label ID="Label8" runat="server" Text="Valor Total de Gastos" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblValorGasto" runat="server" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-5 caja">
                                <asp:Label ID="Label9" runat="server" Text="Total" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblTotal" runat="server" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoDoc" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodProv" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoBod" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblNumFac" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblNumLinea" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblIva" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay" value="Done" type="button" />
                        <input id="btnCancel" value="Cancel" type="button" />
                    </div>
                    <div id="pnlListado" style="display: none;">
                        <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=1&codigocuenta=18&textoretorno=Hidden1"
                            style="height: 500px; width: 900px;"></iframe>
                    </div>

                    <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
