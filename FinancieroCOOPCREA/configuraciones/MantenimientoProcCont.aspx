<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoProcCont.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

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
         .auto-style41 {
             width: 157px;
         }
         .auto-style44 {
             width: 217px;
         }
    </style>

    <script language="javascript" type="text/javascript">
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
      </script>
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
                        <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO PROCESOS CONTABLES" CssClass="etiquetaCabeceraFormulario"></asp:Label>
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
                                        <asp:TextBox ID="txtCodMoneda" runat="server" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged" Width="150px"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label6" runat="server" Text="Concepto:"></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtConcepto" runat="server" Width="338px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtConcepto"
                                                 ErrorMessage="El campo Concepto es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosContables"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style40">

                                        <asp:Label ID="Label3" runat="server" Text="Estado:"></asp:Label>

                                    </td>
                                    <td class="auto-style40">

                                        <asp:TextBox ID="txtEstadoConcepto" runat="server" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlEstadoConcepto" runat="server" OnSelectedIndexChanged="ddlEstadoConcepto_SelectedIndexChanged" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label19" runat="server" Text="Cód. Proceso:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodProcesoContable" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodProcesoContable"
                                                 ErrorMessage="El campo Proceso Contable es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosContables"
                                                 runat="server"/>
                                        <asp:Label ID="lblCodProceso" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label9" runat="server" Text="Cód. Grupo:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodGrupo" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodGrupo"
                                                 ErrorMessage="El campo Cód. Grupo es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosContables"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" Text="Cód. Contabiliza:" Width="90px"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodConta" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodConta"
                                                 ErrorMessage="El campo Cód. Contabiliza es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosContables"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label18" runat="server" Text="Cód. Tipo Doc.:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodTipoDoc" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodTipoDoc"
                                                 ErrorMessage="El campo Cód. Tipo Doc es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="ProcesosContables"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label10" runat="server" Text="Estado Cartera:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtEstado" runat="server" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlEstadoCartera" runat="server" OnSelectedIndexChanged="ddlEstadoCartera_SelectedIndexChanged" AutoPostBack="True">
                                        </asp:DropDownList>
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
                                                        <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda_Click" ToolTip="Guardar" Width="26px" validationgroup="ProcesosContables"/>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                </table>
                        </fieldset>
                    </td>
                    <td valign="top">
                        <fieldset style="width:640px">
                            <legend class="etiquetaCabeceraFormulario">Cabecera</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="125px" ScrollBars="Vertical">
                                <asp:GridView ID="grdCabProCont" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdBodegueros_RowCommand" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodProcContGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="20px" />
                                        </asp:TemplateField>                                        

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField> 
                                        
                                        <asp:TemplateField HeaderText="COM_ESTADO" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblComEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_ESTADO") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>   
                                        
                                        <%--<asp:TemplateField HeaderText="CODIGO_EMPRESA" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodEmpresaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>--%>  
                                        
                                        <asp:TemplateField HeaderText="TIPO_DOC_CODIGO" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoDocCodGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIP_DOC_CODIGO") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>      
                                        
                                        <asp:TemplateField HeaderText="CODIGO_MONEDA" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>    
                                        
                                        <asp:TemplateField HeaderText="PER_CODIGO" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodPeriodoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PER_CODIGO") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField> 
                                        
                                        <asp:TemplateField HeaderText="CODIGO_USUARIO" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField> 
                                        
                                        <asp:TemplateField HeaderText="CODIGO_CONTABILIZA" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodContaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONTABILIZA") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>   
                                        
                                        <asp:TemplateField HeaderText="CODIGO_GRUPO" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>  
                                        
                                        <asp:TemplateField HeaderText="Estado_cartera" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoCarteraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CARTERA") %>'></asp:Label>                                                                                               
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>                  

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" >
                                        
                                        <HeaderStyle Width="70px" />
                                        
                                        </asp:ButtonField>

                                        <%--<asp:ButtonField CommandName="nuevo" Text="Nuevo">
                                            <HeaderStyle Width="40px" />
                                        </asp:ButtonField>--%>
                                        <asp:ButtonField CommandName="EliminarCab" Text="Eliminar"> 
                                            <HeaderStyle Width="40px" />
                                            <ItemStyle ForeColor="Red" />
                                        </asp:ButtonField>
                                        <asp:ButtonField CommandName="Copiar" Text="Copiar"> 
                                            <HeaderStyle Width="40px" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                                </asp:Panel>
                            <asp:ValidationSummary 
                                                    ID="ValProcCont" 
                                                    runat="server" 
                                                    ForeColor="Red"
                                                    ShowSummary="true"
                                                    Width="301px"
                                                    Font-Size="12px" 
                                                    validationgroup="ProcesosContables"
                                                    HeaderText="Revisar los campos con error..." />
                        </fieldset>                        
                    </td>
                </tr>
                <caption>                    
                    <tr>
                        <td colspan="2"> 
                            <asp:Panel ID="Panel3" runat="server" Visible="False">
                                <fieldset style="width:100%;">
                                    <legend class="etiquetaCabeceraFormulario">Datos Detalle</legend>
                                <table id="datosDetalle" >
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4" runat="server" Text="Comprobante Reingreso:"></asp:Label>
                                    </td>
                                    <td class="auto-style41">
                                        <asp:CheckBox ID="chkReingreso" runat="server" />
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="Label11" runat="server" Text="Concepto:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtConceptoDet" runat="server" Width="223px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtConceptoDet"
                                                 ErrorMessage="El campo Concepto es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="DetalleProcesosContables"
                                                 runat="server"/>
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="Label14" runat="server" Text="Rango de Dias Iniciales:"></asp:Label>
                                    </td>
                                    <td class="auto-style44">
                                        <asp:TextBox ID="txtDiasIni" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtDiasIni"
                                                 ErrorMessage="El campo Rango de Dias Iniciales es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="DetalleProcesosContables"
                                                 runat="server"/>
                                    </td>
                                    <td rowspan="3">
                                        <table>
                                            <tr>
                                                <td>
                                                    &nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click">Agregar</asp:LinkButton></td>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label5" runat="server" Text="Cód. Tipo Cuenta:"></asp:Label>
                                    </td>
                                    <td class="auto-style41">
                                        <asp:TextBox ID="txtTipoCuenta" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipoCuenta" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoCuenta_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="Label12" runat="server" Text="Comprobante Credito y Debito:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCredDeb" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCredDeb" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCredDeb_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="Label15" runat="server" Text="Rango de Dias Finales:"></asp:Label>
                                    </td>
                                    <td class="auto-style44">
                                        <asp:TextBox ID="txtDiasFin" runat="server" Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtDiasFin"
                                                 ErrorMessage="El campo Rango de Dias Finales es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="DetalleProcesosContables"
                                                 runat="server"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label7" runat="server" Text="Cód. Cuenta:"></asp:Label>
                                    </td>
                                    <td class="auto-style41">
                                        <asp:TextBox ID="txtCodCuenta" runat="server" Width="67px" OnTextChanged="txtCodCuenta_TextChanged"></asp:TextBox>
                                        <asp:Button ID="btnCargaCuentas" runat="server" CssClass="botonesAbrePopUp" OnClick="btnCargaCuentas_Click" Text="..." />

                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                    OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                                    TargetControlID="btnCargaCuentas">
                                                </asp:ModalPopupExtender>
                                        <input id="Hidden1" type="hidden" />
                                        <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta"
                                                           Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                                        <asp:Label ID="lblMenCuenta" runat="server" Text=""></asp:Label>
                                        <asp:Label ID="lblNomCuenta" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtCodCuenta"
                                                 ErrorMessage="El campo Cód. Cuenta es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="DetalleProcesosContables"
                                                 runat="server"/>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label13" runat="server" Text="Numero de Linea:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNumLinea" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                 ControlToValidate="txtNumLinea"
                                                 ErrorMessage="El campo Numero de Linea es requerido"
                                                 Text="*"
                                                 ForeColor="Red"
                                                    validationgroup="DetalleProcesosContables"
                                                 runat="server"/>
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="Label16" runat="server" Text="Cód. Campo:"></asp:Label>
                                    </td>
                                    <td class="auto-style44">
                                        <asp:TextBox ID="txtCodCampo" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCodCampo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodCampo_SelectedIndexChanged">
                                        </asp:DropDownList>                                        
                                    </td>
                                </tr>
                            </table>
                                </fieldset>
                            </asp:Panel>  
                                <asp:ValidationSummary 
                                                    ID="DetalleProcesosContables" 
                                                    runat="server" 
                                                    ForeColor="Red"
                                                    ShowSummary="true"
                                                    Width="301px"
                                                    Font-Size="12px" 
                                                    validationgroup="DetalleProcesosContables"
                                                    HeaderText="Revisar los campos con error..." />                                                                                                                    
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Panel ID="Panel4" runat="server" Visible="False">
                                <fieldset style="width:640px">
                                <legend class="etiquetaCabeceraFormulario">Detalle</legend>
                                <asp:Panel ID="Panel2" runat="server" Height="112px" ScrollBars="Vertical" Width="1097px">
                                    <asp:GridView ID="grdDetProCont" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdUsuarios_RowCommand" Width="100%" EmptyDataText="No hay datos...">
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
                                            <asp:ButtonField CommandName="seleccionar2" Text="Seleccionar">
                                            <HeaderStyle Width="50px" />
                                            </asp:ButtonField>
                                            <%--<asp:ButtonField CommandName="eliminar" Text="Eliminar" >
                                            <ItemStyle ForeColor="Red" />
                                            </asp:ButtonField>--%>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </fieldset>
                            </asp:Panel>
                        </td>
                        <td>
                           <asp:ImageButton ID="ImageButton1" runat="server" CssClass="itemMenuSelec" Height="26px" ImageUrl="~/icon/document-new.png" OnClick="ImageButton1_Click" ToolTip="Nuevo" Width="26px" Visible="False" />                                    
                        </td>
                    </tr>
                </caption>
            </table>            
            <table width="100%">
                <tr>
                    <td>
                        <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label><asp:Label ID="lblDetalle" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblRowNum" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="pnlListado" style="display:none ;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=<%= txtTipoCuenta.Text %>&codigomoneda=<%= ddlMoneda.SelectedValue %>&textoretorno=Hidden1"
                    style="height: 500px; width: 900px;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
