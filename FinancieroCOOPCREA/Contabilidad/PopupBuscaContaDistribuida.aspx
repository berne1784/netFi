<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupBuscaContaDistribuida.aspx.cs" Inherits="Contabilidad_PopupBuscaContaDistribuida" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayB').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelB').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container col-5">
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>BUSQUEDA CONTABILIDAD DISTRIBUIDA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" CssClass="col-10" Text="Tipo Busqueda"></asp:Label>
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="col-10 txt-small" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                <asp:ListItem Value="FECHA" Selected="True">Por Fechas: </asp:ListItem>
                                <asp:ListItem Value="NUMERO">Por Número: </asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-4">
                            <asp:Panel ID="pnlFechas" CssClass="flex flex-wrap col-10" runat="server">
                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: " CssClass="col-10"></asp:Label>
                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                </div>

                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: " CssClass="col-10"></asp:Label>
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                            </asp:Panel>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label2" runat="server" Text="Número" CssClass="col-10"></asp:Label>
                            <asp:TextBox ID="txtNumero" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10">
                        <asp:Panel ID="Panel1" runat="server" CssClass="tablaFija" Height="300px" ScrollBars="Vertical">
                            <asp:GridView Width="100%" ID="grdContabilizacionDistri" runat="server" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False"
                                OnRowCommand="grdContabilizacionDistri_RowCommand" EmptyDataText="No hay datos..">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Conta.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroContabilizacionGRDCONTADIS" Text='<%# Eval("NUMERO_CONTABILIZA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDCONTADIS" Text='<%# Convert.ToDateTime(Eval("FECHA_CONTABILIZA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="D/C">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDebitoCreditoGRDCONTADIS" Text='<%# Eval("COM_CRE_DEB") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDCONTADIS" Text='<%# Eval("COM_VALOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCONTADIS" Text='<%# Eval("ESTADO").Equals("N") ? "NORMAL" : "ANULADO" %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Contabilizado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblContabilizadoGRDCONTADIS" Text='<%# Eval("CONTABILIZADO").Equals("N") ? "SIN CONTA." : "CONTABILIZADO" %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Concepto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblConceptoGRDCONTADIS" Text='<%# Eval("COM_CONCEPTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
