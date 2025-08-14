<%@ Page Language="C#" Title="Autorización de Créditos Reprogramados" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredAutorizacionReprogramacion.aspx.cs" Inherits="Credito_CredAutorizacionReprogramacion" UICulture="es" Culture="es-MX" %>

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
            setScrollPosCreditos();
        }

        function saveScrollPostCreditos() {
            try {
                document.getElementById("<%=scrollPosCreditos.ClientID%>").value = document.getElementById("divCreditos").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosCreditos() {
            try {
                document.getElementById("divCreditos").scrollTop = document.getElementById("<%=scrollPosCreditos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //****************************************************

    </script>
    <input type="hidden" id="scrollPosCreditos" name="scrollPosCreditos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Autorización de Créditos Reprogramados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div id="divCreditos" onscroll="saveScrollPostCreditos();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                <asp:GridView ID="grdCreditosPendientes" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe facturas en tramite..."
                    AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCreditosPendientes_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSeleccionaPend" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:Label ID="lblCodigoSocioGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Socio">
                            <ItemTemplate>
                                <asp:Label ID="lblSocioGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Número de Crédito">
                            <ItemTemplate>
                                <asp:Label ID="lblNumeroCreditoGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Total Días Mora">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalDiasMoaGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_MORA") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Días Gracia Primera Cuota">
                            <ItemTemplate>
                                <asp:Label ID="lblDiasGraciaGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_GRACIA") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Peridos de Gracia">
                            <ItemTemplate>
                                <asp:Label ID="lblPeridosGraciaGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PERIODOS_GRACIA") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Diferimiento Adicional">
                            <ItemTemplate>
                                <asp:Label ID="lblDiferimientoAdiGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIFER_INT_ADIC") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nro. Cuotas Pendientes">
                            <ItemTemplate>
                                <asp:Label ID="lblNumCuotasPendientesGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUOTAS_PENDIENTES") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tiempo Adicional Reprogramación">
                            <ItemTemplate>
                                <asp:Label ID="lblTiempoAdicionalReproGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUOTAS_ADICIONALES_REPROG") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:TemplateField HeaderText="Valor Interes a Distribuir">
                            <ItemTemplate>
                                <asp:Label ID="lblValorInteresDistriGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_INT_DISTRIB") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <asp:TemplateField HeaderText="Cuotas a Distribuir" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblCuotasDistribuirGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUM_CUOTAS_DISTRIB") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tot.Int.Actual">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalIntActualGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_INT_DISTRIB") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nuevo.Int.1ra Cuota">
                            <ItemTemplate>
                                <asp:Label ID="lblNuevoIntPrimCuotaGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"INT_CALC_PRIM_CUOTA") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tot.Int.Distri.">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalIntDistribGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_INT_DISTRIB") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:Label ID="lblEstadoGRDCREDPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:ButtonField CommandName="selecc" Text="Ver Tabla" />
                    </Columns>
                </asp:GridView>
            </div>

            <div class="col-10 flex flex-just-center" style="margin-top:5px">
                <asp:Label ID="Label3" runat="server" Text="TABLA REPROGRAMADA" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div id="divTabla" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px; margin-top:5px">
                <asp:GridView ID="grdTablaReprogramada" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro...">
                    <Columns>
                        <asp:TemplateField HeaderText="Num. Crédito" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblNumeroCreditoGRDTABREP" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Cuota">
                            <ItemTemplate>
                                <asp:Label ID="lblCuotaGRDTABREP" Text='<%# Eval("cuota") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Fecha Ini." Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblFechaIncialGRDTABREP" Text='<%# Eval("fecha_inicial") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Fecha Pago." Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblFechapPagoGRDTABREP" Text='<%# Eval("fecha_pago") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Saldo Capital" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblSaldoCapitalGRDTABREP" Text='<%# Eval("saldo_capital") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Capital" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblCapitalGRDTABREP" Text='<%# Eval("capital") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Interes" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblInteresGRDTABREP" Text='<%# Eval("interes") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Días Int." Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblDiasInteresGRDTABREP" Text='<%# Eval("dias_int") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Mora" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblMoraGRDTABREP" Text='<%# Eval("mora") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Días Mora" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblDiasMoraGRDTABREP" Text='<%# Eval("dias_mora") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Rubros" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblRubrosGRDTABREP" Text='<%# Eval("rubros") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Gest.Cobro" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblGestionCobroGRDTABREP" Text='<%# Eval("gestion_cobro") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="TOTAL CUOTA" Visible="false">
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

            <div class="col-10" style="margin-top: 5px">
                <div class="col-10 flex flex-just-center">
                    <div class="col-5">
                        <asp:Label ID="Label2" runat="server" Text="Observaciones:"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                    <div class="col-2 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>

                    <div class="col-2 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10 bg-desire" OnClick="btnEliminar_Click" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>