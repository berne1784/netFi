<%@ Page Language="C#" AutoEventWireup="true" Title="Bandeja de Créditos Gerencia" MasterPageFile="~/principal.master" CodeFile="CredBandejaCreditosGerencia.aspx.cs" Inherits="Credito_CredBandejaCreditosGerencia" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Créditos Gerencia" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            
            <div style="display: none">
                <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                <input id="sNumeroRegistro" type="hidden" />
            </div>

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="LISTA CREDITOS">
                    <ContentTemplate>
                        <div id="divScrollCredRev" onscroll="saveScrollPosCredRev();" class="tablaFija" style="height: 390px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdCreditoGerencia" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existen créditos." OnRowDataBound="grdCreditoGerencia_RowDataBound" OnRowCommand="grdCreditoGerencia_RowCommand">
                                <AlternatingRowStyle CssClass="filaAlterna" />
                                <RowStyle CssClass="fila" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSeleccionaGRDDAT" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDDAT_CheckedChanged" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoCreditoGRDDAT" Enabled="false" Visible="false" Text='<%# Bind ("ESTADO_CRED") %>' runat="server"></asp:Label>
                                            <asp:DropDownList ID="cmbEstado" runat="server" Enabled="false" Width="125px">
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="ListaObservaciones" Text="Lista obs." />

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesGRDDAT" Enabled="false" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDDAT" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nom.Suc">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSucursalGRDDAT" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Num.Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCreditoGRDDAT" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fecha.Cred.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCreditoGRDDAT" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cant.Soli.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDDAT" Text='<%# Bind ("CANT_SOLI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cuota">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuotasGRDDAT" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaInteresGRDDAT" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMonedaGRDDAT" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionMonedaGRDDAT" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod.Prod.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRDDAT" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Desc.Prod.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRDDAT" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod.Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDDATOS" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSocioGRDDAT" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle ForeColor="Blue" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedulaSocioGRDDAT" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Periocidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodicidadGRDDAT" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Ofi.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOficialCreditoGRDDAT" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomOficialCreditoGRDDAT" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="obs">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDDAT" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="FIRMA DE ACTAS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label2" runat="server" Text="Busqueda de Créditos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Código Acta:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblCodigoActa" runat="server" ForeColor="#000066" Font-Bold="true" Visible="false"></asp:Label>
                                                <asp:Label ID="lblCodActaGer" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="Fecha Aprobación: "></asp:Label>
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
                                                <asp:Label ID="Label4" runat="server" Text="Observaciones: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservacionesActa" runat="server" Height="50px" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardarCredActas" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarCredActas_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnFirmarActa" runat="server" Text="Firma Acta" CssClass="col-10" OnClick="btnFirmarActa_Click" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnImPDFActa" runat="server" Text="Imprime Acta" CssClass="col-10" OnClick="btnImPDFActa_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-6 caja">
                                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="500px">
                                            <asp:GridView ID="grdCreditosAprobados" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existen créditos.">
                                                <AlternatingRowStyle CssClass="filaAlterna" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDCREDAPROB" Text='<%# Eval ("codigo_socio") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Socio">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSocioGRDCREDAPROB" Text='<%# Eval ("nombre_socio") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nro. Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNroCreditoGRDCREDAPROB" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSucursalGRDCREDAPROB" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sucursal">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSucursalGRDCREDAPROB" Text='<%# Bind ("sucursal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoCreditoGRDCREDAPROB" Text='<%# Bind ("tipo_credito") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cantidad Solicitada">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadSoliGRDCREDAPROB" Text='<%# Bind ("cant_soli") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nro. Cuotas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuotasGRDCREDAPROB" Text='<%# Bind ("num_cuotas") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoPeriodoGRDCREDAPROB" Text='<%# Bind ("codigo_perioc") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Periodo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionPeriodoGRDCREDAPROB" Text='<%# Bind ("descripcion_periodo") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Calificación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCalificacionGRDCREDAPROB" Text='<%# Bind ("calificacion") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodOficialCreditoGRDCREDAPROB" Text='<%# Bind ("oficre") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombre Ofi.Cred.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomOficialCreditoGRDCREDAPROB" CommandName="CodigoSocio" runat="server" Text='<%# Eval("nombre_ofi_cred") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Aprob">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaRegistroGRDDAT" Text='<%# Bind ("fecha_registro") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImPDFActa"/>
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BUSQUEDA DE ACTAS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label6" runat="server" Text="Busqueda de Actas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <asp:RadioButtonList ID="rblTipoBusActas" runat="server" CssClass="col-10 txt-small" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusActas_SelectedIndexChanged" RepeatDirection="Horizontal">
                                                <asp:ListItem Selected="True" Value="S">Actas fimadas</asp:ListItem>
                                                <asp:ListItem Value="N">Actas no firmadas</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label7" runat="server" Text="Tipo de Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Value="FEC">Por Fechas</asp:ListItem>
                                                <asp:ListItem Value="ACT">Por Acta</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>

                                        <div id="divCodActaBusca" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Cod. Acta: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoActaBusca" CssClass="col-2" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="divBusquedaFechas" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Fecha Inicial:"></asp:Label>
                                            </div>
                                            <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:TextBox ID="txtFechaIniBusca" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaIniBusca" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="imgBuscaIni" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgBuscaIni" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniBusca" />
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Fecha Final:"></asp:Label>
                                            </div>
                                            <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:TextBox ID="txtFechaFinBusca" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaFinBusca" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                <asp:CalendarExtender ID="txtFechaFinBusca_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinBusca" />
                                            </div>
                                        </div>

                                        <div id="div1" runat="server" class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnBuscarActas" runat="server" Text="Buscar" OnClick="btnBuscarActas_Click" CssClass="col-10" />
                                                <asp:Label ID="lblCodActaBusca" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblCodActaGerBusca" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblExisteFirmaBusca" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGenerarFirma" runat="server" Text="Generar Firma" OnClick="btnGenerarFirma_Click" CssClass="col-10" />
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnImprimirPDFActa" runat="server" Text="Imprimir Acta" OnClick="btnImprimirPDFActa_Click" CssClass="col-10" />
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:GridView ID="grdActasCab" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun registro." OnRowCommand="grdActasCab_RowCommand">
                                                <RowStyle CssClass="fila" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod.Acta" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoActaGRDCAB" Text='<%# Eval ("codigo_acta") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Acta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodActaGerGRDCAB" Text='<%# Eval ("codigo_acta_ger") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesActaGRDCAB" Text='<%# Eval ("observaciones") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoActaGRDCAB" Text='<%# Eval ("estado_acta") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaActaGRDCAB" Text='<%# Eval ("fecha_sistema") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="F1" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFirma1GRDCAB" Text='<%# Eval ("firma_completa") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="ExisteFirma" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblExisteFirmaGRDCAB" Text='<%# Eval ("existe_firma") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="detalle" Text="Ver Detalle" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-6 caja">
                                        <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="500px">
                                            <asp:GridView ID="grdListaCreditoActa" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun registro.">
                                                <AlternatingRowStyle CssClass="filaAlterna" />
                                                <RowStyle CssClass="fila" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Fecha Aprob">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaAprobacionGRDCREDACT" Text='<%# Bind ("fecha_acta") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDCREDACT" Text='<%# Eval ("codigo_socio") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Socio">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSocioGRDCREDACT" Text='<%# Eval ("nombre_socio") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nro. Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNroCreditoGRDCREDACT" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSucursalGRDCREDACT" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sucursal">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSucursalGRDCREDACT" Text='<%# Bind ("sucursal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoCreditoGRDCREDACT" Text='<%# Bind ("tipo_credito") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cantidad Solicitada">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadSoliGRDCREDACT" Text='<%# Bind ("cant_soli") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nro. Cuotas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuotasGRDCREDACT" Text='<%# Bind ("num_cuotas") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoPeriodoGRDCREDACT" Text='<%# Bind ("codigo_perioc") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Periodo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionPeriodoGRDCREDACT" Text='<%# Bind ("descripcion_periodo") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Calificación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCalificacionGRDCREDACT" Text='<%# Bind ("calificacion") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodOficialCreditoGRDCREDACT" Text='<%# Bind ("oficre") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombre Ofi.Cred.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomOficialCreditoGRDCREDACT" CommandName="CodigoSocio" runat="server" Text='<%# Eval("nombre_ofi_cred") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimirPDFActa"/>
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LAS EXCEPCIONES-->
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenEx" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderObs" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelOBS" Drag="true" OkControlID="btnOkayObs" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelEx" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayObs" value="Done" type="button" />
                <input id="btnCancelOBS" value="Cancel" type="button" />
            </div>
            <input id="hddCodEx" type="hidden" />
            <div id="PanelEx" style="display: none;">
                <iframe id="IframeObs" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
