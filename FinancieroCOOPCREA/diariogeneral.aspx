<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="diariogeneral.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .auto-style40 {
            font-size: large;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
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
                                <td style="width: 120px">Moneda</td>
                                <td>
                                    <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" Width="50px"></asp:TextBox>
                                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" Width="150px">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblMensajeMoneda" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 120px">Doc Inicial</td>
                                <td>
                                    <asp:TextBox ID="txtTipoDocI" runat="server" AutoPostBack="True" OnTextChanged="txtTipoDocI_TextChanged" Width="50px"></asp:TextBox>
                                    <asp:DropDownList ID="cmbTipoDocI" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDocI_SelectedIndexChanged" Width="300px">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblMensajeTipoDocI" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 120px">Doc Final</td>
                                <td>
                                    <asp:TextBox ID="txtTipoDocF" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtTipoDocF_TextChanged"></asp:TextBox>
                                    <asp:DropDownList ID="cmbTipoDocF" runat="server" Width="300px" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDocF_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblMensajeTipoDocF" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 120px">Fecha Inicial</td>
                                <td>
                                    <asp:TextBox ID="txtFechaI" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender
                                        ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                                        PopupButtonID="Image3" TargetControlID="txtFechaI">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 120px">Fecha Final</td>
                                <td>
                                    <asp:TextBox ID="txtFechaF" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaF_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                                        PopupButtonID="Image4" TargetControlID="txtFechaF">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 120px">Estado</td>
                                <td>
                                    <asp:RadioButtonList ID="optTipos" runat="server" RepeatDirection="Horizontal" Style="font-size: small; font-weight: 700">
                                        <asp:ListItem Selected="True" Value="M">Mayorizar</asp:ListItem>
                                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                        <asp:ListItem Value="A">Anular</asp:ListItem>
                                        <asp:ListItem Value="T">Todos</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="text-align: center">
                                    <asp:Button ID="cmdVerPantalla" runat="server" OnClick="cmdVerPantalla_Click" Style="font-weight: 700; font-size: xx-large" Text="Ver Pantalla" Width="250px" />
                                </td>
                                <td style="text-align: center">
                                    <asp:Button ID="cmdExcel" runat="server" Style="font-weight: 700; font-size: xx-large" Text="Excel" Width="250px" OnClick="cmdExcel_Click" />
                                </td>
                                <td style="text-align: center">
                                    <asp:Button ID="cmdPDF" runat="server" Style="font-weight: 700; font-size: xx-large" Text="PDF" Width="250px" OnClick="cmdPDF_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" style="text-align: center">
                                    <asp:Label ID="lblMensaje" runat="server" Style="font-size: medium; font-weight: 700"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <asp:Panel ID="pnlVer" runat="server">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>

                                                    <div style="width: 100%; height: 303px; overflow: scroll;">
                                                        <asp:DataList ID="dtLstDiarioGeneral" runat="server" DataKeyField="COM_NUMERO" OnItemDataBound="dtLstDiarioGeneral_ItemDataBound" Width="100%">
                                                            <ItemTemplate>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td style="width: 50px">Fecha:</td>
                                                                        <td>
                                                                            <asp:Label ID="lblFecha" runat="server" Text='<%# Bind("COM_FECHA") %>'></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50px">Comprobante:</td>
                                                                        <td>
                                                                            <asp:Label ID="lblComprobante" runat="server" Text='<%# Bind("COM_NUMERO") %>'></asp:Label>
                                                                        </td>
                                                                        <td style="width: 50px">Estado:</td>
                                                                        <td>
                                                                            <asp:Label ID="lblEstado" runat="server" Text='<%# Bind("COM_ESTADO") %>'></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="6">
                                                                            <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdDetalle_RowDataBound" ShowFooter="True" Width="100%">
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="CUE_CODIGO" HeaderText="Código">
                                                                                        <HeaderStyle Width="100px" />
                                                                                        <ItemStyle Width="100px" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="CUE_DESCRIPCION" HeaderText="Descripción" />
                                                                                    <asp:TemplateField HeaderText="Concepto">
                                                                                        <FooterTemplate>
                                                                                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Text="TOTAL-------&gt;"></asp:Label>
                                                                                        </FooterTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblConcepto" runat="server" Text='<%# Bind("COM_CONCEPTO") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <FooterStyle HorizontalAlign="Right" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="Débito">
                                                                                        <FooterTemplate>
                                                                                            <asp:Label ID="lblTotalDebito" runat="server" Font-Bold="True" Font-Size="Small"></asp:Label>
                                                                                        </FooterTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblDebito" runat="server" Text='<%# Bind("DEBITO") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <FooterStyle HorizontalAlign="Right" Width="100px" />
                                                                                        <HeaderStyle Width="100px" />
                                                                                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="Crédito">
                                                                                        <FooterTemplate>
                                                                                            <asp:Label ID="lblTotalCredito" runat="server" Font-Bold="True" Font-Size="Small"></asp:Label>
                                                                                        </FooterTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblCredito" runat="server" Text='<%# Bind("CREDITO") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <FooterStyle HorizontalAlign="Right" Width="100px" />
                                                                                        <HeaderStyle Width="100px" />
                                                                                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                                                                                    </asp:TemplateField>
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>&nbsp;</td>
                                                                        <td>&nbsp;</td>
                                                                        <td>&nbsp;</td>
                                                                        <td>&nbsp;</td>
                                                                        <td>&nbsp;</td>
                                                                        <td>&nbsp;</td>
                                                                    </tr>
                                                                </table>
                                                            </ItemTemplate>
                                                        </asp:DataList>
                                                    </div>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right"><span class="auto-style40"><strong>TOTAL GENERAL -----------------&gt;</strong></span><asp:Label ID="lblTotalGD" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblTotalGC" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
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
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

