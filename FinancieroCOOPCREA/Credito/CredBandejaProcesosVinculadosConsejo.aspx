<%@ Page Language="C#" Title="Bandeja operaciones vinculados consejo" EnableEventValidation="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredBandejaProcesosVinculadosConsejo.aspx.cs" Inherits="Credito_CredBandejaProcesosVinculadosConsejo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function Cancelari() {
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredVin();
            setScrollPosTarVin
        }

        function saveScrollPosCredVin() {
            try {
                document.getElementById("<%=scrollPosCredVin.ClientID%>").value = document.getElementById("divScrollCredVin").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredVin() {
            try {
                document.getElementById("divScrollCredVin").scrollTop = document.getElementById("<%=scrollPosCredVin.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosTarVin() {
            try {
                document.getElementById("<%=scrollPosTarVin.ClientID%>").value = document.getElementById("divScrollTarVin").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTarVin() {
            try {
                document.getElementById("divScrollTarVin").scrollTop = document.getElementById("<%=scrollPosTarVin.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosCredVin" name="scrollPosCredVin" value="0" runat="server" />
    <input type="hidden" id="scrollPosTarVin" name="scrollPosTarVin" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja operaciones vinculados consejo" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>
            <div>
                <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click1" style="display:none" Visible="false" EnableViewState="False" />
            </div>
            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CRÉDITOS VINCULADOS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div id="divScrollCredVin" onscroll="saveScrollPosCredVin();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCreditosVinculados" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito vinculados" OnRowCommand="grdCreditosVinculados_RowCommand">
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <RowStyle CssClass="fila" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Número Crédito">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroCreditoGRDVIN" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDVIN" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSocioGRDVIN" Text='<%# Bind ("nombres") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad Solicitado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadSolicitadaGRDVIN" Text='<%# Bind ("cant_soli") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDVIN" Text='<%# Eval ("obs_recomendacion_negocios") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRecomendacionesGRDVIN" Text='<%# Bind ("obs_recomendacion_gerente") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Recomendaciones">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRecomendacionesGRDCREDVIN" Enabled="false" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="cmbEstado" Enabled="false" runat="server" Width="125px">
                                                        <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                        <asp:ListItem Value="F">Aprobado</asp:ListItem>
                                                        <asp:ListItem Value="E">Negado</asp:ListItem>
                                                        <asp:ListItem Value="R">Devolución</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaGRDTARVIN" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDTARVIN_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" CssClass="col-10" />
                                        <asp:Label ID="lblSecuencia" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimir" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TARJETAS VINCULADOS">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div style="display: none">
                                    <asp:Label ID="lblURL" runat="server"></asp:Label>
                                    <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                    <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                                </div>
                                <div id="divScrollTarVin" onscroll="saveScrollPosTarVin();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdTarjetasVinculadas" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe tarjetas vinculadas" OnRowCommand="grdTarjetasVinculadas_RowCommand">
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <RowStyle CssClass="fila" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Número Solicitud">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroSolicitudGRDTARVIN" Text='<%# Bind ("numero_solicitud") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDTARVIN" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSocioGRDTARVIN" Text='<%# Bind ("nombres") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSocioIdentificacionGRDTARVIN" Text='<%# Bind ("numero_identificacion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cupo Solicitado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCupoSolicitadoGRDTARVIN" Text='<%# Bind ("cupo_solicitado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cupo Aprobado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCupoAprobadoGRDTARVIN" Text='<%# Eval ("cupo_aprobado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoEstadoGRDTARVIN" Visible="false" Text='<%# Eval ("estado_bandeja") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblDescripcionEstadoGRDTARVIN" Text='<%# Eval ("descripcion_estado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDTARVIN" Text='<%# Bind ("OBSERVACION") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                            <asp:TemplateField HeaderText="Recomendaciones" Visible="false">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRecomendacionesGRDTC" Enabled="true" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado" Visible="false">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="cmbEstadoGRDTC" Enabled="true" runat="server" Width="125px">
                                                        <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                        <asp:ListItem Value="F">Aprobado</asp:ListItem>
                                                        <asp:ListItem Value="E">Negado</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--<asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaGRDTC" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDTC_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>

                                            <asp:ButtonField CommandName="procesar" Text="Procesar">
                                                <ItemStyle Width="60px" CssClass="txt-small" />
                                            </asp:ButtonField>

                                            <asp:ButtonField Visible="false" CommandName="seleccionar" Text="Seleccionar">
                                                <ItemStyle Width="60px" CssClass="txt-small" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2 caja" style="display:none">
                                        <asp:Button ID="btnGuardarVinTarjetas" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarVinTarjetas_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnImprimirVinTarjetas" runat="server" Text="Imprimir" OnClick="btnImprimirVinTarjetas_Click" CssClass="col-10" />
                                        <asp:Label ID="lblSecuenciaVinTC" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimirVinTarjetas"/>
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:LinkButton ID="LinkButtonConozca" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderConozca" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC"
                PopupControlID="pnlConozca" TargetControlID="LinkButtonConozca">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <div id="pnlConozca" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
