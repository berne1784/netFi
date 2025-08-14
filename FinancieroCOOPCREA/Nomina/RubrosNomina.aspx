<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RubrosNomina.aspx.cs" Inherits="Default3" MasterPageFile="~/principal.master" Title="Nomina Rubros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" src="../jquery/jquery-1.8.2.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.1.0/jquery.min.js"></script>    
    <script type="text/javascript">
        
        <%--function NewExpanseOkayc() {
            document.getElementById('<%=txtCodCli.ClientID %>').value = window.parent.document.getElementById('Hiddenc').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }--%>

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function Cancelar() {
            document.getElementById('txtLugarSoli2.ClientID').value = "";
        }


        <%--function NewExpanseOkayi() {
            document.getElementById('<%=txtCodEmp.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodEmp.UniqueID %>", "");
        }--%>

       <%-- function cargardatos()
        { __doPostBack("<%= Button1.UniqueID %>", ""); }--%>

        function contadorTexto(campo, cuentaCampos, limiteMaximo) {
            if (campo.value.length > limiteMaximo) //Si muy largo, cortar.
                campo.value = campo.value.substring(0, limiteMaximo);
            else
                cuentaCampos.value = (limiteMaximo - campo.value.length);
        }

        function NewExpanseOkayLG(vari) {
            <%--if (vari == 'GAR') {
                document.getElementById('<%=txtCodDirEmpleado.ClientID %>').value = document.getElementById('hidCodL').value;
               document.getElementById('<%=txtDescDirEmpleado.ClientID %>').value = document.getElementById('hidNomL').value;
           }--%>

            <%--if (vari == 'PARR') {
               document.getElementById('<%=txtCodDirConyuge.ClientID %>').value = document.getElementById('hidCodLP').value;
                document.getElementById('<%=txtDescDirConyuge.ClientID %>').value = document.getElementById('hidNomLP').value;
            }--%>

            <%--if (vari == 'CONY') {
                document.getElementById('<%=txtCodLugNacEmp.ClientID %>').value = document.getElementById('hidCodLConyu').value;
                document.getElementById('<%=txtLugNacEmp.ClientID %>').value = document.getElementById('hidNomLConyu').value;
            }--%>

            <%-- if (vari == 'PARRCONY')
            {
                document.getElementById('<%=txtCodResidencia.ClientID %>').value = document.getElementById('hidCodPCony').value;
                document.getElementById('<%=txtDescResidencia.ClientID %>').value = document.getElementById('hidDescPCony').value;                
            }--%>


        }
    </script>
    <style type="text/css">
        .cajasFechas {
            cursor: pointer;
        }

        .capaFoto {
            width: 150px;
            height: 150px;
            /*background: rgba(0, 148, 255, 0.20);*/
        }

        .itemMenuSelec {
            color: #ffffff;
            width: 50px;
            height: 50px;
            border-radius: 50%;
        }

        .itemMenuSelec:hover {
            background-color: #F3F781;
            color: #000000;
        }

        .cabGrid {                        
            background: #424242 url(../Images/grd_cabecera.png) repeat-x top !important;            
        }
    </style>
</asp:Content>
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
    <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
    <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

    <table>
        <tr>
            <td>
                <table>
                    <tr>
                        <td>
                            <asp:ImageButton ID="ibNuevo" runat="server" Width="50px" ImageUrl="~/icon/Nuevo.png" ToolTip="Nuevo" OnClick="ibNuevo_Click1" CssClass="itemMenuSelec" />
                            <asp:ImageButton ID="ibGuardar" runat="server" CssClass="itemMenuSelec" ImageUrl="~/icon/Save.png" OnClick="ibGuardar_Click" ToolTip="Guardar" ValidationGroup="Rubros" Width="50px" />
                            <asp:ImageButton ID="ibEliminar" runat="server" Width="50px" ImageUrl="~/icon/Eliminar1.png" ToolTip="Eliminar" OnClick="ibEliminar_Click" CssClass="itemMenuSelec" ValidationGroup="Rubros" />
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <fieldset>
                                <legend class="etiquetaCabeceraFormulario">Nomina Rubros</legend>
                                <table>
                                    <tr>
                                        <td>Codigo de Rubro:</td>
                                        <td>
                                            <asp:TextBox ID="txtCodRubro" runat="server" Width="30px"></asp:TextBox>
                                            <asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator2"
                                                runat="server"
                                                Text="*"
                                                ForeColor="Red"
                                                ErrorMessage="Codigo de Rubro es requerido..."
                                                ControlToValidate="txtCodRubro"
                                                ValidationGroup="Rubros"
                                                SetFocusOnError="True"
                                                Display="None" />

                                            <asp:ValidatorCalloutExtender
                                                ID="ValidatorCalloutExtender2"
                                                runat="server"
                                                BehaviorID="RequiredFieldValidator2_ValidatorCalloutExtender"
                                                TargetControlID="RequiredFieldValidator2" Enabled="True">
                                            </asp:ValidatorCalloutExtender>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblNewCond" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblRowGrid" runat="server" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Descripcion:</td>
                                        <td>
                                            <asp:TextBox ID="txtDescripcion" runat="server" Width="300px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator1"
                                                runat="server"
                                                Text="*"
                                                ForeColor="Red"
                                                ErrorMessage="Descripcion es requerido..."
                                                ControlToValidate="txtDescripcion"
                                                ValidationGroup="Rubros"
                                                SetFocusOnError="True"
                                                Display="None" />

                                            <asp:ValidatorCalloutExtender
                                                ID="RequiredFieldValidator1_ValidatorCalloutExtender"
                                                runat="server"
                                                BehaviorID="RequiredFieldValidator1_ValidatorCalloutExtender"
                                                TargetControlID="RequiredFieldValidator1" Enabled="True">
                                            </asp:ValidatorCalloutExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Abreviado:</td>
                                        <td>
                                            <asp:TextBox ID="txtAbreviado" runat="server"></asp:TextBox>
                                        </td>
                                        <td rowspan="4">
                                            <table>
                                                <tr>
                                                    <td>Cuenta Contable:</td>
                                                    <td>
                                                        <asp:TextBox ID="txtCtaCtbl" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:RadioButton ID="rdDebito" runat="server" Text="Debito" Checked="True" GroupName="DebCred" />
                                                        <asp:RadioButton ID="rdCredito" runat="server" Text="Credito" GroupName="DebCred" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Cuenta Presupuesto:</td>
                                                    <td>
                                                        <asp:TextBox ID="txtPresupuesto" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Tipo:</td>
                                        <td>
                                            <asp:DropDownList ID="ddlTipo" runat="server">
                                                <asp:ListItem Value="I" Text="Ingresos "></asp:ListItem>
                                                <asp:ListItem Value="E" Text="Egresos "></asp:ListItem>
                                                <asp:ListItem Value="N" Text="Ninguno "></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Considera para IESS:<asp:CheckBox ID="chkConsideraIESS" runat="server" /></td>
                                        <td>Es Imp. Renta:<asp:CheckBox ID="chkImpRenta" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <td>Ingresa Valor:</td>
                                        <td>
                                            <asp:CheckBox ID="chkIngresaValor" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Formula:</td>
                                        <td>
                                            <asp:CheckBox ID="chkFormula" runat="server" OnCheckedChanged="chkFormula_CheckedChanged" AutoPostBack="True" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblNewMod" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblNumGrid" runat="server" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                        <td valign="middle">
                            <fieldset>
                                <table width="450px">
                                    <tr>
                                        <td colspan="2">
                                            <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical">
                                                <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No Hay Datos..." Width="100%" OnRowCommand="grdBusqueda_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField DataField="RUB_CODIGO" HeaderText="Codigo" />
                                                        <asp:BoundField DataField="RUB_DESCRIPCION" HeaderText="Descripcion" />
                                                        <asp:BoundField DataField="RUB_ABREVIADO" HeaderText="Abreviacion" />
                                                        <asp:BoundField DataField="RUB_TIENE_FORMULA" HeaderText="Tiene Formula" />
                                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="cabGrid" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" CssClass="MyTabStyle" Width="100%" Visible="False">
        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="FORMULAS">
            <ContentTemplate>
                <table frame="box" width="100%">
                    <tr>
                        <td>Orden de la Formula:</td>
                        <td>
                            <asp:TextBox ID="txtOrdenFormula" runat="server" Width="30px"></asp:TextBox></td>
                        <td></td>
                        <td>Nombre Dato:</td>
                        <td>
                            <asp:TextBox ID="txtNombreDato" runat="server" MaxLength="20"></asp:TextBox></td>
                        <td>&nbsp;</td>
                        <td>Operador Inicial:</td>
                        <td>
                            <asp:TextBox ID="txtOperadorInicialFormula" runat="server" MaxLength="20"></asp:TextBox>
                        </td>
                        <td></td>
                        <td rowspan="2">
                            <asp:ImageButton ID="ibAgregarFormula" runat="server" CssClass="itemMenuSelec" ImageUrl="~/icon/Agregar1.png" ToolTip="Agregar Formula" Width="50px" OnClick="ibAgregarFormula_Click" />
                            <asp:ImageButton ID="ibNuevaFormula" runat="server" CssClass="itemMenuSelec" ImageUrl="~/icon/Nuevo.png" OnClick="ibNuevaFormula_Click" Width="50px" ToolTip="Nuevo Registro" /></td>
                    </tr>
                    <tr>
                        <td>Tipo Dato:</td>
                        <td>
                            <asp:DropDownList ID="ddlTipoDato" runat="server">
                                <asp:ListItem Value="V">Valor</asp:ListItem>
                                <asp:ListItem Value="T">Tabla</asp:ListItem>
                                <asp:ListItem Value="R">Rubro</asp:ListItem>
                                <asp:ListItem Value="I">Variable</asp:ListItem>
                            </asp:DropDownList></td>
                        <td></td>
                        <td>Nombre Campo:</td>
                        <td>
                            <asp:TextBox ID="txtNombreCampo" runat="server" MaxLength="20"></asp:TextBox></td>
                        <td></td>
                        <td>Operador Final:</td>
                        <td>
                            <asp:TextBox ID="txtOperadorFinalFormula" runat="server" MaxLength="20"></asp:TextBox></td>
                    </tr>
                </table>

                <asp:Panel ID="panelFormulas" runat="server" ScrollBars="Vertical" Height="115px">
                    <asp:GridView ID="grdFormulas" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No hay datos..." OnRowCommand="grdFormulas_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="Codigo">
                                <ItemTemplate>
                                    <asp:Label ID="lblRubCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RUB_CODIGO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Orden">
                                <ItemTemplate>
                                    <asp:Label ID="lblOrdenGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORM_ORDEN")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Operador Inicial">
                                <ItemTemplate>
                                    <asp:Label ID="lblOperadorIniGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORM_OPERADOR1")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo Dato">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipodatoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORM_TIPO_DATO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Rubro/Valor/Tabla/Variable">
                                <ItemTemplate>
                                    <asp:Label ID="lblRubValGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORM_NOMBRE_DATO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Campo/Codigo de Rol">
                                <ItemTemplate>
                                    <asp:Label ID="lblCampoCodGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORM_NOMBRE_CAMPO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Operador Final">
                                <ItemTemplate>
                                    <asp:Label ID="lblOperadorFinalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORM_OPERADOR2")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                            <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                <ControlStyle ForeColor="Red" />
                            </asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </ContentTemplate>
        </asp:TabPanel>

        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CONDICIONES">
            <ContentTemplate>
                <table frame="box" width="100%">
                    <tr>
                        <td>Orden Condicion:</td>
                        <td>
                            <asp:TextBox ID="txtOrdenCondicion" runat="server" Width="30px"></asp:TextBox>
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td rowspan="3">
                            <asp:ImageButton ID="ibAgregarCondicion" runat="server" CssClass="itemMenuSelec" ImageUrl="~/icon/Agregar1.png" ToolTip="Agregar Condicion" Width="50px" OnClick="ibAgregarCondicion_Click" />
                            <asp:ImageButton ID="ibNuevaCondicion" runat="server" CssClass="itemMenuSelec" ImageUrl="~/icon/Nuevo.png" OnClick="ibNuevaCondicion_Click" ToolTip="Nuevo Registro" Width="50px" /></td>
                    </tr>
                    <tr>
                        <td>Operador Inicial:</td>
                        <td>
                            <asp:TextBox ID="txtOperadorInicialCondicion" runat="server"></asp:TextBox></td>
                        <td></td>
                        <td>Tipo Dato 1:</td>
                        <td>
                            <asp:DropDownList ID="ddlTipoDato1Condiciones" runat="server">
                                <asp:ListItem Value="V">Valor</asp:ListItem>
                                <asp:ListItem Value="T">Tabla</asp:ListItem>
                                <asp:ListItem Value="R">Rubro</asp:ListItem>
                                <asp:ListItem Value="I">Variable</asp:ListItem>
                            </asp:DropDownList></td>
                        <td></td>
                        <td>Nombre Dato 1:</td>
                        <td>
                            <asp:TextBox ID="txtNombreDato1Condiciones" runat="server"></asp:TextBox></td>
                        <td></td>
                        <td>Nombre Campo 1:</td>
                        <td>
                            <asp:TextBox ID="txtNombreCampo1Condiciones" runat="server"></asp:TextBox></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>Operador Final:</td>
                        <td>
                            <asp:TextBox ID="txtOperadorFinalCondicion" runat="server"></asp:TextBox></td>
                        <td></td>
                        <td>Tipo Dato 2:</td>
                        <td>
                            <asp:DropDownList ID="ddlTipoDato2Condiciones" runat="server">
                                <asp:ListItem Value="V">Valor</asp:ListItem>
                                <asp:ListItem Value="T">Tabla</asp:ListItem>
                                <asp:ListItem Value="R">Rubro</asp:ListItem>
                                <asp:ListItem Value="I">Variable</asp:ListItem>
                            </asp:DropDownList></td>
                        <td></td>
                        <td>Nombre Dato 2:</td>
                        <td>
                            <asp:TextBox ID="txtNombreDato2Condiciones" runat="server"></asp:TextBox></td>
                        <td></td>
                        <td>Nombre Campo 2:</td>
                        <td>
                            <asp:TextBox ID="txtNombreCampo2Condiciones" runat="server"></asp:TextBox></td>
                        <td></td>
                    </tr>
                </table>
                <asp:Panel ID="panelCondiciones" runat="server" ScrollBars="Vertical" Height="115px">
                    <asp:GridView ID="grdCondiciones" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No hay datos..." OnRowCommand="grdCondiciones_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="Codigo">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondRubCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RUB_CODIGO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Orden Condicion">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondOrdenGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_ORDEN")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Operador 1">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondOperador1GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_OPERADOR1")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo Dato 1">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondTipoDato1GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_TIPO_DATO1")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tabla/Valor/Rubro">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondNombreDato1GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_NOMBRE_DATO1")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Campo/Codigo de Rol 1">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondNombreCampo1GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_NOMBRE_CAMPO1")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Operador 2">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondOperador2GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_OPERADOR2")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo Dato 2">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondTipoDato2GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_TIPO_DATO2")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tabla/Valor/Rubro">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondNombreDato2GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_NOMBRE_DATO2")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Campo/Codigo de Rol 2 ">
                                <ItemTemplate>
                                    <asp:Label ID="lblCondNombreCampo2GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COND_NOMBRE_CAMPO2")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                            <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                <ControlStyle ForeColor="Red" />
                            </asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </ContentTemplate>
        </asp:TabPanel>
    </asp:TabContainer>
</asp:Content>
