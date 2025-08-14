<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AsignacionRubCursos.aspx.cs" Inherits="Educativo_AsignacionRubCursos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodCurso.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            document.getElementById('<%=ddlInstitucion.ClientID %>').value = window.parent.document.getElementById('Hiddeni1').value;

            __doPostBack("<%= txtCodCurso.UniqueID %>", "");
        }

        function NewExpanseOkayi1() {
            document.getElementById('<%=txtCodRubro.ClientID %>').value = window.parent.document.getElementById('Hiddeni2').value;
            document.getElementById('<%=ddlPeriodo.ClientID %>').value = window.parent.document.getElementById('Hiddeni3').value;

            __doPostBack("<%= txtCodRubro.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="Asignación de Rubros a Cursos" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table width="100%">
                            <tr>
                                <td valign="top">
                                    <fieldset>
                                        <legend class="etiquetaCabeceraFormulario">Ingreso de Información</legend>
                                        <table>
                                            <tr>
                                                <td>Institucion: </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlInstitucion" runat="server" AutoPostBack="True"></asp:DropDownList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Periodo:</td>
                                                <td>

                                                    <asp:DropDownList ID="ddlPeriodo" runat="server">
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>Cod. Cursos: </td>
                                                <td>
                                                    <asp:TextBox ID="txtCodCurso" runat="server" Enabled="false"></asp:TextBox><asp:LinkButton ID="lnkCursos" runat="server" Text="...." Font-Size="18px" OnClick="lnkAlumno_Click"></asp:LinkButton>
                                                    <input id="Hiddeni" type="hidden" /><input id="Hiddeni1" type="hidden" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Cod. Rubro:</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodRubro" runat="server" Enabled="false"></asp:TextBox><asp:LinkButton ID="lnkRubro" runat="server" Text="...." Font-Size="18px" OnClick="lnkRubro_Click"></asp:LinkButton>
                                                    <input id="Hiddeni2" type="hidden" /><input id="Hiddeni3" type="hidden" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Valor:</td>
                                                <td>

                                                    <asp:TextBox ID="txtValor" runat="server"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Orden:</td>
                                                <td>

                                                    <asp:TextBox ID="txtOrden" runat="server"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Mes:

                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlMes" runat="server">
                                                        <asp:ListItem Text="ENERO" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="FEBRERO" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="MARZO" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="ABRIL" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="MAYO" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="JUNIO" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="JULIO" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="AGOSTO" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="SEPTIEMBRE" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="OCTUBRE" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="NOVIEMBRE" Value="11"></asp:ListItem>
                                                        <asp:ListItem Text="DICIEMBRE" Value="12"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="8" align="center">
                                                    <br />
                                                    <asp:ImageButton ID="ibNuevo" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/new.png" OnClick="ibNuevo_Click1" ToolTip="Nuevo" />
                                                    <asp:ImageButton ID="ibGuardar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Save.png" OnClick="ibGuardar_Click" ToolTip="Guardar" />
                                                    <asp:ImageButton ID="ibEliminar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Eliminar1.png" OnClick="ibEliminar_Click" ToolTip="Eliminar" />
                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                                <td valign="top">
                                    <fieldset>
                                        <legend class="etiquetaCabeceraFormulario">Lista</legend>
                                        <table>
                                            <tr>
                                                <td align="center">
                                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" TextAlign="Left">
                                                        <asp:ListItem Value="C" Selected="True">Por Código Rubro: </asp:ListItem>
                                                        <asp:ListItem Value="I">Por Cod. Curso</asp:ListItem>
                                                        <asp:ListItem Value="N">Por Mes: </asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtdato" runat="server"></asp:TextBox>
                                                </td>
                                                <td align="center">
                                                    <asp:ImageButton ID="imgBtnBuscar" runat="server" ImageUrl="~/icon/Buscar1.png" OnClick="imgBtnBuscar_Click" Width="40px" />
                                                    <br />
                                                    <asp:Label ID="Label2" runat="server" Text="Buscar"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical">
                                            <asp:GridView ID="grdRubAsigCursos" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdRubAsigCursos_RowCommand" EmptyDataText="No Existen Registros...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Institucion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodInsGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("codigo_unid_educa") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Periodo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPerCodigoGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("per_codigo") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Curso">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCursoGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("codigo_curso") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Rubro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodRubroGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("codigo_rubro") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("valor") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Orden">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOrdenGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("orden") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Mes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoMesGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("mes_aplica") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Mes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMesGRDRUBASIGCUR" runat="server" ReadOnly="true" Text='<%# Eval("nombre_mes") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />

                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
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
