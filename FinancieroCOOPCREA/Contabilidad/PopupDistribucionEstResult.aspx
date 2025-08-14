<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupDistribucionEstResult.aspx.cs" Inherits="Contabilidad_PopupDistribucionEstResult" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayB').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelB').click();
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

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-7">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>BUSQUEDA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small">
                                <asp:ListItem Value="NUM" Selected="True">Por # Distribución</asp:ListItem>
                                <asp:ListItem Value="TDOC">Por Tipo Documento</asp:ListItem>
                                <asp:ListItem Value="FEC">Por Fechas</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-1">
                            <asp:Label ID="Label2" runat="server" Text="# Distribución"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNumero" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Tipo Documento"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodTipoDocumento" runat="server" CssClass="col-1" Enabled="false"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoDocumento" AutoPostBack="true" CssClass="col-8" OnSelectedIndexChanged="ddlTipoDocumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>

                        <div class="col-3">
                            <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-1 flex flex-align-items-center">
                            <asp:Button ID="bntBuscar" runat="server" Text="Buscar" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true ; this.value='Buscando...'" UseSubmitBehavior="false" OnClick="bntBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10">
                        <div class="tablaFija" style="overflow-y:scroll; height:300px">
                            <asp:GridView ID="grdBusqueda" runat="server" CssClass="table" AutoGenerateColumns="false" Width="100%" EmptyDataText="No se ha encontrado ningun resultado con tipo de busqueda seleccionado..."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" OnRowCommand="grdBusqueda_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Distri.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroDistribucionGRDBUS" Text='<%# Eval("NUMERO_DISTRIBUCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Tip.Doc">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoTipoDocumentoGRDBUS" Text='<%# Eval("TIP_DOC_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Doc.Descrip.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionTipoDocumentoGRDBUS" Text='<%# Eval("TIP_DOC_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Conta.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaContaGRDBUS" Text='<%# Convert.ToDateTime(Eval("FECHA_CONTABILIZA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDBUS" Text='<%# Eval("ESTADO").Equals("N") ? "NORMAL" : "ANULADO" %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Contabilizado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblContabilizadoGRDBUS" Text='<%# Eval("CONTABILIZADO").Equals("N") ? "NO CONTABILIZADO" : "CONTABILIZADO" %>' runat="server"></asp:Label>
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
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
