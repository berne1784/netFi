<%@ Page Title="Balance de Comprobación" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="balancecomprobacion.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Balance de Comprobación" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="display: none">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Moneda:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-10"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Cuenta Inicial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCtaInicial" CssClass="col-5" runat="server" OnBlur="CargarDatosCTAI()"></asp:TextBox>
                            <asp:Button ID="btnCtaI" runat="server" Text="..." OnClick="btnCtaI_Click" />
                            <input id="hdI" type="hidden" />
                            <asp:Label ID="lblNomCuentaPlanI" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Cuenta Final:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCtaFinal" CssClass="col-5" OnBlur="CargarDatosCTAF()" runat="server"></asp:TextBox>
                            <asp:Button ID="btnCtaF" runat="server" Text="..." OnClick="btnCtaF_Click" />
                            <input id="hdF" type="hidden" />
                            <asp:Label ID="lblNomCuentaPlanF" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaI" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image11"
                                TargetControlID="txtFechaI">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" TargetControlID="txtFecha">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>
                </div>

                <div class="col-2 caja">
                    <div class="col-10">
                        <asp:CheckBox ID="chkSaldoCeros" runat="server" CssClass="txt-small" Text="Saldos En Cero" TextAlign="Right" />
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:CheckBox ID="chkConsolidado" runat="server" CssClass="txt-small" Text="Consolidado" TextAlign="Right" />
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:CheckBox ID="chkSoloMov" runat="server" CssClass="txt-small" Text="SOLO MOVIMIENTOS" TextAlign="Right" />
                    </div>
                </div>

                <div class="col-3 caja">
                    <asp:ListBox ID="lstNiveles" runat="server" Height="145px" CssClass="col-10"></asp:ListBox>
                </div>

                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerPantalla" runat="server" OnClick="cmdVerPantalla_Click" Text="Ver Pantalla" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="cmdExcel_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdPDF" runat="server" CssClass="col-10" Text="PDF" OnClick="cmdPDF_Click" />
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-8 caja">
                    <asp:Panel ID="pnlVer" runat="server">
                        <div style="width: 100%; height: 303px; overflow: scroll;" class="tablaFija">
                            <asp:GridView ID="grdBalance" runat="server" CssClass="table"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" Width="100%">
                                <Columns>
                                    <asp:BoundField DataField="CUE_CODIGO" HeaderText="Codigo" />
                                    <asp:BoundField DataField="CUE_DESCRIPCION" HeaderText="Descripción" />
                                    <asp:BoundField DataField="sid" HeaderText="Sal Ant D">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="sia" HeaderText="Sal Ant A">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="mov_debitos" HeaderText="Débitos">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="mov_creditos" HeaderText="Créditos">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="saldo_deudor" HeaderText="Sal D">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="saldo_acreedor" HeaderText="Sal A">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                </Columns>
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

                </div>

                <div class="col-2 caja">
                    <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label8" runat="server" CssClass="col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true" Text="Saldos Anteriores Deudor"></asp:Label>

                        <asp:Label ID="lblSalAntDeudor" CssClass="col-10 flex txt-medium flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label9" runat="server" ForeColor="#000066" CssClass="col-10 flex flex-just-center" Font-Bold="true" Text="Saldos Anteriores Acredor"></asp:Label>

                        <asp:Label ID="lblSalAntAcredor" CssClass="col-10 txt-medium flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label10" runat="server" CssClass="col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true" Text="Mov. Per. Débitos"></asp:Label>

                        <asp:Label ID="lblMovPerDebitos" CssClass="col-10 txt-medium flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label11" runat="server" CssClass="col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true" Text="Mov. Per. Créditos"></asp:Label>

                        <asp:Label ID="lblMovPerCreditos" CssClass="col-10 txt-medium flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" CssClass="col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true" Text="Saldos Deudor"></asp:Label>

                        <asp:Label ID="lblSaldosDeudor" CssClass="col-10 txt-medium flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label13" runat="server" CssClass="col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true" Text="Saldos Acreedor"></asp:Label>

                        <asp:Label ID="lblSaldosAcredor" CssClass="col-10 flex txt-medium flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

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
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdPDF"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

