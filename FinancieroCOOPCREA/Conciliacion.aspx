<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Conciliacion.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        ////////////IMPRESIONES NEO

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                // alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }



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
            document.getElementById('<%=txtNumCon.ClientID %>').value = window.parent.document.getElementById('hdI').value;
        }
        function Cancelar1() {
            document.getElementById('<%=txtNumCon.ClientID %>').value = "";
        }

        function CargarDatosCTAI() {
            if (document.getElementById('<%=txtCtaInicial.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAI.UniqueID %>", "");
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>Moneda<asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" Width="150px">
                                            </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td>Fechas</td>
                                                        <td>
                                                            <asp:TextBox ID="txtFechaInicio" runat="server"></asp:TextBox>
                                                            <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" SelectedDate="<%# DateTime.Now %>" TargetControlID="txtFechaInicio">
                                                            </asp:CalendarExtender>
                                                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFechaFinal" runat="server"></asp:TextBox>
                                                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image1" SelectedDate="<%# DateTime.Now %>" TargetControlID="txtFechaFinal">
                                                            </asp:CalendarExtender>
                                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                        </td>
                                                        <td>#Cociliación</td>
                                                        <td>
                                                            <asp:TextBox ID="txtNumCon" runat="server" Width="50px"></asp:TextBox>
                                                            <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click">....</asp:LinkButton>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdRecupera" runat="server" Height="30px" Text="Recuperar Conciliacion" OnClick="cmdRecupera_Click" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Codigo Cuenta<asp:TextBox ID="txtCtaInicial" runat="server" OnBlur="CargarDatosCTAI()"></asp:TextBox>
                                                <asp:LinkButton ID="lnkCtaI" runat="server" OnClick="lnkCtaI_Click">....</asp:LinkButton>
                                                <input id="hdI" type="hidden" />
                                                <asp:Label ID="lblNomCuentaPlanI" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Saldo Inicial<asp:TextBox ID="txtSaldoInicial" runat="server" ReadOnly="True"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="text-align: right">Saldo Final Estado de Cuenta</td>
                                            <td>
                                                <asp:TextBox ID="txtSaldoFinalEstadoCuenta" runat="server" Width="80px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: right">Total Cheques Mes Ant. NO Cobrados</td>
                                            <td>
                                                <asp:TextBox ID="txtTotalCheqMesAntNoCob" runat="server" Width="80px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: right">Total Dep. Mes Ant. NO Registrados</td>
                                            <td>
                                                <asp:TextBox ID="txtTotalDepMesAntNoReg" runat="server" Width="80px"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center">
                        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div style="width: 100%; height: 303px; overflow: scroll;">

                            <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:BoundField DataField="COM_FECHA" HeaderText="Fecha" />
                                    <asp:BoundField DataField="com_numero" HeaderText="Comprobante" />
                                    <asp:BoundField DataField="com_concepto" HeaderText="Concepto" />
                                    <asp:BoundField DataField="com_cheque" HeaderText="Cheque o Deposito" />
                                    <asp:BoundField DataField="debito" HeaderText="Debito" />
                                    <asp:BoundField DataField="credito" HeaderText="Credito" />
                                    <asp:BoundField DataField="saldo" HeaderText="Saldo" />
                                    <asp:BoundField DataField="com_estado" HeaderText="Estado" />
                                    <asp:TemplateField HeaderText="R">
                                        <ItemTemplate>
                                            <asp:CheckBox Checked='<%#Convert.ToBoolean(Eval("r")) %>' ID="chkR" runat="server" AutoPostBack="True" OnCheckedChanged="chkR_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>

                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="width: 200px; text-align: center;">
                                    <asp:Button ID="Button2" runat="server" Text="Calcular" Width="100px" OnClick="Button2_Click" />
                                </td>
                                <td style="width: 300px">&nbsp;</td>
                                <td>Depositos Reg. (E.C.)</td>
                                <td>
                                    <asp:TextBox ID="txtDepReg" runat="server" ReadOnly="True"></asp:TextBox>
                                </td>
                                <td>Depositos No Reg. (E.C.)</td>
                                <td>
                                    <asp:TextBox ID="txtDepNoReg" runat="server" ReadOnly="True"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 200px; text-align: center;">
                                    <asp:Button ID="cmdGrabar" runat="server" Text="Grabar" Width="100px" OnClick="cmdGrabar_Click" />
                                </td>
                                <td style="width: 300px">&nbsp;</td>
                                <td>Cheques Cobrados</td>
                                <td>
                                    <asp:TextBox ID="txtCheqCob" runat="server" ReadOnly="True"></asp:TextBox>
                                </td>
                                <td>Cheques No Cobrados</td>
                                <td>
                                    <asp:TextBox ID="txtCheqNoCob" runat="server" ReadOnly="True"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 200px; text-align: center;">
                                    <asp:Button ID="Button4" runat="server" Text="Imprimir" Width="100px" OnClick="Button4_Click" />
                                </td>
                                <td style="width: 300px">&nbsp;</td>
                                <td>Saldo Final Registrado</td>
                                <td>
                                    <asp:TextBox ID="txtSaldoFinalRegistrado" runat="server" ReadOnly="True" 
                                        OnTextChanged="txtSaldoFinalRegistrado_TextChanged"></asp:TextBox>
                                </td>
                                <td>Valor Conciliado</td>
                                <td>
                                    <asp:TextBox ID="txtValorConciliado" runat="server" ReadOnly="True"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 200px; text-align: center;">&nbsp;</td>
                                <td colspan="4">
                                    &nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td style="width: 200px; text-align: center;">&nbsp;</td>
                                <td style="width: 300px">&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:Button ID="cmdCTAI" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAI_Click" />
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
    </asp:UpdatePanel>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table>
                        <tr>
                            <td>
                                <label class="checkbox">
                                <input type="checkbox" id="useDefaultPrinter"/>
                                <strong>Impresora por defecto</strong>
                                </label>
                                <div id="loadPrinters">
                                    <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                </div>
                            </td>
                            <td>
                                <div id="installedPrinters" style="visibility: hidden">
                                    <br />
                                    <label for="installedPrinterName">
                                    Seleccione una impresora instalada:</label>
                                    <select id="installedPrinterName" name="installedPrinterName">
                                    </select>
                                </div>
                                <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
</asp:Content>

