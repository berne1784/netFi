<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="RelacionProcesosCartera.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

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
                        <asp:Label ID="Label1" runat="server" Text="RELACION PROCESOS DE CARTERA" CssClass="etiquetaCabeceraFormulario"></asp:Label>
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
                                        <asp:Label ID="Label8" runat="server" Text="Moneda"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodMoneda" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged" Width="150px"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label6" runat="server" Text="Descripción Relación:"></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtDescRelacion" runat="server" Width="302px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtDescRelacion"
                                                 Text="*"
                                                 ErrorMessage="El campo Descripcion Relacion es requerido"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style40">

                                        <asp:Label ID="Label3" runat="server" Text="Cód. Relación Padre:"></asp:Label>

                                    </td>
                                    <td class="auto-style40">

                                        <asp:TextBox ID="txtCodRelPadre" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodRelPadre"
                                                 Text="*"
                                                 ErrorMessage="El campo Cod. Relacion Padre es requerido"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" Text="Cód. Relación:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodRel" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodRel"
                                                 Text="*"
                                                 ErrorMessage="El campo Cod. Relacion es requerido"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label19" runat="server" Text="Cód. Proceso:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodProcesoContable" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlDescProcContable" runat="server" AutoPostBack="True" Width="100px" OnSelectedIndexChanged="ddlDescProcContable_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodProcesoContable"
                                                 ErrorMessage="El campo Cod. Proceso es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                 validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                        <asp:Label ID="lblCodProceso" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label9" runat="server" Text="Proceso Contable:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDescProceso" runat="server" Width="302px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtDescProceso"
                                                 ErrorMessage="El campo Proceso Contable es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                 validationgroup="ProcesosCartera"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" Text="Cód. Grupo:" Width="90px"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodGrupo" runat="server" Width="30px" Enabled="False" OnTextChanged="txtCodGrupo_TextChanged"></asp:TextBox> 
                                        <asp:DropDownList ID="ddlCodGrupo" runat="server" OnSelectedIndexChanged="ddlCodGrupo_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>   
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label18" runat="server" Text="Cód. Transacción:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodTransaccion" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodTransaccion"
                                                 ErrorMessage="El campo Cód. Transaccion es requerido"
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
                        <table width="100%">
                            <tr>
                                <td>
                                    <fieldset style="width:300px">
                                <legend class="etiquetaCabeceraFormulario">Detalle Contabilización de Proceso Contable</legend>
                                <asp:Panel ID="Panel2" runat="server" Height="160px" ScrollBars="Vertical" Width="448px">
                                    <asp:GridView ID="grdDetProCont" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%" EmptyDataText="No hay datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Reingreso">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReingreso" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_REINGRESO") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%--<HeaderStyle Width="70px" />--%></asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cód. Tipo Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodTipoCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIP_CUE_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%--<HeaderStyle Width="170px" />--%></asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cód. Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%--<HeaderStyle Width="100px" />--%></asp:TemplateField>
                                            <asp:TemplateField HeaderText="Concepto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConceptoDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CONCEPTO") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%--<HeaderStyle Width="300px" />--%></asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cred. Deb.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCredDeb" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CRE_DEB") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--<asp:TemplateField HeaderText="COM_COMPROMISO" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComCompromiso" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_COMPROMISO") %>'></asp:Label>
                                                </ItemTemplate>
                                           </asp:TemplateField>--%>

                                           <%--<asp:TemplateField HeaderText="COM_DEVEN_GA" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComDevenga" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_DEVEN_GA") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                            <%--<asp:TemplateField HeaderText="COM_DEVEN_IN" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComDevenIn" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_DEVEN_IN") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                            <asp:TemplateField HeaderText="Num. Linea">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumLinea" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_LINEA") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CODIGO_EMPRESA" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoEmp" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CODIGO_PROC_CONTABLE" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProcCont" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CODIGO_MONEDA" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMoneda" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>

                                            <%--<asp:TemplateField HeaderText="PER_CODIGO" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoPeriodo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PER_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                            <asp:TemplateField HeaderText="Rango Dias Ini.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiasIni" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RANGO_DIAS_INI") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%-- <HeaderStyle Width="150px" />--%></asp:TemplateField>
                                            <asp:TemplateField HeaderText="Rango Dias Fin.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiasFin" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RANGO_DIAS_FIN") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%--<HeaderStyle Width="150px" />--%></asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cód. Campo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodCampo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                                </ItemTemplate>
                                                <%--<HeaderStyle Width="100px" />--%></asp:TemplateField>
                                            <%--<asp:ButtonField CommandName="eliminar" Text="Eliminar" >
                                            <ItemStyle ForeColor="Red" />
                                            </asp:ButtonField>--%>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </fieldset>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Busqueda</legend>
                            <table width="50%">
                                <tr>
                                    <td align="center">

                                        <asp:Label ID="Label20" runat="server" Text="Código (0) Busca todo" ForeColor="#006600"></asp:Label>

                                    </td>
                                </tr>
                            </table>
                            <table>
                                <tr>
                                    <td>
                                        Por Cód. Rel. Padre:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiltroPadre" runat="server" Width="30px"></asp:TextBox>
                                    </td>
                                    <td rowspan="3">
                                        &nbsp;</td>
                                    <td rowspan="3">
                                        <asp:ImageButton ID="ImageButton2" runat="server" Height="50px" CssClass="itemMenuSelec"
                                        ImageUrl="~/icon/gtk-find.png" Width="50px" OnClick="ImageButton2_Click"/>
                                    </td>
                                    <td rowspan="3">
                                        <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Por Cód. Relación:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiltroRelacion" runat="server" Width="30px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Por Cód. Grupo:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiltroGrupo" runat="server" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlFiltroGrupo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlFiltroGrupo_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                </tr>
                            </table>

                            </fieldset>
                        <fieldset style="width:640px">
                            <legend class="etiquetaCabeceraFormulario">Relación</legend>                            
                            <asp:Panel ID="Panel1" runat="server" Height="300px" ScrollBars="Vertical" Width="650px">
                                <asp:GridView ID="grdRelacionCartera" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdRelacionCartera_RowCommand" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Relación Padre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodRelPadreGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_RELA_PADRE") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>  

                                        <asp:TemplateField HeaderText="Relación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodRelGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_RELACION") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>  
                                        
                                        <asp:TemplateField HeaderText="Desc. Relación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescRelGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_RELACION") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>    
                                        
                                        <asp:TemplateField HeaderText="Proc. Cont">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodProcContGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Desc. Proceso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescProcGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_PROCESO") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Moneda" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Transacción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTransGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>
                                                                                                                                                                                                                                                                             
                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" >                                        
                                            <%--<HeaderStyle Width="70px" />--%>                                        
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="EliminarCab" Text="Eliminar"> 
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

<%--            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="pnlListado" style="display:none ;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=<%= txtTipoCuenta.Text %>&codigomoneda=<%= ddlMoneda.SelectedValue %>&textoretorno=Hidden1"
                    style="height: 500px; width: 900px;"></iframe>
            </div>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
