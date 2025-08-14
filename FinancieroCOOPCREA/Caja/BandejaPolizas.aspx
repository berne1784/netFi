<%@ Page Language="C#" Title="Bandeja Pólizas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="BandejaPolizas.aspx.cs" Inherits="Caja_BandejaPolizas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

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
            setScrollPosNuevas();
            setScrollPosRenovadas();
            setScrollPosIncremento();
        }

        function saveScrollPosNuevas() {
            try {
                document.getElementById("<%=scrollPosNuevas.ClientID%>").value = document.getElementById("divScrollNuevas").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPosNuevas() {
            try {
                document.getElementById("divScrollNuevas").scrollTop = document.getElementById("<%=scrollPosNuevas.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //************************************

        //***********************************
        function saveScrollPosRenovadas() {
            try {
                document.getElementById("<%=scrollPosRenovadas.ClientID%>").value = document.getElementById("divScrollRenovadas").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPosRenovadas() {
            try {
                document.getElementById("divScrollRenovadas").scrollTop = document.getElementById("<%=scrollPosRenovadas.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //************************************

        //***********************************
        function saveScrollPosIncremento() {
            try {
                document.getElementById("<%=scrollPosIncremento.ClientID%>").value = document.getElementById("divScrollIncremento").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPosIncremento() {
            try {
                document.getElementById("divScrollIncremento").scrollTop = document.getElementById("<%=scrollPosIncremento.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //************************************

        //***********************************
        function saveScrollPosDecremento() {
            try {
                document.getElementById("<%=scrollPosDecremento.ClientID%>").value = document.getElementById("divScrollDecremento").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPosDecremento() {
            try {
                document.getElementById("divScrollDecremento").scrollTop = document.getElementById("<%=scrollPosDecremento.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPosDecremento" name="scrollPosDecremento" value="0" runat="server" />
    <input type="hidden" id="scrollPosIncremento" name="scrollPosIncremento" value="0" runat="server" />
    <input type="hidden" id="scrollPosRenovadas" name="scrollPosRenovadas" value="0" runat="server" />
    <input type="hidden" id="scrollPosNuevas" name="scrollPosNuevas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label9" runat="server" Text="Bandeja de Pólizas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Nuevas">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="Label3" runat="server" CssClass="txt-small" Text="Fecha Inicial  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaIniNuevo" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIniNuevo" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecIniLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaIniNuevo_CalendarExtender1" PopupButtonID="ImgFecIniLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniNuevo" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label4" runat="server" CssClass="txt-small" Text="Fecha Final  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaFinalNuevo" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinalNuevo" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecFinLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaFinalNuevo_CalendarExtender1" PopupButtonID="ImgFecFinLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalNuevo" Enabled="True" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                <asp:Button ID="btnBuscarNuevo" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarNuevo_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExportarExcelNuevo" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExportarExcelNuevo_Click" />
                            </div>
                        </div>
                        <div id="divScrollNuevas" class="tablaFija col-10" onscroll="saveScrollPosNuevas();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdPolizasNuevas" runat="server" Font-Size="11px" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                EmptyDataText="No existe ningun registro..." OnRowCommand="grdPolizasNuevas_RowCommand" OnRowDataBound="grdPolizasNuevas_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Nro.Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNroPlazoGRDPFNUEVO" Text='<%# Bind ("codigo_plazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDPFNUEVO" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblSocioGRDPFNUEVO" Text='<%# Bind ("socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Captación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCaptacionGRDPFNUEVO" Text='<%# Bind ("fecha_captacion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoGRDPFNUEVO" Text='<%# Bind ("capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPlazoGRDPFNUEVO" Text='<%# Bind ("diasplazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaGRDPFNUEVO" Text='<%# Eval ("tasa_interes") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDPFNUEVO" Font-Size="12px" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreSucursalGRDPFNUEVO" Font-Size="12px" Text='<%# Eval ("sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Oficial">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoOficialGRDPFNUEVO" Font-Size="12px" Text='<%# Eval ("codigo_usuario_asesor") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreOficialGRDPFNUEVO" Font-Size="12px" Text='<%# Eval ("usuario_asesor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Exception" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExceptionGRDPFNUEVO" Text='<%# Eval ("excepcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="ver_exception" Text="Excepción">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Renovadas">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="Label1" runat="server" CssClass="txt-small" Text="Fecha Inicial  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaIniReno" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaIniReno" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFechaIniReno" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImgFechaIniReno" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txtFechaIniReno" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label2" runat="server" CssClass="txt-small" Text="Fecha Final  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaFinReno" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaFinReno" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFechaFinReno" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImgFechaFinReno" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txtFechaFinReno" Enabled="True" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                <asp:Button ID="btnRenovadas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnRenovadas_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExportarExcelRenovadas" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExportarExcelRenovadas_Click" />
                            </div>
                        </div>

                        <div id="divScrollRenovadas" class="tablaFija col-10" onscroll="saveScrollPosRenovadas();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdRenovadas" runat="server" Font-Size="11px" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                EmptyDataText="No existe ningun registro..." OnRowDataBound="grdRenovadas_RowDataBound" OnRowCommand="grdRenovadas_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Nro.Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNroPlazoGRDPFRENO" Text='<%# Bind ("codigo_plazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDPFRENO" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblSocioGRDPFRENO" Text='<%# Bind ("socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Captación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCaptacionGRDPFRENO" Text='<%# Bind ("fecha_captacion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoGRDPFRENO" Text='<%# Bind ("capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPlazoGRDPFRENO" Text='<%# Bind ("diasplazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaGRDPFRENO" Text='<%# Eval ("tasa_interes") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDPFRENO" Font-Size="12px" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreSucursalGRDPFRENO" Font-Size="12px" Text='<%# Eval ("sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Oficial">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoOficialGRDPFRENO" Font-Size="12px" Text='<%# Eval ("codigo_usuario_asesor") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreOficialGRDPFRENO" Font-Size="12px" Text='<%# Eval ("usuario_asesor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nro.Poliza.Reno.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNroPolizaRenovaGRDPFRENO" Text='<%# Bind ("poliza_renovada") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Val.Renovación" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorRenovacionGRDPFRENO" Text='<%# Bind ("valor_poliza_renovada") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Exception" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExceptionGRDPFRENO" Text='<%# Eval ("excepcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="ver_exception" Text="Excepción">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>

                                    <asp:ButtonField CommandName="ver_polizas_renovadas" Text="Pólizas Reno.">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Incremento">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="Label5" runat="server" CssClass="txt-small" Text="Fecha Inicial  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaIniIncremento" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender5" runat="server" TargetControlID="txtFechaIniIncremento" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFechaIniIncre" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImgFechaIniIncre" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txtFechaIniIncremento" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label6" runat="server" CssClass="txt-small" Text="Fecha Final  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaFinIncremento" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender6" runat="server" TargetControlID="txtFechaFinIncremento" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFechaFinIncre" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ImgFechaFinIncre" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txtFechaFinIncremento" Enabled="True" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                <asp:Button ID="btnIncremento" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnIncremento_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExportarExcelIncremento" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExportarExcelIncremento_Click" />
                            </div>
                        </div>

                        <div id="divScrollIncremento" class="tablaFija col-10" onscroll="saveScrollPosIncremento();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdIncremento" runat="server" Font-Size="11px" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                EmptyDataText="No existe ningun registro..." OnRowDataBound="grdIncremento_RowDataBound" OnRowCommand="grdIncremento_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Nro.Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNroPlazoGRDPFINCRE" Text='<%# Bind ("codigo_plazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDPFINCRE" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblSocioGRDPFINCRE" Text='<%# Bind ("socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Captación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCaptacionGRDPFINCRE" Text='<%# Bind ("fecha_captacion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoGRDPFINCRE" Text='<%# Bind ("capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Incremento">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncrementoGRDPFINCRE" Text='<%# Bind ("incremento") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPlazoGRDPFINCRE" Text='<%# Bind ("diasplazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaGRDPFINCRE" Text='<%# Eval ("tasa_interes") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDPFINCRE" Font-Size="12px" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreSucursalGRDPFINCRE" Font-Size="12px" Text='<%# Eval ("sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Oficial">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoOficialGRDPFINCRE" Font-Size="12px" Text='<%# Eval ("codigo_usuario_asesor") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreOficialGRDPFINCRE" Font-Size="12px" Text='<%# Eval ("usuario_asesor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nro.Poliza.Reno." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNroPolizarenovaGRDPFINCRE" Text='<%# Bind ("poliza_renovada") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Renovación" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorRenovacionGRDPFINCRE" Text='<%# Bind ("valor_poliza_renovada") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Exception" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExceptionGRDPFINCRE" Text='<%# Eval ("excepcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="ver_exception" Text="Excepción">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>

                                    <asp:ButtonField CommandName="ver_polizas_renovadas" Text="Pólizas Reno.">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="Decremento">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="Label7" runat="server" CssClass="txt-small" Text="Fecha Inicial"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaIniDecremento" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender7" runat="server" TargetControlID="txtFechaIniDecremento" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFechaIniDecre" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender5" PopupButtonID="ImgFechaIniDecre" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txtFechaIniDecremento" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label8" runat="server" CssClass="txt-small" Text="Fecha Final  "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaFinDecremento" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender8" runat="server" TargetControlID="txtFechaFinDecremento" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFechaFinDecre" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender6" PopupButtonID="ImgFechaFinDecre" runat="server" Format="dd/MM/yyyy"
                                    TargetControlID="txtFechaFinDecremento" Enabled="True" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                <asp:Button ID="btnDecremento" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnDecremento_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExportarDecremento" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExportarDecremento_Click" />
                            </div>
                        </div>

                        <div id="divScrollDecremento" class="tablaFija col-10" onscroll="saveScrollPosDecremento();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDecremento" runat="server" Font-Size="11px" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                EmptyDataText="No existe ningun registro..." OnRowDataBound="grdDecremento_RowDataBound" OnRowCommand="grdDecremento_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Nro.Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNroPlazoGRDPFDECRE" Text='<%# Bind ("codigo_plazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDPFDECRE" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblSocioGRDPFDECRE" Text='<%# Bind ("socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Captación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCaptacionGRDPFDECRE" Text='<%# Bind ("fecha_captacion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoGRDPFDECRE" Text='<%# Bind ("capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Decremento">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDecrementoGRDPFDECRE" Text='<%# Bind ("decremento") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPlazoGRDPFDECRE" Text='<%# Bind ("diasplazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaGRDPFDECRE" Text='<%# Eval ("tasa_interes") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDPFDECRE" Font-Size="12px" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreSucursalGRDPFDECRE" Font-Size="12px" Text='<%# Eval ("sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Oficial">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoOficialGRDPFDECRE" Font-Size="12px" Text='<%# Eval ("codigo_usuario_asesor") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreOficialGRDPFDECRE" Font-Size="12px" Text='<%# Eval ("usuario_asesor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Póliza renovada" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPolizaRenovadaGRDPFDECRE" Text='<%# Eval ("poliza_renovada") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Póliza renovada" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorPolizaRenovadaGRDPFDECRE" Text='<%# Eval ("valor_poliza_renovada") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Exception" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExceptionGRDPFDECRE" Text='<%# Eval ("excepcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="ver_exception" Text="Excepción">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>

                                    <asp:ButtonField CommandName="ver_polizas_renovadas" Text="Pólizas Reno.">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div style="display:none">
                <asp:Label ID="lblNumRowPN" runat="server"></asp:Label>
                <asp:Label ID="lblNumRowPR" runat="server"></asp:Label>
                <asp:Label ID="lblNumRowPI" runat="server"></asp:Label>
                <asp:Label ID="lblNumRowPD" runat="server"></asp:Label>
                <asp:Label ID="lblTodasSucursales" runat="server"></asp:Label>
            </div>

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
                <iframe id="IframeEx" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
