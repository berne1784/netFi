<%@ Page Language="C#" Title="Configuración de Productos de Colocaciones" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ConfigProdColocaciones.aspx.cs" Inherits="configuraciones_ConfigProdCaptaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosProductos();
            setScrollPosProductosConfig();
            setScrollPosParametrosAsignados();
        }

        function saveScrollPosProductos() {
            try {
                document.getElementById("<%=scrollPosProductos.ClientID%>").value = document.getElementById("divScrollProductos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosProductos() {
            try {
                document.getElementById("divScrollProductos").scrollTop = document.getElementById("<%=scrollPosProductos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosProductosConfig() {
            try {
                document.getElementById("<%=scrollPosProductosConfig.ClientID%>").value = document.getElementById("divScrollProductosConfig").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosProductosConfig() {
            try {
                document.getElementById("divScrollProductosConfig").scrollTop = document.getElementById("<%=scrollPosProductosConfig.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosParametrosAsignados() {
            try {
                document.getElementById("<%=scrollPosParametrosAsignados.ClientID%>").value = document.getElementById("divScrollParametrosAsignados").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosParametrosAsignados() {
            try {
                document.getElementById("divScrollParametrosAsignados").scrollTop = document.getElementById("<%=scrollPosParametrosAsignados.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosProductos" name="scrollPosProductos" value="0" runat="server" />
    <input type="hidden" id="scrollPosProductosConfig" name="scrollPosProductosConfig" value="0" runat="server" />
    <input type="hidden" id="scrollPosParametrosAsignados" name="scrollPosParametrosAsignados" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox4" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox5" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox6" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox7" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox8" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Configuración de Productos de Colocaciones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div style="display: none">
                <asp:Label ID="Label28" runat="server" Text="Moneda : "></asp:Label>
                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True">
                </asp:DropDownList>
                <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
            </div>
            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Height="430px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel11" runat="server" HeaderText="LISTADO DE PRODUCTOS">
                    <ContentTemplate>
                        <div class="col-10">
                            <div id="divScrollProductos" onscroll="saveScrollPosProductos();" class="tablaFija" style="height: 360px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdProductoColocaciones" runat="server" CssClass="table"
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" Width="100%"
                                    OnSelectedIndexChanged="grdProductoColocaciones_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProColocacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesProdColocacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoProdColoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_GRUPO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                    </Columns>
                                    <SelectedRowStyle BackColor="Yellow" />
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnMantenimientoProd" runat="server" Text="Mantenimiento" CssClass="col-10" OnClick="btnMantenimientoProd_Click" />
                                <input id="Hiddeni" type="hidden" />
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblActElimina" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodProdColocaciones" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="PARAMETROS PARA LA CONFIGURACIÓN">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div id="divScrollProductosConfig" onscroll="saveScrollPosProductosConfig();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdParamDisponibles" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass=" tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="20px" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodColocacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_COLOCACION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDesColocacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnMantParamConfig" runat="server" Text="Mantenimiento" CssClass="col-10" OnClick="btnMantParamConfig_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div id="divScrollParametrosAsignados" onscroll="saveScrollPosParametrosAsignados();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdParamAisgnados" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdParamAisgnados_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Eliminar">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaAsig" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaAsig_CheckedChanged" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="20px" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Prod">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodProdAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Parametro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodColocaAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_COLOCACION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescColocaAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnEliminarAsig" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarAsig_Click" />
                                    </div>
                                </div>

                                <div style="display: none">
                                    <asp:Label ID="lblSoliAsigna" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblCodColocacion" runat="server" Visible="False"></asp:Label>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label14" runat="server" Text="Configuración" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <asp:TabContainer ID="TabContainer3" runat="server" ActiveTabIndex="3" Height="470px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                                    <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel1">
                                        <HeaderTemplate>TASA DE INTERES</HeaderTemplate>
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label40" runat="server" Text="Codigo: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblCodTasaInt" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label2" runat="server" Text="Tasa: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtTasa" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label3" runat="server" Text="Tipo V/P: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlTipoVP" runat="server" AutoPostBack="True" CssClass="col-2">
                                                        <asp:ListItem Value="P">Procentaje</asp:ListItem>
                                                        <asp:ListItem Value="V">Valor</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label4" runat="server" Text="Periodicidad: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlPeriodicidad" runat="server" AutoPostBack="True" CssClass="col-2">
                                                        <asp:ListItem Value="M">Mensual</asp:ListItem>
                                                        <asp:ListItem Value="A">Anual</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label5" runat="server" Text="Fecha Desde: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFecDesde" runat="server" CssClass="col-2"></asp:TextBox><asp:CalendarExtender ID="txtFecDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11"
                                                        TargetControlID="txtFecDesde">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label6" runat="server" Text="Fecha Hasta: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFecHasta" runat="server" CssClass="col-2"></asp:TextBox><asp:CalendarExtender ID="txtFecHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image20"
                                                        TargetControlID="txtFecHasta">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image20" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label12" runat="server" Text="Mod. Interes: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlModInteres" runat="server" AutoPostBack="True" CssClass="col-2">
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevaTasa" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevaTasa_Click" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarTasa" CssClass="col-10" runat="server" Text="Guardar" OnClick="btnGuardarTasa_Click" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnEliminarTasa" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminarTasa_Click" />
                                                </div>
                                            </div>

                                            <div style="display: none">
                                                <asp:Label ID="lblSoliInteres" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblEliminaTasa" runat="server" Visible="False"></asp:Label>

                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel3">
                                        <HeaderTemplate>MORA</HeaderTemplate>
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label41" runat="server" Text="Codigo: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblCodigoMoraInt" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label32" runat="server" Text="Tasa: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtTasaMora" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label33" runat="server" Text="Val./Proc.: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlValPorcMora" CssClass="col-2" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="V">Valor</asp:ListItem>
                                                        <asp:ListItem Value="P">Porcentaje</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label34" runat="server" Text="Periodicidad: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlPeriodicidadMora" CssClass="col-2" runat="server">
                                                        <asp:ListItem Value="M">Mensual</asp:ListItem>
                                                        <asp:ListItem Value="A">Anual</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label35" runat="server" Text="Fecha Desde: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaDesdeMora" runat="server" CssClass="col-2"></asp:TextBox><asp:CalendarExtender ID="txtFechaDesdeMora_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image12"
                                                        TargetControlID="txtFechaDesdeMora">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image12" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label36" runat="server" Text="Fecha Hasta: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaHastMora" runat="server" CssClass="col-2"></asp:TextBox><asp:CalendarExtender ID="txtFechaHastMora_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image13"
                                                        TargetControlID="txtFechaHastMora">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image13" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label7" runat="server" Text="Parámetros de la Mora" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label21" runat="server" Text="Cod. Grupo"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblCodGrupProd" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label ID="Label29" runat="server" Text="Dias Mora Ini."></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtDiasMoraIniParamMora" runat="server" CssClass="col-8 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtDiasMoraIniParamMora_FilteredTextBoxExtender1" FilterType="Numbers"
                                                        runat="server" TargetControlID="txtDiasMoraIniParamMora" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label ID="Label30" runat="server" Text="Dias Mora Fin"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtDiasMoraFinParamMora" runat="server" CssClass="col-8 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtDiasMoraFinParamMora_FilteredTextBoxExtender1" FilterType="Numbers"
                                                        runat="server" TargetControlID="txtDiasMoraFinParamMora" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label ID="Label31" runat="server" Text="Recargo Mora"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtRecargoMoraParamMora" runat="server" CssClass="col-8 txt-align-right"></asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Button ID="btnAgregarParamMora" runat="server" CssClass="col-10" Text="Agregar" OnClick="btnAgregarParamMora_Click" />
                                                </div>
                                            </div>


                                            <div class="col-10" style="margin-top: 5px">
                                                <asp:Panel ID="Panel7" runat="server" Height="150px" ScrollBars="Vertical">
                                                    <asp:GridView ID="grdParamMora" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdParamMora_RowCommand" EmptyDataText="No existe Configurado los Parametro para la Mora...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Cod. Grupo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodGrupoGRDPARAMMORA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_GRUPO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Dias Mora Ini.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDiasMoraGRDPARAMMORA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_MORA_INI")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Dias Mora Fin">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDiasMoraFinGRDPARAMMORA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_MORA_FIN")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Recargo Mora">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRecargoMoraGRDPARAMMORA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RECARGO_MORA")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                                                <ItemStyle ForeColor="Red" />
                                                            </asp:ButtonField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>

                                            <div style="display: none">
                                                <asp:Label ID="lblNewParamMora" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGrdMora" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblSolicitudMora" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblEliminaMora" runat="server" Visible="False"></asp:Label>
                                            </div>


                                            <div class="col-10 flex flex-just-center">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevoMora" runat="server" Text="Nuevo" OnClick="btnNuevoMora_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarMora" runat="server" Text="Guardar" OnClick="btnGuardarMora_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnEliminarMora" runat="server" Text="Eliminar" OnClick="btnEliminarMora_Click" CssClass="col-10" />
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel8" runat="server" HeaderText="TabPanel1">
                                        <HeaderTemplate>CUPOS</HeaderTemplate>
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label42" runat="server" Text="Codigo: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblCodigoCupoInt" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label27" runat="server" Text="Desde: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtDesdeCupo" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label37" runat="server" Text="Hasta: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtHAstaCupo" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label38" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaIniCupo" runat="server" CssClass="col-2"></asp:TextBox><asp:CalendarExtender ID="txtFechaIniCupo_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image14"
                                                        TargetControlID="txtFechaIniCupo">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image14" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label39" runat="server" Text="Fecha Final: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaFinalCupo" runat="server" CssClass="col-2"></asp:TextBox><asp:CalendarExtender ID="txtFechaFinalCupo_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image15"
                                                        TargetControlID="txtFechaFinalCupo">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image15" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label43" runat="server" Text="Plazo Meses Ini: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtPlazoMesIniCupo" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtPlazoMesIniCupo_FilteredTextBoxExtender1" FilterType="Numbers"
                                                        runat="server" TargetControlID="txtPlazoMesIniCupo" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label44" runat="server" Text="Plazo Mese Final: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtPlazoMesFinCupo" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox><asp:FilteredTextBoxExtender ID="txtPlazoMesFinCupo_FilteredTextBoxExtender1" FilterType="Numbers"
                                                        runat="server" TargetControlID="txtPlazoMesFinCupo" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevoCupo" runat="server" Text="Nuevo" OnClick="btnNuevoCupo_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarCupo" runat="server" Text="Guardar" OnClick="btnGuardarCupo_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnEliminarCupo" runat="server" Text="Eliminar" OnClick="btnEliminarCupo_Click" CssClass="col-10" />
                                                </div>
                                            </div>

                                            <div style="display: none">
                                                <asp:Label ID="lblSolicitudCupo" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblEliminaCupo" runat="server" Visible="False"></asp:Label>

                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel9" runat="server" HeaderText="TabPanel1">
                                        <HeaderTemplate>RUBROS</HeaderTemplate>
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label48" runat="server" Text="Codigo Rubro: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:Label ID="lblCodRubroInt" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label49" runat="server" Text="Descripción: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtDescripRubros" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label50" runat="server" Text="Tipo: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlTipoRubro" runat="server" CssClass="col-2" AutoPostBack="True">
                                                        <asp:ListItem Value="I">Ingreso</asp:ListItem>
                                                        <asp:ListItem Value="E">Egreso</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label51" runat="server" Text="Abreviado: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtAbreviadoRubro" CssClass="col-4" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label52" runat="server" Text="Porc./Val.: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlPorcValorRubro" CssClass="col-2" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="P">Porcentaje</asp:ListItem>
                                                        <asp:ListItem Value="V">Valor</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label53" runat="server" Text="Valor: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtValorRubro" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label54" runat="server" Text="Tipo Cuenta: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlTipoCuentaRubro" CssClass="col-2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoCuentaRubro_SelectedIndexChanged">
                                                        <asp:ListItem Value="S">Socio</asp:ListItem>
                                                        <asp:ListItem Value="C">Contable</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label55" runat="server" Text="Forma Aplica: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlFormaAplicaRubro" CssClass="col-4" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="1">Distribución Tabla Crédito</asp:ListItem>
                                                        <asp:ListItem Value="2">Otorgamiento Crédito</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label56" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaIniRubros" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:CalendarExtender ID="txtFechaIniRubros_CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image21"
                                                        TargetControlID="txtFechaIniRubros">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image21" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label57" runat="server" Text="Fecha Final: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaFinRubros" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:CalendarExtender ID="txtFechaFinRubros_CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image22"
                                                        TargetControlID="txtFechaFinRubros">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image22" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label58" runat="server" Text="Tipo Calculo: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlTipoCalculoRubro" CssClass="col-4" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="SV">Suma Valor Solicitado</asp:ListItem>
                                                        <asp:ListItem Value="CN">Calculo Normal</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label59" runat="server" Text="Obtiene Datos: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlObtieneDatosRubros" CssClass="col-4" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="DC">Datos Configuración</asp:ListItem>
                                                        <asp:ListItem Value="OT">Otros Parametros</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label60" runat="server" Text="Modifica Valor: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlModValorRubros" CssClass="col-2" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label61" runat="server" Text="Suma Val. Soli.: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlSumValRubros" CssClass="col-2" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label62" runat="server" Text="Forma Calculo: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlFormaCalRubros" CssClass="col-4" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="F">Fijo</asp:ListItem>
                                                        <asp:ListItem Value="D">Divide Número de Cuotas</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label63" runat="server" Text="Cal. Saldo Insoluto: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlCalSalInsoRubros" CssClass="col-4" runat="server" AutoPostBack="True">
                                                        <asp:ListItem Value="CS">Cantidad Solicitada</asp:ListItem>
                                                        <asp:ListItem Value="SC">Saldo de Capital</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnNuevoRubros" runat="server" Text="Nuevo" OnClick="btnNuevoRubros_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarRubros" runat="server" Text="Guardar" OnClick="btnGuardarRubros_Click" CssClass="col-10" />
                                                </div>
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnEliminarRubro" runat="server" Text="Eliminar" OnClick="btnEliminarRubro_Click" CssClass="col-10" />
                                                </div>
                                            </div>

                                            <div style="display: none">
                                                <asp:Label ID="lblSolicitaRubros" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblEliminaRubros" runat="server" Visible="False"></asp:Label>
                                            </div>

                                        </ContentTemplate>
                                    </asp:TabPanel>

                                </asp:TabContainer>
                            </div>

                            <div class="col-5 caja">
                                <asp:Panel ID="pnlTransacciones" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label8" runat="server" Text="Configuración de Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label20" runat="server" Text="Tipo"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="ddlTipoTransaRubro" runat="server" CssClass="col-9" AutoPostBack="True">
                                                <asp:ListItem Value="1">DEBITO</asp:ListItem>
                                                <asp:ListItem Value="5">ACREDITACION</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label16" runat="server" Text="Producto"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodProdTransa" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="ddlProducto" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProducto_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label17" runat="server" Text="Transacciones"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodTransa" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="ddlTransacciones" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTransacciones_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label18" runat="server" Text="Concepto"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodConcepto" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="ddlConceptos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlConceptos_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                        </div>

                                        <div class="col-2 caja">
                                            <asp:Button ID="btnAgregarRubTransa" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarRubTransa_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:Panel ID="Panel6" runat="server" Height="100px" ScrollBars="Vertical">
                                            <asp:GridView ID="grdRubrosTransa" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdRubrosTransa_RowCommand" EmptyDataText="No se ha Ingresado Ninguna Transacción...">
                                                <Columns>

                                                    <asp:TemplateField HeaderText="T">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodTipoGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Des. Tipo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesTipoGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_TIPO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="C.P.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodProdGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Des. Prod">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesProdGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_PROD")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="C.T.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodTransaGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_TRANSACCION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Des. Transa.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesTransaGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_TRANSAC")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="C.C.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodConcepGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CONCEPTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Des. Concep.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesConcepGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_CONCEPTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>

                                    <div class="col-10" style="display: none">
                                        <asp:Label ID="lblNewRubTransa" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblNumGrid" runat="server" Visible="False"></asp:Label>
                                    </div>
                                </asp:Panel>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                    <asp:Label ID="lblTituloParametros" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label></legend>
                                </div>

                                <asp:Panel ID="pnlConfiguraTasa" runat="server">
                                    <asp:Panel ID="pnlConfTasaInteres" runat="server" CssClass="tablaFija" Height="200px">
                                        <asp:GridView ID="grdConfigTasaProductos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdConfigTasaProductos_RowCommand" EmptyDataText="No existe configurado la Tasa de Interes para el Producto Selccionado...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Interes">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodInteresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_INTERES")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tasa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTasaCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo V/P">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoVPCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Perio.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPeriodicidadCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODICIDAD")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Desde">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaDesdeCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_DESDE")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Hasta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaDesdeHastaCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_HASTA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="B. C. 1" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBaseCal1CONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BASE_CALCULO1")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="B. C. 2" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBaseCal2CONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BASE_CALCULO2")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec. Apli. Ini">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFecApliIniCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_APLICA_INICIAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec. Apli. Fin">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFecApliFinCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_APLICA_FINAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="FECHA" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaSistemaCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_SISTEMA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mod. Interes">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblModInteresCONFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MODIFICA_INTERES")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false">
                                                    <ItemStyle ForeColor="#CC0000" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </asp:Panel>

                                <asp:Panel ID="PnlMora" runat="server">
                                    <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" Height="200px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdMora" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdMora_RowCommand" EmptyDataText="No existe configurado la Mora para el Producto Seleccionado...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Codigo Mora">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodMoraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_MORA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tasa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTasaMoraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="V/P">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValPorcMoraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Periodicidad">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPeriodicidadMoraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODICIDAD")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Desde">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFecDesdeMoraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_DESDE")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Hasta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFecHastaMoraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_HASTA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </asp:Panel>

                                <asp:Panel ID="PnlCupos" runat="server">
                                    <asp:Panel ID="Panel4" runat="server" CssClass="tablaFija" Height="200px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdCupos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdCupos_RowCommand" EmptyDataText="No existe configurado el Cupo para el Producto Seleccionado...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="CodCupo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodCupoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CUPO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desde">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesdeCuposGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESDE_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Hasta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHastaCuposGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "HASTA_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Incial">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIniCuposGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_INICIAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Final">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaFinCuposGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_FINAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Plazo Mese Inicial">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPlaMesIniCuposGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PLAZO_MESES_INI")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Plazo Mese Final">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPlaMesFinCuposGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PLAZO_MESES_FIN")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>

                                    </asp:Panel>
                                </asp:Panel>

                                <asp:Panel ID="PnlRubros" runat="server">
                                    <asp:Panel ID="Panel5" runat="server" CssClass="tablaFija" Height="200px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdRubros" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="No Existe Configurado los Rubros para el Producto Seleccionado..." OnRowCommand="grdRubros_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Codigo Rubro">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_OT_RUB_AD")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Abreviado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAbreRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ABREVIADO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Porc./Val.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPorcValorGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PORC_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tip. Cuenta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CTA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Forma Aplica">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFormaAplicaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORMA_APLICA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Incial">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFecIniRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_INICIAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Final">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaFinalRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_FINAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo Calculo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipCalculoRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CALCULO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Obtiene Datos">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObtieneDatosRubrosGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBTENCION_DATOS")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mod. Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblModValorRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MODIFICA_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Suma Val. Soli.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSumValSoliRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SUMA_AL_VALOR_SOLICITADO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Forma Calculo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFormaCalculoRubroGRd" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORMA_CALCULO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cal. Saldo Insoluto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCalSalInsolutoRubroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALCULO_SALDO_INSOLUTO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </asp:Panel>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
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
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
