<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="tipodocumentos.aspx.cs" Inherits="Default3" %>
<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .itemMenuSelec {
            color: #ffffff;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox runat="server" ID="SINOMessageBox1" />
            <uc1:SINOMessageBox runat="server" ID="SINOMessageBox2" />
            <table style="width: 100%;">
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <table class="fondor" style="width: 100%;">
                            <tr>
                                <td>
                                    <fieldset class="fieldSetAperturaCaja">
                                        <legend class="etiquetaCabeceraFormulario">MANTENIMIENTO DE TIPO DOCUMENTOS</legend>

                                        <table style="width: 100%;">
                                            <tr>
                                                <td>Codigo</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigo" runat="server" Width="100px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Descripcion</td>
                                                <td>
                                                    <asp:TextBox ID="txtDescripcion" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Doc Parte Inicial&nbsp;</td>
                                                <td>
                                                    <asp:TextBox ID="txtDocParteInicial" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Numero</td>
                                                <td>
                                                    <asp:TextBox ID="txtNumero" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Cuenta para Suma</td>
                                                <td>
                                                    <asp:TextBox ID="txtCuentaParaSuma" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Con Codigo</td>
                                                <td>
                                                    <asp:TextBox ID="txtConCodigo" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Cred Debito</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optCredDed" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem>D</asp:ListItem>
                                                        <asp:ListItem>C</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Cual</td>
                                                <td>
                                                    <asp:TextBox ID="txtCual" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Retencion</td>
                                                <td>
                                                    <asp:TextBox ID="txtRetencion" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Contable</td>
                                                <td>
                                                    <asp:TextBox ID="txtContable" runat="server" Width="300px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Moneda</td>
                                                <td>
                                                    <asp:DropDownList ID="cmbMoneda" runat="server" Width="300px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="text-align: center">
                                                    <asp:Label ID="lblMensaje" runat="server" Style="font-weight: 700; font-size: large"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                </td>
                                <td>
                                    <table>

                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibNuevo" runat="server" Height="50px" CssClass="itemMenuSelec"
                                                    ImageUrl="~/icon/document-new.png" Width="50px" OnClick="ibNuevo_Click" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibGuarda" runat="server" Height="50px" CssClass="itemMenuSelec"
                                                    ImageUrl="~/icon/3floppy_unmount.png" Width="50px"
                                                    OnClick="ibGuarda_Click" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibBorra" runat="server" Height="50px" CssClass="itemMenuSelec"
                                                    ImageUrl="~/icon/gtk-cancel.png" Width="50px" OnClick="ibBorra_Click" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibDeshace" runat="server" Height="50px" CssClass="itemMenuSelec"
                                                    ImageUrl="~/icon/edit-undo.png" Width="50px" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="ibImprime" runat="server" Height="50px" CssClass="itemMenuSelec"
                                                    ImageUrl="~/icon/document-print.png" Width="50px" />
                                            </td>
                                        </tr>

                                    </table>


                                </td>
                            </tr>
                        </table>
                    </td>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>Descripción</td>
                                            <td>
                                                <asp:TextBox ID="txtDescripcionBus" runat="server" Width="200px"></asp:TextBox>
                                            </td>
                                            <td rowspan="2">
                                                <asp:ImageButton ID="ImageButton1" runat="server" CssClass="itemMenuSelec" Height="50px" ImageUrl="~/icon/gtk-find.png" OnClick="cmdBusca_Click" Width="50px" />
                                            </td>
                                            <td rowspan="2">
                                                <asp:Label ID="lblmensa" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Moneda</td>
                                            <td>
                                                <asp:DropDownList ID="cmbMonedaBus" runat="server" Width="200px">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div style="width: 100%; height: 250px; overflow: scroll;">
                                        <asp:GridView ID="grdTipoDocumentos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdBancos_RowCommand" Width="100%">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:TemplateField ItemStyle-Width="87px" HeaderText="Codigo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo" Text='<%# Eval("TIP_DOC_CODIGO") %>' Width="87px" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcion" Text='<%# Eval("TIP_DOC_DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:ButtonField CommandName="salir" ItemStyle-Width="87px" Text="Seleccionar" />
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
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

