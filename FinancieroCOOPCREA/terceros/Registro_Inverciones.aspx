<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Registro_Inverciones.aspx.cs" Inherits="Default3"  UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .itemMenuSelec {
            color: #ffffff;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Codigo</td>
                                <td>
                                    <asp:TextBox ID="txtCodigo" runat="server" Width="100px" Enabled="False"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Capital</td>
                                <td>
                                    <asp:TextBox ID="txtCapital" runat="server" Width="200px" OnTextChanged="txtCapital_TextChanged" AutoPostBack="True"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Tas Int.</td>
                                <td>
                                    <asp:TextBox ID="txtTasaInt" runat="server" Width="200px" OnTextChanged="txtTasaInt_TextChanged" AutoPostBack="True"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Por Ret Int</td>
                                <td>
                                    <asp:TextBox ID="txtProRetInt" runat="server" Width="200px" OnTextChanged="txtProRetInt_TextChanged" AutoPostBack="True"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Dias Plazo</td>
                                <td>
                                    <asp:TextBox ID="txtDiasPlazo" runat="server" Width="200px" OnTextChanged="txtDiasPlazo_TextChanged" AutoPostBack="True"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" Width="26px" OnClick="ibNuevo_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>Total</td>
                                <td>
                                    <asp:TextBox ID="txtTotal" runat="server" Width="200px" AutoPostBack="True" ReadOnly="True"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" Width="26px" OnClick="ibGuarda_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>Fec. Coloca.</td>
                                <td>
                                    <asp:TextBox ID="txtFechaColocacion" runat="server" OnTextChanged="txtFechaColocacion_TextChanged" AutoPostBack="True"></asp:TextBox>
                                    <asp:CalendarExtender
                                        ID="txtFechaColocacion_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                                        PopupButtonID="Image3" TargetControlID="txtFechaColocacion">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                                <td>
                                    <asp:ImageButton ID="ibBorra" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/gtk-cancel.png" Width="26px" OnClick="ibBorra_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>Estado</td>
                                <td>
                                    <asp:DropDownList ID="cmbEstado" runat="server" Width="200px">
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:ImageButton ID="imgProcesar" runat="server" Height="27px" ImageUrl="~/Images/reload.jpg" Width="26px" OnClick="imgProcesar_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>Institucion</td>
                                <td>
                                    <asp:DropDownList ID="cmbInstitucion" runat="server" Width="200px">
                                    </asp:DropDownList>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Fec. Venci.</td>
                                <td>
                                    <asp:TextBox ID="txtFechaVencimiento" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Valor Int</td>
                                <td>
                                    <asp:TextBox ID="txtValorInt" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Int Diario</td>
                                <td>
                                    <asp:TextBox ID="txtIntDiario" runat="server" ReadOnly="True" Width="200px"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Valor Reten</td>
                                <td>
                                    <asp:TextBox ID="txtValorReten" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>
                                    <asp:Label ID="lblMensaje" runat="server" Style="font-size: medium"></asp:Label>
                                </td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                    <td>
                        <div style="width: 100%; height: 350px; overflow: scroll;">
                            <asp:GridView ID="grdRegInverciones" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdRegInverciones_RowCommand" Width="100%">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("CODIGO_INVERSION") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="50px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CAPITAL" HeaderText="Capital" />
                                    <asp:BoundField DataField="TASA_INTERES" HeaderText="Tasa Int" />
                                    <asp:BoundField DataField="PORCENTAJE_RET_INTERES" HeaderText="Porc Ret Int" />
                                    <asp:BoundField DataField="DIASPLAZO" HeaderText="Dias Plazo" />
                                    <asp:BoundField DataField="TOTAL" HeaderText="Total" />
                                    <asp:BoundField DataField="FECHA_VENCIMIENTO" HeaderText="Fec Ven" />
                                    <asp:BoundField DataField="ESTADO" HeaderText="Estado" />
                                    <asp:BoundField DataField="CODIGO_INSTITUCION" HeaderText="Institucion" />
                                    <asp:BoundField DataField="FECHA_COLOCACION" HeaderText="Fec. Colocacion" Visible="False" />
                                    <asp:BoundField DataField="VALOR_INTERES" HeaderText="Valor Int" Visible="False" />
                                    <asp:BoundField DataField="INTERES_DIARIO" HeaderText="Int Diario" Visible="False" />
                                    <asp:BoundField DataField="VALOR_RETENCION" HeaderText="Val. Retencion" Visible="False" />
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle Width="50px" />
                                    </asp:ButtonField>
                                </Columns>
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

