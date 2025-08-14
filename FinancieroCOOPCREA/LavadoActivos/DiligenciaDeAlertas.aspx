<%@ Page Language="C#" Title="Diligencia de Alertas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DiligenciaDeAlertas.aspx.cs" Inherits="LavadoActivos_DiligenciaDeAlertas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            setScrollPosBuscaAlertas();
            setScrollPosBuscaAlertasDili();
        }

        //************************************************************************************
        function saveScrollPosBuscaAlertas() {
            try {
                document.getElementById("<%=scrollPosBuscaAlertas.ClientID%>").value = document.getElementById("divBuscaAlertas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBuscaAlertas() {
            try {
                document.getElementById("divBuscaAlertas").scrollTop = document.getElementById("<%=scrollPosBuscaAlertas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************

        //************************************************************************************
        function saveScrollPosBuscaAlertasDili() {
            try {
                document.getElementById("<%=scrollPosBuscaAlertasDili.ClientID%>").value = document.getElementById("divBuscaAlertasDili").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBuscaAlertasDili() {
            try {
                document.getElementById("divBuscaAlertasDili").scrollTop = document.getElementById("<%=scrollPosBuscaAlertasDili.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosBuscaAlertas" name="scrollPosBuscaAlertas" value="0" runat="server" />
    <input type="hidden" id="scrollPosBuscaAlertasDili" name="scrollPosBuscaAlertasDili" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DILIGENCIA DE ALERTAS">
                    <ContentTemplate>
                        <div class="col-10 caja flex flex-just-center">
                            <div class="col-5 flex flex-wrap">
                                <div class="col-3">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btBuscarAlertas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btBuscarAlertas_Click" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardarDiligencias" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarDiligencias_Click" />
                                </div>
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="divBuscaAlertas" onscroll="saveScrollPosBuscaAlertas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 340px">
                                <asp:GridView ID="grdBuscaAlertas" CssClass="table" Width="100%" AutoGenerateColumns="false" EmptyDataText="No se ha encontrado ningun registro..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Alerta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroAlertaGRDBUSALERTA" Text='<%# Eval("NUMERO_ALERTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Persona" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTipoPersonaGRDBUSALERTA" Text='<%# Eval("CODIGO_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDesTipoPersonaGRDBUSALERTA" Text='<%# Eval("DESC_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroIdGRDBUSALERTA" Text='<%# Eval("NUMERO_ID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombres" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigosSocioGRDBUSALERTA" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreSocioGRDBUSALERTA" Text='<%# Eval("NOMBRES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Alerta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoAlertaGRDBUSALERTA" Text='<%# Eval("CODIGO_ALERTA") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionAlertaGRDBUSALERTA" Text='<%# Eval("DESC_ALERTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDBUSALERTA" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDBUSALERTA" Text='<%# Eval("FECHA_SISTEMA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Diligencia" Visible="true">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDiligenciaGRDBUSALERTA" Enabled="false" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaGRDBUSALERTA" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDBUSALERTA_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="ALERTAS DILIGENCIADAS">
                    <ContentTemplate>
                        <div class="col-10 caja flex flex-just-center">
                            <div class="col-5 flex flex-wrap">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" Text="Fecha Diligencia Inicial"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaIniDiligencia" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaIniDiligencia" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniDiligencia" />
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="Fecha Diligencia Final"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinDiligencia" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaFinDiligencia" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton4" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton4" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinDiligencia" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnBuscaAlertas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscaAlertas_Click" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                                </div>
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="divBuscaAlertasDili" onscroll="saveScrollPosBuscaAlertasDili();" class="col-10 tablaFija" style="overflow-y: scroll; height: 340px">
                                <asp:GridView ID="grdAlertasDiligenciadas" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado ningun registro..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="false" runat="server" OnRowCommand="grdAlertasDiligenciadas_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Alerta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroAlertaGRDBUSALERTADI" Text='<%# Eval("NUMERO_ALERTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Persona" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTipoPersonaGRDBUSALERTADI" Text='<%# Eval("CODIGO_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDesTipoPersonaGRDBUSALERTADI" Text='<%# Eval("DESC_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroIdGRDBUSALERTA" Text='<%# Eval("NUMERO_ID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombres" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigosSocioGRDBUSALERTADI" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreSocioGRDBUSALERTADI" Text='<%# Eval("NOMBRES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Alerta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoAlertaGRDBUSALERTADI" Text='<%# Eval("CODIGO_ALERTA") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionAlertaGRDBUSALERTADI" Text='<%# Eval("DESC_ALERTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDBUSALERTADI" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDBUSALERTADI" Text='<%# Eval("FECHA_SISTEMA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Dili." Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaDiligenciaGRDBUSALERTADI" Text='<%# Eval("FECHA_DILIGENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Obs.Diligencia" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObsDiligenciaGRDBUSALERTADI" Text='<%# Eval("OBSERVAC_DILIGENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" ShowHeader="False" HeaderStyle-HorizontalAlign="Left" Visible="true">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDigit" runat="server" CommandName="Digit" Text="Digitalizacion"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LA DOCUMENTOLOGIA-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
