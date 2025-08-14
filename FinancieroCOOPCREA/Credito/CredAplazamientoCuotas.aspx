<%@ Page Language="C#" MasterPageFile="~/principal.master" Title="Aplazamiento de cuotas" AutoEventWireup="true" CodeFile="CredAplazamientoCuotas.aspx.cs" Inherits="Credito_CredAplazamientoCuotas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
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

        function Aplazamiento() {
            if (document.getElementById('<%=txtNumCuotasAplazamiento.ClientID %>').value.length != 0) {
                __doPostBack("<%= btnAplazamiento.UniqueID %>", "");
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxGuardadoExitoso" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBoxGeneradoExitoso" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Alivio Financiero" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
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
                <asp:Label ID="lblNumeroCuotasPendiente" runat="server"></asp:Label>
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
                                                <asp:TemplateField HeaderText="" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaReprogramaGRDTABREP" Text='<%# Eval("FECHA_REPROGRAMA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Numero Credito" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroCreditoGRDTABREP" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="N°">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrdenGRDTABREP" Text='<%# Eval("ORDENCAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Ini.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIniCalGRDTABREP" Text='<%# Convert.ToDateTime(Eval("fecinical")).ToShortDateString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Fin">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaFinCalGRDTABREP" Text='<%# Convert.ToDateTime(Eval("fecfincal")).ToShortDateString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoGRDTABREP" Text='<%# Eval("SALDOCAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Capital">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCapitalGRDTABREP" Text='<%# Eval("CAPITALCAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasGRDTABREP" Text='<%# Eval("DIASINTCAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Interés">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteresGRDTABCAL" Text='<%# Eval("INTERESCAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Int.Cal." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaInteresCalGRDTABCAL" Text='<%# Eval("fechaintcal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Int.Distribuido">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInteres1GRDTABREP" Text='<%# Eval("INTERES_1") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Mora" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasMoraGRDTABREP" Text='<%# Eval("DIASMORACAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mora" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMoraGRDTABREP" Text='<%# Eval("MORACAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rubros">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubrosGRDTABREP" Text='<%# Eval("RUBROSCAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Gestion Cobro" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGestionCobroGRDTABREP" Text='<%# Eval("GESTION_COBRO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalCalGRDTABREP" Text='<%# Eval("totalcal") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDTABREP" Text='<%# Eval("ESTADOCAL") %>' runat="server"></asp:Label>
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
                <div class="col-2">
                    <div class="col-10 caja">

                        <div class="bordered-container" style="border: 2px solid black;" >
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label5" runat="server" Text="Diferimiento" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <asp:Label ID="Label6" runat="server" Text="# Periodos Gracia:"></asp:Label>
                            <asp:TextBox ID="txtNumCuotasAplazamiento" runat="server" AutoPostBack="true" OnSelectedIndexChanged="txtCutasDistr_SelectedIndexChanged">
                            </asp:TextBox>



                            <asp:Label ID="lblSelectedValue" runat="server" Text=""></asp:Label>

                            <br />
                            <div class="col-10 flex flex-just-left" style="display:none">
                                <asp:Label ID="Label4" runat="server" Text="# Cuotas Distribuir:"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCutasDistr" runat="server" OnBlur="Aplazamiento();" Width="40" Value="0"></asp:TextBox>
                                <asp:Button ID="btnAplazamiento" runat="server" Text="Button" Style="display: none" OnClick="btnAplazamiento_Click" />
                            </div>
                            <div class="col-10 flex flex-just-left">
                                <div class="col-2">
                                    <asp:DropDownList ID="ddlIntCuotas" runat="server" AutoPostBack="true">
                                        <asp:ListItem Selected="True" Value="I">INICIO</asp:ListItem>
                                        <asp:ListItem Value="P">PRORROTEO</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnGenerar" runat="server" Text="Generar" OnClick="btnGenerar_Click" CssClass="col-10" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" VisibleI="false" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" CssClass="col-10" Visible="false" />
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
            <asp:PostBackTrigger ControlID="btnImprimir" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
