<%@ Page Language="C#" Title="Bandeja de Créditos" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="BandejaCreditos.aspx.cs" Inherits="Credito_BandejaCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        //document.onkeypress = KeyPressed;
        //function KeyPressed(e)
        //{ return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function Cancelar1() {

        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function NuevaPestanaCredito(sNumeroCredito, sCodigoProducto, sCodigoSocio) {
            if (sNumeroCredito.length != 0) {
                if (sNumeroCredito.length != 0 && sCodigoSocio.length != 0 && sCodigoProducto.length != 0) {
                    window.open('SolicitudCredito.aspx?sNumCredito=' + (sNumeroCredito) + '&sCodSocio=' + (sCodigoSocio) + '&sCodProducto=' + (sCodigoProducto), '_ blank');
                }
                else {
                    alert("No se puede recuperar el Crédito Nro.: " + sNumeroCredito + " debido a que no estan completos los datos Por Favor revisar la información.");
                }
            }
            else {
                alert("No se puede cargar el Crédito por que no existe el número.");
            }
        }

        function NuevaPestanaInfoSocio(sCodigoSocio) {
            if (sCodigoSocio.length != 0) {
                window.open('../InformacioSocio.aspx?sCodSocio=' + (sCodigoSocio), '_ blank');
            }
            else {
                alert("No se puede verificar la información del socio debido a que no existe el código.")
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredLiq();
            setScrollPosCredAprob();
            setScrollPosCredRev();
            setScrollPosCredTecAprob();
            setScrollPosCredPend();
            setScrollPosCredCancel();
        }

        function saveScrollPosCredLiq() {
            try {
                document.getElementById("<%=scrollPosCredLiq.ClientID%>").value = document.getElementById("divScrollCredLiq").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredLiq() {
            try {
                document.getElementById("divScrollCredLiq").scrollTop =
                   document.getElementById("<%=scrollPosCredLiq.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosCredAprob() {
            try {
                document.getElementById("<%=scrollPosCredAprob.ClientID%>").value = document.getElementById("divScrollCredAprob").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredAprob() {
            try {
                document.getElementById("divScrollCredAprob").scrollTop =
                   document.getElementById("<%=scrollPosCredAprob.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosCredRev() {
            try {
                document.getElementById("<%=scrollPosCredRev.ClientID%>").value = document.getElementById("divScrollCredRev").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredRev() {
            try {
                document.getElementById("divScrollCredRev").scrollTop =
                   document.getElementById("<%=scrollPosCredRev.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosCredTecAprob() {
            try {
                document.getElementById("<%=scrollPosCredTecAprob.ClientID%>").value = document.getElementById("divScrollCredTecAprob").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredTecAprob() {
            try {
                document.getElementById("divScrollCredTecAprob").scrollTop =
                   document.getElementById("<%=scrollPosCredTecAprob.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosCredPend() {
            try {
                document.getElementById("<%=scrollPosCredPend.ClientID%>").value = document.getElementById("divScrollCredPend").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredPend() {
            try {
                document.getElementById("divScrollCredPend").scrollTop =
                   document.getElementById("<%=scrollPosCredPend.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosCredCancel() {
            try {
                document.getElementById("<%=scrollPosCredCancel.ClientID%>").value = document.getElementById("divScrollCredCancel").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredCancel() {
            try {
                document.getElementById("divScrollCredCancel").scrollTop =
                   document.getElementById("<%=scrollPosCredCancel.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/


    </script>
    <input type="hidden" id="scrollPosCredLiq" name="scrollPosCredLiq" value="0" runat="server" />
    <input type="hidden" id="scrollPosCredAprob" name="scrollPosCredAprob" value="0" runat="server" />
    <input type="hidden" id="scrollPosCredRev" name="scrollPosCredRev" value="0" runat="server" />
    <input type="hidden" id="scrollPosCredTecAprob" name="scrollPosCredTecAprob" value="0" runat="server" />
    <input type="hidden" id="scrollPosCredPend" name="scrollPosCredPend" value="0" runat="server" />
    <input type="hidden" id="scrollPosCredCancel" name="scrollPosCredCancel" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        CRÉDITOS LIQUIDADOS
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10">
                            <div class="col-10 flex flex-wrap flex-just-center">
                                <div class="col-1">
                                    <asp:Label ID="Label3" runat="server" CssClass="txt-small" Text="Fecha Inicial &lt;br&gt;Liquidación: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaIniLiq" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIniLiq" Mask="99/99/9999" MaskType="Date"
                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                    <asp:ImageButton ID="ImgFecIniLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaIniLiq_CalendarExtender1" PopupButtonID="ImgFecIniLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniLiq" Enabled="True" />
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label4" runat="server" CssClass="txt-small" Text="Fecha Final &lt;br&gt;Liquidación: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinalLiq" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinalLiq" Mask="99/99/9999" MaskType="Date"
                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                    <asp:ImageButton ID="ImgFecFinLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaFinalLiq_CalendarExtender1" PopupButtonID="ImgFecFinLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalLiq" Enabled="True" />
                                </div>
                                <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                    <asp:Button ID="btnBuscarCredLiq" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarCredLiq_Click" />
                                </div>
                                <div class="caja col-1 flex flex-align-items-center">
                                    <asp:Button ID="btnExportarExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExportarExcel_Click" />
                                </div>
                            </div>

                            <div class="col-10 flex" style="margin-top: 5px">
                                <div id="divScrollCredLiq" onscroll="saveScrollPosCredLiq();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCreditosLiquidados" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito liquidado..." OnRowCommand="grdCreditosLiquidados_RowCommand">
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <RowStyle CssClass="fila" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:DropDownList AutoPostBack="true" Enabled="false" ID="cmbEstadoGRDCREDALIQ" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="100px" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                                        <asp:ListItem Value="N">Negado</asp:ListItem>
                                                        <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                        <asp:ListItem Value="R">Revisión</asp:ListItem>
                                                        <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="OBS">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkObsCreditoGRDCREDALIQ" CommandName="ObsCredito" runat="server" Text="..." />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones" Visible="False">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtObservacionesGRDCREDALIQ" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Fec.Liquidación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaRevisionGRDCREDALIQ" Text='<%# Bind ("FECHA_LIQUIDACION") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Días Tramite">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiasTramiteGRDCREDALIQ" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDCREDALIQ" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nom.Suc">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSucursalGRDCREDALIQ" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Num.Credito">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkNumCreditoGRDCREDALIQ" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Fecha.Cred.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaCreditoGRDCREDALIQ" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cant.Soli.">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkValorGRDCREDALIQ" CommandName="valor_credito" runat="server" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cuota">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumCuotasGRDCREDALIQ" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Tasa">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTasaInteresGRDCREDALIQ" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMonedaGRDCREDALIQ" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionMonedaGRDCREDALIQ" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Prod.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProductoGRDCREDALIQ" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Desc.Prod.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionProductoGRDCREDAPRO" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lnkCodigoSocioGRDCREDALIQ" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSocioGRDCREDALIQ" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <ControlStyle ForeColor="Blue" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCedulaSocioGRDCREDALIQ" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Periocidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPeriodicidadGRDCREDALIQ" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Ofi.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOficialCreditoGRDCREDALIQ" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomOficialCreditoGRDCREDALIQ" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="obs">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDCREDALIQ" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="pieTabla" />
                                        <PagerStyle CssClass="paginadorTabla" />
                                        <SelectedRowStyle CssClass="filaSeleccionada" />
                                        <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                        <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                        <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                        <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        CRÉDITOS APROBADOS
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="lblEtiFechaIni" runat="server" CssClass="txt-small" Text="Fecha Inicial &lt;br&gt;Aprobación: "></asp:Label><br />
                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox><asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="lblEtiFechaFin" runat="server" CssClass="txt-small" Text="Fecha Final &lt;br&gt;Aprobación: "></asp:Label><br />
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox><asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                            </div>

                            <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                <asp:Button ID="btnBuscarCredAprob" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarCredAprob_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExcelCredAprob" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcelCredAprob_Click" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="divScrollCredAprob" onscroll="saveScrollPosCredAprob();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCreditosApro" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito aprobado..." OnRowCommand="grdCreditosApro_RowCommand">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" ID="cmbEstadoGRDCREDAPRO" Enabled="false" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="100px" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                    <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                    <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="N">Negado</asp:ListItem>
                                                    <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="R">Revisión</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="OBS">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkObsCreditoGRDCREDAPRO" CommandName="ObsCreditoAPRO" runat="server" Text="..." />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" Visible="False">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDCREDAPRO" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fec.Aprobación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDCREDAPRO" Text='<%# Bind ("FECHA_APROBACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Tramite">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasTramiteGRDCREDAPRO" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDCREDAPRO" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Suc">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRDCREDAPRO" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Credito">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkNumCreditoGRDCREDAPRO" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' /><asp:Label ID="lblNumeroCreditoGRDCREDAPRO" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server" Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDCREDAPRO" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkValorGRDCREDAPRO" CommandName="valor_credito" runat="server" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cuota">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuotasGRDCREDAPRO" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tasa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDCREDAPRO" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCREDAPRO" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCREDAPRO" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCREDAPRO" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCREDAPRO" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkCodigoSocioGRDCREDAPRO" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSocioGRDCREDAPRO" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle ForeColor="Blue" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCedulaSocioGRDCREDAPRO" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periocidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDCREDAPRO" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOficialCreditoGRDCREDAPRO" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOficialCreditoGRDCREDAPRO" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="obs">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCREDAPRO" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="mensaje" Text="Mensaje">
                                            <ItemStyle ForeColor="#003300" />
                                        </asp:ButtonField>
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <RowStyle CssClass="fila" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        CRÉDITOS EN REVISÓN
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10">
                            <div id="divScrollCredRev" onscroll="saveScrollPosCredRev();" class="tablaFija" style="height: 390px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdDatos" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" OnRowDataBound="grdDatos_RowDataBound">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Excep.">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkExcepcionesGRDDAT" CommandName="ListaExcepciones" Text="Excep" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoCreditoGRDDAT" Visible="false" Text='<%# Bind ("ESTADO_CRED") %>' runat="server"></asp:Label>
                                                <asp:DropDownList AutoPostBack="true" ID="cmbEstado" runat="server" Width="125px" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                                    <%--<asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                    <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                    <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="N">Negado</asp:ListItem>
                                                    <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="R">Revisión</asp:ListItem>
                                                    <asp:ListItem Value="V">Vinculado</asp:ListItem>--%>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDDAT" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                                <asp:LinkButton ID="lnkObsCreditoGRDCREDDAT" CommandName="ObsCreditoREV" runat="server" Text="OBS" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Tentativa Liquidación">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFechaTentativaLiquidacionGRDDAT" Width="100px" runat="server"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskFechaI" runat="server" TargetControlID="txtFechaTentativaLiquidacionGRDDAT" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <%--<asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />--%>
                                                <asp:CalendarExtender ID="txtFechaTentativaLiquidacionGRDDAT_CalendarExtender" PopupButtonID="txtFechaTentativaLiquidacionGRDDAT" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaTentativaLiquidacionGRDDAT" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fec.Revi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDDAT" Text='<%# Bind ("FECHA_REVISION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Tramite">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasTramiteGRDDAT" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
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
                                                <asp:LinkButton ID="lnkNumCreditoGRDDAT" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDDAT" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkValorGRDDAT" CommandName="valor_cred" runat="server" Text='<%# Eval("CANT_SOLI") %>' />
                                                <%--<asp:Label ID="lblValorGRDDAT" Text='<%# Convert.ToDecimal(Eval ("")).ToString("#####0.00") %>' runat="server"></asp:Label>--%>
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
                                                <asp:Label ID="lnkCodigoSocioGRDDATOS" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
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
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoVinculadoGRD" Text='<%# Bind ("CAUSAL_VINCULACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Vinculado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripVinculadoGRD" Text='<%# Bind ("DESC_CRED_VINC") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div>
                                <asp:Label ID="Label1" CssClass="txt-small" runat="server" Text="Num.Créditos<br> Aprobados"></asp:Label>
                            </div>
                            <div>
                                <asp:TextBox ID="txtNumCredAprobados" runat="server" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                            </div>
                            <div style="margin-left: 10px">
                                <asp:Label ID="Label2" runat="server" CssClass="txt-small" Text="Total de Créditos<br> Aprobados"></asp:Label>
                            </div>
                            <div>
                                <asp:TextBox ID="txtTotalCredAprobados" runat="server" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                            </div>
                            <div class="caja">
                                <asp:Button ID="cmdActualizarCampos" runat="server" OnClick="cmdActualizarCampos_Click" Text="Guardar Datos" CssClass="botonesFormularios" Width="150px" />
                            </div>
                            <div class="caja">
                                <asp:Button ID="btnActualizarInfo" CssClass="botonesFormularios" runat="server" Text="Actualizar Información" OnClick="btnActualizarInfo_Click" Style="left: 0px; top: 0px" Width="150px" />
                            </div>
                            <div class="caja">
                                <asp:Button ID="btnExcelCredRevision" CssClass="botonesFormularios" runat="server" Width="150px" Text="Excel" OnClick="btnExcelCredRevision_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        CRÉDITOS EN TÉCNICO APROBADO
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10">
                            <div id="divScrollCredTecAprob" class="tablaFija" onscroll="saveScrollPosCredTecAprob();" style="height: 390px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCreditoTecnicoAprob" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" OnRowCommand="grdCreditoTecnicoAprob_RowCommand" EmptyDataText="No Existen creditos en Tecnico Aprobado...">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" ID="cmbEstadoGRDCREDTECAPRO" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px" OnSelectedIndexChanged="cmbEstadoGRDCREDTECAPRO_SelectedIndexChanged">
                                                    <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="V">Verificado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDCREDTECAPRO" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                                <asp:LinkButton ID="lnkObsCreditoGRDCREDTECAPRO" CommandName="ObsCreditoTEC" runat="server" Text="OBS" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fec.Tecnico">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDCREDTECAPRO" Text='<%# Bind ("FECHA_TECNICO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Tramite">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasTramiteGRDCREDTECAPRO" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDCREDTECAPRO" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Suc">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRDCREDTECAPRO" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Credito">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkNumCreditoGRDCREDTECAPRO" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDCREDTECAPRO" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkValorGRDCREDTECAPRO" CommandName="valor_credito" runat="server" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cuota">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuotasGRDCREDTECAPRO" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tasa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDCREDTECAPRO" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCREDTECAPRO" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCREDTECAPRO" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCREDTECAPRO" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCREDTECAPRO" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkCodigoSocioGRDCREDTECAPRO" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSocioGRDCREDPEN" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle ForeColor="Blue" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCedulaSocioGRDCREDTECAPRO" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periocidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDCREDTECAPRO" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOficialCreditoGRDCREDTECAPRO" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOficialCreditoGRDCREDTECAPRO" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="obs">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCREDTECAPRO" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="caja col-2">
                                <asp:Button ID="btnGuardarTecAprob" runat="server" Text="GUARDAR" CssClass="col-10" OnClick="btnGuardarTecAprob_Click" />
                            </div>
                            <div class="caja col-2">
                                <asp:Button ID="btnExcelCredTec" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcelCredTec_Click" />
                            </div>
                            <div>
                                <asp:Label ID="lblMensajeTecAprob" runat="server"></asp:Label>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        CRÉDITOS EN PROCESO O EN ESTADO PENDIENTE
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10">
                            <div id="divScrollCredPend" class="tablaFija" onscroll="saveScrollPosCredPend();" style="height: 390px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCreditosPendientes" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" OnRowCommand="grdCreditosPendientes_RowCommand" EmptyDataText="No existen creditos en estado Pendiente...">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" ID="cmbEstadoGRDCREDPEN" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px" OnSelectedIndexChanged="cmbEstadoGRDCREDPEN_SelectedIndexChanged">
                                                    <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                    <asp:ListItem Value="V">Verificado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDCREDPEN" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                                <asp:LinkButton ID="lnkObsCreditoGRDCREDPEN" CommandName="ObsCreditoPEN" runat="server" Text="OBS" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fec.Pendiente">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDCREDPEN" Text='<%# Bind ("FECHA_PENDIENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Tramite">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasTramiteGRDCREDPEN" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDCREDPEN" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Suc">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRDCREDPEN" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Credito">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkNumCreditoGRDCREDPEN" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDCREDPEN" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkValorGRDCREDPEN" CommandName="valor_credito_pend" runat="server" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cuota">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuotasGRDCREDPEN" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tasa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDCREDPEN" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCREDPEN" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCREDPEN" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCREDPEN" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCREDPEN" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkCodigoSocioGRDCREDPEN" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSocioGRDCREDPEN" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle ForeColor="Blue" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCedulaSocioGRDCREDPEN" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periocidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDCREDPEN" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOficialCreditoGRDCREDPEN" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOficialCreditoGRDCREDPEN" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="obs">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCREDPEN" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <RowStyle CssClass="fila" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnCargarCredPendientes" runat="server" Text="LISTA CREDITOS PENDIENTES" CssClass="col-10" OnClick="btnCargarCredPendientes_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardarCredPendientes" runat="server" Text="GUARDAR" CssClass="col-10" OnClick="btnGuardarCredPendientes_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnExcelCredPend" runat="server" CssClass="col-10" Text="Excel" OnClick="btnExcelCredPend_Click" />
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblMensajeCredPendientes" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        CRÉDITOS CANCELADOS
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="Label5" runat="server" CssClass="txt-small" Text="Fecha Inicial &lt;br&gt;Cancelación: "></asp:Label><br />
                                <asp:TextBox ID="txtfechaIniCancelacion" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox><asp:MaskedEditExtender
                                    ID="MaskedEditExtender4" runat="server" TargetControlID="txtfechaIniCancelacion" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecIniCancel" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImgFecIniCancel" runat="server" Format="dd/MM/yyyy" TargetControlID="txtfechaIniCancelacion" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label6" runat="server" CssClass="txt-small" Text="Fecha Final &lt;br&gt;Cancelación: "></asp:Label><br />
                                <asp:TextBox ID="txtfechaFinCancelacion" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox><asp:MaskedEditExtender
                                    ID="MaskedEditExtender5" runat="server" TargetControlID="txtfechaFinCancelacion" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecFinCancel" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImgFecFinCancel" runat="server" Format="dd/MM/yyyy" TargetControlID="txtfechaFinCancelacion" Enabled="True" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="brnCredCancelados" runat="server" Text="Buscar" CssClass="col-10" OnClick="brnCredCancelados_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExcelCredCancel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcelCredCancel_Click" />
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollCredCancel" class="tablaFija" onscroll="saveScrollPosCredCancel();" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCredCancelados" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito cancelados..." OnRowCommand="grdCredCancelados_RowCommand">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" Enabled="false" ID="cmbEstadoGRDCREDALIQ" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                    <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                    <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="N">Negado</asp:ListItem>
                                                    <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="R">Revisión</asp:ListItem>
                                                    <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                                    <asp:ListItem Value="C">Cancelado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="OBS" Visible="true">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkObsCreditoGRDCREDACAN" CommandName="ObsCreditoCAN" runat="server" Text="OBS" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" Visible="False">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDCREDALIQ" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fec.Cancelación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDCREDCANCEL" Text='<%# Bind ("FECHA_CANCELACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Tramite">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasTramiteGRDCREDCANCEL" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDCREDCANCEL" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Suc">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRDCREDCANCEL" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Credito">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkNumCreditoGRDCREDCANCEL" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDCREDCANCEL" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkValorGRDCREDCANCEL" CommandName="valor_credito" runat="server" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cuota">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuotasGRDCREDCANCEL" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tasa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDCREDCANCEL" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCREDCANCEL" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCREDCANCEL" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCREDCANCEL" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCREDCANCEL" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkCodigoSocioGRDCREDCANCEL" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSocioGRDCREDCANCEL" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle ForeColor="Blue" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCedulaSocioGRDCREDCANCEL" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periocidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDCREDCANCEL" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOficialCreditoGRDCREDCANCEL" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOficialCreditoGRDCREDCANCEL" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="obs">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCREDCANCEL" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="Hidden1" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel11" Drag="true" OkControlID="btnOkay11" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="Panel11" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay11" value="Done" type="button" />
                <input id="btnCancel11" value="Cancel" type="button" />
            </div>
            <input id="hddCod" type="hidden" />
            <div id="Panel11" style="display: none;" class="modal">
                <iframe id="Iframe3" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LAS EXCEPCIONES-->
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenEx" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderEx" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelEx" Drag="true" OkControlID="btnOkayEx" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelEx" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayEx" value="Done" type="button" />
                <input id="btnCancelEx" value="Cancel" type="button" />
            </div>
            <input id="hddCodEx" type="hidden" />
            <div id="PanelEx" style="display: none;">
                <iframe id="IframeEx" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LAS OBSERVACIONES-->
            <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenOBS" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderOBS" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelOBS" Drag="true" OkControlID="btnOkayOBS" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelOBS" TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayOBS" value="Done" type="button" />
                <input id="btnCancelOBS" value="Cancel" type="button" />
            </div>
            <input id="hddCodOBS" type="hidden" />
            <div id="PanelOBS" style="display: none;">
                <iframe id="IframeOBS" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
