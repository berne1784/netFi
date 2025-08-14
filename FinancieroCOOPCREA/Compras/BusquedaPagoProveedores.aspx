<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="BusquedaPagoProveedores.aspx.cs" Inherits="Compras_BusquedaPagoProveedores" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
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
            <uc1:OKMessageBoxPopup ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBoxPopup ID="SINOMessageBoxPopup1" runat="server" />
            <div class="modal-container col-7">
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>BUSQUEDA PAGO PROVEEDORES</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                <asp:ListItem Value="P" Selected="True">Por Proveedor</asp:ListItem>
                                <asp:ListItem Value="C">Por Codigo Compra</asp:ListItem>
                                <asp:ListItem Value="F">Por Fecha</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-1">
                            <asp:Panel ID="pnlProveedor" runat="server">
                                <asp:Label ID="Label2" runat="server" Text="Proveedor: "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-6"></asp:TextBox>
                                <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="PanelProv" TargetControlID="btnBuscarProveedor">
                                </asp:ModalPopupExtender>
                                <input id="hidCodigoProv" type="hidden" />
                            </asp:Panel>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Size="8pt" ForeColor="#000066"></asp:Label>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Código Compra"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodigoCompra" runat="server" CssClass="col-9"></asp:TextBox>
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

                        <div class="col-1 caja">
                            <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" Text="Buscar" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" Height="300px" CssClass="tablaFija" ScrollBars="Vertical">
                            <asp:GridView ID="grdPagos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe registro de pagos..." OnRowCommand="grdPagos_RowCommand" OnRowCreated="grdPagos_RowCreated">
                                <Columns>
                                    <asp:TemplateField HeaderText="ProvCodigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProveedorCodigoGRDPAGOS" Text='<%# Eval("prov_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProveedorGRDPAGOS" Text='<%# Eval("proveedor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaPagoGRDPAGOS" Text='<%# Eval("fecha_pago") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Número Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroPagoGRDPAGOS" Text='<%# Eval("numero_pago") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDPAGOS" Text='<%# Eval("estado").Equals("N") ? "NORMAL" : "ANULADO"  %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Pagado" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorPagadoRDPAGOS" Text='<%# Eval("valor_pagado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="PanelProv" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
