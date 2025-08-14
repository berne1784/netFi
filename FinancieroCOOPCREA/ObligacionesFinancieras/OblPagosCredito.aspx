<%@ Page Language="C#" Title="Pagos de Créditos Instituciones" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="OblPagosCredito.aspx.cs" Inherits="ObligacionesFinancieras_OblPagosCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        /*
        Busqueda Institucion
        **/
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function CancelarLN() {
        }

        function cancel2() {
            window.parent.document.getElementById('btnCancelS').click();
        }

        function CancelarS() {
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCreditos();

            function saveScrollPosCreditos() {
                try {
                    document.getElementById("<%=scrollPosCreditos.ClientID%>").value = document.getElementById("divScrollCreditos").scrollTop;
                }
                catch (ex) { };
            }
            function setScrollPosCreditos() {
                try {
                    document.getElementById("divScrollCreditos").scrollTop = document.getElementById("<%=scrollPosCreditos.ClientID%>").value;
                }
                catch (ex1) { };
            }
            /******************************************/

            /*****************************************/
            function saveScrollPosCuotas() {
                try {
                    document.getElementById("<%=scrollPosCuotas.ClientID%>").value = document.getElementById("divScrollCuotas").scrollTop;
                }
                catch (ex) { };
            }
            function setScrollPosCuotas() {
                try {
                    document.getElementById("divScrollCuotas").scrollTop = document.getElementById("<%=scrollPosCuotas.ClientID%>").value;
                }
                catch (ex1) { };
            }
            /******************************************/

            /*****************************************/
            function saveScrollPosTablaVariable() {
                try {
                    document.getElementById("<%=scrollPosCuotas.ClientID%>").value = document.getElementById("divScrollTablaVariable").scrollTop;
                }
                catch (ex) { };
            }
            function setScrollPosTablaVariable() {
                try {
                    document.getElementById("divScrollTablaVariable").scrollTop = document.getElementById("<%=scrollPosTablaVariable.ClientID%>").value;
                }
                catch (ex1) { };
            }
        }
    </script>
    <input type="hidden" id="scrollPosCreditos" name="scrollPosCreditos" value="0" runat="server" />
    <input type="hidden" id="scrollPosCuotas" name="scrollPosCuotas" value="0" runat="server" />
    <input type="hidden" id="scrollPosTablaVariable" name="scrollPosTablaVariable" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Pagos de Créditos de Instituciones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-6">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Institución:"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:TextBox ID="txtCodInstitucion" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBuscarInstitucion" runat="server" Text="..." Style="margin-left: 5px; margin-right: 5px;" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender7"
                                runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancelLC"
                                OkControlID="btnOkLN"
                                OnCancelScript="CancelarLN();"
                                PopupControlID="pnlBusquedaInstitucion"
                                TargetControlID="btnBuscarInstitucion">
                            </asp:ModalPopupExtender>
                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkLN" type="button" value="Done" />
                                <input id="btnCancelLN" type="button" value="Cancel" />
                            </div>
                            <asp:TextBox ID="txtNombreInstitucion" runat="server" CssClass="col-6" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:CheckBox ID="chkVerCancelados" Text="Ver créditos cancelados" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkVerCancelados_CheckedChanged" runat="server" />
                        </div>
                    </div>
                </div>
                <div class="col-10 flex flex-wrap" style="margin-top:5px">
                    <div class="col-3 caja">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label16" runat="server" Text="Nro. Pago:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNumeroPago" ForeColor="#000066" CssClass="txt-medium" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 20px">
                            <asp:Label ID="Label17" runat="server" Text="Información del Pago" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 caja" style="margin-top:5px">
                            <div class="col-10">
                                <asp:Label ID="lblCuotaPendiente" runat="server" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <asp:Label ID="lblCuotaTotalPendiente" runat="server" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <asp:Label ID="lblFechaCuotaPendiente" runat="server" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label2" runat="server" Text="Capital Pendiente:" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblCapitalPendiente" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label3" runat="server" Text="Total Pendiente:" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblTotalPendiente" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja" style="margin-top: 5px">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="Label19" runat="server" Text="Cuenta Bancos:" CssClass="col-2"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoCuentaBancos" Enabled="false" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlCuentasBancos" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCuentasBancos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label9" runat="server" Text="Cuotas:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCuotas" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label13" runat="server" Text="Valor Cuota:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtValorCuota" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label5" runat="server" Text="Capital:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCapital" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label6" runat="server" Text="Interes:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtInteres" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-3">
                                    <asp:Label ID="Label7" runat="server" Text="Mora:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtMora" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-3">
                                    <asp:Label ID="Label8" runat="server" Text="Rubros:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtRubros" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-3">
                                    <asp:Label ID="Label10" runat="server" Text="Notificaciones:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNotificaciones" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-3">
                                    <asp:Label ID="Label11" runat="server" Text="Costo Judicial:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="CostoJudicial" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-3">
                                    <asp:Label ID="Label12" runat="server" Text="Gestion Cobro:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtGestionCobro" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label14" runat="server" Text="TOTAL:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtpagoTotalCredito" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label15" runat="server" Text="Observaciones:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtObservaciones" TextMode="MultiLine" Height="50px" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center caja">
                                <asp:Button ID="btnNuevo" runat="server" CssClass="col-5" Text="Nuevo" OnClick="btnNuevo_Click" />
                            </div>
                            <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center caja">
                                <asp:Button ID="btnGuardarPago" runat="server" Text="Guardar Cuota" CssClass="col-5" OnClick="btnGuardarPago_Click" />
                            </div>
                            <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center caja">
                                <asp:Button ID="btnPagoTotal" runat="server" Text="Guardar Pago Total" CssClass="col-5" OnClick="btnPagoTotal_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-7 caja">
                        <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                            <asp:Label ID="Label18" runat="server" Text="Crédito de la Institución" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div id="divScrollCreditos" onscroll="saveScrollPosCreditos();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdCreditosIns" runat="server" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se ha encontrado ningun registro..." OnRowCommand="grdCreditosIns_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Moneda" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMonedaGRDCREDINS" Text='<%# Eval("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Moneda">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripMonedaGRDCREDINS" Text='<%# Eval("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDCREDINS" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCreditoGRDCREDINS" Text='<%# Eval("FECHA_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad Solicitada">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadSolicitadaGRDCREDINS" Text='<%# Eval("CANT_SOLI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoCreditoGRDCREDINS" Text='<%# Eval("ESTADO_CRED") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaInteresGRDCREDINS" Text='<%# Eval("TASA_INTERES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="col-10">
                            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="3" Style="min-height: 350px; height: auto; overflow: hidden;"
                                Width="100%" CssClass="tabs flex flex-wrap col-10">
                                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="TABLA DE VARIABLE">
                                    <ContentTemplate>
                                        <div id="divScrollTablavariable" onscroll="saveScrollPosTablaVariable();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdTablaVariable" runat="server" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Orden">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOrdenGRDTABVAR" Text='<%# Eval("ORDENCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Capital">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapitalGRDTABVAR" Text='<%# Eval("CAPITALCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Final">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaIncialGRDTABVAR" Text='<%# Convert.ToDateTime(Eval("FECFINCAL")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Interes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInteresGRDTABVAR" Text='<%# Eval("INTERESCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Mora">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMoraGRDTABVAR" Text='<%# Eval("MORACAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Rubros">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRubrosGRDTABVAR" Text='<%# Eval("RUBROSCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                   <%-- <asp:TemplateField HeaderText="Rubro Ori.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRubroOriginalGRDTABVAR" Text='<%# Eval("rubro_original") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Inicial">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaInicialGRDTABVAR" Text='<%# Convert.ToDateTime(Eval("FECINICAL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Saldo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoGRDTABVAR" Text='<%# Eval("SALDOCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoGRDTABVAR" Text='<%# Eval("ESTADOCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>--%>

                                                    <asp:TemplateField HeaderText="Días Mora">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasMoraGRDTABVAR" Text='<%# Eval("DIASMORACAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Días Interes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasInteresGRDTABVAR" Text='<%# Eval("DIASINTCAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="TOTAL">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalGRDTABVAR" Text='<%# Eval("TOTAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </ContentTemplate>
                                </asp:TabPanel>

                                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CUOTAS CANCELADAS">
                                    <ContentTemplate>
                                        <div id="divScrollCuotas" onscroll="saveScrollPosCuotas();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdCuotasCanceladas" runat="server" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="# Pago">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroPagoGRDCAN" Text='<%# Eval("pago_numero") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaGRDCAN" Text='<%# Eval("fecha") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDCAN" Text='<%# Eval("valor") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Capital">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapitalGRDCAN" Text='<%# Eval("capital") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Interes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInteresGRDCAN" Text='<%# Eval("interes") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Rubros">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRubrosGRDCAN" Text='<%# Eval("rubros") %>' runat="server"></asp:Label>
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
                </div>
                <div style="display: none">
                    <asp:Label ID="lblNumRegGRDCRED" runat="server"></asp:Label>
                    <asp:Label ID="lblNumeroCredito" runat="server"></asp:Label>
                </div>
            </div>


            <!--MODALES-->
            <asp:Panel ID="pnlBusquedaInstitucion" runat="server" CssClass="modal">
                <div class="modal-container col-8">
                    <div class="modal-header">
                        <h2>Busqueda Institucion Financiera</h2>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div style="margin-top: 5px">
                            <asp:Panel ID="Panel3" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server">
                                <asp:GridView ID="grdBusquedaInstitucion" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBusquedaInstitucion_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodEmpresaGRDListaInst" Text='<%# Eval("CODIGO_EMPRESA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodInstGRDListaInst" Text='<%# Eval("INS_CODIGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nom. Institucion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomInstGRDListaInst" Text='<%# Eval("INS_NOMBRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Id." Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoIdInstGRDListaInst" Text='<%# Eval("INS_TIPO_IDENTIFICACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Id">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdInstGRDListaInst" Text='<%# Eval("INS_RUC") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Direccion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDirInstGRDListaInst" Text='<%# Eval("INS_DIRECCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Ciudad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCiudadInstGRDListaInst" Text='<%# Eval("INS_CIUDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Telefono">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTelInstGRDListaInst" Text='<%# Eval("INS_TELEFONO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Contacto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblContInstGRDListaInst" Text='<%# Eval("INS_CONTACTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Representante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRepInstGRDListaInst" Text='<%# Eval("INS_REPRESENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Id. Representante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdRepInstoGRDListaInst" Text='<%# Eval("INS_CIREPRESENTANTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo. Institucion" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoInstGRDListaInst" Text='<%# Eval("TIPO_ENTIDAD_FINANCIERA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRDListaInst" Text='<%# Eval("INS_ESTADO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                    </Columns>
                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                        <div class="col-10" style="display: none">
                            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
