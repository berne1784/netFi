<%@ Page Language="C#" Title="Registro Billetes" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CajaRegistroBilletes.aspx.cs" Inherits="Caja_CajaRegistroBilletes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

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
            setScrollPosRegistro();
            setScrollPosSeries();
        }
        //**********
        function saveScrollPosRegistro() {
            try {
                document.getElementById("<%=scrollPosRegistro.ClientID%>").value = document.getElementById("divScrollRegistro").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRegistro() {
            try {
                document.getElementById("divScrollRegistro").scrollTop = document.getElementById("<%=scrollPosRegistro.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //***********

        //**********
        function saveScrollPosSeries() {
            try {
                document.getElementById("<%=scrollPosSeries.ClientID%>").value = document.getElementById("divScrollSeries").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSeries() {
            try {
                document.getElementById("divScrollSeries").scrollTop = document.getElementById("<%=scrollPosSeries.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosRegistro" name="scrollPosRegistro" value="0" runat="server" />
    <input type="hidden" id="scrollPosSeries" name="scrollPosSeries" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Registro de Billetes" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>
            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRAR">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label2" runat="server" Text="Ingreso de Información" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="# Registro:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblNumeroRegistro" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label15" runat="server" Text="Servicio:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlTipoServicio" CssClass="col-5" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Cod.Agen.Entidad:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoAgenciaEntidad" CssClass="col-2" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Parroquia:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtParroquia" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Identificación:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlTipoIdentificacion" CssClass="col-2" runat="server">
                                                    <asp:ListItem Selected="True" Value="C">Cédula</asp:ListItem>
                                                    <asp:ListItem Value="R">RUC</asp:ListItem>
                                                    <asp:ListItem Value="P">Pasaporte</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txtIndentificacion" CssClass="col-4" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Apellidos:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtApellidos" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Nombres:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombres" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Denominación:"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label11" runat="server" Text="50"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotBilletes50" AutoPostBack="true" OnTextChanged="txtTotBilletes50_TextChanged" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label12" runat="server" Text="100"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotBilletes100" AutoPostBack="true" OnTextChanged="txtTotBilletes100_TextChanged" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label13" runat="server" Text="Total:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTotal" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label14" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Denominación: "></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:RadioButtonList ID="rblDenominacion" CssClass="txt-small" RepeatDirection="Horizontal" runat="server">
                                                    <asp:ListItem Selected="True" Value="1">100</asp:ListItem>
                                                    <asp:ListItem Value="2">50</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                                            </div>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <div id="divScrollSeries" onscroll="saveScrollPosSeries();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                <asp:GridView ID="grdSeries" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                    AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Codigo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Denominación">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDenominacionGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Serie">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtSerieGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "numero_serie_billetes")%>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:ButtonField CommandName="eliminarGRD" ControlStyle-ForeColor="#cc0000" Text="X" ItemStyle-Width="100px">
                                                            <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimir" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BUSQUEDA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-1">
                                <asp:RadioButtonList ID="rblTipoBusqueda" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="true" CssClass="txt-small" runat="server">
                                    <asp:ListItem Selected="True" Value="FEC">Por Fechas</asp:ListItem>
                                    <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                            <asp:Panel ID="pnlFechas" runat="server" CssClass="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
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
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlNumeroRegistro" CssClass="col-1" runat="server">
                                <div class="col-10">
                                    <asp:Label ID="Label16" runat="server" Text="# Registro"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtSecuenciaBusqueda" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </asp:Panel>

                            <div class="col-1 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                            </div>
                        </div>

                        <div id="divScrollRegistro" onscroll="saveScrollPosRegistro();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdBusquedaRegistros" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                OnRowCommand="grdBusquedaRegistros_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Registro">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaPagoGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoervicioGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_SERVICIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Servicio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcioinServicioGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("DESCRIPCION_SERVICIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTIpoIdentificacionGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("TIPO_IDENTIFICACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Identificación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdentificacionGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("NUMERO_IDENTIFICACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Apellidos">
                                        <ItemTemplate>
                                            <asp:Label ID="lblApellidosGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("APELLIDOS_CLIENTE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreContribuyenteGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE_CLIENTE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Billetes 100">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroBilletes100GRDREG" runat="server" ReadOnly="true" Text='<%# Eval("DENOMINACION_100") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Billetes 50">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroBilletes50GRDREG" runat="server" ReadOnly="true" Text='<%# Eval("DENOMINACION_50") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TOTAL">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalGRDREG" runat="server" ReadOnly="true" Text='<%# Eval("MONTO_TOTAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="verRegistro" Text="Ver Registro">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
