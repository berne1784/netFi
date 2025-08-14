<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PagosCredTabOriCal.aspx.cs" Inherits="PagosCredTabOriCal" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBoxPopup1" runat="server" />
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>TABLAS DE AMORTIZACIÓN CONTRATADA Y CALCULADA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div id="cho" class="modal-content">
                    <asp:Panel ID="Panel3" runat="server">
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: center">
                                    <asp:Label ID="Label8" runat="server" Text="NÚMERO DE CREDITO: " CssClass="EstiloLabel1"></asp:Label>
                                    <asp:Label ID="lblNumCred" runat="server" CssClass="EstiloLabel2"></asp:Label>

                                </td>
                                <td style="text-align: center">
                                    <asp:Label ID="Label25" runat="server" Text="NÚMERO DE PAGO: " CssClass="EstiloLabel1"></asp:Label>
                                    <asp:Label ID="lblNumCuota" runat="server" CssClass="EstiloLabel2"></asp:Label>

                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: center">
                                    <fieldset style="width: 900px">
                                        <legend class="etiquetaCabeceraFormulario">TABLA CONTRATADA</legend>
                                        <asp:DataList ID="DataList1EncaTab1" runat="server">
                                            <HeaderTemplate>
                                                <tr>
                                                    <td style="border: 1px solid black; width: 64px; height: 20px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="lblFecha" runat="server" Text="# Cred"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 17px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="lblTran" runat="server" Text="#"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 89px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="lblConcepto" runat="server" Text="Fec.Ini.Cal"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 89px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="Label2" runat="server" Text="Fec.Fin.Cal"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 74px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label3" runat="server" Text="SaldoCal."></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 73px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label4" runat="server" Text="CapitalCal"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 68px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label5" runat="server" Text="Int.Cal"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 67px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label14" runat="server" Text="Dias.Int.Cal"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 68px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label15" runat="server" Text="MoraCal."></asp:Label>
                                                    </td>

                                                    <td style="border: 1px solid black; width: 67px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label9" runat="server" Text="DiasMoraCal."></asp:Label>
                                                    </td>

                                                    <td style="border: 1px solid black; width: 64px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label20" runat="server" Text="Rub.Cal."></asp:Label>
                                                    </td>

                                                    <td style="border: 1px solid black; width: 68px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label21" runat="server" Text="Tot.Cal."></asp:Label>
                                                    </td>

                                                    <td style="border: 1px solid black; width: 31px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label22" runat="server" Text="E.Cal."></asp:Label>
                                                    </td>

                                                    <td style="border: 1px solid black; width: 30px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label23" runat="server" Text="E"></asp:Label>
                                                    </td>

                                                    <td style="border: 1px solid black; width: 89px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label24" runat="server" Text="Fec.Rees."></asp:Label>
                                                    </td>
                                                </tr>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:DataList>
                                        <div style="overflow: auto; width: 990px; height: 150px">
                                            <asp:Panel ID="Panel2" runat="server">
                                                <table style="width: 100%; border-collapse: collapse;" id="centrarBloque"
                                                    bgcolor="White">
                                                    <asp:DataList ID="dataListTab1" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td style="border: 1px solid black; width: 78px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblFecha" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITO")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 20px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblIdTran" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "ORDENCAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblTran" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECINICAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblIdConcepto" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECFINCAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblConcepto" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "SALDOCAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblTransaccion" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "CAPITALCAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblEfecIng" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "INTERESCAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label13" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "DIASINTCAL")%> '></asp:Label>
                                                                </td>

                                                                <%-- <td style="border: 1px solid black; width: 300px" bgcolor="#ffffff">
                                                    <asp:Label ID="Label9" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECHAINTCAL")%> '></asp:Label>
                                                </td>--%>

                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label10" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "MORACAL")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label11" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "DIASMORACAL")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 80px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label12" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "RUBROSCAL")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label16" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "TOTALCAL")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 40px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label17" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "ESTADOCAL")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 40px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label18" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label19" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_REESTRUCTURA")%> '></asp:Label>
                                                                </td>

                                                                <%-- <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                    <asp:Image ID="ImageButtonDetalles" runat="server" ImageUrl="~/Images/find.png"
                                                        Width="18px" Style="cursor: pointer;" />
                                                    <asp:PopupControlExtender ID="PopupDetalles" runat="server"
                                                        DynamicServiceMethod="GetDynamicContent"
                                                        DynamicContextKey='<%#Eval("FECHA_SISTEMA") + "$" + Eval("USUARIO") + "$" + Eval("TERMINAL") + "$" + Eval("NUM_MOVIMIENTO") + "$"%>'
                                                        TargetControlID="ImageButtonDetalles"
                                                        Position="Right"
                                                        DynamicControlID="detallesgridPanel"
                                                        PopupControlID="detallesgridPanel">
                                                    </asp:PopupControlExtender>
                                                </td>--%>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:DataList>
                                                </table>
                                            </asp:Panel>
                                        </div>
                                    </fieldset>
                                    <fieldset style="width: 900px">
                                        <legend class="etiquetaCabeceraFormulario">TABLA CALCULADA</legend>

                                        <asp:DataList ID="dataListEncaTab2" runat="server">
                                            <HeaderTemplate>
                                                <tr>
                                                    <td style="border: 1px solid black; width: 77px; height: 20px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="lblFechaC" runat="server" Text="# Cred"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 20px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="lblTranC" runat="server" Text="#"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 100px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="lblConceptoC" runat="server" Text="Fecha"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 69px" align="center" bgcolor="#3399ff">
                                                        <asp:Label ID="Label2C" runat="server" Text="Saldo"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 100px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label3C" runat="server" Text="Capital"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 99px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label4C" runat="server" Text="Interés"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 99px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label5C" runat="server" Text="Pago"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 99px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label14C" runat="server" Text="Rubros"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 99px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label15C" runat="server" Text="Total"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 20px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label1" runat="server" Text="E"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 79px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label6" runat="server" Text="D.Mora"></asp:Label>
                                                    </td>
                                                    <td style="border: 1px solid black; width: 100px" align="center" class="style10" bgcolor="#3399ff">
                                                        <asp:Label ID="Label7" runat="server" Text="Fec.Rees."></asp:Label>
                                                    </td>
                                                </tr>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:DataList>

                                        <div style="overflow: auto; width: 990px; height: 150px">
                                            <asp:Panel ID="Panel1" runat="server">
                                                <table style="width: 100%; text-align: center; border-collapse: collapse;" id="Table1"
                                                    bgcolor="White">
                                                    <asp:DataList ID="dataListTab2" runat="server" Style="text-align: center">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td style="border: 1px solid black; width: 78px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblFecha2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITO")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 20px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblIdTran2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblTran2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECHA")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 70px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblIdConcepto2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "SALDO")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblConcepto2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "CAPITAL")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblTransaccion2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "INTERES")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="lblEfecIng2" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "PAGO")%> '></asp:Label>
                                                                </td>
                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label132" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "RUBROS")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label10" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "TOTAL")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 20px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label11" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 80px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label12" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_MORA")%> '></asp:Label>
                                                                </td>

                                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                                    <asp:Label ID="Label16" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_REESTRUCTURA")%> '></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:DataList>
                                                </table>
                                            </asp:Panel>
                                        </div>

                                    </fieldset>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center"></td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
