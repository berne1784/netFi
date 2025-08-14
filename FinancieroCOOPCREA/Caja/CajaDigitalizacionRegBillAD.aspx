<%@ Page Language="C#" AutoEventWireup="true" Title="Digitalización Billetes AD" MasterPageFile="~/principal.master" CodeFile="CajaDigitalizacionRegBillAD.aspx.cs" Inherits="Caja_CajaDigitalizacionRegBillAD" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Digitalización Billetes AD" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap" style="margin-top:5px">
                        <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" Enabled="false" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="true" />
                        </div>
                        <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" Enabled="false" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="true" />
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Listado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divListaGrid" onscroll="saveScrollPostListaGrid();" class="col-10 tablaFija" style="overflow-y: scroll; height: 500px">
                        <asp:GridView ID="grdregBillAD" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdregBillAD_RowCommand"
                            EmptyDataText="No existe resgistros.">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Reg.Billetes">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoRegBillGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_reg_bill_ad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoDesFonGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_destino_fondos") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_persona_tit") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo ID.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoIDGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Identificación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdentificacionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_identificacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Agencia Transacción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAgenciaTransaccionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"agencia_transaccion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Origen Denominación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrigenDenominacionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"origen_denominacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Destino Fondos">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDestinoFondosGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"destino_fondos_descripcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TOTAL TRANSACCIÓN">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalTransaccionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"movi_total_transa") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario Transa.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioTransaGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Transaccion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaRegGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_transaccion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Movi." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoMovimientoGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_movimiento") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="digi" Text="Digitalización" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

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
