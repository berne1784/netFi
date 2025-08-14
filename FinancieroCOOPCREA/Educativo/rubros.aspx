<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rubros.aspx.cs" Inherits="Educativo_cursos" MasterPageFile="~/principal.master" Title="" UICulture="es" Culture="es-MX" %>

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
                            <asp:Label ID="Label5" runat="server" Text="Mantenimiento de rubros" CssClass="etiquetaCabeceraFormulario" Font-Size="25px"></asp:Label>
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
                                    <td>Codigo Rubro:</td>
                                    <td>
                                        <asp:TextBox ID="txtCodRubro" runat="server"></asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator1"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtCodRubro"
                                                        ValidationGroup="rubro"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Genera IVA:</td>
                                    <td>
                                        <asp:CheckBox ID="chkGenIva" runat="server" />
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>

                                        &nbsp;</td>
                                    <td>

                                        &nbsp;</td>
                                    <td>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label7" runat="server" Text="Considera Beca: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:CheckBox ID="chkConsideraBeca" runat="server" />

                                    </td>
                                </tr>
                                <tr>
                                    <td>Descripcion:</td>
                                    <td colspan="5">
                                        <asp:TextBox ID="txtDescripcion" runat="server" Width="300px" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator2"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtDescripcion"
                                                        ValidationGroup="rubro"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>                                   
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                    <td colspan="5">
                                        &nbsp;</td>                                    
                                </tr>
                                <tr>
                                    <td colspan="6" align="center">
                                        <asp:ImageButton ID="ibNuevo" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/new.png" ToolTip="Nuevo" OnClick="ibNuevo_Click" />
                                        <asp:ImageButton ID="ibGuardar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Save.png" ToolTip="Guardar" OnClick="ibGuardar_Click" ValidationGroup="rubro" />
                                        <asp:ImageButton ID="ibEliminar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Eliminar1.png" ToolTip="Eliminar" OnClick="ibEliminar_Click" ValidationGroup="rubro" />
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
                                    <td>Por codigo de rubro:</td>
                                    <td>
                                        <asp:RadioButton ID="rdCodRubro" runat="server" Checked="True" GroupName="bus" /></td>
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
                                    <td>Por descripcion:</td>
                                    <td><asp:RadioButton ID="rdDescripcion" runat="server" GroupName="bus" /></td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Listado</legend>                            

                            <asp:Panel ID="Panel1" runat="server" ScrollBars="vertical" Height="300px">
                                <asp:GridView ID="grdRubros" runat="server" AutoGenerateColumns="false" EmptyDataText="No hay datos..." CssClass="mGrid" OnRowCommand="grdCursos_RowCommand">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Ins.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUE" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_UNID_EDUCA") %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="Periodo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodoR" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("PER_CODIGO") %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodR" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_RUBRO") %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                      
                                        <asp:TemplateField HeaderText="Descripcion" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION") %>' Width="200px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IVA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIVA" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("GENERA_IVA") %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Beca">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBecaGRDRUBROS" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CONSIDERA_BECA") %>' Width="20px"></asp:Label>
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
