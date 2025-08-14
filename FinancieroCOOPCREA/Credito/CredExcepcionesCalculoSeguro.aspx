<%@ Page Language="C#" Title="Excepción de Calculo de Seguro" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredExcepcionesCalculoSeguro.aspx.cs" Inherits="Credito_CredExcepcionesCalculoSeguro" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function CargarDatos() {
            __doPostBack("<%= Button3.UniqueID %>", "");
        }

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button3.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Excepción de Calculo de Seguro" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer2" runat="server" Height="450px" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="Tab1" runat="server" HeaderText="CRÉDITOS">
                    <ContentTemplate>
                        <div class="col-10 caja">
                            <label class="txt-small" style="margin: 0 5px;">Socio:</label>
                            <asp:TextBox ID="txtNumeroCuenta" runat="server" Style="margin: 0 5px;" Width="60px" onBlur="CargarDatos();"></asp:TextBox>
                            <asp:Label ID="lblCodigoSocio" runat="server" Style="display: none"></asp:Label>
                            <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                                runat="server" TargetControlID="txtNumeroCuenta">
                            </asp:FilteredTextBoxExtender>
                            <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button3_Click" Style="display: none;" />
                            <asp:TextBox ID="txtCliente" Style="margin: 0 5px;" runat="server" Width="250px" ForeColor="#0000CC"></asp:TextBox>

                            <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                            <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender"
                                runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel"
                                OkControlID="btnOkay"
                                TargetControlID="btnBuscaSocio"
                                PopupControlID="Panel1"
                                Drag="true"
                                OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();">
                            </asp:ModalPopupExtender>

                            <input id="Hidden1" type="hidden" />

                            <div style="display: none">
                                <label class="txt-small" style="margin: 0 5px;">Incluir Cancelados:</label>
                                <asp:CheckBox ID="Chkcancelados" runat="server" Style="margin: 0 5px;" AutoPostBack="True" OnCheckedChanged="Chkcancelados_CheckedChanged"></asp:CheckBox>
                            </div>
                            <asp:TextBox ID="txtId" Style="margin: 0 5px;" runat="server" Width="90px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                        </div>
                        <div id="tdivi" class="col-10 flex flex-wrap" runat="server">
                            <div class="col-10 flex flex-just-center" style="display: none;">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server"></asp:Label>
                                </div>
                                <div class="col-3 flex flex-wrap">
                                    <div class="col-10">
                                        <asp:Label ID="lblNumeroCredito" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblN" runat="server" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblNumCuentaPC" runat="server" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblFechaCon" runat="server" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblPrecancelacion" runat="server" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblTipoPago" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="Label3" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-10" style="display: none">
                            <asp:Label ID="lblNumeroLineaGrid" runat="server"></asp:Label>
                        </div>

                        <div class="col-10">
                            <div class="col-10 caja flex flex-wrap" id="tgrilla" runat="server">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label4" runat="server" Text="Créditos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10">
                                        <div id="pcred" runat="server" style="max-height: 99px; width: 100%; overflow: auto;" class="tablaFija">
                                            <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" GridLines="None"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                Width="100%" OnRowCommand="grdCreditos_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Tip.Soc" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoClienteGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TIPO_CLI") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Socio" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionTipoSocioGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_TIPO_SOCIO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProductoGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Producto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionProductoGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_PRODUCTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoMonedaGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Moneda" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionMonedaGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MONEDA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="# Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCreditoGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cant.Soli.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadSolicitadaGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CANT_SOLI") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CREDITO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="# Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuentaGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUEN_NUMERO_CUENTA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Notif.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNotificacionesGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOTIFICACIONES") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="C.Judi.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCostoJudicialGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COSTO_JUDICIAL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Gestion Cobro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblGestionCobroGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GESTION_COBRO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoGRDCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CRED") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                                                </Columns>
                                            </asp:GridView>

                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label5" runat="server" Text="Cuotas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <asp:Panel ID="pAmorta" runat="server" Style="margin-top: 15px; max-height: 200px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                    <asp:GridView ID="grdAmortaC" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None" OnRowCommand="grdAmortaC_RowCommand"
                                        EmptyDataText="No se ha encontrado ningun registro..." HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <Columns>
                                            <asp:TemplateField HeaderText="N°">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroOrdenCalGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDENCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Final">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaFinalGRDTABCAL" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECFINCAL")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Saldo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSaldoGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SALDOCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Capital">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCapitalGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CAPITALCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Días">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiasGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIASINTCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Interés">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInteresGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"INTERESCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Días Mora">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIDiasMoraGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIASMORACAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Mora">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMoraGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MORACAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rubros">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRubrosGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RUBROSCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Gestion Cobro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGestionCobroGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GESTION_COBRO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRDTABCAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADOCAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="documentologia" Text="Documentologia" />

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaPend" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaPend_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="BUSQUEDA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Tipo Busqueda"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                    <asp:ListItem Value="FEC" Selected="True">Por Fecha</asp:ListItem>
                                    <asp:ListItem Value="COD">Por Num. Crédito</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                            <div class="col-3">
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

                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="# Crédito"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNumeroCredito" runat="server"></asp:TextBox>
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" Text="Buscar" />
                            </div>
                        </div>

                        <div style="display:none">
                            <asp:Label ID="lblNumReg" runat="server"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <asp:GridView ID="grdBusquedaCuotas" AutoGenerateColumns="false" Width="100%" CssClass="table" OnRowCommand="grdBusquedaCuotas_RowCommand"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay registros..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Nro.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCuotaGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDENCAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Mora">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasMoraGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIASMORACAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSocioGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOCIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuAutorizaGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_AUTORIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario Autoriza">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUsuAutorizaGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_USUARIO_AUTORIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Autoriza">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaAutorizaGRDBUSCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_AUTORIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesGRDBUSCRED" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="documentologia" Text="Documentologia" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=1&tipopersona=0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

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
