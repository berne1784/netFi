<%@ Page Language="C#" MaintainScrollPositionOnPostback="true" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="EncuestaCreditos.aspx.cs" Inherits="Credito_EncuestaCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        //document.onkeypress = KeyPressed;
        //function KeyPressed(e)
        //{ return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        $(document).ready(function () {
            HTMLInputElement.prototype.scrollIntoView = function (a) { this.scrollIntoViewIfNeeded(); }
            HTMLSelectElement.prototype.scrollIntoView = function (a) { this.scrollIntoViewIfNeeded(); }
            HTMLAreaElement.prototype.scrollIntoView = function (a) { this.scrollIntoViewIfNeeded(); }
        });


        function cerrarModal() {
            $("#modalEncuesta").hide();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = `translate(0,${this.scrollTop}px)`;
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosMainContent();
        }
        //*******************************
        function saveScrollPosMainContent() {
            try {
                document.getElementById("<%=scrollPosMainContent.ClientID%>").value = document.getElementById("divContainer").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosMainContent() {
            try {
                document.getElementById("divContainer").scrollTop = document.getElementById("<%=scrollPosMainContent.ClientID%>").value;
            }
            catch (ex1) { };
        }
        </script>
        <input type="hidden" id="scrollPosMainContent" name="scrollPosMainContent" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="0" Height="450px"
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
                            </div>

                            <div class="col-10 flex" style="margin-top: 5px">
                                <div id="divScrollCredLiq" onscroll="saveScrollPosCredLiq();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCreditosLiquidados" runat="server" Width="100%"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito liquidado..." OnRowCommand="grdCreditosLiquidados_RowCommand">
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <RowStyle CssClass="fila" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Estado" Visible="False">
                                                <%--<ItemTemplate>
                                                    <asp:DropDownList AutoPostBack="true" Enabled="false" ID="cmbEstadoGRDCREDALIQ" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                                        <asp:ListItem Value="N">Negado</asp:ListItem>
                                                        <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                        <asp:ListItem Value="R">Revisión</asp:ListItem>
                                                        <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>--%>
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
                                                    <asp:Label ID="lnkNumCreditoGRDCREDALIQ" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Fecha.Cred.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaCreditoGRDCREDALIQ" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cant.Soli.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDCREDALIQ" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' runat="server"></asp:Label>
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
                                                    <asp:Label ID="lnkCodigoSocioGRDCREDALIQ" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>' />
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
                                            <asp:ButtonField CommandName="encuesta" Text="Encuesta de Satisfaccion" />
                                        </Columns>
                                        <FooterStyle CssClass="pieTabla" />
                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" />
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

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        VER ENCUESTAS
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 caja">
                            <div class="col-10 flex flex-wrap flex-just-center">
                                <div class="col-2">
                                    <asp:Label ID="Label1" runat="server" CssClass="txt-small" Text="Fecha Inicial &lt;br&gt;Encuesta: "></asp:Label>
                                    <asp:TextBox ID="txtFechaBusquedaEnc" runat="server" CssClass="col-8" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaBusquedaEnc" Mask="99/99/9999" MaskType="Date"
                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                    <asp:ImageButton ID="ImgFechaBusquedaEnc" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImgFechaBusquedaEnc" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaBusquedaEnc" Enabled="True" />
                                </div>
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" CssClass="txt-small" Text="Fecha Final &lt;br&gt;Encuesta: "></asp:Label>
                                    <asp:TextBox ID="txtFechaFinBusquedaEnc" runat="server" CssClass="col-8" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaFinBusquedaEnc" Mask="99/99/9999" MaskType="Date"
                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                    <asp:ImageButton ID="ImgFechaFinBusquedaEnc" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImgFechaFinBusquedaEnc" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinBusquedaEnc" Enabled="True" />
                                </div>
                                <div class="col-2 caja flex flex-just-center">
                                    <asp:Button ID="btnBuscarEncuesta" runat="server" Text="Buscar encuesta" OnClick="btnBuscarEncuesta_Click" />
                                </div>
                            </div>
                        </div>


                        <!--Grid view de busqueda-->
                        <div class="col-10 flex" style="margin-top: 5px">
                            <div id="divScrollBusEnc" class="col-10 tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdEncuestas" runat="server" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" OnRowCommand="grdEncuestas_RowCommand"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ninguna encuesta realizada...">

                                    <Columns>

                                        <asp:TemplateField HeaderText="Cod. Socio" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusCodSocio" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nombres" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusNombres" Text='<%# Bind ("NOMBRES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num. Credito" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusNumCred" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Parametro Encuesta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusParamEncuesta" Text='<%# Bind ("CODIGO_PARAM_ENCUESTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num. Encuesta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusNumEncuesta" Text='<%# Bind ("NUMERO_ENCUESTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha Ingreso" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusFechaIngreso" Text='<%# Convert.ToDateTime(Eval ("FECHA_INGRESO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDBusObservaciones" Text='<%# Bind ("OBSERVACIONES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar"></asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div id="divScrollBusDetEnc" class="col-10 tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdDetEncuesta" runat="server" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay datos...">

                                    <Columns>

                                        <asp:TemplateField HeaderText="Cod. Parametro" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusParam" Text='<%# Bind ("CODIGO_PARAM_ENCUESTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num. Encuesta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusNumEnc" Text='<%# Bind ("NUMERO_ENCUESTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod. Pregunta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusCodPreg" Text='<%# Bind ("CODIGO_PREGUNTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pregunta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusDescPreg" Text='<%# Bind ("DESCRIPCION_PREGUNTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod. Item" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusCodElemento" Text='<%# Bind ("CODIGO_ELEMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusDescElemento" Text='<%# Bind ("DESCRIPCION_ELEMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Info. Adicional" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGRDDetBusInfoAdic" Text='<%# Bind ("INFORMACION_ADIC") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>


            <!--DIV PARA MODAL DE ENCUESTA-->
            <div class="modal" id="modalEncuesta" runat="server" visible="false">
                <div id="divContainer" class="modal-container" onscroll="saveScrollPosMainContent();">
                    <div class="modal-header">
                        <h3>Encuesta de satisfaccion</h3>
                    </div>
                    <div class="col-10 caja flex flex-just-center">
                        <div class="col-5 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Tipo de Encuesta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoTipoEncuenta" Enabled="false" CssClass="col-1" runat="server"></asp:TextBox>
                                <asp:DropDownList ID="ddTipoEncuenta" CssClass="col-8" AutoPostBack="true" OnSelectedIndexChanged="ddTipoEncuenta_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label6" runat="server" Text="Datos encuesta" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-5 caja" style="margin-top: 5px">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <label class="col-10 txt-medium bold">Socio:</label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNomSocioModal" CssClass="txt-medium" runat="server" Visible="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <label class="col-10 txt-medium bold">Sucursal:</label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNomSucModal" CssClass="txt-medium" runat="server" Visible="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <label class="col-10 txt-medium bold">Oficial:</label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNomOficialModal" CssClass="txt-medium" runat="server" Visible="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <b>Num. Encuesta: </b>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNumEncuesta" CssClass="txt-big bold" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <b class="col-10 txt-medium">Observaciones:</b>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtObservaciones" Width="300px" runat="server" placeholder="Observaciones"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <b>Cerrar encuesta</b>
                                    </div>
                                    <div class="col-8">
                                        <asp:CheckBox ID="chkCierraEncuesta" OnCheckedChanged="chkCierraEncuesta_CheckedChanged" runat="server" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnEnviar" runat="server" Text="Guardar encuesta" CssClass="col-10" OnClick="btnEnviar_Click" />
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnCancelar" CssClass="bg-desire col-10" runat="server" Text="Salir" OnClick="btnCancelar_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja" style="margin-top: 5px">
                                <label class="col-10 txt-medium bold">Telefonos:</label>
                                <asp:Panel runat="server" ID="divScrollTlf" class="col-10 tablaFija" Style="height: auto; max-height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdNumTelSocioGaran" runat="server" Width="100%"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                        <Columns>

                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDTel" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoGRDTel" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Numero">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroGRDTel" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Compania">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCompaniaGGRDTel" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COMPANIA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDTel" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>

                                </asp:Panel>
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="preguntas" class="col-10">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label7" runat="server" Text="Preguntas" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top:5px">
                                    <div class="col-10 flex flex-wrap">
                                        <div id="divP1" runat="server" class="col-2 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodPregunta1" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta1" CssClass="col-10 txt-small flex flex-just-center bold" runat="server" Text="1.- Estado de llamada:"></asp:Label>
                                                <asp:Label ID="lblAuxP1" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblAuxP11" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta1" runat="server" Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg1" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg1_CheckedChanged1"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP1" runat="server" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                        <div id="divP2" runat="server" class="col-3 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodPregunta2" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta2" CssClass="col-10 txt-small flex flex-just-center bold" runat="server" Text="2.- Usted conoce a la Cooperativa CREA mediante:"></asp:Label>
                                                <asp:Label ID="lblAuxP2" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta2" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg2" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg2_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP2" placeholder="Observaciones" runat="server" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>

                                        </div>

                                        <div id="divP3" runat="server" class="col-2 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodPregunta3" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta3" CssClass="col-10 txt-small flex flex-just-center bold" runat="server" Text="3.- En que tiempo aprobaron su credito?:"></asp:Label>
                                                <asp:Label ID="lblAuxP3" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta3" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP3" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP3" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG3" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg3" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg3_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP3" runat="server" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                        <div id="divP4" runat="server" class="col-3 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodPregunta4" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta4" CssClass="col-10 txt-small flex flex-just-center bold" runat="server" Text="4.- Califique la atencion brindada por el Asesor de credito:"></asp:Label>
                                                <asp:Label ID="lblAuxP4" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta4" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP4" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP4" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG4" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg4" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg4_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP4" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div id="divP5" runat="server" class="col-2 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoPregunta5" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta5" CssClass="col-10 txt-small flex flex-just-center bold" runat="server"></asp:Label>
                                                <asp:Label ID="lblAuxP5" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta5" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP5" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP5" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG5" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg5" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg5_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP5" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div id="divP6" runat="server" class="col-3 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoPregunta6" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta6" CssClass="col-10 txt-small flex flex-just-center bold" runat="server"></asp:Label>
                                                <asp:Label ID="lblAuxP6" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta6" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP6" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP6" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG6" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg6" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg6_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP6" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div id="divP7" runat="server" class="col-2 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoPregunta7" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta7" CssClass="col-10 txt-small flex flex-just-center bold" runat="server"></asp:Label>
                                                <asp:Label ID="lblAuxP7" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta7" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP7" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP7" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG7" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg7" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg7_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP7" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div id="divP8" runat="server" class="col-3 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoPregunta8" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta8" CssClass="col-10 txt-small flex flex-just-center bold" runat="server"></asp:Label>
                                                <asp:Label ID="lblAuxP8" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta8" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP8" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP8" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG8" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg8" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg8_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP8" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div id="divP9" runat="server" class="col-2 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoPregunta9" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta9" CssClass="col-10 txt-small flex flex-just-center bold" runat="server"></asp:Label>
                                                <asp:Label ID="lblAuxP9" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta9" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP9" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP9" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG9" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg9" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg9_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP9" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div id="divP10" runat="server" class="col-3 caja" style="margin-bottom: 12px;">
                                            <div class="col-10">
                                                <asp:Label ID="lblCodigoPregunta10" CssClass="col-10 txt-medium" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblPregunta10" CssClass="col-10 txt-small flex flex-just-center bold" runat="server"></asp:Label>
                                                <asp:Label ID="lblAuxP10" runat="server" Visible="false"></asp:Label>
                                            </div>
                                            <asp:GridView ID="grdPregunta10" runat="server"
                                                Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No Hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueGP10" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripcion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGP10" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ELEMENTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Value" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneOBSPG10" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkPreg10" runat="server" AutoPostBack="true" OnCheckedChanged="chkPreg10_CheckedChanged"></asp:CheckBox>
                                                            <asp:TextBox ID="txtObservacionesP10" runat="server" placeholder="Observaciones" Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <asp:Label ID="lblNumCred" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblCodSocio" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblExtension" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblIP" runat="server" Visible="false"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
