<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupBusquedaSolicitudActivoFIjo.aspx.cs" Inherits="ActivosFijos_PopupBusquedaSolicitudCompra" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me, sdoc) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('HiddenD').value = sdoc;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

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
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>BUSQUEDA SOLICITUD DE COMPRA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                <asp:ListItem Value="C" Selected="True">Por Número de Solicitud</asp:ListItem>
                                <asp:ListItem Value="F">Por Fecha</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-2">
                            <asp:Panel ID="pnlNumSoli" runat="server">
                                <asp:Label ID="lblEtiquetaBusqueda" runat="server" Text="# Solicitud"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNumeroSolicitud" runat="server" CssClass="col-9"></asp:TextBox>
                            </asp:Panel>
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

                        <div class="col-2">
                            <div class="col-10 caja">
                                <asp:Button ID="btnBuscar" CssClass="col-10" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="300px">
                            <asp:GridView ID="grdListaSolicitudCompra" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdListaSolicitudCompra_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Tipo Documento">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoDocumentoGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_DOC_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Motivo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMotivoSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MOTIVO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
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
