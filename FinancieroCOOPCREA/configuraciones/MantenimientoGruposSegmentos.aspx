<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoGruposSegmentos.aspx.cs" Inherits="configuraciones_MantenimientoGruposSegmentos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblElimina" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td valign="top">
                        <fieldset style="width: 500px">
                            <legend class="etiquetaCabeceraFormulario">Ingreso de Datos</legend>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label1" runat="server" Text="Código: "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodigoG" runat="server" Width="50px"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtCodigoG_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodigoG" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" Text="Descripción:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDescripcionG" runat="server" Height="50px" TextMode="MultiLine" Width="300px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label3" runat="server" Text="Dias Decla. Vencido:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDiasDecVen" runat="server" Width="50px"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtDiasDecVen_FilteredTextBoxExtender" runat="server" TargetControlID="txtDiasDecVen" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4" runat="server" Text="Código Super: "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodSuper" runat="server" Width="50px"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%">
                                <tr>
                                    <td align="center" class="auto-style42">
                                        <asp:ImageButton ID="ImgBtnNuevo" runat="server" ImageUrl="~/icon/new.png" Width="50px" OnClick="ImgBtnNuevo_Click" />
                                        <br />
                                        <asp:Label ID="Label17" runat="server" Text="Nuevo"></asp:Label>
                                    </td>
                                    <td align="center">
                                        <asp:ImageButton ID="ImgBtnGuardar" runat="server" ImageUrl="~/icon/Save.png" Width="50px" OnClick="ImgBtnGuardar_Click" />
                                        <br />
                                        <asp:Label ID="Label18" runat="server" Text="Grabar"></asp:Label>
                                    </td>

                                    <td align="center">
                                        <asp:ImageButton ID="ImgBtnEliminar" runat="server" ImageUrl="~/icon/Eliminar1.png" Width="50px" OnClick="ImgBtnEliminar_Click" />
                                        <br />
                                        <asp:Label ID="Label19" runat="server" Text="Eliminar"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td valign="top">
                        <fieldset style="width: 600px">
                            <legend class="etiquetaCabeceraFormulario">Listado</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                                <asp:GridView ID="grdGruposSegmentos" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnSelectedIndexChanged="grdGruposSegmentos_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod.Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoGRDGRUPSEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesGRDGRUPSEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_GRUPO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Emp.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodEmpGRDGRUPSEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dias Dec.Ven.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasDecVEnGRDGRUPSEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_DECLARA_VENCIDO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Super">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSuperGRDGRUPSEG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUPER") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>

            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
