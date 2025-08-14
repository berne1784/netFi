<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="balancegeneral.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCtaInicial.ClientID %>').value = window.parent.document.getElementById('hdI').value;
            CargarDatosCTAI();
        }
        function Cancelar() {
            document.getElementById('<%=txtCtaInicial.ClientID %>').value = "";
            __doPostBack("<%= cmdCTAI.UniqueID %>", "");
        }

        function NewExpanseOkay1() {
            document.getElementById('<%=txtCtaFinal.ClientID %>').value = window.parent.document.getElementById('hdF').value;
            CargarDatosCTAF();
        }
        function Cancelar1() {
            document.getElementById('<%=txtCtaFinal.ClientID %>').value = "";
            __doPostBack("<%= cmdCTAF.UniqueID %>", "");
        }

        function CargarDatosCTAI() {
            if (document.getElementById('<%=txtCtaInicial.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAI.UniqueID %>", "");
        }

        function CargarDatosCTAF() {
            if (document.getElementById('<%=txtCtaFinal.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAF.UniqueID %>", "");
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table style="width: 100%;">
              
                <tr>
                    <td>
                     <fieldset >
                        <legend>Balance General</legend>
                     
                        <table style="width: 100%;">
                            <tr>
                                <td class="etiquetaFormulario" style="text-align:right">Moneda:</td>
                                
                                <td>
                                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" Width="150px" CssClass="configuracionControles">
                                    </asp:DropDownList>
                                </td>
                                <td rowspan="5" style="vertical-align: top">
                                    <asp:ListBox ID="lstNiveles" runat="server" Height="100px" Width="300px" CssClass="configuracionControles"></asp:ListBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="etiquetaFormulario" style="text-align:right">Cuenta Inicial</td>
                                <td>
                                    <asp:TextBox ID="txtCtaInicial" runat="server" OnBlur="CargarDatosCTAI()" CssClass="configuracionControles"></asp:TextBox>
                                    <asp:LinkButton ID="lnkCtaI" runat="server" OnClick="lnkCtaI_Click">....</asp:LinkButton>
                                    <input id="hdI" type="hidden" />
                                    <asp:Label ID="lblNomCuentaPlanI" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="etiquetaFormulario" style="text-align:right">Cuenta Final</td>
                                <td>
                                    <asp:TextBox ID="txtCtaFinal" OnBlur="CargarDatosCTAF()" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                    <asp:LinkButton ID="lnkCtaF" runat="server" OnClick="lnkCtaF_Click">....</asp:LinkButton>
                                    <input id="hdF" type="hidden" />
                                    <asp:Label ID="lblNomCuentaPlanF" runat="server"></asp:Label>
                                </td>
                            </tr>


                            <tr>
                                <td class="etiquetaFormulario" style="text-align:right">Fecha Inicio</td>
                                <td>
                                    <asp:TextBox ID="txtFechaI" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image11" 
                                        TargetControlID="txtFechaI">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                            </tr>

                            <tr>
                                <td class="etiquetaFormulario" style="text-align:right">Fecha</td>
                                <td>
                                    <asp:TextBox ID="txtFecha" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                    <asp:CalendarExtender
                                        ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                                        PopupButtonID="Image3" TargetControlID="txtFecha">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkSaldoCeros" runat="server" Text="Saldos En Cero" TextAlign="Left" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkConsolidado" runat="server" Text="Cosolidado" TextAlign="Left" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkSoloMov" runat="server" Text="SOLO MOVIMIENTOS" TextAlign="Left" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkExcluirCompCierre" runat="server" Text="Excluir Comp. Cierre" TextAlign="Left" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center">
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <asp:Button ID="cmdVerPantalla" runat="server" OnClick="cmdVerPantalla_Click" Text="Ver Pantalla" Width="250px" CssClass="botonesFormularios"/>
                                </td>
                                <td>
                                    <asp:Button ID="cmdExcel" runat="server" Text="Excel" Width="250px" CssClass="botonesFormularios" OnClick="cmdExcel_Click"/>
                                </td>
                                <td>
                                    <asp:Button ID="cmdPDF" runat="server" Text="PDF" Width="250px" CssClass="botonesFormularios" OnClick="cmdPDF_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Panel ID="pnlVer" runat="server">
                            <div style="width: 100%; height: 250px; overflow: scroll;">
                                <asp:GridView ID="grdBalance" runat="server" CssClass="grids" GridLines="None" OnRowDataBound="grdBalance_RowDataBound" Width="100%">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <FooterStyle CssClass="pieTabla" />
                                    <HeaderStyle CssClass="cabeceraTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlImprimir" runat="server">
                            <table style="width: 100%;">
                                <tr>
                                    <td style="text-align: center">
                                        <iframe id="IframeImprimir" runat="server"
                                            style="height: 400px; width: 900px;"></iframe>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <br />
                    </td>
                </tr>


            </table>
            <asp:Button ID="cmdCTAI" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAI_Click" />
            <asp:Button ID="cmdCTAF" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAF_Click" />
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
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="height: 650px; width: 1000px;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
<%--      <asp:AsyncPostBackTrigger ControlID="cmdImprimeSol" EventName="Click" />--%>
         <asp:PostBackTrigger ControlID="cmdPDF" />
    </Triggers>

    </asp:UpdatePanel>
</asp:Content>

