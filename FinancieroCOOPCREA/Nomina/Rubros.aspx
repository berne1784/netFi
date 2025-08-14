<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Rubros.aspx.cs" Inherits="Default3" MasterPageFile="~/principal.master" Title="Rubros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" src="../jquery/jquery-1.8.2.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.1.0/jquery.min.js"></script>
    <script type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function Cancelar() {
            document.getElementById('txtLugarSoli2.ClientID').value = "";
        }

        function contadorTexto(campo, cuentaCampos, limiteMaximo) {
            if (campo.value.length > limiteMaximo) //Si muy largo, cortar.
                campo.value = campo.value.substring(0, limiteMaximo);
            else
                cuentaCampos.value = (limiteMaximo - campo.value.length);
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                </div>

                <div class="col-9 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label3" runat="server" Text="Datos del Rubro" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1Cod" runat="server" Text="Código del Rubro:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodRubro" runat="server" CssClass="col-2"></asp:TextBox>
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
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Descripción:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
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
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblFormula" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCondicion" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Abreviado:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtAbreviado" CssClass="col-4" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1T" runat="server" Text="Tipo:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:DropDownList ID="ddlTipo" runat="server" CssClass="col-9">
                                    <asp:ListItem Value="I" Text="Ingresos "></asp:ListItem>
                                    <asp:ListItem Value="E" Text="Egresos "></asp:ListItem>
                                    <asp:ListItem Value="N" Text="Ninguno "></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label1CC" runat="server" Text="Cuenta Contable:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtCtaCtbl" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Cuenta Presupuesto:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtPresupuesto" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Rub. Sumatoria:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:DropDownList ID="ddlRubSumatoria" runat="server" AutoPostBack="True" CssClass="col-9">
                                    <asp:ListItem Value="">NINGUNO</asp:ListItem>
                                    <asp:ListItem Value="T">TOTALIZA</asp:ListItem>
                                    <asp:ListItem Value="L">LIQUIDO PAGAR</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Considera para IESS:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:CheckBox ID="chkConsideraIESS" runat="server" />
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Débito:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:RadioButton ID="rdDebito" runat="server" CssClass="txt-small" Checked="True" GroupName="DebCred" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Es Imp. Renta:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:CheckBox ID="chkImpRenta" TextAlign="Left" CssClass="txt-small" runat="server" />
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Crédito:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:RadioButton ID="rdCredito" runat="server" CssClass="txt-small" GroupName="DebCred" />
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblNumGridCondicion" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Ingreso Valor:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:CheckBox ID="chkIngresaValor" CssClass="txt-small" TextAlign="Left" runat="server" />
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label13" runat="server" Text="Formula:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:CheckBox ID="chkFormula" runat="server" CssClass="txt-small" TextAlign="Left" OnCheckedChanged="chkFormula_CheckedChanged" AutoPostBack="True" />
                            </div>
                        </div>
                    </div>

                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label4" runat="server" Text="Lista de Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 255px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%" OnRowCommand="grdBusqueda_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="RUB_CODIGO" HeaderText="Codigo" />
                                    <asp:BoundField DataField="RUB_DESCRIPCION" HeaderText="Descripcion" />
                                    <asp:BoundField DataField="RUB_ABREVIADO" HeaderText="Abreviacion" />
                                    <asp:BoundField DataField="RUB_TIENE_FORMULA" HeaderText="Tiene Formula" />
                                    <asp:BoundField DataField="rub_sumatoria" HeaderText="Rub.Sumatoria" />
                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Width="100%" CssClass="tabs col-10 flex flex-wrap" Visible="False">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="FORMULAS" CssClass="PanelEst" Font-Size="10px">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-1">
                                            <asp:Label ID="Label14" runat="server" Text="Orden Formula"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtOrdenFormula" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label15" runat="server" Text="Op.Inicial"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtOperadorInicialFormula" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label16" runat="server" Text="Tipo Datos"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="ddlTipoDato" runat="server" CssClass="col-9">
                                                <asp:ListItem Value="T">Tabla</asp:ListItem>
                                                <asp:ListItem Value="R">Rubro</asp:ListItem>
                                                <asp:ListItem Value="I">Variable</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label17" runat="server" Text="Nombre Dato"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreDato" runat="server" MaxLength="20" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label18" runat="server" Text="Nombre Campo"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreCampo" runat="server" MaxLength="20" CssClass="col-9"></asp:TextBox>
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label19" runat="server" Text="Ope.Final"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtOperadorFinalFormula" runat="server" MaxLength="20" Width="90px"></asp:TextBox>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="btnNuevoFormula" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoFormula_Click" />
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="btnAgregarFormula" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarFormula_Click" />
                                        </div>
                                        <div style="display: none">
                                            <asp:Label ID="lblNumGridFormula" runat="server" Visible="False"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:Panel ID="panelFormulas" runat="server" ScrollBars="Vertical" Height="115px">
                                            <asp:GridView ID="grdFormulas" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay datos..." OnRowCommand="grdFormulas_RowCommand" Width="100%">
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
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CONDICIONES">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-9 flex flex-wrap caja">
                                            <div class="col-2">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label20" runat="server" Text="Orden Condición:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtOrdenCondicion" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label21" runat="server" Text="Operador Incial:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtOperadorInicialCondicion" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label22" runat="server" Text="Operador Final:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:TextBox ID="txtOperadorFinalCondicion" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-2">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label23" runat="server" Text="TIpo Dato 1:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:DropDownList ID="ddlTipoDato1Condiciones" runat="server" CssClass="col-9">
                                                            <asp:ListItem Value="T">Tabla</asp:ListItem>
                                                            <asp:ListItem Value="R">Rubro</asp:ListItem>
                                                            <asp:ListItem Value="I">Variable</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label24" runat="server" Text="Tipo Dato 2:"></asp:Label>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:DropDownList ID="ddlTipoDato2Condiciones" runat="server" CssClass="col-9">
                                                            <asp:ListItem Value="T">Tabla</asp:ListItem>
                                                            <asp:ListItem Value="R">Rubro</asp:ListItem>
                                                            <asp:ListItem Value="I">Variable</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-3">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label25" runat="server" Text="Nombre Dato 1:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtNombreDato1Condiciones" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label26" runat="server" Text="Nombre Dato 2:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtNombreDato2Condiciones" runat="server" CssClass="col-9"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-3">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label27" runat="server" Text="Nombre Campo 1:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtNombreCampo1Condiciones" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-4">
                                                        <asp:Label ID="Label28" runat="server" Text="Nombre Campo 2:"></asp:Label>
                                                    </div>
                                                    <div class="col-6">
                                                        <asp:TextBox ID="txtNombreCampo2Condiciones" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-1 caja">
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnNuevoCondicion" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoCondicion_Click" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnAgregarCondicion" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarCondicion_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:Panel ID="panelCondiciones" runat="server" ScrollBars="Vertical" Height="115px">
                                            <asp:GridView ID="grdCondiciones" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay datos..." OnRowCommand="grdCondiciones_RowCommand" Width="100%">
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
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
