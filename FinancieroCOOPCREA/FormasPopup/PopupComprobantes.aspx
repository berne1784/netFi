<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupComprobantes.aspx.cs" Inherits="FormasPopup_PopupComprobantes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCodCDOC1').value = codigo;
            window.parent.document.getElementById('btnOkayCDOC').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelCDOC').click();
        }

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
                // $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }



    </script>
    <style type="text/css">
        .auto-style1 {
            height: 69px;
        }
    </style>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table>
                <tr>
                    <td>
                        <div class="anchoPopup">
                            <div id="PopupHeader" class="anchoPopup">
                                <div class="TitlebarLeft">COMPROBANTES</div>
                                <div class="TitlebarRight" onclick="cancel();">
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtNumComprobantes" runat="server" Style="display: none;"></asp:TextBox>
                        <asp:Label ID="lblCodSucursal" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblPeriodoCOM" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblC" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
            <table style="width: 100%;">
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td class="auto-style1">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>Moneda
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" Width="40px"></asp:TextBox>
                                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" Width="150px">
                                                </asp:DropDownList>
                                                <asp:Label ID="lblMensajeMoneda" runat="server"></asp:Label>
                                            </td>
                                            <td>T. DOC</td>
                                            <td>
                                                <asp:TextBox ID="txtTipoDoc" runat="server" Width="50px" AutoPostBack="True"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTipoDoc" runat="server" Width="150px" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:Label ID="lblMensajeTipoDoc" runat="server"></asp:Label>
                                            </td>
                                            <td>No:</td>
                                            <td>
                                                <asp:Label ID="lblNumComprobante" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="X-Large" ForeColor="#000099"></asp:Label>
                                            </td>
                                            <td>FECHA:</td>
                                            <td>
                                                <asp:TextBox ID="txtFecha" runat="server"></asp:TextBox>
                                                <asp:CalendarExtender
                                                    ID="txtFecha_CalendarExtender" runat="server" SelectedDate='<%# DateTime.Now %>' Enabled="True" Format="MMMM d, yyyy"
                                                    PopupButtonID="Image3" TargetControlID="txtFecha">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </td>
                                            <td>ESTADO:</td>
                                            <td>
                                                <asp:Label ID="lblEstado" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="X-Large" Style="color: #CC0000; font-size: large;"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <table>
                                        <tr>
                                            <td>

                                                <asp:Button ID="cmdImprimir" runat="server" CssClass="botonesFormularios" OnClick="cmdImprimir1_Click" Text="Imprimir PDF" Width="100px" />

                                            </td>
                                            <td>

                                                <asp:Button ID="cmdImprimir0" runat="server" CssClass="botonesFormularios" OnClick="cmdImprimir0_Click" Text="Imprimir TXT" Width="100px" />

                                            </td>
                                            <td>

                                                <asp:Button ID="cmdImpCheq" runat="server" CssClass="botonesFormularios" OnClick="cmdImpCheq_Click" Text="Imprimir cheque" Width="100px" />

                                            </td>
                                            <td>

                                                <asp:Label ID="lblNumReteComp" runat="server"></asp:Label>

                                            </td>
                                            
                                        </tr>
                                        <tr>
                                            <td colspan="3">
                                                <label class="checkbox">
                                                    <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                                    <strong>Impresora por defecto</strong>
                                                </label>
                                                <div id="loadPrinters">
                                                    <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                                </div>
                                                <hr />
                                                <asp:CheckBox ID="chkImpD" runat="server" Text="Impresión Directa" Checked="True" Enabled="False" />
                                            </td>
                                            
                                        </tr>
                                        <tr>
                                            <td colspan="3">
                                                <div id="installedPrinters" style="visibility: hidden">
                                                    <br />
                                                    <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                                    <select name="installedPrinterName" id="installedPrinterName"></select>
                                                </div>
                                                <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>CONCEPTO</td>
                                            <td>FUENTE</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtConceptoCabecera" runat="server" Height="70px" TextMode="MultiLine" Width="400px" AutoPostBack="True"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFuente" runat="server" Height="70px" TextMode="MultiLine" Width="400px"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel1" runat="server">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 150px">
                                                    <asp:Label ID="lblBeneficiarioDeudor" runat="server"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBeneficiarioDeudor" runat="server" Width="200px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                    <asp:Panel ID="Panel2" runat="server">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td class="auto-style40">
                                                    <asp:Label ID="lblNumFactura" runat="server"># Factura</asp:Label>
                                                </td>
                                                <td class="auto-style41">
                                                    <asp:TextBox ID="txtNumFactura" runat="server" Width="200px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">
                                                    <asp:Label ID="lblClienteProveedor" runat="server"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtClienteProveedor" runat="server" Width="200px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <div style="width: 100%; height: 150px; overflow: scroll;">
                                        <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                                            Width="100%">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="R">
                                                    <EditItemTemplate>
                                                        <asp:CheckBox ID="chkR" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? false : true %>' Checked='<%# DataBinder.Eval(Container.DataItem, "R").Equals("S") ? true : false %>' runat="server" />
                                                        <asp:Label ID="lblR" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? true : false %>' Text='<%# Bind("R") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblR" Text='<%# Bind("R") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cod Tipo Cuenta">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblCodTipCuenta" Text='<%# Bind("CodigoTipoCuenta") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodTipCuenta" Text='<%# Bind("CodigoTipoCuenta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Nom Tipo Cuenta">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblNomTipCuenta" Text='<%# Bind("NombreTipoCuenta") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomTipCuenta" Text='<%# Bind("NombreTipoCuenta") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Num Cuenta">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblNumCuenta" Text='<%# Bind("NumeroCuentaPlan") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumCuenta" Text='<%# Bind("NumeroCuentaPlan") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cuenta">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblCuenta" Text='<%# Bind("NombreCuentaPlan") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCuenta" Text='<%# Bind("NombreCuentaPlan") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Concepto">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtConcepto" Text='<%# Bind("Concepto") %>' runat="server"></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConcepto" Text='<%# Bind("Concepto") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DC">
                                                    <EditItemTemplate>
                                                        <asp:RadioButtonList ID="optDC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? true : false %>' SelectedValue='<%# Bind("DC") %>' runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem Value="D">D</asp:ListItem>
                                                            <asp:ListItem Value="C">C</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                        <asp:Label ID="lblDC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("3") ? false : true %>' Text='<%# Bind("DC") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDC" Text='<%# Bind("DC") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Valor">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtValor" Text='<%# Bind("Valor") %>' Width="50px" runat="server"></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValor" Text='<%# Bind("Valor") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="C">
                                                    <EditItemTemplate>
                                                        <asp:CheckBox ID="chkC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? true : false %>'
                                                            Checked='<%# DataBinder.Eval(Container.DataItem, "C").Equals("S") ? true : false %>' runat="server" />
                                                        <asp:Label ID="lblC" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? false : true %>'
                                                            Text='<%# Bind("C") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblC" Text='<%# Bind("C") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DG">
                                                    <EditItemTemplate>
                                                        <asp:CheckBox ID="chkDG" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? true : false %>'
                                                            Checked='<%# DataBinder.Eval(Container.DataItem, "DG").Equals("S") ? true : false %>' runat="server" />
                                                        <asp:Label ID="lblDG" Visible='<%# DataBinder.Eval(Container.DataItem, "CodigoTipoCuenta").Equals("2") ? false : true %>'
                                                            Text='<%# Bind("DG") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDG" Text='<%# Bind("DG") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DI">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblDI" Text='<%# Bind("DI") %>' runat="server"></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDI" Text='<%# Bind("DI") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" VerticalAlign="Top" />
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
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel3" runat="server">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 150px">Banco</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoBanco" runat="server" ReadOnly="True" Width="30px"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreBanco" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
                                                </td>
                                                <td style="width: 150px">Num Cheque</td>
                                                <td>
                                                    <asp:TextBox ID="txtNumCheque" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Num Cuenta</td>
                                                <td>
                                                    <asp:TextBox ID="txtNumCuenta" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
                                                </td>
                                                <td style="width: 150px">Num Transferencia</td>
                                                <td>
                                                    <asp:TextBox ID="txtNumTransferencia" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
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
                                                        <td style="width: 100px">Contabilizado</td>
                                                        <td>
                                                            <asp:TextBox ID="txtCodigoContabilizado" runat="server" Width="40px" ReadOnly="True"></asp:TextBox>
                                                            <asp:TextBox ID="txtNombreContabilizado" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100px">Revisado</td>
                                                        <td>
                                                            <asp:TextBox ID="txtCodigoRevisado" runat="server" Width="40px" AutoPostBack="True"></asp:TextBox>
                                                            <asp:DropDownList ID="cmbRevisado" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbRevisado_SelectedIndexChanged" Width="200px" Enabled="False">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lblMensajeRevisado" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td>
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td style="width: 100px">Debito</td>
                                                        <td>
                                                            <asp:TextBox ID="txtDebito" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100px">Credito</td>
                                                        <td>
                                                            <asp:TextBox ID="txtCredito" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100px">Diferencia</td>
                                                        <td>
                                                            <asp:TextBox ID="txtDiferencia" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td>
                                                <table style="width: 100%; vertical-align: bottom;">
                                                    <tr>
                                                        <td style="width: 100px">Comprometivo</td>
                                                        <td>
                                                            <asp:TextBox ID="txtComprometivo" runat="server" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100px">Devengado</td>
                                                        <td>
                                                            <asp:TextBox ID="txtDevengadoG" runat="server" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" style="text-align: center">
                                                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" Text="Gastos"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="vertical-align: bottom">
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td>Devengado</td>
                                                        <td>
                                                            <asp:TextBox ID="txtDevengadoI" runat="server" ReadOnly="True"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;</td>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style40" colspan="2" style="text-align: center">
                                                            <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" Text="Ingresos"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <asp:LinkButton ID="LinkButton3" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel3" Drag="true"
                OkControlID="btnOkay3" PopupControlID="pnlImpComprobantes"
                TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay3" value="Done" type="button" />
                <input id="btnCancel3" value="Cancel" type="button" />
            </div>
            <div id="pnlImpComprobantes" style="display: none;">
                <iframe id="Iframe3" frameborder="0" runat="server"
                    style="height: 400px; width: 900px;"></iframe>
            </div>


            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2" Drag="true"
                OkControlID="btnOkay2" OnCancelScript="Cancelar2();"
                PopupControlID="pnlRetencion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>
            <div id="pnlRetencion" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="height: 550px; width: 1000px;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
