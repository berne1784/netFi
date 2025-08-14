<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AsignacionUsuarios.aspx.cs" Inherits="AsignacionUsuarios" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">


    <style type="text/css">
        .auto-style40 {
            width: 522px;
        }
    </style>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:Panel ID="Panel1" runat="server">
                <table width="100%">
                    <tr>
                        <td>

                        </td>
                    </tr>
                </table>

                <table>
                    <tr>
                        <td>

                            <asp:Label ID="Label1" runat="server" Text="USUARIOS : "></asp:Label>

                        </td>
                        <td>

                            <asp:TextBox ID="txtCodUsuario" runat="server" Width="40px"></asp:TextBox>

                        </td>
                        <td>

                            <asp:DropDownList ID="ddlUsuarios" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged">
                            </asp:DropDownList>

                        </td>
                    </tr>
                </table>

                <table width="100%">
                    <tr>
                        <td class="auto-style40">
                            <table style="width: 49%">
                                <tr>
                                    <td>                                    
                            <fieldset>
                                <legend> Listado de Productos</legend>
                            <asp:Panel ID="Panel2" runat="server" ScrollBars="Auto" Height="121px" Width="519px">
                                         <asp:GridView ID="grdProducto" runat="server" CssClass="mGrid" AutoGenerateColumns="False" Width="500px" OnSelectedIndexChanged="grdProducto_SelectedIndexChanged">
                                             <Columns>
                                              <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo">
                                              <ItemTemplate>
                                                 <asp:Label ID="lblCodigoProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                              </ItemTemplate>
                                                  <ItemStyle HorizontalAlign="Left" />
                                             </asp:TemplateField>

                                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Producto">
                                                  <ItemTemplate>
                                                     <asp:Label ID="lblProductoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "producto")%> '></asp:Label>
                                                  </ItemTemplate>
                                                     <ItemStyle HorizontalAlign="Left" />
                                             </asp:TemplateField>
                                                 <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                           </Columns>
                                             <SelectedRowStyle BackColor="Yellow" />
                                         </asp:GridView>
                                       </asp:Panel>
                            </fieldset>
                                 </td>
                                </tr>
                                <tr>
                                    <td>
                                         <fieldset>
                                            <legend>Transacciones</legend>
                                          <asp:Panel ID="Panel3" runat="server" ScrollBars="Auto" Width="300px" Height="104px">
                                <asp:GridView ID="grdTransacciones" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged">
                                    <Columns>
                                     <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo">
                                       <ItemTemplate>
                                        <asp:Label ID="lblCodigoTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_transaccion")%> '></asp:Label>
                                       </ItemTemplate>
                                         <ItemStyle HorizontalAlign="Left" />
                                      </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="D/C">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDCGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "deb_cre")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                    </Columns>
                                    <SelectedRowStyle BackColor="Yellow" />
                                </asp:GridView>
                            </asp:Panel>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <fieldset>
                                            <legend> Concepto Transacción</legend>
                                        <asp:Panel ID="pnlConcepto" runat="server" ScrollBars="Auto" Width="518px" Height="169px">
                                         <asp:GridView ID="grdConcepto" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnSelectedIndexChanged="grdConcepto_SelectedIndexChanged">
                                             <Columns>
                                                 <asp:TemplateField HeaderText="Codigo">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblCodConTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_concepto")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Descripción">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblDesConTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Abreviado">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblAbreviadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "abreviado")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Afecta Caja">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblAfecCajaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "afecta_caja")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Contabiliza">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblContaConTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "contabiliza")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Visualiza">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblConTraVisuaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "visualiza")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Tipo Tran.">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblTipoTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_TRANSACCION")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="ID Tran." Visible="False">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblIDTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_TRANSA")%> '></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                                 <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                             </Columns>
                                             <SelectedRowStyle BackColor="Yellow" />
                                         </asp:GridView>
                                     </asp:Panel>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="lblCodProducto" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblCodTran" runat="server" Visible="False"></asp:Label>

                                    </td>
                                </tr>
                                </table>
                        </td>
                        <td>

                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>