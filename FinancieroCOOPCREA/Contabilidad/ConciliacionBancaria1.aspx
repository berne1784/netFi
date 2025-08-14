<%@ Page Language="C#" Title="Conciliación Bancaria" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ConciliacionBancaria.aspx.cs" Inherits="Contabilidad_ConciliacionBancaria" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoCuenta.ClientID %>').value = window.parent.document.getElementById('hdI').value;
            __doPostBack("<%= txtCodigoCuenta.UniqueID %>", "");
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtNumeroConciliacion.ClientID %>').value = window.parent.document.getElementById('HiddenBP1').value;
            __doPostBack("<%= txtNumeroConciliacion.UniqueID %>", "");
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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
                document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="CONCILIACIÓN BANCARIA" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="# Conciliación"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNumeroConciliacion" runat="server" AutoPostBack="True" OnTextChanged="txtNumeroConciliacion_TextChanged" CssClass="col-4" Enabled="False"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label17" runat="server" Text="Fecha Conciliación:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblFechaConciliacion" runat="server" Font-Size="10pt"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label16" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtObservaciones" runat="server" Height="65px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Incial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaI" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaI" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFechaI"></asp:CalendarExtender>
                            <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaF" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaF" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:CalendarExtender ID="txtFechaF_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFechaF"></asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Código Cuenta: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodigoCuenta" CssClass="col-5" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoCuenta_TextChanged"></asp:TextBox>
                            <asp:Button ID="btnCuentas" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnCuentas_Click" />
                            <input id="hdI" type="hidden" />
                            <br />
                            <asp:Label ID="lblNombreCuenta" runat="server" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Saldo Incial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblSaldoIncial" runat="server" Font-Size="10pt" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Button ID="btnGenerar" runat="server" Text="GENERAR" CssClass="col-10" OnClick="btnGenerar_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Saldo Final Estado Cuenta: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtSaldoFinalAntEstCuenta" runat="server" CssClass="col-7 txt-align-right">0.00</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Total Cheques Mes Ant. NO Cobrados: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtTotChequesMesAntNoCo" runat="server" CssClass="col-7 txt-align-right" ReadOnly="True">0.00</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Total Dep Mes Ant. NO Registrados: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtTotDepMesAntNoRegis" runat="server" CssClass="col-7 txt-align-right" ReadOnly="True">0.00</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Button ID="btnCalcular" runat="server" Text="CALCULAR" CssClass="col-10" OnClick="btnCalcular_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div class="col-10">
                        <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="1" Height="400px" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DETALLE CONCILIACIÓN">
                                <ContentTemplate>
                                    <div id="divScroll" onscroll="saveScrollPos();" style="height: 300px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                        <asp:GridView ID="grdConciliacionBancaria" runat="server" CssClass="table" Width="100%" AutoGenerateColumns="False" 
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRDCONBANC" Text='<%# Convert.ToDateTime(Eval("com_fecha")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Comprobante">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroComprobanteGRDCONBANC" Text='<%# Eval("com_numero") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Beneficiario">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBeneficiarioGRDCONBANC" Text='<%# Eval("com_beneficiario") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Concepto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConceptoGRDCONBANC" Text='<%# Eval("com_concepto") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cheques">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblChequesGRDCONBANC" Text='<%# Eval("com_cheque") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Débito">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDebitoGRDCONBANC" Text='<%# Eval("debito") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Crédito">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCreditoGRDCONBANC" Text='<%# Eval("credito") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoGRDCONBANC" Text='<%# Eval("saldo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="R">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" Checked='<%# Eval("R").Equals("S") ? true : false %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INGRESO DE CHEQUES Y DEPÓSITOS ANT.">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-3 caja">
                                            <div class="col-10">
                                                <asp:Label ID="Label18" runat="server" Text="Fecha"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaIngre" runat="server" CssClass="col-4"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIngre" Mask="99/99/9999" MaskType="Date"
                                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" BehaviorID="_content_MaskedEditExtender2" Century="2000" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" />
                                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaIngre" BehaviorID="_content_CalendarExtender1"></asp:CalendarExtender>
                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </div>

                                            <div class="col-10" style="margin-top:5px">
                                                <asp:Label ID="Label19" runat="server" Text="Comprobante"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtComprobanteIngre" runat="server" CssClass="col-10"></asp:TextBox>
                                            </div>

                                            <div class="col-10" style="margin-top:5px">
                                                <asp:Label ID="Label20" runat="server" Text="Beneficiario"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtBeneficiarioIngre" runat="server" CssClass="col-10"></asp:TextBox>
                                            </div>

                                            <div class="col-10" style="margin-top:5px">
                                                <asp:Label ID="Label21" runat="server" Text="Concepto"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtConceptoIngre" runat="server" CssClass="col-10"></asp:TextBox>
                                            </div>

                                            <div class="col-10" style="margin-top:5px">
                                                <asp:Label ID="Label22" runat="server" Text="Cheques"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtChequeIngre" runat="server" CssClass="col-5"></asp:TextBox>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-3">
                                                    <asp:RadioButtonList ID="rblDC" runat="server" CssClass="txt-small" AutoPostBack="True" OnSelectedIndexChanged="rblDC_SelectedIndexChanged" RepeatDirection="Vertical">
                                                        <asp:ListItem Selected="True">D</asp:ListItem>
                                                        <asp:ListItem>C</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label23" runat="server" Text="Débito"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtDebitoIngre" runat="server" CssClass="col-9 txt-align-right">0.00</asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label24" runat="server" Text="Crédito"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCreditoIngre" runat="server" CssClass="col-9 txt-align-right">0.00</asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-center" style="margin-top:5px">
                                                <div class="col-5 caja">
                                                    <asp:Button ID="btnAgregar" runat="server" CssClass="col-10" Text="AGREGAR" OnClick="btnAgregar_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-7 caja">
                                            <div id="divScroll1" onscroll="saveScrollPos();" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                <asp:GridView ID="grdConciliacionIngreso" runat="server" Width="100%" AutoGenerateColumns="False"
                                                    CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                                    EmptyDataText="No se Ingresado ningun registro.." OnRowCommand="grdConciliacionIngreso_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaGRDCONINGRE" Text='<%# Convert.ToDateTime(Eval("com_fecha")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Comprobante">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumeroComprobanteGRDCONINGRE" Text='<%# Eval("com_numero") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Beneficiario">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBeneficiarioGRDCONINGRE" Text='<%# Eval("com_beneficiario") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblConceptoGRDCONINGRE" Text='<%# Eval("com_concepto") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cheques">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblChequesGRDCONINGRE" Text='<%# Eval("com_cheque") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Débito">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDebitoGRDCONINGRE" Text='<%# Eval("debito") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Crédito">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCreditoGRDCONINGRE" Text='<%# Eval("credito") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="R">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSeleccionaREG" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaREG_CheckedChanged" Checked='<%# Eval("registrado").Equals("S") ? true : false %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle ForeColor="Red" />
                                                        </asp:ButtonField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblNewIngreso" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>
                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-4">
                                    <asp:Label ID="Label10" runat="server" Text="Depósitos Reg(E.C): "></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtDepRegEC" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True">0.00</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                <div class="col-4">
                                    <asp:Label ID="Label12" runat="server" Text="Cheques Cobrados: "></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtChequesCobrados" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True" >0.00</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                <div class="col-4">
                                    <asp:Label ID="Label14" runat="server" Text="Saldo Final Registro: "></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtSaldoFinReg" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True" >0.00</asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-4 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                <div class="col-4">
                                    <asp:Label ID="Label11" runat="server" Text="Depósitos No Reg.(E.C): "></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtDepNoRegEC" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True" >0.00</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                <div class="col-4">
                                    <asp:Label ID="Label13" runat="server" Text="Cheques No Cobrados: "></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtChequesNoCobrados" runat="server" CssClass="col-9 txt-align-right" ReadOnly="True" >0.00</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                <div class="col-4">
                                    <asp:Label ID="Label15" runat="server" Text="VALOR CONCILIADO: " Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtValorConciliado" runat="server" CssClass="col-9 txt-align-right" Font-Size="14pt" Font-Bold="true" ForeColor="#000066" ReadOnly="True" >0.00</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label25" runat="server" Text="DIFERENCIA: " Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblDiferecia" runat="server" Text="0.00" CssClass="col-9 txt-align-right" Font-Bold="True" Font-Size="13pt"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-2 caja">
                            <div class="col-10 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" CssClass="col-10"  OnClick="btnNuevo_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnGrabar" runat="server" Text="GRABAR" UseSubmitBehavior="false" OnClientClick="this.disabled = true ; this.value='Guardando...';" CssClass="col-10" OnClick="btnGrabar_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnBuscarConciliacion" runat="server" CssClass="col-10"  OnClick="btnBuscarConciliacion_Click" Text="BUSCAR" />
                                <input id="HiddenBP1" type="hidden" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnExcel" runat="server" CssClass="col-10"  OnClick="btnExcel_Click" Text="EXCEL" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnImprimir" runat="server" Text="Imp.Det." CssClass="col-10"  OnClick="btnImprimir_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnImpConciliacion" runat="server" Text="Imp.Conciliación" CssClass="col-10"  OnClick="btnImpConciliacion_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div style="display: none">
                <asp:Label ID="lblInsertCabecera" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodigoSucursalConta" runat="server" Visible="False"></asp:Label>
            </div>

            <asp:Button ID="cmdCTAI" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAI_Click" />
            <%--<asp:Button ID="cmdCTAF" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAF_Click" />--%>
            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlPlanCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlPlanCuentas" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir" />
            <asp:PostBackTrigger ControlID="btnImpConciliacion" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
