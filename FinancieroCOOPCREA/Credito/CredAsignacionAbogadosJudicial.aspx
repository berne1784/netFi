<%@ Page Language="C#" AutoEventWireup="true" Title="Reasignación de Abogado" CodeFile="CredAsignacionAbogadosJudicial.aspx.cs" MasterPageFile="~/principal.master" Inherits="Credito_CredAsignacionAbogadosJudicial" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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

        function NewExpanseOkay() {

            document.getElementById('<%=txtCodSocioFiltro.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            window.parent.document.getElementById('Hidden1').value = "";
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtCodSocioFiltro.ClientID %>').value = "";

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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCOSJU();
            setScrollPosCREDCOSJU();
        }

        function saveScrollPosCOSJU() {
            try {
                document.getElementById("<%=scrollPosCOSJU.ClientID%>").value = document.getElementById("divScrollCOSJU").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCOSJU() {
            try {
                document.getElementById("divScrollCOSJU").scrollTop =
                    document.getElementById("<%=scrollPosCOSJU.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //*******************************

        //*******************************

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
    </script>
    <input type="hidden" id="scrollPosCOSJU" name="scrollPosCOSJU" value="0" runat="server" />
    <input type="hidden" id="scrollPosCREDCOSJU" name="scrollPosCREDCOSJU" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label9" runat="server" Text="Reasignación de Abogados" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-2">
                    <div id="FiltrosDiv" runat="server" class="col-10 flex flex-wrap">
                        <div class="col-10 flex flex-wrap caja">
                            <div class="col-10 txt-align-center" style="margin-bottom: 5px">
                                <asp:Label ID="Label2" runat="server" Text="Fecha de Créditos" ForeColor="#000066"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:Label ID="Label3" runat="server" Text="Fecha Inicial"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecIniLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender1" PopupButtonID="ImgFecIniLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicial" Enabled="True" />
                            </div>
                            <div class="col-5">
                                <asp:Label ID="Label4" runat="server" Text="Fecha Final"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecFinLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImgFecFinLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                            </div>
                        </div>
                        <div class="col-10 flex flex-wrap caja">
                            <div class="col-5">
                                <asp:Label ID="Label5" runat="server" Text="Fecha de Corte:"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaCorte" runat="server" CssClass="col-7"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaCorte" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder=""
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecCorte" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImgFecCorte" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaCorte" Enabled="True" />
                            </div>
                        </div>

                        <div class="col-10 caja">
                            <asp:CheckBox ID="chkTodos" runat="server" CssClass="txt-small" Text="Todos los Procesos Judiciales" AutoPostBack="True" OnCheckedChanged="chkTodos_CheckedChanged" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Label ID="Label10" runat="server" Text="Procesos Judiciales"></asp:Label>
                            <asp:DropDownList ID="ddlCostosJudiciales" runat="server" CssClass="col-10" OnSelectedIndexChanged="ddlCostosJudiciales_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="col-10 flex flex-wrap caja">
                            <asp:Label ID="Label6" runat="server" Text="Abogado Origen"></asp:Label>
                            <br />
                            <asp:DropDownList ID="ddlAbogados" runat="server" CssClass="col-10" ></asp:DropDownList>
                        </div>

                        <div class="col-10 flex flex-wrap caja">
                            <asp:Label ID="Label1" runat="server" Text="Abogado Destino"></asp:Label>
                            <br />
                            <asp:DropDownList ID="ddlAbogadoDestino" runat="server" CssClass="col-10" AutoPostBack="True" OnSelectedIndexChanged="ddlAbogadoDestino_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-10 flex flex-wrap caja">
                            <asp:Label ID="Label8" runat="server" Text="Motio"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtMotivo" CssClass="col-10" Height="50px" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div id="ConsultasDiv" runat="server" visible="false" class="col-10 flex flex-wrap">
                        <div class="col-10 flex flex-wrap caja">
                            <div class="col-10 flex flex-just-center">
                                <div class="col-10 flex flex-just-s-around">
                                    <div class="col-5">
                                        <label class="txt-small" style="color: #000066">Num. Juicio</label>
                                        <asp:RadioButton ID="rdNumJuicio" AutoPostBack="true" GroupName="ConsultasFiltros" runat="server" OnCheckedChanged="rdNumJuicio_CheckedChanged" Checked="true" />
                                    </div>
                                    <div class="col-5">
                                        <label class="txt-small" style="color: #000066">Cod. Socio</label>
                                        <asp:RadioButton ID="rdCodSocio" AutoPostBack="true" GroupName="ConsultasFiltros" OnCheckedChanged="rdCodSocio_CheckedChanged" runat="server" />
                                    </div>
                                </div>
                            </div>
                            <div id="NumJuicioDiv" runat="server" visible="true" class="col-10 txt-align-center" style="margin-bottom: 5px; margin-top: 5px;">
                                <asp:TextBox ID="txtNumJuicioFiltro" placeholder="Numero Juicio" runat="server"></asp:TextBox>
                            </div>
                            <div id="CodSocioDiv" runat="server" visible="false" class="col-10 txt-align-center" style="margin-bottom: 5px; margin-top: 5px;">
                                <asp:TextBox ID="txtCodSocioFiltro" runat="server" Width="60px" OnTextChanged="txtCodSocioFiltro_TextChanged" AutoPostBack="True"></asp:TextBox><%--GREGADO EL ONCLICK--%>
                                <asp:FilteredTextBoxExtender ID="txtCodSocioFiltro_FilteredTextBoxExtender" FilterType="Numbers"
                                    runat="server" TargetControlID="txtCodSocioFiltro">
                                </asp:FilteredTextBoxExtender>
                                <asp:TextBox ID="txtSocio" Style="margin: 0 5px;" runat="server" Width="100px" ForeColor="#0000CC"></asp:TextBox>

                                <!--Inicio Link-->
                                <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                                <asp:LinkButton ID="lnkSocio0"
                                    Style="margin: 0 5px;"
                                    runat="server"
                                    OnClick="lnkSocio0_Click">...</asp:LinkButton>

                                <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender"
                                    runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel"
                                    OkControlID="btnOkay"
                                    TargetControlID="lnkSocio0"
                                    PopupControlID="Panel1"
                                    Drag="true"
                                    OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();">
                                </asp:ModalPopupExtender>
                                <!-- Fin Link -->
                            </div>
                        </div>
                    </div>

                    <div class="col-10 caja txt-align-center" style="display: none">
                        <asp:Label ID="Label7" runat="server" Text="Opciones" Font-Bold="true" CssClass="txt-align-center" ForeColor="#000066"></asp:Label>
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnProcesar" runat="server" Text="Procesar" CssClass="col-10" OnClick="btnProcesar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGenCambioAbogado" runat="server" Text="Generar Cambio" CssClass="col-10" OnClick="btnGenCambioAbogado_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnExcel" runat="server" Text="Exportar Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                    </div>
                </div>
                <div class="col-8">
                    <div class="col-10 txt-align-center">
                        <asp:Label ID="lblRowGRDCOSTJU" runat="server" Text="0" Visible="false"></asp:Label>
                        <asp:Label ID="lblRowsGRDCRED" runat="server" Text="0" Visible="false"></asp:Label>
                    </div>

                    <div class="col-10">
                        <div class="col-10" style="margin-bottom: 5px">
                            <asp:CheckBox ID="chkSeleccionarTodos" Text="Selecionar Todos" CssClass="txt-small" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" AutoPostBack="true" runat="server" />
                        </div>
                        <div id="divScrollCREDCOSJU" class="tablaFija" onscroll="saveScrollPosCREDCOSJU();" style="height: 450px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdCreditosCostosJudi" runat="server" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" AutoGenerateColumns="False"
                                EmptyDataText="No existe ningun crédito liquidado..." OnRowCommand="grdCreditosCostosJudi_RowCommand">
                                <AlternatingRowStyle CssClass="filaAlterna" />
                                <RowStyle CssClass="fila" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSeleccionaPend" runat="server" AutoPostBack="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodAbogadoGRDCREDCOSTJU" Text='<%# Bind ("abo_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Abogado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAbogadoGRDCREDCOSTJU" Text='<%# Bind ("ABOGADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Proce.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaProcesoCostoJuGRDCREDCOSTJU" Text='<%# Bind ("fecha_ult_proc") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Proce.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasProcesoCostoJuGRDCREDCOSTJU" Text='<%# Bind ("dias_proceso") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCostoCtoJuGRDCREDCOSTJU" Text='<%# Bind ("cj_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proc.Judicial">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripCostoJuGRDCREDCOSTJU" Text='<%# Bind ("PROCESO_JUDICIAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor C.Judicial" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCostoJudicialGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval("COSTO_JUDICIAL")).ToString("###,##0.00")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Juicio" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumoerJuicioGRDCREDCOSTJU" Text='<%# Bind ("NRO_JUICIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Juzgado" ItemStyle-HorizontalAlign="Right" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroJuzgadoGRDCREDCOSTJU" Text='<%# Bind ("NRO_JUZGADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuantia" ItemStyle-HorizontalAlign="Right" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuantiaGRDCREDCOSTJU" Text='<%# Bind ("CUANTIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="A quien" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAquienGRDCREDCOSTJU" Text='<%# Bind ("A_QUIEN") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Est.Proceso" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoProcesoGRDCREDCOSTJU" Text='<%# Bind ("estado_proceso") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ciudad Demanda" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCiudadDemandaGRDCREDCOSTJU" Text='<%# Bind ("ciudad_demanda") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Tramite" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodTramiteGRDCREDCOSTJU" Text='<%# Bind ("cod_tramite") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Med. Cautelar" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMenCautelarGRDCREDCOSTJU" Text='<%# Bind ("medida_cautelar") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Recibido" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRecibidoGRDCREDCOSTJU" Text='<%# Bind ("CJ_RECIBO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDCREDCOSTJU" Text='<%# Bind ("CJ_VALOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom.Suc">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSucursalGRDCREDCOSTJU" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num.Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCreditoGRDCREDCOSTJU" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha.Cred." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCreditoGRDCREDCOSTJU" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cant.Soli.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantSoliGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Deuda">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalDeudaGRDCREDCOSTJU" CssClass="txt-align-right" Text='<%# Convert.ToDecimal(Eval ("TOTAL_DEUDA")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuota">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuotasGRDCREDCOSTJU" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaInteresGRDCREDCOSTJU" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Desc.Prod.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRDCREDCOSTJU" Style="min-width: 200px" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ult. Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaUltPagoGRDCREDCOSTJU" Text='<%# Convert.ToDateTime(Eval ("fecha_ult_pago")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDCREDCOSTJU" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSocioGRDCREDCOSTJU" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle ForeColor="Blue" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Medida Cautelar" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomCautelarGRDCREDCOSTJU" Text='<%# Bind ("nom_cautelar") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado" Visible="false">
                                        <ItemTemplate>
                                            <asp:DropDownList AutoPostBack="true" Enabled="false" ID="cmbEstadoGRDCREDALIQ" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px">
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
                                            <asp:TextBox ID="txtObservacionesGRDCREDCOSTJU" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fec.Liquidación" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaRevisionGRDCREDCOSTJU" Text='<%# Bind ("FECHA_LIQUIDACION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDCREDCOSTJU" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Prod." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRDCREDCOSTJU" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedulaSocioGRDCREDCOSTJU" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Periocidad" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodicidadGRDCREDCOSTJU" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ofi." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOficialCreditoGRDCREDCOSTJU" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom.Ofi.Cred." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomOficialCreditoGRDCREDCOSTJU" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="obs" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDCREDCOSTJU" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Cau." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodCautelarGRDCREDCOSTJU" Text='<%# Bind ("cod_cautelar") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Mora" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasMoraGRDCREDCOSTJU" Text='<%# Eval ("DIAS_MORA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Deuda Capital" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDeudaCapitalDeudaGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval ("DEUDA_CAPITAL")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Deuda Interes" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDeudaInteresDeudaGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval ("DEUDA_INTERES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Deuda Mora" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDeudaMoraDeudaGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval ("DEUDA_MORA")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Notificaciones" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNotificacionesGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval ("NOTIFICACIONES")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="gestion Cobro" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGestionCobroGRDCREDCOSTJU" Text='<%# Convert.ToDecimal(Eval ("DEUDA_GESTION_COB")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Color" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblColorGRDCREDCOSTJU" Text='<%# Eval ("COLOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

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
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay" value="Done" type="button" />
            </div>
            <input id="hddCod" type="hidden" />
            <div id="Panel11" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--Busqueda cod socio-->
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse"
                    frameborder="0"
                    src="../ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=1&tipopersona=0"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
            <div id="PanelEx" style="display: none;" class="modal">
                <iframe id="IframeEx" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Panel ID="detallesgridPanel" runat="server"
                Style="display: none; background-color: #FFFFCC; font-size: 11px; border: solid 1px Black;">
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
