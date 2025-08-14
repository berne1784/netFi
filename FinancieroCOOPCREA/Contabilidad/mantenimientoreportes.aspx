<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="mantenimientoreportes.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .itemMenuSelec {
            color: #ffffff;
        }
    </style>
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
        function CargarDatos() {
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
        function NewExpanseOkay2() {
            document.getElementById('<%=txtCodigoReporte.ClientID %>').value = window.parent.document.getElementById('hddBusMat').value;
            __doPostBack("<%= cmdMatenimiento.UniqueID %>", "");
        }
        function Cancelar2() {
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
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="width: 10%">&nbsp;</td>
                                <td style="width: 150px">Codigo:</td>
                                <td>
                                    <asp:TextBox ID="txtCodigoReporte" runat="server"></asp:TextBox>
                                </td>
                                <td style="width: 10%; vertical-align: top;" rowspan="6">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" Width="26px" OnClick="ibNuevo_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" Width="26px" OnClick="ibGuarda_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibBusca" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/gtk-find.png" OnClick="ibBusca_Click" Width="26px" />
                                                <input id="hddBusMat" type="hidden" />
                                            </td>
                                            
                                        </tr>
                                        <tr>
                                            <td>&nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%">&nbsp;</td>
                                <td style="width: 150px">Moneda</td>
                                <td>
                                    <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" Width="50px"></asp:TextBox>
                                    <asp:DropDownList ID="cmbMoneda" runat="server" Width="200px" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblMensajeMoneda" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%">&nbsp;</td>
                                <td style="width: 150px">Descripción:</td>
                                <td>
                                    <asp:TextBox ID="txtDescCab" runat="server" Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%">&nbsp;</td>
                                <td colspan="2">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>Columna1</td>
                                            <td>Columna2</td>
                                            <td>Columna3</td>
                                            <td>Columna4</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtColA" runat="server" Width="90%"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtColB" runat="server" Width="90%"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtColC" runat="server" Width="90%"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtColD1" runat="server" Width="90%"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%">&nbsp;</td>
                                <td style="width: 150px">Tipo:</td>
                                <td>
                                    <asp:DropDownList ID="cmbTipo" runat="server" Width="200px">
                                        <asp:ListItem Selected="True" Value="T">PATRIMONIAL</asp:ListItem>
                                        <asp:ListItem Value="R">PRESUPUESTARIO</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%">&nbsp;</td>
                                <td style="width: 150px">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>Tipo Cuenta</td>
                                <td>cuenta</td>
                                <td>Descripcion</td>
                                <td>Col Pintar</td>
                                <td>Toma Valor</td>
                                <td>Valor se Obtiene</td>
                                <td>Imprime</td>
                                <td>Acum Resul.</td>
                                <td>Op. Ejecutar</td>
                                <td>Num. Ord.</td>
                                <td rowspan="3" style="width: 50px">
                                    <asp:Button ID="cmdAgregar" runat="server" Text="Agregar" OnClick="cmdAgregar_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="cmbTipoCuenta" runat="server" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoCuenta_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblCodigoTipoCuenta" runat="server" Visible="False" Width="20px"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" Width="70px"></asp:TextBox>
                                                <input id="Hidden1" type="hidden" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lnkSocio" runat="server" Text="..."></asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado" TargetControlID="lnkSocio">
                                                </asp:ModalPopupExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtDescripcion" runat="server" Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="3">
                                                <asp:Label ID="lblNomCuentaPlan" runat="server" ReadOnly="true"></asp:Label>
                                                <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtColPintar" runat="server" Width="60px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:DropDownList ID="cmbREP_CON_VAL" runat="server" Width="150px">
                                        <asp:ListItem Value="1">Toma el Valor Cuenta</asp:ListItem>
                                        <asp:ListItem Value="0">No Considera el Valor Cuenta</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="cmbREP_VALOR_OBTIENE" runat="server" Width="80px">
                                        <asp:ListItem Value="D">DEBITO</asp:ListItem>
                                        <asp:ListItem Value="C">CREDITO</asp:ListItem>
                                        <asp:ListItem Value="S">SALDO</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="cmbREP_IMPRIME" runat="server" Width="80px">
                                        <asp:ListItem Value="S">Imprimi</asp:ListItem>
                                        <asp:ListItem Value="N">No Imprime</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtResulAcum" runat="server" Width="70px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtOpeEjecutar" runat="server" Width="70px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtNumOrd" runat="server" Width="50px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="10" style="font-size: x-large; text-align: center">
                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grdDetalle" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                            OnRowDeleting="grdDetalle_RowDeleting" OnRowEditing="grdDetalle_RowEditing"
                            OnRowCancelingEdit="grdDetalle_RowCancelingEdit" OnRowUpdating="grdDetalle_RowUpdating">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="Cod Tip Cta">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblCodTipoCta" runat="server" Text='<%# Bind("CODIGOTIPOCUENTA") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodTipoCta" runat="server" Text='<%# Bind("CODIGOTIPOCUENTA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nom. Tip. Cta.">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblNomTipoCta" runat="server" Text='<%# Bind("NOMBRETIPOCUENTA") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomTipoCta" runat="server" Text='<%# Bind("NOMBRETIPOCUENTA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Num. Cta.">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblNumCta" runat="server" Text='<%# Bind("NUMEROCUENTAPLAN") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCta" runat="server" Text='<%# Bind("NUMEROCUENTAPLAN") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nombre Cta">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblNomCta" runat="server" Text='<%# Bind("NOMBRECUENTAPLAN") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomCta" runat="server" Text='<%# Bind("NOMBRECUENTAPLAN") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtConcepto" Width="150px" runat="server" Text='<%# Bind("CONCEPTO") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblConcepto" runat="server" Text='<%# Bind("CONCEPTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rep Columna">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtRepColumna" Width="50px" runat="server" Text='<%# Bind("REP_COLUMNA") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepColumna" runat="server" Text='<%# Bind("REP_COLUMNA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rep Con Valor">
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="cmbRepConValor" Width="50px" runat="server" SelectedValue='<%# Bind("REP_CON_VAL") %>'>
                                            <asp:ListItem Value="1">Toma el Valor Cuenta</asp:ListItem>
                                            <asp:ListItem Value="0">No Considera el Valor Cuenta</asp:ListItem>
                                        </asp:DropDownList>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepConValor" runat="server" Text='<%# Bind("REP_CON_VAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rep Valor Obtiene">
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="cmbRepValorObtiene" Width="50px" runat="server" SelectedValue='<%# Bind("REP_VALOR_OBTIENE") %>'>
                                            <asp:ListItem Value="D">DEBITO</asp:ListItem>
                                            <asp:ListItem Value="C">CREDITO</asp:ListItem>
                                            <asp:ListItem Value="S">SALDO</asp:ListItem>
                                        </asp:DropDownList>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepValorObt" runat="server" Text='<%# Bind("REP_VALOR_OBTIENE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rep Imp">
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="cmbRepImp" Width="50px" runat="server" SelectedValue='<%# Bind("REP_IMPRIME") %>'>
                                            <asp:ListItem Value="S">Imprimi</asp:ListItem>
                                            <asp:ListItem Value="N">No Imprime</asp:ListItem>
                                        </asp:DropDownList>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepImp" runat="server" Text='<%# Bind("REP_IMPRIME") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rep Acum">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtRepAcum" Width="50px" runat="server" Text='<%# Bind("REP_ACUMULA") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepAcum" Width="50px" runat="server" Text='<%# Bind("REP_ACUMULA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rep Ope">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtRepOpe" Width="50px" runat="server" Text='<%# Bind("REP_OPERACION") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepOpe" runat="server" Text='<%# Bind("REP_OPERACION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Num Linea">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtNumLinea" Width="50px" runat="server" Text='<%# Bind("NUMERO_LINEA") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumLinea" runat="server" Text='<%# Bind("NUMERO_LINEA") %>'></asp:Label>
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
                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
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
            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                Style="display: none;" OnClick="cmdCargarCuenta_Click" />

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2" Drag="true"
                OkControlID="btnOkay2" OnOkScript="NewExpanseOkay2();" OnCancelScript="Cancelar2();"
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

            <asp:Button ID="cmdMatenimiento" runat="server" Text="Cargar Mantenimientos"
                Style="display: none;" OnClick="cmdMatenimiento_Click" />

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

