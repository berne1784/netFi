<%@ Page Language="C#" AutoEventWireup="true" Title="Confirmación DPF Desmaterializado" MasterPageFile="~/principal.master" CodeFile="CajaConfirmacionDPFDesmaterializado.aspx.cs" Inherits="Caja_CajaConfirmacionDPFDesmaterializado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function ImprimePDF() {
            __doPostBack("<%= btnImpPDFTab.UniqueID %>", "");
        }

        function ImprimePDFReporte() {
            __doPostBack("<%= btnGenRepFirmado.UniqueID %>", "");
        }

        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }

        function myButtonRep(sNumeroRegReporte) {
            document.getElementById('sNumeroRegReporte').value = sNumeroRegReporte;
            document.getElementById('<%=txtNumRegGRDREP.ClientID %>').value = document.getElementById('sNumeroRegReporte').value;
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

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Confirmación DPF Desmaterializado" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CONFIRMACIÓN">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-3 caja">
                                        <div class="col-10" style="margin-top: 5px">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label3" runat="server" Text="Tipo de Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-10">
                                                <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                                    <asp:ListItem Selected="True" Value="SN">Por Nombre del Socio</asp:ListItem>
                                                    <asp:ListItem Value="SC">Por Código del Socio</asp:ListItem>
                                                    <asp:ListItem Value="SI">Por Cédula del Socio</asp:ListItem>
                                                    <asp:ListItem Value="FE">Por Fechas</asp:ListItem>
                                                    <asp:ListItem Value="CP">Por Secuencial</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div id="divSocio" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label4" runat="server" Text="Socio:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div id="divCodigoPlazo" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label2" runat="server" Text="Secuencia:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoPlazo" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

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

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-7 caja">
                                        <div id="divScrollLicitud" onscroll="saveScrollPosLicitud();" class="tablaFija" style="height: 320px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdCertificados" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCertificados_RowCommand"
                                                EmptyDataText="No existen resgistros." OnRowDataBound="grdCertificados_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSeleccionaPend" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="imprimir" Text="Imprimir" />

                                                    <asp:TemplateField HeaderText="F">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFirmaDigitalGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"firma_digital") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionesGRDCER" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Código Plazo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoPlazoGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_plazo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Socio">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSocioGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoIdentifiacionGRDCER" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_identificacion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Capital">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapitalGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"capital") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Días Plazo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasPlazoGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"diasplazo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tasa Interes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTasaInteresGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tasa_interes") %>'></asp:Label>%
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Interes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInteresGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"interes") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="TOTAL">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"total") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Captación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaCaptacionGRDCER" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_captacion")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Vencimiento">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaVencimientoGRDCER" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_vencimiento")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Act.Fin." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoActividadFinanGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_act_financiera") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Producto" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProductoGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_producto_cer") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Num.Certificado" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCertificadoGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_certificado") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Prod.Cuen." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProdCuentaGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_producto_cuen") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Numero Cuenta" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuentaGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tiene Retencio" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTieneRetencioGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tiene_retencion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Renovacion" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRenovacionGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"renovacion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Forma Pago Interes" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFormaPagoInteresGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"forma_pago_interes") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Usu.Asesor" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoUsuAsesorGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_usuario_asesor") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Porce.Imp.Renta" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPorceImpRentaGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"porcentaje_impuesto_renta") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Poliza" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoPolizaGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tipo_poliza") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Poliza Renovada" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPolizaRenovadaGRDCER" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"poliza_renovada") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div style="display: none">
                                            <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                            <input id="sNumeroRegistro" type="hidden" />
                                            <asp:Button ID="btnImpPDFTab" OnClick="btnImpPDFTab_Click" Style="display: none" runat="server" Text="Button" />
                                            <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div id="divUsuariosFirma" runat="server" class="col-4">
                                                <asp:Panel ID="pnlRegistroFirma" runat="server">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label8" runat="server" Text="Usuarios Firma:"></asp:Label>
                                                        </div>
                                                        <div class="col-7">
                                                            <asp:DropDownList ID="ddlUsuariosFirmas" Enabled="false" CssClass="col-9" runat="server"></asp:DropDownList>
                                                            <asp:TextBox ID="txtDocumento64" runat="server" Visible="false"></asp:TextBox>
                                                            <asp:TextBox ID="txtClaveEncriptada" runat="server" Visible="false"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                        <div class="col-6 caja">
                                                            <asp:Button ID="btnGenerarFirma" CssClass="col-10" runat="server" Text="Generar Firma" OnClick="btnGenerarFirma_Click" />
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>

                                            <div id="divConfirmacion" runat="server" class="col-4 flex flex-just-center">
                                                <div class="col-5 caja">
                                                    <asp:Button ID="btnConfirmar" runat="server" Text="Confirmar" CssClass="col-10" OnClick="btnConfirmar_Click" />
                                                </div>
                                                <div class="col-5 caja">
                                                    <asp:Button ID="btnRechazar" runat="server" Text="Anular" CssClass="col-10 bg-desire" OnClick="btnRechazar_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImpPDFTab" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="REPORTES">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5 caja">
                                        <div class="col-10" style="border-bottom: 1px solid#c2c2c2">
                                            <asp:Label ID="Label14" runat="server" Text="Generar Reportes" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Tipo Reporte:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlTipoReporte" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoReporte_SelectedIndexChanged" CssClass="col-9" runat="server">
                                                    <asp:ListItem Selected="True" Value="R1">FORMULARIO REGISTRO DE NEGOCIACIONES PARA EMISORES</asp:ListItem>
                                                    <asp:ListItem Value="R2">ARCHIVO PARA CARGA MASIVA DE SUBCUENTAS DE VALOR</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Fecha Inicial:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtFechaIniRep" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIniRep" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImgFIR" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImgFIR" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniRep" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Fecha Final:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtFechaFinRep" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinRep" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImgFFR" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImgFFR" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinRep" />
                                            </div>
                                        </div>

                                        <div id="divFirmaReportes" runat="server" class="col-10">
                                            <div id="divddlUsuarioFirmaRep" runat="server" class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label9" runat="server" Text="Usuarios firma:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlUsuariosFirmaReportes" Enabled="false" CssClass="col-5" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGenerar" CssClass="col-10" runat="server" Text="Generar EXCEL" OnClick="btnGenerar_Click" />
                                            </div>
                                            <div class="col-2 caja" id="divbtnRegFirmaReporte" runat="server">
                                                <asp:Button ID="btnFirmaReportes" CssClass="col-10" runat="server" Text="Generar Firma" OnClick="btnFirmaReportes_Click" />
                                            </div>
                                            <div id="divbtnGenPDFRep" runat="server" class="col-2 caja">
                                                <asp:Button ID="btnGeneraPDF" CssClass="col-10" runat="server" Text="Generar PDF" OnClick="btnGeneraPDF_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-5 caja">
                                        <div class="col-10" style="border-bottom: 1px solid#c2c2c2">
                                            <asp:Label ID="Label12" runat="server" Text="Busqueda de reportes firmados" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Fecha Inicial: "></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:TextBox ID="txtFecIniBusqueda" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender4" runat="server" TargetControlID="txtFecIniBusqueda" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecIniBusqueda" />
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label11" runat="server" Text="Fecha Final: "></asp:Label>
                                            </div>

                                            <div class="col-2">
                                                <asp:TextBox ID="txtFecFinBusqueda" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender5" runat="server" TargetControlID="txtFecFinBusqueda" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecFinBusqueda" />
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnBuscarReportes" runat="server" Text="Buscar" OnClick="btnBuscarReportes_Click" CssClass="col-10" />
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="150px" CssClass="col-10">
                                                <asp:GridView ID="grdReportesFirmados" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdReportesFirmados_RowCommand"
                                                    EmptyDataText="No existen resgistros." OnRowDataBound="grdReportesFirmados_RowDataBound">
                                                    <Columns>
                                                        <asp:ButtonField CommandName="imprimir" Text="Imprimir" />
                                                        <asp:ButtonField CommandName="detalle" Text="Detalle" />

                                                        <asp:TemplateField HeaderText="Secuencia">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSecuenciaRepGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"secuencia_rep") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoReporteGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_reporte") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Reporte">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripcionReporteGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_reporte") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoUsuarioFirmaGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"usu_firma") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Usuario Firma">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblUsuarioFirmaGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usu_firma") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaSistemaGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_sistema") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoUsuarioSesionGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_usuario") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Usuario">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombreUsuarioSesionGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoSucursalGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sucursal">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombreSucursalGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Documento" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDocumentoGRDREPFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"documento") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div class="col-10" style="border-bottom: 1px solid#c2c2c2">
                                                <asp:Label ID="Label13" runat="server" Text="Detalle" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                            </div>

                                            <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="150px" CssClass="col-10" Style="margin-top: 5px">
                                                <asp:GridView ID="grdDetalleReportes" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                                    EmptyDataText="No existen resgistros." >
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Código Plazo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoPlazoGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_plazo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Casa de Valores" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCasaValoresGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"casa_valores") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo Valor" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoValorGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tipo_valor") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Monto negociado">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblMontoNegociadoGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"monto_negociado") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Plazo Días">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPazoDiasGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"plazo_dias") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tasa Interes">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTasaInteresGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tasa_interes") %>'></asp:Label>%
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Vencimiento">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaVencimientoGRDREPDETFIR" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_vencimiento")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Beneficiario Final">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBeneficiarioFinalGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"beneficiario_final") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor Interes">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorInteresGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_interes") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Clase Poliza" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblClasePolizaGRDREPDETFIR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"clase_poliza") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div style="display:none">
                                            <asp:TextBox ID="txtNumRegGRDREP" Text="0" runat="server"></asp:TextBox>
                                            <input id="sNumeroRegReporte" type="hidden" />
                                            <asp:Button ID="btnGenRepFirmado" OnClick="btnGenRepFirmado_Click" Style="display: none" runat="server" Text="Button" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnGeneraPDF" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
