<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ParamCalificaCartera.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
     <style type="text/css">
        .EstiloLabel1 {
            Font-Size: 13pt;
            color: #000066;
            font-weight: bold;
        }
         .auto-style40 {
             height: 22px;
         }
         </style>

    <%--<script language="javascript" type="text/javascript">
         document.onkeypress = KeyPressed;

         function ValidNum(e) {
             var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
             return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
         }


         function KeyPressed(e)
         { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

         function NewExpanseOkay() {
             document.getElementById('<%=txtCodCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
             __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
          }
          
         function Cancelar() {
            
          }
      </script>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="PARAMETROS DE CALIFICACION DE CARTERA" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td valign="top">
                        <fieldset style="width:450px">
                            <legend class="etiquetaCabeceraFormulario">Datos Cabecera</legend>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" Text="Cód. Grupo:" Width="90px"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodGrupo0" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCodGrupo0" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodGrupo_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label6" runat="server" Text="Calificación:"></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtCalificacion" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCalificacion"
                                                 Text="*"
                                                 ErrorMessage="El campo Calificacion es requerido"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style40">

                                        <asp:Label ID="Label3" runat="server" Text="Dia Minimo:"></asp:Label>

                                    </td>
                                    <td class="auto-style40">

                                        <asp:TextBox ID="txtDiaMinimo" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtDiaMinimo"
                                                 Text="*"
                                                 ErrorMessage="El campo Dia Minimo: es requerido"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" Text="Dia Maximo:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDiaMaximo" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtDiaMaximo"
                                                 Text="*"
                                                 ErrorMessage="El campo Dia Maximo es requerido"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label19" runat="server" Text="Porcentaje Minimo:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtPorcMinimo" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtPorcMinimo"
                                                 ErrorMessage="El campo Porcentaje Minimo es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                 validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label9" runat="server" Text="Porcentaje Maximo:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtPorcMaximo" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtPorcMaximo"
                                                 ErrorMessage="El campo Porcentaje Maximo es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                 validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <table>
                                                <tr>
                                                    <td style="width: 100px" align="center">
                                                        <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" Width="26px" ToolTip="Nuevo" OnClick="ibNuevo_Click" />
                                                    </td>
                                                    <td style="width: 100px" align="center">
                                                        <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda_Click" ToolTip="Guardar" Width="26px" validationgroup="ProcesosCartera"/>
                                                    </td>
                                                </tr>
                                            </table>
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
                                    <td>
                                        Por Cód. Grupo:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiltroGrupo" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlFiltroGrupo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlFiltroGrupo_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        <asp:ImageButton ID="ImageButton2" runat="server" Height="50px" CssClass="itemMenuSelec"
                                        ImageUrl="~/icon/gtk-find.png" Width="50px" OnClick="ImageButton2_Click"/>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                            </table>

                            </fieldset>
                        <fieldset style="width:640px">
                            <legend class="etiquetaCabeceraFormulario">Parametros Calificación Cartera</legend>                            
                            <asp:Panel ID="Panel1" runat="server" Height="125px" ScrollBars="Vertical" Width="650px">
                                <asp:GridView ID="grdParamCalCartera" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdRelacionCartera_RowCommand" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodEmpresaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>  

                                        <asp:TemplateField HeaderText="Cod. Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>  
                                        
                                        <asp:TemplateField HeaderText="Calificacion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCalificacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CALIFICACION") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>    
                                        
                                        <asp:TemplateField HeaderText="Dia Minimo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasMinGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_MIN") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dia Maximo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiaMaxGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_MAX") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Procentaje Minimo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPorcMinGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PORCENTAJE_MIN") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Porcentaje Maximo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPorcMaxGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PORCENTAJE_MAX") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>
                                                                                                                                                                                                                                                                             
                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" >                                        
                                            <%--<HeaderStyle Width="70px" />--%>                                        
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="Eliminar" Text="Eliminar"> 
                                            <%--<HeaderStyle Width="40px" />--%>
                                            <ItemStyle ForeColor="Red" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                                </asp:Panel>                            
                        </fieldset>                        
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:ValidationSummary 
                                                    ID="ValProcCart" 
                                                    runat="server" 
                                                    ForeColor="Red"
                                                    ShowSummary="true"
                                                    Width="301px"
                                                    Font-Size="12px" 
                                                    validationgroup="ProcesosCartera"
                                                    HeaderText="Revisar los campos con error..." />
                    </td>
                </tr>
            </table>  
            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>         
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
