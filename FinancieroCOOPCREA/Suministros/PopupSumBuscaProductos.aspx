<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupSumBuscaProductos.aspx.cs" Inherits="Suministros_PopupSumBuscaProductos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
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

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-7">
                <div class="modal-header">
                    <div>
                        <h2>Suministros</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="DES">Por Descripción</asp:ListItem>
                                <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                <%--<asp:ListItem Value="FEC">Por Fechas</asp:ListItem>--%>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaCodDescrip" runat="server"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodigoDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-4">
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

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div id="divSuministros" onscroll="saveScrollPosSuministros();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdSuministros" AutoGenerateColumns="false" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                            EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdSuministros_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSuministroGRDSUM" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSuministroGRDSUM" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoCuentaGRDSUM" Text='<%# Bind ("CUE_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descrip.Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionCuentaGRDSUM" Text='<%# Bind ("CUE_DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Afec.Inv.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAfectaInventarioGRDSUM" Text='<%# Bind ("PROD_AFECTA_INVENTARIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblNumRegGRD" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
