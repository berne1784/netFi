<%@ Page Language="C#" Title="Administración de procesos en insolvencia" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredAdministracionCredInsolvencias.aspx.cs" Inherits="Credito_CredAdministracionCredInsolvencias" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCREDCOSJU();
        }

        function saveScrollPosCREDCOSJU() {
            try {
                document.getElementById("<%=scrollPosCREDCOSJU.ClientID%>").value = document.getElementById("divScrollCREDCOSJU").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCREDCOSJU() {
            try {
                document.getElementById("divScrollCREDCOSJU").scrollTop =
                    document.getElementById("<%=scrollPosCREDCOSJU.ClientID%>").value;
            }
            catch (ex1) { };
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%=btnDatosSocio.UniqueID %>", "");
        }

        function DatosSocio() {
            __doPostBack("<%=btnDatosSocio.UniqueID %>", "");
        }
    </script>
    <input type="hidden" id="scrollPosCREDCOSJU" name="scrollPosCREDCOSJU" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Administración de procesos en insolvencia" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" Height="550px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="BUSQUEDA DE CRÉDITO">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-3 caja">
                                <div class="col-10">
                                    <asp:Label ID="Label2" runat="server" Text="Tipo Busqueda"></asp:Label>
                                    <div style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px"></div>
                                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                        <asp:ListItem Selected="True" Value="SO">Por Socio</asp:ListItem>
                                        <asp:ListItem Value="NC">Por Numero de credito</asp:ListItem>
                                        <asp:ListItem Value="FE">Por Fechas</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px"></div>
                                <div id="divSocios" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSocio" OnBlur="DatosSocio();" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                                        <asp:Label ID="lblNombreSocio" runat="server" CssClass="col-10"></asp:Label>
                                        <asp:Button ID="btnDatosSocio" runat="server" Style="display: none" OnClick="btnDatosSocio_Click" Text="Button" />

                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                            OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                                        </asp:ModalPopupExtender>
                                        <input id="hidCodigoSocio" type="hidden" />

                                        <div class="popup_Buttons" style="display: none">
                                            <input id="btnOkay" value="Done" type="button" />
                                            <input id="btnCancel" value="Cancel" type="button" />
                                        </div>
                                        <div id="Panel1" style="display: none;" class="modal">
                                            <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                        </div>
                                    </div>
                                </div>

                                <div id="divNumeroCredito" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label4" runat="server" Text="Número crédito:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNumeroCredito" CssClass="col-5" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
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
                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </asp:Panel>

                                <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-7 caja">
                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divScrollCREDCOSJU" class="tablaFija" onscroll="saveScrollPosCREDCOSJU();" style="height: 500px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdCreditosCostosJudi" runat="server" Width="100%" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" AutoGenerateColumns="False"
                                            EmptyDataText="No existe ningun crédito liquidado..." OnRowCommand="grdCreditosCostosJudi_RowCommand">
                                            <AlternatingRowStyle CssClass="filaAlterna" />
                                            <RowStyle CssClass="fila" />
                                            <Columns>
                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSocioGRDCREDCJ" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreSocioGRDCREDCJ" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSucursalGRDCREDCJ" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreSucursalGRDCREDCJ" Text='<%# Bind ("descripcion_sucursal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Credito" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCreditoGRDCREDCJ" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Producto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionProductoGRDCREDCJ" Text='<%# Bind ("descripcion_producto") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cant.Solicitada">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCantidadSolicitadaGRDCREDCJ" Text='<%# Bind ("cant_soli") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Proceso" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoProcesoGRDCREDCJ" Text='<%# Eval ("codigo_proceso") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro.Juicio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroJuicioGRDCREDCJ" Text='<%# Eval ("nro_juicio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Proceso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaProcesoGRDCREDCJ" CssClass="txt-align-right" Text='<%# Eval ("fecha_proceso") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Mora">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasMoraGRDCREDCJ" Text='<%# Bind ("dias_mora") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mora">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMoraGRDCREDCJ" Text='<%# Bind ("mora") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro. Cuotas">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCuotasGRDCREDCJ" Text='<%# Bind ("numero_cuotas") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Total Deuda">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalDeudaGRDCREDCJ" Text='<%# Eval ("total_deuda") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Crédito">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaCreditoGRDCREDCJ" Text='<%# Convert.ToDateTime(Eval ("fecha_credito")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Proceso" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasProcesoGRDCREDCJ" Text='<%# Bind ("dias_proceso") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="ADMINISTRACIÓN">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-3 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label5" runat="server" Text="Información" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="lblCodSocio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-2" runat="server"></asp:Label>
                                        <asp:Label ID="lblNomSocio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-8" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Credito: "></asp:Label>
                                    </div>
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="lblNumeroCredito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-2" runat="server"></asp:Label>
                                        <asp:Label ID="lblDescripcionProducto" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-7" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label8" runat="server" Text="Cantidad Solicitada"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblCanSoli" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Total Deuda"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblTotDeuda" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Proceso Judicial:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoProceso" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlProceso" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlProceso_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Nombre del demandado:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNombreDemandado" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label12" runat="server" Text="Nro. Juicio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNumeroJuicio" CssClass="col-5" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label13" runat="server" Text="Motivo:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtMotivo" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-7 caja">
                                <div style="width: 100%; height: 500px; overflow: scroll;" class="tablaFija">
                                    <asp:GridView ID="grdDetalleCostos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333"
                                        GridLines="None" Width="100%" OnRowCommand="grdDetalleCostos_RowCommand"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                         CssClass="table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ShowHeader="False" HeaderStyle-HorizontalAlign="Left" Visible="true">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDigit" runat="server" CommandName="Digit" Text="Digitalizacion"></asp:LinkButton>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CJ Num.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCJNumeroGRD" Text='<%# Eval("CJ_NUMERO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigo" Text='<%# Eval("CJ_CODIGO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Proc.Judicial">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionCstJud" Text='<%# Eval("DESCRIP_COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="M.C.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMedidaCautelarGRD2" Text='<%# Eval("MEDIDA_CAUTELAR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoCautelarGRD2" Text='<%# Eval("COD_CAUTELAR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Medida Cautelar">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreCautelarGRD2" Text='<%# Eval("NOM_CAUTELAR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod Abog.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodAbog" Text='<%# Eval("ABO_CODIGO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Abogado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAbogado" Text='<%# Eval("ABOGADO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFecha" Text='<%# Eval("CJ_FECHA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodUsuario" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuario" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Credito" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroCreditoGRDDET" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Motivo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMotivo" Text='<%# Eval("CJ_MOTIVO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Recibo">                                                
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRecibo" Text='<%# Eval("CJ_RECIBO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValor" Text='<%# Eval("CJ_VALOR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstado" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomEstado" Text='<%# Eval("NOMBRE_ESTADO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoTramiteGRD" Text='<%# Eval("COD_TRAMITE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNroJuicioGRD" Text='<%# Eval("NRO_JUCIO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">                                                
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNroJuzgadoGRD" Text='<%# Eval("NRO_JUZGADO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuantiaGRD" Text='<%# Eval("CUANTIA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAquienGRD" Text='<%# Eval("A_QUIEN") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoProcesoGRD" Text='<%# Eval("ESTADO_PROCESO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCiudadDemandaGRD" Text='<%# Eval("CIUDAD_DEMANDA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMedidaCautelarGRD" Text='<%# Eval("MEDIDA_CAUTELAR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LA DOCUMENTOLOGIA-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
