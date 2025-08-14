<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="comprobantes.aspx.cs" Inherits="Default2" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
        function NewExpanseOkay1() {
            document.getElementById('<%=txtNumComprobantes.ClientID %>').value = window.parent.document.getElementById('Hidden2').value;
            if (document.getElementById('<%=txtNumComprobantes.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarComprobantes.UniqueID %>", "");
        }
        function Cancelar1() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
        function NewExpanseOkay2() {
        }
        function Cancelar2() {
        }

        function botonok() {
        }
        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

    </script>
    <style type="text/css">
        .auto-style40 {
            height: 24px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <table style="width: 100%;">
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>Moneda
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" Width="50px" OnTextChanged="txtMoneda_TextChanged"></asp:TextBox>
                                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" Width="150px">
                                                </asp:DropDownList>
                                                <asp:Label ID="lblMensajeMoneda" runat="server"></asp:Label>
                                            </td>
                                            <td>T. DOC</td>
                                            <td>
                                                <asp:TextBox ID="txtTipoDoc" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtTipoDoc_TextChanged"></asp:TextBox>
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
                                                    PopupButtonID="Image3" TargetControlID="txtFecha" >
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

                                <td rowspan="3">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" Text="Nuevo" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="cmdGrabar" OnClientClick="this.disabled = true" UseSubmitBehavior="false" runat="server" Text="Grabar" Width="100px" OnClick="cmdGrabar_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="cmdImprimir" runat="server" OnClick="cmdImprimir_Click" Text="Imprimir" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="cmdVerRetencion" runat="server" OnClick="cmdVerRetencion_Click" Text="Ver Retención" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNumReteComp" runat="server"></asp:Label>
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
                                                <asp:TextBox ID="txtConceptoCabecera" runat="server" Height="70px" TextMode="MultiLine" Width="400px" AutoPostBack="True" OnTextChanged="txtConceptoCabecera_TextChanged"></asp:TextBox>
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
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>R</td>
                                            <td>Tipo Cuenta</td>
                                            <td>Numero Cuenta</td>
                                            <td>Nombre Cuenta</td>
                                            <td>Concepto</td>
                                            <td>D/C</td>
                                            <td>Valor</td>
                                            <td>
                                                <asp:Label ID="lblOpciones" runat="server" Text="Opciones"></asp:Label>
                                            </td>
                                            <td rowspan="3" style="text-align: right">
                                                <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkR" runat="server" AutoPostBack="True" OnCheckedChanged="chkR_CheckedChanged" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="cmbTipoCuenta" runat="server" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoCuenta_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:Label ID="lblCodigoTipoCuenta" runat="server" Visible="False"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" Width="100px"></asp:TextBox>
                                                <asp:LinkButton ID="lnkSocio" runat="server" Text="..."></asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                    OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                                    TargetControlID="lnkSocio">
                                                </asp:ModalPopupExtender>
                                                <input id="Hidden1" type="hidden" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
                                                <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtConcepto" runat="server" Height="40px" TextMode="MultiLine" Width="200px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:RadioButtonList ID="optDC" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Selected="True">D</asp:ListItem>
                                                    <asp:ListItem>C</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtValor" runat="server" Width="100px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Panel ID="Panel4" runat="server">
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <asp:CheckBox ID="chkC" runat="server" Text="C" />
                                                            </td>
                                                            <td>
                                                                <asp:CheckBox ID="chkDG" runat="server" Text="DG" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                                <asp:Panel ID="Panel5" runat="server">
                                                    <asp:RadioButton ID="optDI" runat="server" Checked="True" Text="DI" />
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="8" style="font-size: x-large; text-align: center">
                                                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div style="width: 100%; height: 150px; overflow: scroll;">
                                        <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                                            Width="100%" OnRowDeleting="grdDetalle_RowDeleting" OnRowEditing="grdDetalle_RowEditing"
                                            OnRowCancelingEdit="grdDetalle_RowCancelingEdit" OnRowUpdating="grdDetalle_RowUpdating">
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
                                                <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left">
                                                    <EditItemTemplate>
                                                        <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                                        <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit"></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" />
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
                                                            <asp:TextBox ID="txtCodigoRevisado" runat="server" Width="40px" AutoPostBack="True" OnTextChanged="txtCodigoRevisado_TextChanged"></asp:TextBox>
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

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=<%= lblCodigoTipoCuenta.Text %>&codigomoneda=<%= txtMoneda.Text %>&textoretorno=Hidden1"
                    style="height: 500px; width: 900px;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
                OkControlID="btnOkay1" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="pnlBusComprobantes"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <input id="Hidden2" type="hidden" />

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="pnlBusComprobantes" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="listadoComprobantes.aspx?codigomoneda=<%= txtMoneda.Text %>"
                    style="height: 600px; width: 900px;"></iframe>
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
                    style="height: 680px; width: 1000px;"></iframe>
            </div>

            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                Style="display: none;" OnClick="cmdCargarCuenta_Click" />
            <asp:Button ID="cmdCargarComprobantes" runat="server" Text="Cargar Comprobantes"
                Style="display: none;" OnClick="cmdCargarComprobantes_Click" />

            <asp:TextBox ID="txtNumComprobantes" runat="server" Style="display: none;"></asp:TextBox>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

