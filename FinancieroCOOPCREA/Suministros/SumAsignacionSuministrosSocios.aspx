<%@ Page Language="C#" Title="Asignación de Suministros a Socios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumAsignacionSuministrosSocios.aspx.cs" Inherits="Suministros_SumAsignacionSuministrosSocios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {
            var SocioAsigna = document.getElementById('<%= txtBanderaSocioAsig.ClientID %>').value;
            if (SocioAsigna == 'SA') {
                document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                CargarDatosSocio();
            }
            else {
                document.getElementById('<%= txtCodigoSocioBusca.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                CargarDatosSocioBusca();
            }
        }

        function CargarDatosSocio() {
            var sCodigoSocio = document.getElementById('<%= txtCodigoSocio.ClientID %>').value;
            if (sCodigoSocio.length != 0) {
                __doPostBack("<%= btnBuscaDatosSocio.UniqueID %>", "");
            }
        }

        function CargarDatosSocioBusca() {
            var sCodigoSocio = document.getElementById('<%= txtCodigoSocioBusca.ClientID %>').value;
            if (sCodigoSocio.length != 0) {
                __doPostBack("<%= btnBuscaNombresSocios.UniqueID %>", "");
            }
        }

        function Cancelari() {
        }

        function SocioAsigna() {
            var sCodigoSocio = 'SA';
            document.getElementById('<%= txtBanderaSocioAsig.ClientID %>').value = sCodigoSocio;

        }

        function SocioBusca() {
            var sCodigoSocio = 'SB';
            document.getElementById('<%= txtBanderaSocioAsig.ClientID %>').value = sCodigoSocio;
        }

        function ValidarCantidad() {
            __doPostBack("<%= btnValidaCantidades.UniqueID %>", "");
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
            setScrollPosSuministrosDetalle();
            setScrollPosListaAsignacion();
            setScrollPosListaAsignacionDetalle();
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
        //***************

        //***************
        function saveScrollPosSuministrosDetalle() {
            try {
                document.getElementById("<%=scrollPosSuministrosDetalle.ClientID%>").value = document.getElementById("divSuministrosDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSuministrosDetalle() {
            try {
                document.getElementById("divSuministrosDetalle").scrollTop = document.getElementById("<%=scrollPosSuministrosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //***************

        //***************
        function saveScrollPosListaAsignacion() {
            try {
                document.getElementById("<%=scrollPosListaAsignacion.ClientID%>").value = document.getElementById("divListaAsignacion").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaAsignacion() {
            try {
                document.getElementById("divListaAsignacion").scrollTop = document.getElementById("<%=scrollPosListaAsignacion.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //***************

        //***************
        function saveScrollPosListaAsignacionDetalle() {
            try {
                document.getElementById("<%=scrollPosListaAsignacionDetalle.ClientID%>").value = document.getElementById("divListaAsignacionDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaAsignacionDetalle() {
            try {
                document.getElementById("divListaAsignacionDetalle").scrollTop = document.getElementById("<%=scrollPosListaAsignacionDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosSuministros" name="scrollPosSuministros" value="0" runat="server" />
    <input type="hidden" id="scrollPosSuministrosDetalle" name="scrollPosSuministrosDetalle" value="0" runat="server" />
    <input type="hidden" id="scrollPosListaAsignacion" name="scrollPosListaAsignacion" value="0" runat="server" />
    <input type="hidden" id="scrollPosListaAsignacionDetalle" name="scrollPosListaAsignacionDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="470px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="ASIGNACIÓN DE SUMINISTROS A SOCIOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Cabecera de la Asignación" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="# Asignación:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblNumeroAsignacion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label4" runat="server" Text="Estado:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label5" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" onBlur="CargarDatosSocio();"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtCodigoSocio_FilteredTextBoxExtender" FilterType="Numbers"
                                            runat="server" TargetControlID="txtCodigoSocio">
                                        </asp:FilteredTextBoxExtender>

                                        <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-6"></asp:TextBox>
                                        <asp:Button ID="btnBuscaDatosSocio" runat="server" Text="" OnClick="btnBuscaDatosSocio_Click" Style="display: none" />
                                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClientClick="SocioAsigna();" />
                                        <asp:TextBox ID="txtBanderaSocioAsig" runat="server" Style="display: none"></asp:TextBox>
                                        <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                            PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                            TargetControlID="btnBuscaSocio">
                                        </asp:ModalPopupExtender>

                                        <div class="popup_Buttons" style="display: none">
                                            <input id="btnOkay_1" value="Done" type="button" />
                                            <input id="btnCancel_1" value="Cancel" type="button" />
                                            <input id="btnCanceli" value="Cancel" type="button" />
                                            <input id="btnOkayi" value="Cancel" type="button" />
                                        </div>

                                        <div id="Div1" style="display: none;">

                                            <iframe id="Iframe4" frameborder="0" src="../ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                                        </div>
                                        <input id="Hiddeni" type="hidden" />
                                        <input id="Nombre" type="hidden" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtObservaciones" CssClass="col-10" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-6 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label7" runat="server" Text="Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divSuministros" onscroll="saveScrollPosSuministros();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdSuministros" AutoGenerateColumns="false" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                            EmptyDataText="No se he encontrado ningun registro..." runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSuministroGRDSUM" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionSuministroGRDSUM" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Stock">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStockSucursalGRDSUM" Text='<%# Bind ("STOCK_SUCURSAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Catidad">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCantidadGRDSUM" OnBlur="ValidarCantidad();" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtCantidadGRDSUM_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidadGRDSUM" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div style="display:none">
                                        <asp:Button ID="btnValidaCantidades" runat="server" Text="Button" style="display:none" OnClick="btnValidaCantidades_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="col-10" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divSuministrosDetalle" onscroll="saveScrollPosSuministrosDetalle();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdSuminitrosDetalle" AutoGenerateColumns="false" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                            EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdSuminitrosDetalle_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSuministroGRDSUMDET" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionSuministroGRDSUMDET" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Catidad">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCantidadGRDSUMDET" Text='<%# Bind ("CANTIDAD") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="ENTREGA DE SUMINISTROS A SOCIOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="FE"> Por Fechas</asp:ListItem>
                                            <asp:ListItem Value="CS"> Por Socio</asp:ListItem>
                                            <asp:ListItem Value="CA"> Por # Asignación</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-6">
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

                                        <asp:Label ID="lblEtiquetaCodigo" runat="server"></asp:Label>
                                        <br />
                                        <asp:Panel ID="pnlSocioBusca" runat="server">
                                            <asp:TextBox ID="txtCodigoSocioBusca" runat="server" CssClass="col-2" onBlur="CargarDatosSocioBusca();"></asp:TextBox>
                                            <asp:TextBox ID="txtNombreSocioBusca" runat="server" CssClass="col-6"></asp:TextBox>
                                            <asp:Button ID="btnBuscaSocios" runat="server" Text="..." OnClientClick="SocioBusca();" />
                                            <asp:Button ID="btnBuscaNombresSocios" runat="server" Text="Button" OnClick="btnBuscaNombresSocios_Click" style="display:none" />
                                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                                PopupControlID="Div2" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                                TargetControlID="btnBuscaSocios">
                                            </asp:ModalPopupExtender>
                                            <div id="Div2" style="display: none;">
                                                <iframe id="Iframe1" frameborder="0" src="../ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                            </div>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlNumeroSuministro" runat="server">
                                            <asp:TextBox ID="txtNumeroSolicitud" runat="server"></asp:TextBox>
                                        </asp:Panel>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscaAsignaciones" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscaAsignaciones_Click" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divListaAsignacion" onscroll="saveScrollPosListaAsignacion();" class="tablaFija" style="height: 350px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdListaAsignacion" AutoGenerateColumns="false" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                            EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdListaAsignacion_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="# Asignación">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoAsignacionGRDLSTASI" Text='<%# Bind ("SUM_CODIGO_ASIGNACION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSocioGRDLSTASI" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombresSocioGRDLSTASI" Text='<%# Bind ("NOMBRES_SOCIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="detalle" Text="Ver Detalle" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label8" runat="server" Text="Detalle" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <div id="divListaAsignacionDetalle" onscroll="saveScrollPosListaAsignacionDetalle();" class="tablaFija" style="height: 280px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                                <asp:GridView ID="grdDetalleAsignacion" AutoGenerateColumns="false" CssClass="table"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                                    EmptyDataText="No se he encontrado ningun registro..." runat="server">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoProductoGRDASIGDET" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Suministro">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDetalleProductoGRDASIGDET" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cantidad">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCantidadGRDASIGDET" Text='<%# Bind ("CANTIDAD") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Costo Unitario" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCostoUnitarioGRDASIGDET" Text='<%# Bind ("COSTO_UNITARIO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblNumeroRegGRD" runat="server"></asp:Label>
                                                <asp:Label ID="lblCodigoAsignacion" runat="server"></asp:Label>
                                                <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-7 caja">
                                                <div class="col-2">
                                                    <asp:Label ID="Label9" runat="server" Text="Observaciones:"></asp:Label>
                                                </div>
                                                <div class="col-10">
                                                    <asp:TextBox ID="txtObservacionesEntrega" CssClass="col-10" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-3 caja">
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnRealizarEntrega" runat="server" Text="Realizar Entrega" CssClass="col-10" OnClick="btnRealizarEntrega_Click" />
                                                </div>
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnImprimirActa" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimirActa_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnImprimirActa" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
