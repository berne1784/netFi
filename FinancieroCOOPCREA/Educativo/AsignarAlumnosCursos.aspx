<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AsignarAlumnosCursos.aspx.cs" Inherits="Educativo_AsignarAlumnosCursos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodAlumno.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            document.getElementById('<%=ddlInstitucion.ClientID %>').value = window.parent.document.getElementById('Hiddeni1').value;

            __doPostBack("<%= txtCodAlumno.UniqueID %>", "");
        }

        function NewExpanseOkayi1() {
            document.getElementById('<%=txtCodCurso.ClientID %>').value = window.parent.document.getElementById('Hiddeni2').value;
            document.getElementById('<%=ddlPeriodo.ClientID %>').value = window.parent.document.getElementById('Hiddeni3').value;

            __doPostBack("<%= txtCodCurso.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="Asignación de Alumnos a Cursos" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table width="100%">
                            <tr>
                                <td valign="top">
                                    <fieldset style="width:300px">
                                        <legend class="etiquetaCabeceraFormulario">Ingreso de la Información</legend>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="Unid.Educa.: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlInstitucion" runat="server" AutoPostBack="True" Width="200px"></asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label3" runat="server" Text="Alumno: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodAlumno" runat="server" Enabled="false"></asp:TextBox><asp:LinkButton ID="lnkAlumno" runat="server" Text="...." Font-Size="18px" OnClick="lnkAlumno_Click"></asp:LinkButton>
                                                <input id="Hiddeni" type="hidden" /><input id="Hiddeni1" type="hidden" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label4" runat="server" Text="Periodo: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlPeriodo" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label5" runat="server" Text="Curso: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodCurso" runat="server" Enabled="false"></asp:TextBox><asp:LinkButton ID="lnkCursos" runat="server" Text="...." Font-Size="18px" OnClick="lnkCursos_Click"></asp:LinkButton>
                                                <input id="Hiddeni2" type="hidden" />
                                                <input id="Hiddeni3" type="hidden" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <table width="100%">
                                                    <tr>
                                                        <td align="center">
                                                            <asp:ImageButton ID="imgBtnNuevo" runat="server" ImageUrl="~/icon/new.png" OnClick="imgBtnNuevo_Click" Width="40px" />
                                                            <br />
                                                            <asp:Label ID="Label6" runat="server" Text="Nuevo"></asp:Label>
                                                        </td>
                                                        <td align="center">
                                                             <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/icon/Save.png" OnClick="ImageButton2_Click" Width="40px" />
                                                            <br />
                                                            <asp:Label ID="Label7" runat="server" Text="Guardar"></asp:Label>
                                                        </td>
                                                        <td align="center">
                                                             <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/icon/Eliminar1.png" OnClick="ImageButton3_Click" Width="40px" />
                                                            <br />
                                                            <asp:Label ID="Label8" runat="server" Text="Eliminar"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                        </fieldset>
                                </td>
                                <td valign="top">
                                    <fieldset style="width:645px">
                                        <legend class="etiquetaCabeceraFormulario">Lista</legend>
                                        <table>
                                            <tr>
                                                <td align="justify">
                                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" TextAlign="Left">
                                                        <asp:ListItem Value="CA" Selected="True">Por Código Alumno: </asp:ListItem>
                                                        <asp:ListItem Value="PE">Por Periodo: </asp:ListItem>
                                                        <asp:ListItem Value="CC">Por Codigo Curso: </asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtdato" runat="server"></asp:TextBox>
                                                </td>
                                                <td align="center">
                                                    <asp:ImageButton ID="imgBtnBuscar" runat="server" ImageUrl="~/icon/Buscar1.png" OnClick="imgBtnBuscar_Click" Width="40px" />
                                                    <br />
                                                    <asp:Label ID="Label9" runat="server" Text="Buscar"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:Panel ID="Panel1" runat="server" Height="300px" Width="815px" ScrollBars="Vertical">
                                            <asp:GridView ID="grdAsigAlumnosCursos" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdAsigAlumnosCursos_RowCommand" EmptyDataText="No Existen Registros...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Institucion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodInsGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("codigo_unid_educa") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nom.Ins.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomInsGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("nombre_unid_educa") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Alumno">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodAlumnoGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("codigo_alumno") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                     <asp:TemplateField HeaderText="Nom.Alumno">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomAlumnoGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("nombre_alumno") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Curso">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodCursoGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("codigo_curso") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Desc.Curso">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripCursoGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("Descripcion_curso") %>' Width="87px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Per.Cod.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPerCodigoGRDALUCUR" runat="server" ReadOnly="true" Text='<%# Eval("per_codigo") %>' Width="87px"></asp:Label>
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
