<%@ Page Language="C#" Title="Consulta Equifax" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="EquiConsultaEquifax.aspx.cs" Inherits="Equifax360_EquifaxReporte" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById("Hiddeni").value.split("^")[0]
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }

        function DatosSocio() {
            var sCodigoSocio = document.getElementById('<%=txtCodigoSocio.ClientID %>').value
            if (sCodigoSocio.length != 0) {
                __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
            }
        }

        function InfoDatosEqui() {
            var sCedula = document.getElementById('<%=txtCedulaSocio.ClientID %>').value
            if (sCedula.length != 0) {
                __doPostBack("<%= btnBuscaDatosScore.UniqueID %>", "");
            }
        }

        function Cancelar() {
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
            <uc1:OKMessageBox runat="server" ID="OKMessageBox1" />
            <uc1:SINOMessageBox runat="server" ID="SINOMessageBox1" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Consulta Equifax 360" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center">
                        <div class="col-8 flex flex-just-center">
                            <asp:RadioButtonList ID="rblSocioNoSocio" RepeatDirection="Horizontal" CssClass="col-7 txt-small" AutoPostBack="true" OnSelectedIndexChanged="rblSocioNoSocio_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="S">Socio</asp:ListItem>
                                <asp:ListItem Value="N">No Socio</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <asp:Panel ID="pnlSocio" CssClass="col-10" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Socio:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="DatosSocio();" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-7"></asp:TextBox>
                                <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                                <asp:Button ID="btnDatosSocio" runat="server" Text="Button" Style="display: none" OnClick="btnDatosSocio_Click" />

                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCanceli" Drag="true" OkControlID="btnOkayi" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkayi();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                                </asp:ModalPopupExtender>

                                <input id="Hiddeni" type="hidden" />
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlCedulaSocio" CssClass="col-10" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Cédula:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlTipoIdentificacion" CssClass="col-3" runat="server">
                                    <asp:ListItem Selected="True" Value="C">Cedula</asp:ListItem>
                                    <asp:ListItem Value="E">Extranjero</asp:ListItem>
                                </asp:DropDownList>
                                <asp:TextBox ID="txtCedulaSocio" CssClass="col-4" runat="server"></asp:TextBox>
                                <asp:Button ID="btnBuscaDatosScore" runat="server" OnClick="btnBuscaDatosScore_Click" Style="display: none" Text="Button" />
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2"></div>
                        <div class="col-8">
                            <asp:Label ID="lblNombreSujeto" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <asp:Panel ID="pnlConyuge" CssClass="col-10" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Conyuge:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblCodigoIDConyuge" runat="server" Visible="false"></asp:Label>
                                <asp:TextBox ID="txtCedulaConyuge" runat="server" CssClass="col-3"></asp:TextBox>
                                <asp:TextBox ID="txtNombreConyuge" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col col-3 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="lblEtiquetaScoreSocio" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="lblScoreSocio" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <asp:LinkButton ID="lnkImprimirScoreSocio" CssClass="txt-small" runat="server" OnClick="lnkImprimirScoreSocio_Click">Imprimir Score</asp:LinkButton>
                            </div>
                        </div>
                        <div class="col col-3 caja" id="divScoreConyuge" runat="server">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="lblEtiquetaScoreConyuge" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="lblScoreConyuge" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <asp:LinkButton ID="lnkImprimirScoreConyuge" Visible="false" CssClass="txt-small" runat="server" OnClick="lnkImprimirScoreConyuge_Click">Imprimir Score</asp:LinkButton>
                            </div>
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblIdConsultaEquifax" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoEstCivil" runat="server"></asp:Label>
                        <asp:Label ID="lblIDConsultaEquifaxCony" runat="server"></asp:Label>
                        <asp:Label ID="lblRutaArchivo" runat="server"></asp:Label>
                    </div>
                    <div class="col-10">
                        <asp:GridView ID="GridView1" runat="server"></asp:GridView>
                        <asp:GridView ID="GridView2" runat="server"></asp:GridView>
                        <asp:GridView ID="GridView3" runat="server"></asp:GridView>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="RESULTADO SEGMENTACIÓN">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                                    <div class="col-3"></div>
                                    <div class="col-3">
                                        <asp:Label ID="lblEtiquetaRS" runat="server" Text="SOCIO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblEtiquetaConyuge" runat="server" Text="CONYUGE" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label5" runat="server" Text="Resultado Evaluación: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblResultValorSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divResuValCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblResultValorConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label6" runat="server" Text="Modelo: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblModeloSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divModCony" runat="server" class="col-3  caja">
                                        <asp:Label ID="lblModeloConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label9" runat="server" Text="Segmentación: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblSegmentacionSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divSegmentacionCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblSegmentacionConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label12" runat="server" Text="Ingresos: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblIngresosSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divIngreCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblIngresosConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label15" runat="server" Text="Resta Gasto Financiero: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblRestaGastosFinanSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divresGasFinanCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblRestaGastosFinanConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label18" runat="server" Text="Score Deudor: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblScoreDeudorSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divScoreDeuCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblScoreDeudorConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label21" runat="server" Text="Score Sobreendeudamiento: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblScoreSobreEndeSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divScoreSobreCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblScoreSobreEndeConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label24" runat="server" Text="Income Predictor: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblIncomePredictorSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divIncomePredicCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblIncomePredictorConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="Nivel de Ingreso: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblNivelIngresosSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divNivelIngreCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblNivelIngresosConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label30" runat="server" Text="Ingreso Validado: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblIngresoValidadoSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divIngreValidadoCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblIngresoValidadoConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label33" runat="server" Text="Capacidad de Pago: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblCapacidadPagoSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divCapaciPagoCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblCapacidadPagoConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label36" runat="server" Text="Tipo de Producto: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblTipoProductoSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divTipoProd" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblTipoProductoConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label39" runat="server" Text="Cupo Sugerido: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblCupoAprobadoSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divCupoAprobCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblCupoAprobadoConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label42" runat="server" Text="Gasto Financiero: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Label ID="lblGastoFinancieroSocio" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                    <div id="divGastoFinanCony" runat="server" class="col-3 caja">
                                        <asp:Label ID="lblGastoFinancieroConyuge" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="RESULTADO POLITICAS">
                            <ContentTemplate>
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom:5px">
                                    <asp:Label ID="lblEtiquetaRP" runat="server" Text="SOCIO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <asp:Panel ID="Panel3" runat="server" Width="100%" ScrollBars="Vertical" Height="200px">
                                    <asp:GridView ID="grdResultPoliticas" AutoGenerateColumns="false" Width="100%" CssClass="table txt-small" EmptyDataText="No existe información."
                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Política">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPoliticaGRDRESUPOL" runat="server" Text='<%# Eval("POLITICA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDRESUPOL" runat="server" Text='<%# Eval("VALOR") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Decisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDecisionGRDRESUPOL" runat="server" Text='<%# Eval("DECISION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>

                                <div id="divResuPoliCony" runat="server" class="col-10">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px; margin-top: 5px">
                                        <asp:Label ID="Label8" runat="server" Text="CONYUGE" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <asp:Panel ID="Panel4" runat="server" Width="100%" ScrollBars="Vertical" Height="200px">
                                        <asp:GridView ID="grdResultPoliticasCony" AutoGenerateColumns="false" Width="100%" CssClass="table txt-small" EmptyDataText="No existe información."
                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Política">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPoliticaGRDRESUPOLCONY" runat="server" Text='<%# Eval("POLITICA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDRESUPOLCONY" runat="server" Text='<%# Eval("VALOR") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Decisión">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDecisionGRDRESUPOLCONY" runat="server" Text='<%# Eval("DECISION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DETALLE TARJETAS">
                            <ContentTemplate>
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="lblEtiquetaDT" runat="server" Text="SOCIO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <asp:Panel ID="Panel2" runat="server" Width="100%" ScrollBars="Vertical" Height="200px">
                                    <asp:GridView ID="grdDetalleTarjetas" AutoGenerateColumns="false" Width="100%" CssClass="table txt-small" EmptyDataText="No existe información."
                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Institución">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInstitucionGRDDETTAR" runat="server" Text='<%# Eval("INSTITUCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Emisor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEmisorGRDDETTAR" runat="server" Text='<%# Eval("EMISOR") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Antiguedad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAntiguedadGRDDETTAR" runat="server" Text='<%# Eval("ANTIGUEDAD") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cupo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCupoGRDDETTAR" runat="server" Text='<%# Eval("CUPO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Saldo Actual">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSaldoActualGRDDETTAR" runat="server" Text='<%# Eval("SALDOACTUAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Saldo Prom.Ult. 6 Meses">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSaldoPromUlt6MesesGRDDETTAR" runat="server" Text='<%# Eval("SALDOPROMEDIOULTIMOS6MESES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="% Uso Tarjeta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPorceUsuTarjetaGRDDETTAR" runat="server" Text='<%# Eval("PORCENTAJEUSOTARJETA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="% Rela.Deuda.TC.Deuda">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPorceRealDeudaTCDeudaGRDDETTAR" runat="server" Text='<%# Eval("PORCENTAJERELACIONDEUDATCDEUDATOTAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nro.Tarjeta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroTarjetaGRDDETTAR" runat="server" Text='<%# Eval("numerotarjetainv") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>

                                <div id="divDetTarCony" runat="server" class="col-10">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                        <asp:Label ID="Label13" runat="server" Text="CONYUGE" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <asp:Panel ID="Panel5" runat="server" Width="100%" ScrollBars="Vertical" Height="200px">
                                        <asp:GridView ID="grdDetalleTarjetasCony" AutoGenerateColumns="false" Width="100%" CssClass="table txt-small" EmptyDataText="No existe información."
                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Institución">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInstitucionGRDDETTARCONY" runat="server" Text='<%# Eval("INSTITUCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Emisor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEmisorGRDDETTARCONY" runat="server" Text='<%# Eval("EMISOR") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Antiguedad">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAntiguedadGRDDETTARCONY" runat="server" Text='<%# Eval("ANTIGUEDAD") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cupo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCupoGRDDETTARCONY" runat="server" Text='<%# Eval("CUPO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Actual">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoActualGRDDETTARCONY" runat="server" Text='<%# Eval("SALDOACTUAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo Prom.Ult. 6 Meses">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoPromUlt6MesesGRDDETTARCONY" runat="server" Text='<%# Eval("SALDOPROMEDIOULTIMOS6MESES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="% Uso Tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPorceUsuTarjetaGRDDETTARCONY" runat="server" Text='<%# Eval("PORCENTAJEUSOTARJETA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="% Rela.Deuda.TC.Deuda">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPorceRealDeudaTCDeudaGRDDETTARCONY" runat="server" Text='<%# Eval("PORCENTAJERELACIONDEUDATCDEUDATOTAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nro.Tarjeta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroTarjetaGRDDETTARCONY" runat="server" Text='<%# Eval("numerotarjetainv") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;" class="modal">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="lnkImprimirScoreSocio" />
            <asp:PostBackTrigger ControlID="lnkImprimirScoreConyuge" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
