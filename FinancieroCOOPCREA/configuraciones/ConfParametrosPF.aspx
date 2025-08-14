<%@ Page Language="C#" Title="Parametrización Plazo Fijo" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ConfParametrosPF.aspx.cs" Inherits="configuraciones_ConfParametrosPF" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosConfig();
        }

        function saveScrollPosConfig() {
            try {
                document.getElementById("<%=scrollPosConfig.ClientID%>").value = document.getElementById("divScrollConfig").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosConfig() {
            try {
                document.getElementById("divScrollConfig").scrollTop = document.getElementById("<%=scrollPosConfig.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/


    </script>
    <input type="hidden" id="scrollPosConfig" name="scrollPosConfig" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Parametrización Plazo Fijo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-10 caja">
                    <div style="display: none">
                        <asp:Label ID="lblNUMREG" runat="server"></asp:Label>
                        <asp:Label ID="lblNEW" runat="server"></asp:Label>
                    </div>
                    <div class="col-10 caja flex flex-wrap">
                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label2" runat="server" Text="Código Rango"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoRango" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" TargetControlID="txtCodigoRango"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCodigoRango">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label3" runat="server" Text="Rango Inicial"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtRangoIncial" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtRangoIncial"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtRangoIncial">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label4" runat="server" Text="Rango Final"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtRangoFinal" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtRangoFinal"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtRangoFinal">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label5" runat="server" Text="Fecha Vigencia Incial"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaViInicial" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="txtFechaViInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="txtFechaViInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaViInicial" />
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label6" runat="server" Text="Fecha Vigencia Final"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFechaViFinal" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaViFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="txtFechaViFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaViFinal" />
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label7" runat="server" Text="Día Incial"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtDiaIncial" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtDiaIncial"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtDiaIncial">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label8" runat="server" Text="Día Final"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtDiaFinal" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtDiaFinal"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtDiaFinal">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label9" runat="server" Text="Tasa"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtTasa" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtTasa"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTasa">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-1 flex flex-wrap flex-just-center">
                            <div class="col-10 caja">
                                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                            </div>

                        </div>

                        <div class="col-1 flex flex-wrap flex-just-center">
                            <div class="col-10 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </div>

                    <div id="divScrollConfig" onscroll="saveScrollPosConfig();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdListaParametros" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe registros..." runat="server" OnRowCommand="grdListaParametros_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Rango">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoRangoGRDPARAM" Text='<%# Bind ("CODIGO_RANGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Rango Inicial">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRangoInicialGRDPARAM" Text='<%# Bind ("RANGO_INICIAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Rango Final">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRangoFinalGRDPARAM" Text='<%# Bind ("RANGO_FINAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vigencia Inicial">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaViIncialGRDPARAM" Text='<%# Convert.ToDateTime(Eval ("FECHA_VIGENCIA_INICIAL")).ToShortDateString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vigencia Final">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaViFinalGRDPARAM" Text='<%# Convert.ToDateTime(Eval ("FECHA_VIGENCIA_FINAL")).ToShortDateString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Días Int.Inicial">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiasIntIniGRDPARAM" Text='<%# Bind ("DIAS_INT_INI") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Días Int.Final">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiasIntFinGRDPARAM" Text='<%# Bind ("DIAS_INT_FIN") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tasa">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTasaGRDPARAM" Text='<%# Bind ("TASA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-ForeColor="#cc0000" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
