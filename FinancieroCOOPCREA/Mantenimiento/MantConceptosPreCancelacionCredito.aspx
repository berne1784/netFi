<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantConceptosPreCancelacionCredito.aspx.cs" Inherits="Credito_MantConceptosPreCancelacionCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <table style="width: 100%;">
                <tr>
                    <td valign="top">
                        <table style="width: 100%;">
                            <tr>
                                <td>Codigo</td>
                                <td>
                                    <asp:TextBox ID="txtCodigo" runat="server" ReadOnly="True" Width="100px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>Concepto:</td>
                                <td>
                                    <asp:TextBox ID="txtConcepto" runat="server" Width="300px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>

                                    Estado:

                                </td>
                                <td>

                                    <asp:DropDownList ID="ddlEstado" runat="server" AutoPostBack="True">
                                        <asp:ListItem Value="A">Activo</asp:ListItem>
                                        <asp:ListItem Value="I">Inactivo</asp:ListItem>
                                    </asp:DropDownList>

                                </td>
                            </tr>
                            <tr>
                                <td></td>
                                <td align="left">
                                    <table>
                                        <tr>
                                            <td>

                                                <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" OnClick="ibNuevo_Click" Width="26px" />

                                            </td>
                                            <td>

                                                <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda_Click" Width="26px" />

                                            </td>
                                            <td>

                                                <asp:ImageButton ID="ibBorra" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/gtk-cancel.png" OnClick="ibBorra_Click" Width="26px" />

                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">

                                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>

                                </td>
                            </tr>
                        </table>
                    </td>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td>Nombre</td>
                                <td>
                                    <asp:TextBox ID="txtNomBus" runat="server"></asp:TextBox>
                                    
                                </td>
                                <td>
                                    <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" CssClass="botonesFormularios" Height="30px" Width="100px" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <div style="width: 100%; height: 350px; overflow: scroll;">
                                        <asp:GridView ID="grdMedidasCautelares" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdMedidasCautelares_RowCommand" Width="100%" EmptyDataText="No existen registros...">
                                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Codigo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("CODIGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="50px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Nombre">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombre" runat="server" Text='<%# Eval("CONCEPTO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstado" runat="server" Text='<%# Eval("ESTADO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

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
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
