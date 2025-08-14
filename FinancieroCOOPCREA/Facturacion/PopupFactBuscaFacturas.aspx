<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupFactBuscaFacturas.aspx.cs" Inherits="Facturacion_PopupFactBuscaFacturas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('HiddenS').value = me;
            window.parent.document.getElementById('btnOkayS').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelS').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Listado Facturas</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div style="display:none">
                        <asp:Label ID="lblNumRegGRD" runat="server"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="NOM">Por Nombre</asp:ListItem>
                                <asp:ListItem Value="ID">Por Identificacion</asp:ListItem>
                                <asp:ListItem Value="FE">Por Fechas</asp:ListItem>
                                <asp:ListItem Value="NF">Por Nro. Factura</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-3" id="divNombreID" runat="server">
                            <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-3" id="divFechas" runat="server">
                            <div class="col-10 flex flex-wrap">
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
                            </div>
                        </div>
                        <div class="col-4 flex flex-wrap flex-align-content-center flex-align-items-center" id="divNroFactura" runat="server">
                            <div class="col-2">
                                <asp:TextBox ID="txtEstablecimiento" AutoPostBack="true" OnTextChanged="txtEstablecimiento_TextChanged" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-2">
                                <asp:TextBox ID="txtPuntoEmision" AutoPostBack="true" OnTextChanged="txtPuntoEmision_TextChanged" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtSecuencial" AutoPostBack="true" OnTextChanged="txtSecuencial_TextChanged" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" CssClass="col-10" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" Height="300px" CssClass="tablaFija" ScrollBars="Vertical">
                            <asp:GridView ID="grdFacturas" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe registro." OnRowCommand="grdFacturas_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="RUC Empresa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRucEmpresaGRDFACT" Text='<%# Eval("ruc_empresa") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Documento" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDocumentoGRDFACT" Text='<%# Eval("documento") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Numero Factura">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroFacturaGRDFACT" Text='<%# Eval("numero_factura") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Razon Social" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRazonSocialGRDFACT" Text='<%# Eval("razonsocial") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Emision">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaEmisionGRDFACT" Text='<%# Convert.ToDateTime(Eval("fechaemision")).ToShortDateString()  %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Comprador">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRazonSocialCompradorGRDFACT" Text='<%# Eval("razonsocialcomprador")  %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Indetificacion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdentificacionGRDFACT" Text='<%# Eval("identificacioncomprador")  %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion Factura">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionFacturaGRDFACT" Text='<%# Eval("descripcion_factura")  %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="Importe Total" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblImporteTotalGRDFACT" Text='<%# Eval("importetotal") %>' runat="server"></asp:Label>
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
