<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ReportesEspeciales.aspx.cs" Inherits="ReportesEspeciales" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    
    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />

    <script language="javascript" type="text/javascript">
       
        document.onkeypress = KeyPressed;
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        
        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkayG').click();
            
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelG').click();
        }
        
        function Cancelar2() {
        }

        function CancelarG() {
        }

        
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:Panel ID="pnlReportesEspeciales" runat="server">
                <div class="modal-container" style="width: 1050px;">
                    <div class="modal-header">
                        <h3>Reportes Especiales</h3>
                        <span class="fa fa-times-circle color-desire txt-big modal-close" onclick="cancel();"></span>
                    </div>

                    <div class="modal-content">
                        <fieldset>
            <table width="100%">
                <tr>
                    <td>

                        <asp:RadioButton ID="rblBalanceGeneral" runat="server" Text="Balance General" Checked="True" AutoPostBack="True" OnCheckedChanged="rblBalanceGeneral_CheckedChanged" />

                    </td>
                    <td>

                        <asp:RadioButton ID="rblBalanceComprobacion" runat="server" Text="Balance Comprobación" AutoPostBack="True" OnCheckedChanged="rblBalanceComprobacion_CheckedChanged" />

                    </td>
                    <td>

                        <asp:RadioButton ID="rblBalanceResultados" runat="server" AutoPostBack="True" OnCheckedChanged="rblBalanceResultados_CheckedChanged" Text="Balance Resultados" />

                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">

                        <asp:CheckBox ID="chkBalanceMensual" runat="server" Text="Balance Mensual" AutoPostBack="True" />

                    </td>
                    <td class="auto-style1">

                        <asp:RadioButton ID="rbBalanceLiquidez" runat="server" OnCheckedChanged="rbBalanceLiquidez_CheckedChanged" Text="Balance Liquidez" AutoPostBack="True" />

                    </td>
                </tr>
                <tr>
                    <td>

                    </td>
                    <td>

                        <asp:Label ID="lblEtiEstruc" runat="server" Text="Estructura: " Visible="False"></asp:Label>
                        <asp:TextBox ID="txtCodEstructura" runat="server" Height="19px" ReadOnly="True" Visible="False" Width="40px"></asp:TextBox>
                        <asp:DropDownList ID="ddlCodEstructura" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodEstructura_SelectedIndexChanged" Visible="False">
                            <asp:ListItem Value="F11">Liquidez Mensual</asp:ListItem>
                            <asp:ListItem Value="F12">Liquidez Quincenal</asp:ListItem>
                            <asp:ListItem Value="F13">Liquidez Diario</asp:ListItem>
                            <asp:ListItem Value="F14">Liquidez Semanal</asp:ListItem>
                        </asp:DropDownList>

                    </td>
                </tr>
            </table>
          </fieldset>
          
           <asp:Panel ID="pnlFechas" runat="server" Visible="False"> 
            <fieldset>            
                <table width="100%">
                    <tr>
                        <td>

                            <asp:Label ID="Label5" runat="server" Text="Fecha Inicial : "></asp:Label>

                        </td>
                        <td>
                             <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True"></asp:TextBox>
                                                                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaInicial">
                                                                            </asp:CalendarExtender>
                                                                            <asp:Image ID="Image2" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                                            <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                                            </asp:MaskedEditExtender>
                        </td>
                        <td>

                            <asp:Label ID="Label6" runat="server" Text="Fecha Final : "></asp:Label>

                        </td>
                        <td>
                             <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="True"></asp:TextBox>
                                                                            <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFechaFinal">
                                                                            </asp:CalendarExtender>
                                                                            <asp:Image ID="Image3" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                                            <asp:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                                            </asp:MaskedEditExtender>
                        </td>
                    </tr>
                </table>          
           </fieldset>
         </asp:Panel>

          <asp:Panel ID="pnlMeses" runat="server">
            <fieldset>

                <legend class="etiquetaCabeceraFormulario">MESES</legend>
                
            <table width="100%">
                <tr>
                    <td>

                        <asp:CheckBox ID="chk1" runat="server" Text="Enero" AutoPostBack="True" />

                    </td>
                    <td>

                        <asp:CheckBox ID="chk2" runat="server" Text="Febrero" AutoPostBack="True" />

                    </td>
                    <td>

                        <asp:CheckBox ID="chk3" runat="server" Text="Marzo" AutoPostBack="True" />

                    </td>
                    <td>
                        <asp:CheckBox ID="chk4" runat="server" Text="Abril" AutoPostBack="True" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chk5" runat="server" Text="Mayo" AutoPostBack="True" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chk6" runat="server" Text="Junio" AutoPostBack="True" />
                    </td>
                </tr>
                <tr>
                    <td>

                        <asp:CheckBox ID="chk7" runat="server" Text="Julio" AutoPostBack="True" />

                    </td>
                    <td>
                        <asp:CheckBox ID="chk8" runat="server" Text="Agosto" AutoPostBack="True" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chk9" runat="server" Text="Septiembre" AutoPostBack="True" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chk10" runat="server" Text="Octubre" AutoPostBack="True" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chk11" runat="server" Text="Noviembre" AutoPostBack="True" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chk12" runat="server" Text="Diciembre" AutoPostBack="True" />
                    </td>
                </tr>
               
            </table>         
           </fieldset>
         </asp:Panel>

            <fieldset>
            <table>
                <tr>
                    <td>

                        <asp:Label ID="Label1" runat="server" Text="Periodo Contable"></asp:Label>

                    </td>
                    <td>

                        <asp:DropDownList ID="ddlPeriodoContable" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlPeriodoContable_SelectedIndexChanged">
                        </asp:DropDownList>

                    </td>
                    <td>
                        <asp:Panel ID="pnlMeses1" runat="server">
                        <asp:CheckBox ID="chkFechaCorte" runat="server" Text="Fecha Corte" AutoPostBack="True" />                                                

                        <asp:TextBox ID="txtFechaCorte" runat="server" AutoPostBack="True"></asp:TextBox>
                                                                            <asp:CalendarExtender ID="dpNacSocio_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaCorte">
                                                                            </asp:CalendarExtender>
                                                                            <asp:Image ID="Image1" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                                            <asp:MaskedEditExtender ID="dpNacSocio_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaCorte" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                                            </asp:MaskedEditExtender>
                     </asp:Panel>
                    </td>
                </tr>
            </table>
         </fieldset>
            <table width="100%">
                <tr>
                    <td>
                        <fieldset>
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:Label ID="Label2" runat="server" Text="Codigo Inicial : "></asp:Label>

                                </td>
                                <td>
                                    
                                    <asp:TextBox ID="txtCodInicial" runat="server" OnTextChanged="txtCodInicial_TextChanged" AutoPostBack="True"></asp:TextBox>
                                     
                                     
                                    <asp:Button ID="btnCodInicial" runat="server" CssClass="botonesAbrePopUp" OnClick="btnCodInicial_Click" Text="...." />
                                     
                                     
                                </td>
                                <td>
                                   
                                </td>
                                
                            </tr>
                            <tr>
                                <td>

                                </td>
                                <td>

                                    <asp:Label ID="lblNomCuentaInicial" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Green"></asp:Label>
                                    <asp:Label ID="lblI" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblCod" runat="server" Visible="False"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td>

                                    <asp:Label ID="Label3" runat="server" Text="Codigo Final : "></asp:Label>

                                </td>
                                <td>
                                    
                                    <asp:TextBox ID="txtCodFinal" runat="server" AutoPostBack="True" OnTextChanged="txtCodFinal_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnCodFinal" runat="server" Text="...." OnClick="btnCodFinal_Click" CssClass="botonesAbrePopUp" />
                                    
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    
                                </td>
                                <td>

                                    <asp:Label ID="lblNomCuentaFinal" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Green"></asp:Label>
                                    <asp:Label ID="lblF" runat="server" Visible="False"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td class="auto-style1">

                                    <asp:Label ID="Label4" runat="server" Text="Sucursal : "></asp:Label>

                                </td>
                                <td class="auto-style1">
                                    
                                    <asp:DropDownList ID="ddlSucursal" runat="server">
                                    </asp:DropDownList>
                                    
                                </td>
                            </tr>
                            <tr>
                                <td>

                                    &nbsp;</td>
                                <td>

                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:CheckBox ID="chkConsolidado" runat="server" Text="Consolidado" AutoPostBack="True" />

                                    </td>
                            </tr>
                        </table>
                       </fieldset>

                      <asp:Panel ID="pnlOpciones" runat="server">
                        <fieldset>                            
                        <table width="100%" style="height:55px">
                            <tr>
                                <td>

                                    <asp:CheckBox ID="chkCuentasSaldo0" runat="server" Text="Cuentas Saldo 0" AutoPostBack="True" />

                                </td>
                                <td>

                                    <asp:RadioButton ID="rblAuxiliares" runat="server" Text="Auxiliares" AutoPostBack="True" OnCheckedChanged="rblAuxiliares_CheckedChanged" />

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:CheckBox ID="chkConsideraCierrePeriodo" runat="server" Text="Cosidera Cierre del Periodo" Checked="True" AutoPostBack="True" />

                                </td>
                                <td>

                                    <asp:RadioButton ID="rblGrupos" runat="server" Text="Grupos" Checked="True" AutoPostBack="True" OnCheckedChanged="rblGrupos_CheckedChanged" />

                                </td>
                            </tr>
                        </table>                       
                       </fieldset>
                     </asp:Panel>
                        <table width="100%">
                            <tr>
                                <td align="center">

                                    <asp:Button ID="btnGenerarRep" runat="server" Text="VER EN  PANTALLA" OnClick="btnGenerarRep_Click" CssClass="botonesFormularios" Height="30px" Width="170px" />

                                    <asp:Button ID="btnExcel" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="btnExcel_Click" Text="Generar Archivo Excel" Width="170px" />

                                </td>
                            </tr>
                            <tr>
                                <td align="center">

                                    <asp:Button ID="btnGenXML" runat="server" CssClass="botonesFormularios" Height="30px" Text="Generar Archivo .Zip" Width="170px" OnClick="btnGenXML_Click" Visible="False" />
                                    <asp:Button ID="btnGenExcel" runat="server" CssClass="botonesFormularios" Height="30px" Text="Generar Archivo Excel" Width="170px" OnClick="btnGenExcel_Click" Visible="False" />

                                </td>
                            </tr>
                        </table>

                    </td>
                    <td valign="top">
                      <fieldset>
                          <legend class="etiquetaCabeceraFormulario">NIVELES</legend>
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto" Height="144px">
                            <asp:GridView ID="grdNiveles" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnSelectedIndexChanged="grdNiveles_SelectedIndexChanged">
                                <Columns>                                    
                                     <asp:TemplateField HeaderText="VALOR">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParValorGRD" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("PAR_VALOR") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                     <asp:TemplateField HeaderText="DESCRIPCIÓN">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcioGRD" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("PAR_DESCRIPCION") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                   
                                </Columns>
                                <SelectedRowStyle BackColor="Yellow" />
                                <HeaderStyle CssClass="bg-high-blue table-header color-white" />
                            </asp:GridView>
                        </asp:Panel>
                      </fieldset>
                    </td>
                </tr>
                
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:Label ID="lblValor" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>
                      </td>
                </tr>
            </table>
                    </div>

                </div>


            
                </asp:Panel>
            <%--CssClass="auto-style2"--%>
            <asp:Panel ID="pnlPlanCuentas" runat="server" Visible="false" CssClass="modal-container" style="width: 700px;">
                <div class="modal-header">
                    <h3>PLAN DE CUENTAS</h3>
                </div>
                <div class="modal-content">
                    <fieldset style="width:560px">
           <asp:Panel ID="Panel3" runat="server">
            <table width="100%">
                <tr>
                    <td>
                       <fieldset>
                        <asp:Panel ID="Panel4" runat="server" ScrollBars="Auto" Width="554px" CssClass="tablaFija" Height="150px">
                            <asp:GridView ID="grdPlanCuentas" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnSelectedIndexChanged="grdPlanCuentas_SelectedIndexChanged">
                                <Columns>
                                    <asp:TemplateField HeaderText="NUM. CTA." ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodCuenta" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("cue_codigo") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    <asp:TemplateField HeaderText="DESCRIPCION"  ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuenDes" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("cue_descripcion") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TIPO"  ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCueGrupoMov" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("cue_grup_mov") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    
                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                </Columns>
                                <HeaderStyle CssClass="tableHeader table-header color-white bg-high-blue" />
                                <SelectedRowStyle BackColor="Yellow" />
                            </asp:GridView>
                        </asp:Panel>
                      </fieldset>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                      <fieldset>
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:Label ID="Label7" runat="server" Text="Número Cuenta : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtNumCuenta" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                   
                                    <asp:Label ID="Label8" runat="server" Text="Nombre Cuenta : "></asp:Label>
                                   
                                </td>
                                <td>

                                    <asp:TextBox ID="txtNomCuenta" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                        </table>
                       </fieldset>

                        
                       <fieldset>
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:RadioButton ID="rbMovimiento" runat="server" Text="Movimiento" AutoPostBack="True" Checked="True" OnCheckedChanged="rbMovimiento_CheckedChanged" />

                                </td>
                                <td>

                                    <asp:RadioButton ID="rbGrupo" runat="server" Text="Grupo" AutoPostBack="True" OnCheckedChanged="rbGrupo_CheckedChanged" />

                                </td>
                                <td>

                                    <asp:RadioButton ID="rbTodo" runat="server" Text="Todo" AutoPostBack="True" OnCheckedChanged="rbTodo_CheckedChanged" />

                                </td>
                            </tr>
                        </table>
                       </fieldset>
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Button ID="btnAceptar" runat="server" Text="ACEPTAR" OnClick="btnAceptar_Click" CssClass="botonesFormularios" Height="30px" Width="100px" />
                                </td>
                                <td>
                                    <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" OnClick="btnBuscar_Click" CssClass="botonesFormularios" Height="30px" Width="100px" />
                                </td>
                                <td>

                                    <asp:Button ID="btnSalirPlanCuentas" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="btnSalirPlanCuentas_Click" Text="Salir" Width="100px" />

                                </td>
                            </tr>
                           
                        </table>

                    </td>
                    <td valign="middle" align="center">
                      <fieldset>
                       <asp:Panel ID="Panel5" runat="server" Height="100px">
                        <table width="100%">
                            <tr>
                                <td align="center">

                                    <asp:Label ID="Label9" runat="server" Text="Periodo Contable"></asp:Label>

                                </td>                                
                            </tr>
                            <tr>
                                <td align="center">

                                    <asp:Label ID="lblPeriodo" runat="server"></asp:Label>

                                </td>
                            </tr>
                        </table>
                      </asp:Panel>
                     </fieldset>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>

                        <asp:Label ID="lblNumCuentaI" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNomCuentaI" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblOpciones" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="Label10" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="Label11" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNumCuentaF" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNomCuentaF" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="Label12" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
            </table>
         </asp:Panel>
            </fieldset>
                </div>
            </asp:Panel>


            <asp:Panel ID="pnlGrilla" runat="server" Visible="False">
                <table width="100%">
                    <tr>
                        <td>
                            <div class="anchoPopup">
                            <div  id="Div1">
                                <div class="TitlebarLeft">Resultados</div>
                               <%-- <div class="TitlebarRight" onclick="cancel();">
                                </div>--%>
                            </div>
                        </div>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td>

                            &nbsp;</td>
                        <td>
                            <asp:Button ID="btnXML" runat="server" Text="Generar Archivo XML" OnClick="btnXML_Click" CssClass="botonesFormularios" Height="30px" Width="170px" Visible="False" />
                        </td>
                        <td>
                            <asp:Button ID="btnTXT" runat="server" Text="Generar Archivo Texto" OnClick="btnTXT_Click" CssClass="botonesFormularios" Height="30px" Width="170px" Visible="False" />
                        </td>
                        <td>

                            <asp:Label ID="lblSeparador" runat="server" Text="Separador Para <br> Archivo Texto" Visible="False"></asp:Label>

                        </td>
                        <td>

                            <asp:TextBox ID="txtSeparador" runat="server" Width="50px" Visible="False">|</asp:TextBox>

                        </td>
                        <td>

                            <asp:Button ID="btnSalir" runat="server" OnClick="btnSalir_Click" Text="SALIR" CssClass="botonesFormularios" Height="30px" />

                        </td>
                    </tr>
                    
                </table>
                <table width="100%">
                    <tr>
                        <td>
                            <asp:Panel ID="Panel2" runat="server" ScrollBars="Auto" Width="844px" Height="325px">
                                <asp:GridView ID="grdResultado" runat="server" CssClass="mGrid" EmptyDataText="NO HAY DATOS...">
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>


            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" 
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel1" Drag="true" 
                        OnOkScript="NewExpanseOkay1();" 
                        OkControlID="btnOkay1" 
                        PopupControlID="PanelRepEsp" 
                        OnCancelScript="Cancelar1();"
                        TargetControlID="LinkButton1">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay1" value="Done" type="button" />
                        <input id="btnCancel1" value="Cancel" type="button" />
                    </div>

                    <div id="PanelRepEsp" style="display: none;">
                        <iframe id="Iframe1" runat="server" frameborder="0"                            
                            height="650px" width="750px" scrolling="auto"></iframe>



                         <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel2" Drag="true" OkControlID="btnOkay2" OnCancelScript="Cancelar2();"
                OnOkScript="NewExpanseOkay2();" PopupControlID="Panel222" TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>
           
            <div id="Panel222" style="display: none;">
                <iframe id="Iframe2" runat="server" frameborder="0" 
                    height="650px" width="950px" scrolling="auto"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" runat="server" ClientIDMode="AutoID" EnableViewState="false">
        <ProgressTemplate>
            <div class="modal">
                <p><i class="txt-big color-white">Cargando....</i></p>
                <span class="fa fa-times-circle close-preloader"></span>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <%--<asp:UpdateProgress ID="UpdateProgress1" runat="server" ClientIDMode="AutoID" EnableViewState="false">
        <ProgressTemplate>
           <div class="Background"></div>
             <div class="Progress">
               <p style="text-align:center"> 
                   <b style="text-decoration-color:white; height:20px">Procesando Datos, Espere por favor... 
                       <br />
                   </b> 
               </p>
                  <p style="text-align:center">
                      <img alt="" src="Images/cargando.gif" width="120px" />                     
                  </p>   
                 <p style="text-align:center">
                     <%if(UpdateProgress1.Visible)%>
                     <% {%>
                     <asp:Button ID="Button3" runat="server" CssClass="botonesFormularios" Height="18px" Text="Cancelar" Width="200px" Font-Size="10pt" />
                     <% }%>
                 </p>                               
        </div>           
        </ProgressTemplate>
    </asp:UpdateProgress>--%>  

</asp:Content>