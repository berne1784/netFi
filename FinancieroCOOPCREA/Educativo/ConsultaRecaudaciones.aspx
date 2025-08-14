<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ConsultaRecaudaciones.aspx.cs" Inherits="Educativo_ConsultaRecaudaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
         function NewExpanseOkayi() {
            document.getElementById('<%=txtCodAlumno.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;

            __doPostBack("<%= txtCodAlumno.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="CONSULTA DE RUBROS POR PAGAR" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Unidad Educativa: "></asp:Label>
                                </td>
                                <td>

                                    <asp:DropDownList ID="ddlUnidadEducativa" runat="server" AutoPostBack="True">
                                    </asp:DropDownList>

                                </td>
                                <td>

                                    <asp:Label ID="Label5" runat="server" Text="Cuenta: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtCuentaUnidEduca" runat="server" Enabled="False" Width="90px"></asp:TextBox>

                                </td>
                                <td>

                                    <asp:Label ID="Label6" runat="server" Text="Num.ID.: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtIdUnidEduca" runat="server" Enabled="False" Width="90px"></asp:TextBox>

                                </td>
                                <td>
                                    <asp:Label ID="Label11" runat="server" Text="Periodo: "></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlPeriodo" runat="server">
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:Label ID="lblCodProducto" runat="server" Visible="false"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label2" runat="server" Text="ALUMNO: "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodAlumno" runat="server" Width="70px" AutoPostBack="True" OnTextChanged="txtCodAlumno_TextChanged"></asp:TextBox>
                                    <asp:TextBox ID="txtNomAlumno" runat="server" Width="345px" Enabled="False"></asp:TextBox>
                                    <asp:Button ID="btnListaAlumnos" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnListaAlumnos_Click" />
                                    <input id="Hiddeni" type="hidden" /><input id="Hiddeni1" type="hidden" />
                                </td>
                                <td>
                                    <asp:Label ID="Label12" runat="server" Text="Cod.Curso: "></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodCurso" runat="server" Width="80px" Enabled="False"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                            <asp:GridView ID="grdRecaudacion" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No existen registro de rubros a cancelar...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Rubro">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoRubroGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_RUBRO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Mes">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMesAplicanGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("MES_APLICA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom.Mes">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomMesGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE_MES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="VAL.ORI.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorOriginalGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_ORIGINAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Beca">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodBecaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_BECA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="VALOR">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("VALOR") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="Label10" runat="server" Text="TOTAL: " Font-Size="13pt"></asp:Label>
                        <asp:Label ID="lblTotal" runat="server" Font-Bold="True" Font-Size="13pt" ForeColor="#000066"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="btnNuevo" runat="server" Text="NUEVA CONSULTA" CssClass="botonesGrandesFormularios" OnClick="btnNuevo_Click" />
                    </td>
                </tr>
            </table>

             <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
