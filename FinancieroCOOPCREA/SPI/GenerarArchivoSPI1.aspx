<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="GenerarArchivoSPI1.aspx.cs" Inherits="SPI_GenerarArchivoSPI1" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = `translate(0,${this.scrollTop}px)`;
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosTransGen();
        }

        function saveScrollPostFactAuto() {
            try {
                document.getElementById("<%=scrollPosTransGen.ClientID%>").value = document.getElementById("divGrdDetalleSPI").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosTransGen() {
            try {
                document.getElementById("divGrdDetalleSPI").scrollTop = document.getElementById("<%=scrollPosTransGen.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosTransGen" name="scrollPosFactAuto" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                <h1 style="color: #000066;">Generacion Archivo SPI 1</h1>
            </div>
            <asp:TabContainer ID="TabContainer1" runat="server"
                Width="100%" CssClass="tabs flex flex-wrap col-10">

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Transferencias">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 flex flex-wrap" style="max-height: 290px;">
                                <div class="col-10 caja flex flex-wrap">
                                    <!--Numero Referencia--->
                                    <div class="col-10 caja flex flex-wrap">
                                        <div class="col-10 flex flex-just-center">
                                            <label class="txt-medium bold" style="color: #000066;">Num. Referencia</label>
                                        </div>
                                        <div class="col-10 flex flex-just-center">
                                            <asp:TextBox ID="txtNumSecReferencia" AutoPostBack="true" Width="150px" runat="server" OnTextChanged="txtNumSecReferencia_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-10 caja flex flex-just-center" style="height: 50px; margin-top: 5px;">
                                        <asp:Button ID="btnTransPendientes" runat="server" Text="TRANSFERENCIAS PENDIENTES" CssClass="botonesFormularios" Width="200px" Height="40px" OnClick="btnTransPendientes_Click" />
                                    </div>
                                    <div class="col-10 caja flex flex-just-center" style="height: 50px;">
                                        <asp:Button ID="btnActualizarSPI1" runat="server" Text="GRABAR SPI1" CssClass="botonesFormularios" Width="200px" Height="40px" OnClick="btnActualizarSPI1_Click" />
                                    </div>
                                    <div class="col-10 caja flex flex-just-center">
                                        <asp:Button ID="btnRevisarSPI1" runat="server" Text="REVISAR SPI1 GENERADO" Width="200px" OnClick="btnRevisarSPI1_Click" />
                                    </div>
                                    <div class="col-10 caja flex flex-just-center" style="height: 50px; margin-top: 5px;">
                                        <asp:Button ID="btnGeneraSPI1" runat="server" Text="GENERAR ARCHIVO ZIP" CssClass="botonesFormularios" Visible="false" Width="200px" Height="40px" OnClick="btnGeneraSPI1_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="flex flex-wrap" style="margin-left: 10px; width: 79%;">
                                <!--Cabecera-->
                                <div id="capa_cabecera" runat="server" visible="false" class="col-10 caja" style="margin-bottom: 10px;">
                                    <h1 class="txt-big bold" style="color: #565656;">Cabecera</h1>
                                    <asp:GridView ID="grdCabeceraSPI"
                                        runat="server"
                                        Width="100%"
                                        AutoGenerateColumns="False"
                                        GridLines="None"
                                        CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        EmptyDataText="No Hay Datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaCab" Text='<%# Eval("FECHA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Num. Referencia">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumSecRefCab" Text='<%#Eval("NUMSECREFERENCIA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Registros">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumTotRegCab" Text='<%#Eval("NUMTOTREGOPI") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotValCab" Text='<%#Eval("TOTVALOROPI") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Suma cod. control">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSumaCodContrplCab" Text='<%#Eval("SUMA_CODIGOCONTROL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cta. Cooperativa">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCtaCoopCab" Text='<%#Eval("CTACOOP") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <RowStyle BackColor="#e8e8e8" />
                                    </asp:GridView>
                                </div>
                                <!--Detalle-->
                                <div id="capa_detalle" runat="server" visible="false" class="col-10 caja">
                                    <h1 class="txt-big bold" style="color: #565656;">Detalle</h1>
                                    <div onscroll="saveScrollPosCredLiq();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdDetalle"
                                            runat="server"
                                            Width="100%"
                                            AutoGenerateColumns="False"
                                            GridLines="None"
                                            CssClass="table col-10"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            EmptyDataText="No Hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Movimiento">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lblCodMovDetSPI" Text='<%# Eval("CODIGO_MOVIMIENTO") %>' ForeColor="DarkRed" runat="server"></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaDetSPI" Text='<%# Eval("FECHA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Ordena">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaOrdenaDetSPI" Text='<%# Eval("FECHA_ORDENA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num. Referencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumSecRefDetSPI" Text='<%#Eval("NUMSECREFERENCIA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomSocioDetSPI" Text='<%#Eval("NOMBRESSOCIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorDetSPI" Text='<%#Eval("VALOR") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Origen Orden pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrigenOrdenPagoDetSPI" Text='<%#Eval("ORIGEN_ORDEN_PAGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Codigo 1">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo1DetSPI" Text='<%#Eval("CODIGO1") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Concepto Orden Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConceptoOrdenPagoDetSPI" Text='<%#Eval("CONCEPTO_ORDEN_PAGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta Dep.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaDepDetSPI" Text='<%#Eval("CUENTA_DEP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num. Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumCuentaDetSPI" Text='<%#Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Codigo 2">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo2DetSPI" Text='<%#Eval("CODIGO2") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSucursalDetSPI" Text='<%#Eval("SUCURSAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta Destino">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCtaDestinoDetSPI" Text='<%#Eval("CUENTA_DESTINO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo Cuenta Dep.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipCueDepDetSPI" Text='<%#Eval("TIPCUE_DEP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Dueno Dep.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDuenioDepDetSPI" Text='<%#Eval("DUENIO_DEP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObsDetSPI" Text='<%#Eval("OBS") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cedula Destino">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCedulaDestinoDetSPI" Text='<%#Eval("CEDULA_DESTINO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <!--Detalle Transferencias Pendientes--->
                                <div id="capa_detalle_pend" runat="server" visible="true" class="col-10 caja">
                                    <h1 class="txt-big bold" style="color: #565656;">Transferencias Pendientes</h1>
                                    <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                        <div class="col-10">
                                            <label class="txt-small bold" style="color: #000066;">Num. Total Transferencias:</label>
                                            <asp:Label ID="lblTotalItems" CssClass="txt-medium bold" ForeColor="#565656" runat="server" Visible="true"></asp:Label>
                                        </div>
                                        <div class="col-10">
                                            <label class="txt-small bold" style="color: #000066;">Valor Total Transferencias:</label>
                                            <asp:Label ID="lblTotalValor" CssClass="txt-medium bold" ForeColor="#565656" runat="server" Visible="true"></asp:Label>
                                        </div>
                                    </div>
                                    <div id="divGrdDetalleSPI" onscroll="saveScrollPostFactAuto();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdDetalleSPI"
                                            runat="server"
                                            Width="100%"
                                            AutoGenerateColumns="False"
                                            GridLines="None"
                                            CssClass="table col-10"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            EmptyDataText="No Hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkMarcarDet" AutoPostBack="true" runat="server" OnCheckedChanged="chkMarcarDet_CheckedChanged" Checked="true"></asp:CheckBox>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Movimiento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodMovDet" Text='<%# Eval("CODIGO_MOVIMIENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Ordena">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaOrdenaDet" Text='<%# Eval("FECHA_ORDENA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num. Referencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumSecRefDet" Text='<%#Eval("NUMSECREFERENCIA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre Socio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomSocioDet" Text='<%#Eval("NOMBRESSOCIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorDet" Text='<%#Eval("VALOR") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Origen Orden pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrigenOrdenPagoDet" Text='<%#Eval("ORIGEN_ORDEN_PAGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Codigo 1">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo1Det" Text='<%#Eval("CODIGO1") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Concepto Orden Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConceptoOrdenPagoDet" Text='<%#Eval("CONCEPTO_ORDEN_PAGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta Dep.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuentaDepDet" Text='<%#Eval("CUENTA_DEP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num. Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumCuentaDet" Text='<%#Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Codigo 2">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo2Det" Text='<%#Eval("CODIGO2") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSucursalDet" Text='<%#Eval("SUCURSAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuenta Destino">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCtaDestinoDet" Text='<%#Eval("CUENTA_DESTINO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo Cuenta Dep.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipCueDepDet" Text='<%#Eval("TIPCUE_DEP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Dueno Dep.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDuenioDepDet" Text='<%#Eval("DUENIO_DEP") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObsDet" Text='<%#Eval("OBS") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cedula Destino">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCedulaDestinoDet" Text='<%#Eval("CEDULA_DESTINO") %>' runat="server"></asp:Label>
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

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Consultas">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5" style="margin-bottom: 10px;">
                                <label class="txt-small">Fecha Inicial:</label>
                                <asp:TextBox ID="txtFechaInicial" runat="server" Width="125px" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                    CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecInicial" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                    Height="16px" /><asp:CalendarExtender ID="txtFechaInicial_CalendarExtender1"
                                        PopupButtonID="ImgFecInicial" runat="server" Format="dd/MM/yyyy"
                                        TargetControlID="txtFechaInicial" Enabled="True" />
                            </div>

                            <div class="col-5" style="margin-bottom: 10px;">
                                <label class="txt-small" style="margin-right: 6px;">Fecha Final:</label>
                                <asp:TextBox ID="txtFechaFinal" runat="server" Width="125px" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                    CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecFinal" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server"
                                    Height="16px" /><asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1"
                                        PopupButtonID="ImgFecFinal" runat="server" Format="dd/MM/yyyy"
                                        TargetControlID="txtFechaFinal" Enabled="True" />
                            </div>

                            <div class="col-10" style="margin-bottom: 10px;">
                                <asp:Button ID="btnConsultar" runat="server" OnClick="btnConsultar_Click" Text="Consultar" />
                            </div>


                            <div class="col-10" style="overflow: auto; max-height: 400px;">
                                <asp:GridView ID="grdConsultaSPI" runat="server"
                                    Width="100%"
                                    AutoGenerateColumns="False"
                                    GridLines="None"
                                    CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    EmptyDataText="No Hay Datos...">

                                    <Columns>

                                        <asp:TemplateField HeaderText="Fecha Envio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFecCons" Text='<%# Eval("FECHA_ENVIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Num. Referencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumRefCons" Text='<%# Eval("NUMERO_REFERENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Num. Total Transf">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumTotCons" Text='<%# Eval("NUM_TOTAL_TRANSF") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total Transferencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotCons" Text='<%# Eval("TOTAL_TRANSF") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
