<%@ Page Language="C#" Title="Bandeja de Créditos Smart" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="BandejaCreditosSmart.aspx.cs" Inherits="Credito_BandejaCreditosSmart" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        //document.onkeypress = KeyPressed;
        //function KeyPressed(e)
        //{ return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function Cancelar1() {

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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setscrollPosCredPreca();
        }
        /******************************************/

        /*****************************************/
        function savescrollPosCredPreca() {
            try {
                document.getElementById("<%=scrollPosCredPreca.ClientID%>").value = document.getElementById("divScrollCredPreca").scrollTop;
            }
            catch (ex) { };
        }
        function setscrollPosCredPreca() {
            try {
                document.getElementById("divScrollCredPreca").scrollTop =
                   document.getElementById("<%=scrollPosCredPreca.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/


    </script>
    <input type="hidden" id="scrollPosCredPreca" name="scrollPosCredPreca" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">

                 <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        PRECALIFICACIÓN SMART
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-1">
                                <asp:Label ID="Label7" runat="server" CssClass="txt-small" Text="Fecha Inicial: "></asp:Label><br />
                                <asp:TextBox ID="txtfechaIniPreca" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox><asp:MaskedEditExtender
                                    ID="MaskedEditExtender6" runat="server" TargetControlID="txtfechaIniPreca" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecIniPreca" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImgFecIniPreca" runat="server" Format="dd/MM/yyyy" TargetControlID="txtfechaIniPreca" Enabled="True" />
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label8" runat="server" CssClass="txt-small" Text="Fecha Final: "></asp:Label><br />
                                <asp:TextBox ID="txtfechaFinPreca" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox><asp:MaskedEditExtender
                                    ID="MaskedEditExtender7" runat="server" TargetControlID="txtfechaFinPreca" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecFinPreca" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ImgFecFinPreca" runat="server" Format="dd/MM/yyyy" TargetControlID="txtfechaFinPreca" Enabled="True" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnPrecaCredito" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnPrecaCredito_Click" />
                            </div>
                            <div class="caja col-1 flex flex-align-items-center">
                                <asp:Button ID="btnExcelPrecaCredito" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcelPrecaCredito_Click" />
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollCredPreca" class="tablaFija" onscroll="savescrollPosCredPreca();" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdPrecaCredito" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito cancelados...">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Fecha Consulta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaConsultaGRDCREDPRECA" Text='<%# Bind ("FECHA_CONSULTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Identificación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdentificacionGRDCREDPRECA" Text='<%# Bind ("IDENTIFICACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre Apellidos">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomApellidoGRDCREDPRECA" Text='<%# Bind ("NOMBRES_APELLIDOS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Agencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAgenciaGRDCREDPRECA" Text='<%# Bind ("AGENCIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Celular">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkCelularGRDCREDPRECA" runat="server" Text='<%# Bind("CELULAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Correo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCorreoGRDCREDPRECA" Text='<%# Bind("EMAIL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observación">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkObservacionGRDCREDPRECA" runat="server" Text='<%# Bind ("OBSERVACION") %>' />
                                            </ItemTemplate>
                                            <%--<ItemStyle HorizontalAlign="Right" />--%>
                                        </asp:TemplateField>                                       
                                       
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="Hidden1" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel11" Drag="true" OkControlID="btnOkay11" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="Panel11" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay11" value="Done" type="button" />
                <input id="btnCancel11" value="Cancel" type="button" />
            </div>
            <input id="hddCod" type="hidden" />
            <div id="Panel11" style="display: none;" class="modal">
                <iframe id="Iframe3" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LAS EXCEPCIONES-->
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenEx" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderEx" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelEx" Drag="true" OkControlID="btnOkayEx" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelEx" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayEx" value="Done" type="button" />
                <input id="btnCancelEx" value="Cancel" type="button" />
            </div>
            <input id="hddCodEx" type="hidden" />
            <div id="PanelEx" style="display: none;">
                <iframe id="IframeEx" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LAS OBSERVACIONES-->
            <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenOBS" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderOBS" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelOBS" Drag="true" OkControlID="btnOkayOBS" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelOBS" TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayOBS" value="Done" type="button" />
                <input id="btnCancelOBS" value="Cancel" type="button" />
            </div>
            <input id="hddCodOBS" type="hidden" />
            <div id="PanelOBS" style="display: none;">
                <iframe id="IframeOBS" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
