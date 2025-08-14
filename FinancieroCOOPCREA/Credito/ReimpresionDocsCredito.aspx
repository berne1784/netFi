<%@ Page Language="C#" Title="Reimpresion de Documentos de Crédito" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ReimpresionDocsCredito.aspx.cs" Inherits="Credito_ReimpresionDocsCredito" UICulture="es" Culture="es-MX" %>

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

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="~/imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredLiq();
           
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

    </script>
    <input type="hidden" id="scrollPosCredLiq" name="scrollPosCredLiq" value="0" runat="server" />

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
>
                            </div>

                            <div class="col-10 flex" style="margin-top: 5px">
                                <div id="divScrollCredLiq" onscroll="saveScrollPosCredLiq();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCreditosLiquidados" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito liquidado..." OnRowCommand="grdCreditosLiquidados_RowCommand" >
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
                                                    <asp:Label ID="lnkValorGRDCREDALIQ" CommandName="valor_credito" runat="server" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cuota"  Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumCuotasGRDCREDALIQ" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server" ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Tasa"  Visible="False">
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
                                            <asp:TemplateField HeaderText="Cod.Prod."  Visible="False">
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
                                            <asp:TemplateField HeaderText="Periocidad"  Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPeriodicidadGRDCREDALIQ" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Ofi."  Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOficialCreditoGRDCREDALIQ" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomOficialCreditoGRDCREDALIQ" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="obs"  Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDCREDALIQ" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="DocPdfPagare" ButtonType="Image" ImageUrl="~/icon/verpdf.png" Text="PAGARE"  HeaderText="PAGARE" >
                                                <ControlStyle Height="60px" />
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                            <asp:ButtonField CommandName="DocPdfTabAmort" ButtonType="Image" ImageUrl="~/icon/verpdf.png" Text="TABLA AMORTIZACION"  HeaderText="TABLA AMORTIZACION">
                                                <ControlStyle Height="60px" />
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                            <asp:ButtonField CommandName="DocPdfLiq" ButtonType="Image" ImageUrl="~/icon/verpdf.png" Text="LIQUIDACION"  HeaderText="LIQUIDACION">
                                                <ControlStyle Height="60px"  />
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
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
                
            </asp:TabContainer>

            <asp:LinkButton ID="LinkButtonDOCUPDF" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUPDF" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUPDF" Drag="true"
                OkControlID="btnOkayDOCUPDF" PopupControlID="PanelDOCUPDF"
                TargetControlID="LinkButtonDOCUPDF">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUPDF" value="Done" type="button" />
                <input id="btnCancelDOCUPDF" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUPDF" type="hidden" />
            <div id="PanelDOCUPDF" style="display: none">
                <iframe id="IframeDOCUPDF" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Label ID="lblRutasArchivos" runat="server" style="display: none"></asp:Label>

<%--            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
            </div>--%>


        </ContentTemplate>
<%--        <Triggers>
            <asp:PostBackTrigger ControlID="DocPdfPagare" />
        </Triggers>--%>
    </asp:UpdatePanel>
</asp:Content>
