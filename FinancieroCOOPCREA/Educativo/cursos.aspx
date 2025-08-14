<%@ Page Language="C#" AutoEventWireup="true" CodeFile="cursos.aspx.cs" Inherits="Educativo_cursos" MasterPageFile="~/principal.master" Title="" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel" runat="server">

        <ContentTemplate>

            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <table width="100%" style="align-content: center">
                <tr>
                    <td align="center">
                        <legend>
                            <asp:Label ID="Label5" runat="server" Text="Mantenimiento de cursos" CssClass="etiquetaCabeceraFormulario" Font-Size="25px"></asp:Label>
                        </legend>
                    </td>
                </tr>
            </table>

            <br />

            <table width="100%">
                <tr>
                    <td valign="top">
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Ingreso de Información</legend>
                            <table>
                                <tr>
                                    <td>Institucion:</td>
                                    <td>
                                        <asp:DropDownList ID="ddlInstitucion" runat="server" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged"></asp:DropDownList></td>
                                    <td colspan="4"></td>
                                </tr>
                                <tr>
                                    <td>Cod. Periodo:</td>
                                    <td>
                                        <asp:DropDownList ID="ddlPeriodo" runat="server" OnSelectedIndexChanged="ddlPeriodo_SelectedIndexChanged"></asp:DropDownList></td>
                                    <td></td> 
                                    <td><%--Nivel:--%></td>                                   
                                    <td colspan="2">
                                        <%--<asp:DropDownList ID="ddlNivel" runat="server"></asp:DropDownList>--%></td>
                                </tr>
                                <tr>
                                    <td>Codigo:</td>
                                    <td>
                                        <asp:TextBox ID="txtCodCurso" runat="server"></asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator1"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtCodCurso"
                                                        ValidationGroup="curso"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Tutor:</td>
                                    <td>
                                        <asp:TextBox ID="txtTutor" runat="server" Width="200px"></asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator3"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtTutor"
                                                        ValidationGroup="curso"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Descripcion 1:</td>
                                    <td colspan="5">
                                        <asp:TextBox ID="txtDescripcion1" runat="server" Width="300px" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator2"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtDescripcion1"
                                                        ValidationGroup="curso"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>                                   
                                </tr>
                                <tr>
                                    <td>Descripcion 2:</td>
                                    <td colspan="5">
                                        <asp:TextBox ID="txtDescripcion2" runat="server" Width="300px" TextMode="MultiLine"></asp:TextBox>
                                    </td>                                    
                                </tr>
                                <tr>
                                    <td colspan="6" align="center">
                                        <asp:ImageButton ID="ibNuevo" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/new.png" ToolTip="Nuevo" OnClick="ibNuevo_Click" />
                                        <asp:ImageButton ID="ibGuardar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Save.png" ToolTip="Guardar" OnClick="ibGuardar_Click" ValidationGroup="curso" />
                                        <asp:ImageButton ID="ibEliminar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Eliminar1.png" ToolTip="Eliminar" OnClick="ibEliminar_Click" ValidationGroup="curso" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>

                    <td valign="top">
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Busqueda</legend>
                            <table>
                                <tr>
                                    <td>Por codigo de curso:</td>
                                    <td>
                                        <asp:RadioButton ID="rdCodCurso" runat="server" Checked="True" GroupName="bus" /></td>
                                    <td rowspan="3">
                                        <asp:TextBox ID="txtDatos" runat="server"></asp:TextBox>
                                    </td>
                                    <td rowspan="3">
                                        <asp:ImageButton ID="ibBuscar" Width="50px" Height="50px" runat="server" ImageUrl="~/icon/Buscar1.png" OnClick="ibBuscar_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label6" runat="server" Text="Por codigo de institucion:" Visible="False"></asp:Label>
                                    </td>
                                    <td><asp:RadioButton ID="rdCodInstitucion" runat="server" GroupName="bus" Visible="False" /></td>
                                </tr>
                                <tr>
                                    <td>Por descripcion 1:</td>
                                    <td><asp:RadioButton ID="rdDescripcion" runat="server" GroupName="bus" /></td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Listado</legend>                            

                            <asp:Panel ID="Panel1" runat="server" ScrollBars="vertical" Height="300px">
                                <asp:GridView ID="grdCursos" runat="server" AutoGenerateColumns="false" EmptyDataText="No hay datos..." CssClass="mGrid" OnRowCommand="grdCursos_RowCommand" Width="100%" OnRowCreated="grdCursos_RowCreated">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodC" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_CURSO") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ins.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUE" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_UNID_EDUCA") %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Per.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodoC" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("PER_CODIGO") %>' Width="30px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nivel">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("NIVEL") %>' Width="30px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Tutor" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTutor" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("TUTOR") %>' Width="100px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion 1" Visible="true" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion1" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION") %>' Width="100px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion 2" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion2" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION2") %>' Width="100px"></asp:Label>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
