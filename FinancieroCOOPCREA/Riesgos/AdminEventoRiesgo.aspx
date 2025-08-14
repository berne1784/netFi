<%@ Page Language="C#" Title="Admin. Evento Riesgo" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdminEventoRiesgo.aspx.cs" Inherits="Riesgos_AdminEventoRiesgo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script type="text/javascript">
        function cancelPC() {
            window.parent.document.getElementById('btnCancelPRECANCRED').click();
        }

        function CalculoPerdidaEstResult() {
            var sNum1 = document.getElementById('<%=txtInteresesGanados.ClientID %>').value;
            var sNum2 = document.getElementById('<%=txtNumeroCredito.ClientID %>').value;

            if (sNum1.length != 0 && sNum2.length != 0) {
                __doPostBack("<%= btnCalculoPerdidaEstResulado.UniqueID %>", "");
            }
        }

        function CalculoAfecPatrimonio() {
            var sNum1 = document.getElementById('<%=txtValorPatrimonio.ClientID %>').value;
            var sNum2 = document.getElementById('<%=txtNumCreditosPromedios.ClientID %>').value;

            if (sNum1.length != 0 && sNum2.length != 0) {
                __doPostBack("<%= btnCalculoAfecPatrimonio.UniqueID %>", "");
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRiesgos();
            setScrollPosListaRiesgos();
        }

        //************************************************************************************
        function saveScrollPosRiesgos() {
            try {
                document.getElementById("<%=scrollPosRiesgos.ClientID%>").value = document.getElementById("divRiesgos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRiesgos() {
            try {
                document.getElementById("divRiesgos").scrollTop = document.getElementById("<%=scrollPosRiesgos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************


        //************************************************************************************
        function saveScrollPosListaRiesgos() {
            try {
                document.getElementById("<%=scrollPosListaRiesgos.ClientID%>").value = document.getElementById("divListaRiesgos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaRiesgos() {
            try {
                document.getElementById("divListaRiesgos").scrollTop = document.getElementById("<%=scrollPosListaRiesgos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosRiesgos" name="scrollPosRiesgos" value="0" runat="server" />
    <input type="hidden" id="scrollPosListaRiesgos" name="scrollPosListaRiesgos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="600px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="ADMINISTRACIÓN EVENTOS DE RIESGO">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-3 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label3" runat="server" Text="Fecha Inicial:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtFechaIncial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaIncial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaIncial_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIncial" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label4" runat="server" Text="Fecha Final:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscar_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label7" runat="server" Text="Intereses Ganados"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtInteresesGanados" OnBlur="CalculoPerdidaEstResult();" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtInteresesGanados"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtInteresesGanados">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:Button ID="btnCalculoPerdidaEstResulado" runat="server" Text="Button" Style="display: none" OnClick="btnCalculoPerdidaEstResulado_Click" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label8" runat="server" Text="Número Crédito:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumeroCredito" OnBlur="CalculoPerdidaEstResult();" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtNumeroCredito"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNumeroCredito">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label9" runat="server" Text="Valor Patrimonio"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorPatrimonio" OnBlur="CalculoAfecPatrimonio();" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtValorPatrimonio"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorPatrimonio">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:Button ID="btnCalculoAfecPatrimonio" runat="server" Text="Button" Style="display: none" OnClick="btnCalculoAfecPatrimonio_Click" />
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label10" runat="server" Text="# Creditos Promedio"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumCreditosPromedios" OnBlur="CalculoAfecPatrimonio();" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtNumCreditosPromedios"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNumCreditosPromedios">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-8">
                                            <asp:Label ID="Label11" runat="server" Text="Estimación de peridida con afectación al patrimonio"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="lblEstimacionPerdida" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-8">
                                            <asp:Label ID="Label12" runat="server" Text="Estimación de perdidad con afectación al estado de resultados"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="lblAfectacionPerdidaEstResult" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-4 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                    <div class="col-4">
                                        <label class="txt-medium">Num. Evento Riesgo:</label>
                                    </div>
                                    <div class="col-6">
                                        <asp:Label ID="lblNumEventoRiesgo" CssClass="txt-medium" runat="server" Style="color: dodgerblue; font-weight: bold;"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                    <div class="col-4">
                                        <asp:Label ID="Label1" runat="server" Text="Fecha:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtFechaEve" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaEve" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaEve" />
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                    <div class="col-5">
                                        <label class="txt-small">Tipo de Control</label>
                                        <br />
                                        <asp:DropDownList ID="ddlTipoControl" runat="server" CssClass="col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoControl_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="Label14" runat="server" Text="Descripción"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDescripTipoControl" runat="server" CssClass="col-10" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                    <div class="col-5">
                                        <label class="txt-small">Documento de Control</label>
                                        <br />
                                        <asp:DropDownList ID="ddlDocControl" runat="server" CssClass="col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlDocControl_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="Label15" runat="server" Text="Descripción"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDescripDocuControl" runat="server" CssClass="col-10" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                    <div class="col-5">
                                        <label class="txt-small">Frecuencia</label>
                                        <br />
                                        <asp:DropDownList ID="ddlFrecuencia" runat="server" CssClass="col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlFrecuencia_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="Label16" runat="server" Text="Descripción"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDescripFrecuencia" runat="server" CssClass="col-10" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>

                                <div id="divAnexoControl" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5">
                                        <asp:Label ID="Label6" runat="server" Text="Anexos de Control:"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlAnexoControl" AutoPostBack="true" OnSelectedIndexChanged="ddlAnexoControl_SelectedIndexChanged" CssClass="col-9" runat="server"></asp:DropDownList>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="Label17" runat="server" Text="Descripción"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDescripAnexoControl" runat="server" CssClass="col-10" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                    <div class="col-4">
                                        <label class="txt-small bold" style="color: dodgerblue;">Riesgo de Control</label>
                                    </div>
                                    <div class="col-6">
                                        <asp:DropDownList ID="ddlRiesgoControl" Enabled="false" CssClass="col-9" runat="server" Style="color: dodgerblue; font-weight: bold;" OnSelectedIndexChanged="ddlRiesgoControl_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-3 caja">
                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px;">
                                    <label class="txt-small bold" style="color: dodgerblue;">Calificación Riesgo Control</label>
                                    <div>
                                        <asp:TextBox ID="txtValRiesgoControl" Enabled="false" Style="color: dodgerblue; font-weight: bold; max-width: 100px;" runat="server"></asp:TextBox>
                                        <asp:TextBox ID="txtPorcCalculo" Style="color: dodgerblue; font-weight: bold; max-width: 100px; display: none;" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px; display: none">
                                    <label class="txt-small">Efectividad Tipo Control</label>
                                    <div>
                                        <asp:TextBox ID="txtEfectividadTipoControl" Enabled="false" Style="color: dodgerblue; font-weight: bold; max-width: 100px;" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin-bottom: 5px;">
                                    <label class="txt-small">Riesgo Residual</label>
                                    <div>
                                        <asp:TextBox ID="txtRiesgoResidual" Style="color: dodgerblue; font-weight: bold; max-width: 100px;" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlRiesgoResidual" Enabled="false" runat="server" OnSelectedIndexChanged="ddlRiesgoResidual_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divEstrategiaImplementar" runat="server" class="col-10 caja flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Label ID="lblPlanAccionTexto" runat="server" Font-Bold="true" ForeColor="#800000" CssClass="txt-medium" Font-Italic="true"></asp:Label>
                                        <asp:Label ID="lblPlanAccionSN" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-3">
                                        <asp:Label ID="Label13" runat="server" Text="Estrategia a Implementar:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlEstrategiaImpletar" CssClass="col-9" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGuardar" CssClass="col-10" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja flex flex-wrap" style="margin-top: 5px">
                            <div id="divRiesgos" onscroll="saveScrollPosRiesgos();" class="col-10 tablaFija" style="overflow-y: scroll; max-height: 200px">
                                <asp:GridView ID="grdRiesgos" AutoGenerateColumns="false" Width="100%"
                                    CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No se han encontrado registros..." OnRowCommand="grdRiesgos_RowCommand" runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroRiesgoGRDRIES" Text='<%# Eval("NUMERO_RIESGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRiesgoGRDRIES" Text='<%# Convert.ToDateTime(Eval("FECHA_RIESGO")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 1--%>
                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo1CodGRDRIES" Text='<%# Eval("nivel1_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 1 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo1DescripGRDRIES" Text='<%# Eval("nivel1_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo2CodGRDRIES" Text='<%# Eval("nivel1_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 2 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo2DescripGRDRIES" Text='<%# Eval("nivel1_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo3CodGRDRIES" Text='<%# Eval("nivel1_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 3 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo3DescripGRDRIES" Text='<%# Eval("nivel1_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo4CodGRDRIES" Text='<%# Eval("nivel1_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 4 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo4DescripGRDRIES" Text='<%# Eval("nivel1_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo5CodGRDRIES" Text='<%# Eval("nivel1_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo5DescripGRDRIES" Text='<%# Eval("nivel1_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 2--%>
                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo1CodGRDRIES" Text='<%# Eval("nivel2_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 1 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo1DescripGRDRIES" Text='<%# Eval("nivel2_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo2CodGRDRIES" Text='<%# Eval("nivel2_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 2 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo2DescripGRDRIES" Text='<%# Eval("nivel2_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo3CodGRDRIES" Text='<%# Eval("nivel2_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 3 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo3DescripGRDRIES" Text='<%# Eval("nivel2_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo4CodGRDRIES" Text='<%# Eval("nivel2_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 4 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo4DescripGRDRIES" Text='<%# Eval("nivel2_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo5CodGRDRIES" Text='<%# Eval("nivel2_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo5DescripGRDRIES" Text='<%# Eval("nivel2_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 3--%>
                                        <asp:TemplateField HeaderText="" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo1CodGRDRIES" Text='<%# Eval("nivel3_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Riesgo" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo1DescripGRDRIES" Text='<%# Eval("nivel3_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo2CodGRDRIES" Text='<%# Eval("nivel3_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 2 N3" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo2DescripGRDRIES" Text='<%# Eval("nivel3_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo3CodGRDRIES" Text='<%# Eval("nivel3_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 3 N3" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo3DescripGRDRIES" Text='<%# Eval("nivel3_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo4CodGRDRIES" Text='<%# Eval("nivel3_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 4 N3" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo4DescripGRDRIES" Text='<%# Eval("nivel3_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo5CodGRDRIES" Text='<%# Eval("nivel3_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N3" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo5DescripGRDRIES" Text='<%# Eval("nivel3_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 4--%>
                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo1CodGRDRIES" Text='<%# Eval("nivel4_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 1 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo1DescripGRDRIES" Text='<%# Eval("nivel4_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo2CodGRDRIES" Text='<%# Eval("nivel4_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 2 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo2DescripGRDRIES" Text='<%# Eval("nivel4_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo3CodGRDRIES" Text='<%# Eval("nivel4_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 3 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo3DescripGRDRIES" Text='<%# Eval("nivel4_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo4CodGRDRIES" Text='<%# Eval("nivel4_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 4 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo4DescripGRDRIES" Text='<%# Eval("nivel4_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo5CodGRDRIES" Text='<%# Eval("nivel4_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo5DescripGRDRIES" Text='<%# Eval("nivel4_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valoración Act.Seg.Info." Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValoracionActSegInfoGRDRIES" Text='<%# Eval("valora_activo_seg_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Vulnerabilidad" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVulnerabilidadGRDRIES" Text='<%# Eval("vulnerab_seg_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Amenaza" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmenazaGRDRIES" Text='<%# Eval("amenaza_seg_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Confidencialidad" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConfidencialidadGRDRIES" Text='<%# Eval("cali_confiden_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Integridad" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIntegridadGRDRIES" Text='<%# Eval("cali_integridad_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dsiponibilidad" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDisponibilidadGRDRIES" Text='<%# Eval("cali_disponib_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoImpactoInfoGRDRIES" Text='<%# Eval("codigo_impacto_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción Impacto" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionImpactoInfoGRDRIES" Text='<%# Eval("desc_impacto_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Evento Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEventoRiesgoGRDRIES" Text='<%# Eval("EVENTO_RIESGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Posible Causa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPosibleCausaProGRDRIES" Text='<%# Eval("POSIBLE_CAUSA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Consecuencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConsecuenciaGRDRIES" Text='<%# Eval("CONSECUENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Probabilidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProbabilidadGRDRIES" Text='<%# Eval("CODIGO_PROBABILIDAD") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionProbabilidadGRDRIES" Text='<%# Eval("DESCRIP_PROBABILIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Impacto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoImpactoGRDRIES" Text='<%# Eval("CODIGO_IMPACTO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionImpactoGRDRIES" Text='<%# Eval("DESCRIP_IMPACTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Riesgo Inherente">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRiesgoInherenteGRDRIES" Text='<%# Eval("CODIGO_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripRiesgoInherenteGRDRIES" Text='<%# Eval("DESCRIP_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRDRIES" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Riesgo Inherente" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRiesgoInherenteGRDRIES" Text='<%# Eval("riesgo_inherente") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Sub.Ori">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSubOriGRDRIES" Text='<%# Eval("codigo_sub_ori_r") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="O/R">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOportunidadRiesgoCodGRDRIES" Visible="false" Text='<%# Eval("oport_o_riesgo")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblOportunidadRiesgoDesGRDRIES" Text='<%# Eval("oport_o_riesgo").Equals("R")?"Riesgo" : "Oportunidad" %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Oportunidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOportunidadMejoraGRDRIES" Text='<%# Eval("oportunidad_mejora") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar_riesgo" Text="Selecionar">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Label ID="lblNumRegistroGRD" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblCodigoCombo1N3" runat="server" Visible="false"></asp:Label>

                                <asp:Label ID="lblCodigoProbabilidad" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblCodigoImpacto" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="LISTA ADMIN. DE EVENTOS DE RIESGOS">
                    <ContentTemplate>
                        <div class="col-10 caja flex flex-wrap">
                            <div class="col-1">
                                <asp:Label ID="Label2" runat="server" Text="Fecha Incial:"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:TextBox ID="txtFechaInicialBusca" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaInicialBusca" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="ImageButton4" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton4" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicialBusca" />
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label5" runat="server" Text="Fecha Final:"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:TextBox ID="txtFechaFinalBusca" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender5" runat="server" TargetControlID="txtFechaFinalBusca" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="ImageButton5" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImageButton5" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalBusca" />
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscarAdminEvento" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarAdminEvento_Click" />
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="divListaRiesgos" onscroll="saveScrollPosListaRiesgos();" class="col-10 tablaFija" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdListaRiesgos" AutoGenerateColumns="false" Width="100%"
                                    CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No se han encontrado registros..." runat="server">
                                    <Columns>

                                        <asp:TemplateField HeaderText="# de Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroRiesgoGRDRIES" Text='<%# Eval("NUMERO_RIESGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha de Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRiesgoGRDRIES" Text='<%# Convert.ToDateTime(Eval("FECHA_RIESGO")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Evento Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEventoRiesgoGRDRIES" Text='<%# Eval("EVENTO_RIESGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Posible Causa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPosibleCausaProGRDRIES" Text='<%# Eval("POSIBLE_CAUSA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 1--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo1CodGRDRIES" Text='<%# Eval("nivel1_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proceso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo1DescripGRDRIES" Text='<%# Eval("nivel1_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo2CodGRDRIES" Text='<%# Eval("nivel1_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proc. Nivel 1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo2DescripGRDRIES" Text='<%# Eval("nivel1_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo3CodGRDRIES" Text='<%# Eval("nivel1_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proc. Nivel 2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo3DescripGRDRIES" Text='<%# Eval("nivel1_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo4CodGRDRIES" Text='<%# Eval("nivel1_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proc. Nivel 3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo4DescripGRDRIES" Text='<%# Eval("nivel1_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo5CodGRDRIES" Text='<%# Eval("nivel1_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo5DescripGRDRIES" Text='<%# Eval("nivel1_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 2--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo1CodGRDRIES" Text='<%# Eval("nivel2_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Etapa Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo1DescripGRDRIES" Text='<%# Eval("nivel2_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo2CodGRDRIES" Text='<%# Eval("nivel2_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ER. Nivel 1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo2DescripGRDRIES" Text='<%# Eval("nivel2_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo3CodGRDRIES" Text='<%# Eval("nivel2_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ER. Nivel 2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo3DescripGRDRIES" Text='<%# Eval("nivel2_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo4CodGRDRIES" Text='<%# Eval("nivel2_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ER. Nivel 3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo4DescripGRDRIES" Text='<%# Eval("nivel2_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo5CodGRDRIES" Text='<%# Eval("nivel2_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo5DescripGRDRIES" Text='<%# Eval("nivel2_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 3--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo1CodGRDRIES" Text='<%# Eval("nivel3_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo1DescripGRDRIES" Text='<%# Eval("nivel3_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo2CodGRDRIES" Text='<%# Eval("nivel3_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TR. Nivel. 1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo2DescripGRDRIES" Text='<%# Eval("nivel3_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo3CodGRDRIES" Text='<%# Eval("nivel3_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TR. Nivel. 2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo3DescripGRDRIES" Text='<%# Eval("nivel3_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo4CodGRDRIES" Text='<%# Eval("nivel3_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TR. Nivel. 3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo4DescripGRDRIES" Text='<%# Eval("nivel3_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--FIN NIVEL 3--%>

                                        <asp:TemplateField HeaderText="Activo de Información">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValoracionActSegInfoGRDRIES" Text='<%# Eval("valora_activo_seg_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Vulnerabilidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVulnerabilidadGRDRIES" Text='<%# Eval("vulnerab_seg_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Amenaza">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmenazaGRDRIES" Text='<%# Eval("amenaza_seg_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Confidencialidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConfidencialidadGRDRIES" Text='<%# Eval("cali_confiden_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Integridad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIntegridadGRDRIES" Text='<%# Eval("cali_integridad_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Disponibilidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDisponibilidadGRDRIES" Text='<%# Eval("cali_disponib_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoImpactoInfoGRDRIES" Text='<%# Eval("codigo_impacto_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Impacto de Activo de Información">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionImpactoInfoGRDRIES" Text='<%# Eval("desc_impacto_info") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Probabilidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProbabilidadGRDRIES" Text='<%# Eval("CODIGO_PROBABILIDAD") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionProbabilidadGRDRIES" Text='<%# Eval("DESCRIP_PROBABILIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Impacto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoImpactoGRDRIES" Text='<%# Eval("CODIGO_IMPACTO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionImpactoGRDRIES" Text='<%# Eval("DESCRIP_IMPACTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Riesgo Inherente">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRiesgoInherenteGRDRIES" Text='<%# Eval("CODIGO_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripRiesgoInherenteGRDRIES" Text='<%# Eval("DESCRIP_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Definición del Evento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOportunidadRiesgoCodGRDRIES" Visible="false" Text='<%# Eval("oport_o_riesgo")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblOportunidadRiesgoDesGRDRIES" Text='<%# Eval("oport_o_riesgo").Equals("R")?"Riesgo" : "Oportunidad" %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Oportunidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOportunidadMejoraGRDRIES" Text='<%# Eval("oportunidad_mejora") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estimación de Perdida con afectación a los Resulados">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoResultadosGRDLISRIES" Text='<%# Eval("estima_perd_afecta_er")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estimación de Perdida con Afectacion alPatrimonio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstimPerdAfectaPatriGRDLISRIES" Text='<%# Eval("estima_perd_afeta_patri")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoTipoControlGRDLISRIES" Text='<%# Eval("codigo_tipo_control")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDecripcionTipoControlGRDLISRIES" Text='<%# Eval("decripcion_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip.Tipo Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionTipoControlGRDLISRIES" Text='<%# Eval("descrip_tipo_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Docu.Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoDocuControlGRDLISRIES" Text='<%# Eval("codigo_docu_control")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDecripcionDocuControlGRDLISRIES" Text='<%# Eval("descripcion_docu_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip.Doc.Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionDocControlGRDLISRIES" Text='<%# Eval("descrip_doc_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Frecuencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoFrecuenciaGRDLISRIES" Text='<%# Eval("codigo_frecuencia")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDecripcionFrecuenciaGRDLISRIES" Text='<%# Eval("descripcion_frecuencia")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip.Frecuencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionFrecuenciaGRDLISRIES" Text='<%# Eval("descrip_frecuencia")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoAnexosControlGRDLISRIES" Text='<%# Eval("cod_anex_cont_seg_info")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Anexos de Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionAnexosControlGRDLISRIES" Text='<%# Eval("descripcion_anexo_con")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip. Anexo Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionAnexoControlGRDLISRIES" Text='<%# Eval("descrip_anexo_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Riesgo Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRiesgoControlGRDLISRIES" Text='<%# Eval("codigo_riesgo_control")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDecripcionRiesgoControlGRDLISRIES" Text='<%# Eval("descripcion_riesgo_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Val.Ries.Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorRiesgoControlGRDLISRIES" Text='<%# Eval("valor_riesgo_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Riesgo.Resi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRiesgoResidualGRDLISRIES" Text='<%# Eval("codigo_riesgo_residual")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescriopcionRiesgoResidualGRDLISTRIE" Text='<%# Eval("descripcion_riesgo_residual")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Req.Plan Acción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequierePlanAccionGRDLISRIES" Text='<%# Eval("requiere_plan_accion")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoEstrategaImpGRDLISRIES" Text='<%# Eval("codigo_estra_imp")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip. Estrategia Impl.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionEstrategaImpGRDLISRIES" Text='<%# Eval("descrip_estrategia_imp")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%--DESDE AQUI SE ACULTA--%>
                                        <asp:TemplateField HeaderText="Consecuencia" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConsecuenciaGRDRIES" Text='<%# Eval("CONSECUENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo5CodGRDRIES" Text='<%# Eval("nivel3_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N3" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo5DescripGRDRIES" Text='<%# Eval("nivel3_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--NIVEL 4--%>
                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo1CodGRDRIES" Text='<%# Eval("nivel4_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 1 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo1DescripGRDRIES" Text='<%# Eval("nivel4_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo2CodGRDRIES" Text='<%# Eval("nivel4_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 2 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo2DescripGRDRIES" Text='<%# Eval("nivel4_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo3CodGRDRIES" Text='<%# Eval("nivel4_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 3 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo3DescripGRDRIES" Text='<%# Eval("nivel4_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo4CodGRDRIES" Text='<%# Eval("nivel4_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 4 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo4DescripGRDRIES" Text='<%# Eval("nivel4_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo5CodGRDRIES" Text='<%# Eval("nivel4_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N4" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel4Combo5DescripGRDRIES" Text='<%# Eval("nivel4_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Riesgo Inherente" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRiesgoInherenteGRDRIES" Text='<%# Eval("riesgo_inherente") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Sub.Ori" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSubOriGRDRIES" Text='<%# Eval("codigo_sub_ori_r") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--DESDE AQUI--%>
                                        <asp:TemplateField HeaderText="Interes Ganado" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteresGanadoGRDLISRIES" Text='<%# Eval("interes_ganado")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Créditos" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroCreditosGRDLISRIES" Text='<%# Eval("numero_creditos")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor Patrimonio" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorPatrimonioGRDLISRIES" Text='<%# Eval("valor_patrimonio")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Cred.Promedio" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroCredPromedioGRDLISRIES" Text='<%# Eval("num_cred_promedio")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%--<asp:TemplateField HeaderText="Tipo de Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoTipRiesgoProGRDLISRIES" Text='<%# Eval("CODIGO_TIPO_R") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreTipRiesgoProGRDLISRIES" Text='<%# Eval("DESCRIP_TIPO_RIESGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Origen de Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoOriRiesgoProGRDLISRIES" Text='<%# Eval("CODIGO_ORIGEN_R") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreOriRiesgoProGRDLISRIES" Text='<%# Eval("DESCRIP_ORIGEN_RIESGO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Riesgo Inherente">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRiesgoInherenteGRDLISRIES" Text='<%# Eval("CODIGO_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripRiesgoInherenteGRDLISRIES" Text='<%# Eval("DESCRIP_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="V.Riesgo Inh.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRiesgoInherenteGRDLISRIES" Text='<%# Eval("RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRiesgoGRDLISRIES" Text='<%# Convert.ToDateTime(Eval("FECHA_RIESGO")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        
                                        <asp:TemplateField HeaderText="Efec.Tipo Control">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEfecTIpoControlControlGRDLISRIES" Text='<%# Eval("efectividad_tipo_control")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="% Calculo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPorcentaleCalculoGRDLISRIES" Text='<%# Eval("porcentaje_calculo")%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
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
