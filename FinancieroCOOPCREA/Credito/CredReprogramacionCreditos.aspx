<%@ Page Language="C#" MasterPageFile="~/principal.master" Title="Reprogramación de Crédito" EnableEventValidation="false" AutoEventWireup="true" CodeFile="CredReprogramacionCreditos.aspx.cs" Inherits="Credito_CredReprogramacionCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script src="../jquery/jquery.min.js"></script>
    <script type="text/javascript">
        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= txtNumeroCuenta.UniqueID %>", "");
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
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Reprogramación de Crédito" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-align-items-center">
                <div class="col-1">
                    <asp:Label ID="Label2" runat="server" Text="Socio:"></asp:Label>
                </div>
                <div class="col-4">
                    <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtNumeroCuenta_TextChanged"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                        runat="server" TargetControlID="txtNumeroCuenta">
                    </asp:FilteredTextBoxExtender>
                    <asp:TextBox ID="txtCliente" runat="server" Enabled="false" CssClass="col-7" ForeColor="#0000CC"></asp:TextBox>

                    <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                    <asp:ModalPopupExtender ID="btnBuscaSocio_ModalPopupExtender"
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
                </div>
                <div class="col-1">
                    <asp:Label ID="Label3" runat="server" Text="ID/RUC:"></asp:Label>
                </div>
                <div class="col-2">
                    <asp:TextBox ID="txtId" runat="server" Enabled="false" CssClass="col-10" ForeColor="#0000CC"></asp:TextBox>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblNumeroCredito" runat="server"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-8" style="margin-top: 5px">
                    <div id="divScrollCreditos" class="tablaFija" onscroll="saveScrollPosCreditos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                        <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" CssClass="table" EmptyDataText="No se ha encotrado ningun crédito..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdCreditos_RowCommand" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="Tip.Soc">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTipoCliGRDCRED" Text='<%# Bind ("CODIGO_TIPO_CLI") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripTipoSocioCliGRDCRED" Text='<%# Bind ("DESCRIPCION_TIPO_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Prod">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodProductoGRDCRED" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Prod">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripProductoGRDCRED" Text='<%# Bind ("DESCRIPCION_PRODUCTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Moned">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoMonedaGRDCRED" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Moneda">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripMonedaGRDCRED" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Num.Cred">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCreditoGRDCRED" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cant.Sol">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCantidadSolicitadoGRDCRED" Text='<%# Bind ("CANT_SOLI") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCreditoGRDCRED" Text='<%# Bind ("FECHA_CREDITO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta#">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaNumeroGRDCRED" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Notif">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNotificacionesGRDCRED" Text='<%# Eval ("NOTIFICACIONES") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C. Judi">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostoJudicialGRDCRED" Text='<%# Eval ("COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Gestion Cobro">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGestionCobroGRDCRED" Text='<%# Bind ("GESTION_COBRO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Est.Cred">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoCreditoGRDCRED" Text='<%# Bind ("ESTADO_CRED") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Obs">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDCRED" Text='<%# Bind ("OBSERVACION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10">
                        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="400px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="TABLA AMORT. ORIGINAL">
                                <ContentTemplate>
                                    <div class="col-10">
                                        <asp:Panel ID="poriginal" runat="server" Style="margin-top: 15px; max-height: 300px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                            <asp:GridView ID="grdOriginal" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="N°">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroGRDTABORI" Text='<%# Eval("ORDEN") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaGRDTABORI" Text='<%# Convert.ToDateTime(Eval("FECHA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Saldo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoGRDTABORI" Text='<%# Eval("SALDO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Capital">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapitalGRDTABORI" Text='<%# Eval("CAPITAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Días">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasGRDTABORI" Text='<%# Eval("DIASI") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Interés">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInteresGRDTABORI" Text='<%# Eval("INTERES") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Pago">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPagoGRDTABORI" Text='<%# Eval("PAGO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Rubros">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRubrosGRDTABORI" Text='<%# Eval("RUBROS") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Total">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRubrosGRDTABORI" Text='<%# Eval("TOTAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TABLA AMORT. CALCULADA">
                                <ContentTemplate>
                                    <div class="col-10">
                                        <asp:Panel ID="pAmorta" runat="server" Style="margin-top: 15px; max-height: 300px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                            <asp:GridView ID="grdAmortaC" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" OnRowDataBound="grdAmortaC_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="N°">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOrdenGRDTABCAL" Text='<%# Eval("ORDENCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Final">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaFinalGRDTABCAL" Text='<%# Convert.ToDateTime(Eval("FECFINCAL")).ToShortDateString() %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Saldo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoGRDTABCAL" Text='<%# Eval("SALDOCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Capital">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapitalGRDTABCAL" Text='<%# Eval("CAPITALCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Días">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasGRDTABCAL" Text='<%# Eval("DIASINTCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Interés">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInteresGRDTABCAL" Text='<%# Eval("INTERESCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Int.Distribuido">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInteres1GRDTABCAL" Text='<%# Eval("INTERES_1") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Días Mora">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasMoraGRDTABCAL" Text='<%# Eval("DIASMORACAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Mora">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMoraGRDTABCAL" Text='<%# Eval("MORACAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Rubros">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRubrosGRDTABCAL" Text='<%# Eval("RUBROSCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Gestion Cobro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblGestionCobroGRDTABCAL" Text='<%# Eval("GESTION_COBRO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Total">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalGRDTABCAL" Text='<%# Eval("TOTAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoGRDTABCAL" Text='<%# Eval("ESTADOCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TABLA REPROGRAMADA">
                                <ContentTemplate>
                                    <div class="col-10">
                                        <asp:GridView ID="grdTablaReprogramada" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Num. Crédito"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCreditoGRDTABREP" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cuota">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuotaGRDTABREP" Text='<%# Eval("cuota") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Ini."  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIncialGRDTABREP" Text='<%# Eval("fecha_inicial") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Pago."  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechapPagoGRDTABREP" Text='<%# Eval("fecha_pago") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Capital"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoCapitalGRDTABREP" Text='<%# Eval("saldo_capital") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Capital"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCapitalGRDTABREP" Text='<%# Eval("capital") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Interes"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresGRDTABREP" Text='<%# Eval("interes") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Int."  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasInteresGRDTABREP" Text='<%# Eval("dias_int") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mora"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMoraGRDTABREP" Text='<%# Eval("mora") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Mora"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasMoraGRDTABREP" Text='<%# Eval("dias_mora") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rubros"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubrosGRDTABREP" Text='<%# Eval("rubros") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Gest.Cobro"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGestionCobroGRDTABREP" Text='<%# Eval("gestion_cobro") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="TOTAL CUOTA"  Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalCuotaGRDTABREP" Text='<%# Eval("total_cuota") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEspacioGRDTABREP" Text='<%# Eval("espacio") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Fec.Ini.Nueva">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIncialNuevaGRDTABREP" Text='<%# Convert.ToDateTime(Eval("fecini_nueva")).ToShortDateString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Pago Nueva">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaPagoNuevaGRDTABREP" Text='<%# Convert.ToDateTime(Eval("fecha_pago_nueva")).ToShortDateString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Nueva">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasNuevaGRDTABREP" Text='<%# Eval("dias_nuevo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Capital Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoCapitalNuevoGRDTABREP" Text='<%# Eval("saldo_capital_nuevo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Capital Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCapitalNuevoGRDTABREP" Text='<%# Eval("CAPITAL_NUEVO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Int.Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresNuevaGRDTABREP" Text='<%# Eval("interes_nuevo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Int. 1 Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresUnoNuevaGRDTABREP" Text='<%# Eval("interes_1_nuevo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mora Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMoraNuevaGRDTABREP" Text='<%# Eval("mora_nue") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Gestion Cobro Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGestionCobroNuevoGRDTABREP" Text='<%# Eval("gestion_cobro_nue") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rubros Nuevo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubrosNuevoGRDTABREP" Text='<%# Eval("rubros_nuevo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                               <%-- <asp:TemplateField HeaderText="Int.a la Fec.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresALaFechaGRDTABREP" Text='<%# Eval("interes_a_la_fecha") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rubros Cal.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubrosCalGRDTABREP" Text='<%# Eval("rubroscal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="TOTAL CUOTAS">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalCuotasNuevoGRDTABREP" Text='<%# Eval("total_cuota_n") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>
                </div>
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Label ID="Label4" runat="server" Text="Días Gracia Primera Cuota"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlTiempoAplazamiento" CssClass="col-9" runat="server"></asp:DropDownList>
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:CheckBox ID="chkDifAdi" Text="Diferimiento Adicional" CssClass="txt-small" runat="server" />
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px; display:none">
                        <asp:Label ID="Label9" runat="server" Text="Periodos de gracia"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtPeriodosGracia" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtPeriodosGracia"
                            FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtPeriodosGracia">
                        </asp:FilteredTextBoxExtender>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Cuotas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-5 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label5" runat="server" Text="Nro. Cuotas Pendientes"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNumCuotasPend" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-5 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label6" runat="server" Text="Num. Cuotas adicionales"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNumCuotasAdicional" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtNumCuotasAdicional"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNumCuotasAdicional">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label8" runat="server" Text="Interés" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-5 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label10" runat="server" Text="Int.Calc. 1ra Cuota"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtInteresPrimCuota" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="lblValorInteres" runat="server" Text="Total Interes Actual"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtValorInteresDistrib" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label11" runat="server" Text="Total Interes Distribuir"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtTotalIntDistribuir" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-5 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="lblCuotasDistrib" runat="server" Text="Cuotas a Distribuir"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCuotasDitrib" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCuotasDitrib"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCuotasDitrib">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGenerarReprogramacion" runat="server" Text="Generar" OnClick="btnGenerarReprogramacion_Click" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardarReprogramacion" runat="server" Text="Guardar" OnClick="btnGuardarReprogramacion_Click" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimirSolicitud" runat="server" Text="Imprimir Solicitud" OnClick="btnImprimirSolicitud_Click" CssClass="col-10" />
                        <asp:Button ID="btnReimprimeSolicitud" runat="server" Text="Imprimir Solicitud" OnClick="btnReimprimeSolicitud_Click" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimirTabla" runat="server" Text="Imprimir Tabla" OnClick="btnImprimirTabla_Click" CssClass="col-10" />
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse"
                    frameborder="0"
                    src="../ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=1&tipopersona=0"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirTabla" />
            <asp:PostBackTrigger ControlID="btnImprimirSolicitud"/>
            <asp:PostBackTrigger ControlID="btnReimprimeSolicitud"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
