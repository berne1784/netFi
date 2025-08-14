<%@ Page Language="C#" Title="Solicitud Vacaciones" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="IngresoSolicitudVacaciones.aspx.cs" Inherits="Nomina_IngresoSolicitudVacaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRoles();
            setScrollPosOpSis();
            setScrollPosOpAsig();
        }

        function saveScrollPosRoles() {
            try {
                document.getElementById("<%=scrollPosRoles.ClientID%>").value = document.getElementById("divRoles").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRoles() {
            try {
                document.getElementById("divRoles").scrollTop =
                   document.getElementById("<%=scrollPosRoles.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************
        function saveScrollPosOpSis() {
            try {
                document.getElementById("<%=scrollPosOpSis.ClientID%>").value = document.getElementById("divOpciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpSis() {
            try {
                document.getElementById("divOpciones").scrollTop =
                   document.getElementById("<%=scrollPosOpSis.ClientID%>").value;
            }
            catch (ex1) { };
        }


        //************************************************************
        function saveScrollPosOpAsig() {
            try {
                document.getElementById("<%=scrollPosOpAsig.ClientID%>").value = document.getElementById("divOpAsignadas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpAsig() {
            try {
                document.getElementById("divOpAsignadas").scrollTop =
                   document.getElementById("<%=scrollPosOpAsig.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosRoles" name="scrollPosRoles" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpSis" name="scrollPosOpSis" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpAsig" name="scrollPosOpAsig" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label1" runat="server" Text="SOLICITUD DE VACACIONES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>

                <!--INGRESO DE VACACIONES-->
                <div class="col-3 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label13Et" runat="server" Text="Datos del Empleado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Código Soli:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodSoli" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                        <div class="col-3" style="display: none">
                            <asp:Label ID="Label16" runat="server" Text="Código Emp:"></asp:Label>
                        </div>
                        <div class="col-7" style="display: none">
                            <asp:TextBox ID="txtCodEmp" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>

                        <div class="col-3">
                            <asp:Label ID="LblCargo" runat="server" Text="Código Cargo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodCargo" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:TextBox ID="txtNombreCargo" runat="server" CssClass="col-7"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Nombres: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombres" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>


                    <%--                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Estado"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlOpciones" runat="server" AutoPostBack="True" CssClass="col-4" OnSelectedIndexChanged="ddlOpciones_SelectedIndexChanged">
                                <asp:ListItem Value="0">Seleccione...</asp:ListItem>
                                <asp:ListItem Value="A">APROBADO</asp:ListItem>
                                <asp:ListItem Value="E">ELIMINADO</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>--%>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label15" runat="server" Text="Fecha solicitud: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Panel ID="pnlFechaSoli" runat="server">
                                <asp:TextBox ID="txtfechaSoli" runat="server" CssClass="col-4"></asp:TextBox>
                                <asp:CalendarExtender ID="txtfechaSoli_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy"
                                    PopupButtonID="Image12" TargetControlID="txtfechaSoli">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image12" Visible="false" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </asp:Panel>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Vacaciones Anticipadas:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:RadioButtonList ID="rblVacacionesAnticipadas" TextAlign="Right" CssClass="txt-small" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Value="S">SI</asp:ListItem>
                                <asp:ListItem Value="N" Selected="True">NO</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaIni" runat="server" CssClass="col-4"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaIni_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11"
                                TargetControlID="txtFechaIni">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Fecha Final: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaFin" runat="server" CssClass="col-4" AutoPostBack="True" OnTextChanged="txtFechaFin_TextChanged"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaFin_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy"
                                PopupButtonID="Image3" TargetControlID="txtFechaFin">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px"> 
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="Generar Dias: "></asp:Label>
                        </div>
                        <div class="col-7">
                          <asp:Button runat="server" id="btnGenerarDias" Text="Generar Dias" OnClick="btnGenerarDias_Click"/>
                        </div>
                    </div>
                    
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Dias Solicitados: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDiasSolicitados" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Dias Disponibles"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDiasDisponibles" runat="server" CssClass="col-3" BackColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtObservaciones" runat="server" CssClass="col-4" TextMode="MultiLine" MaxLength="900" Height="45px" Width="200px"> </asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-5 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-5 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-5 caja">
                            <asp:Button ID="btnImprimirSol" runat="server" Text="Imprimir Solicitud" CssClass="col-10" OnClick="btnImprimirSol_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-7 caja flex flex-wrap">

                    <!--SOLICITUDES ALAMACENADAS-->
                    <div class="col-10 caja">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label17" runat="server" Text="Solicitudes Almacenadas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:LinkButton ID="LkMuestarSoli" runat="server" OnClick="LkMuestarSoli_Click">Ver Solicitudes </asp:LinkButton>
                        </div>

                        <div class="col-10 txt-align-left" style="margin-top: 5px">
                            <asp:CheckBox ID="chkTodasOpciones" runat="server" AutoPostBack="True" CssClass="txt-small" Text="Seleccionar Todas las Opciones" />
                        </div>

                        <div id="divOpciones" onscroll="saveScrollPosOpSis();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdOpciones" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%" OnRowDataBound="grdOpciones_RowDataBound"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Opciones..." OnRowCommand="grdOpciones_RowCommand">
                                <Columns>

                                    <asp:TemplateField HeaderText="COD_SOLICITUD">
                                        <ItemTemplate>
                                            <asp:Label ID="lblcodsolicitud" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOLICITUD") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SOLICITANTE">
                                        <ItemTemplate>
                                            <asp:Label ID="lblnombempleado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_EMPLEADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="FECHA INICIAL" SortExpression="dd/MM/yyyy">
                                        <ItemTemplate>
                                            <asp:Label ID="lblfechaini" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_INICIAL")).ToShortDateString() %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="FECHA FINAL" SortExpression="dd/MM/yyyy">
                                        <ItemTemplate>
                                            <asp:Label ID="lblfechafin" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FINAL")).ToShortDateString() %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="DIAS SOLICITADOS">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiassolicitados" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_SOLICITA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="FECHA ING SOLICITUD" SortExpression="dd/MM/yyyy">
                                        <ItemTemplate>
                                            <asp:Label ID="lblfechaingsolicitud" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_SOLICITUD")).ToShortDateString() %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="OBSERVACION">
                                        <ItemTemplate>
                                            <asp:Label ID="lblobservacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRD" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                                            <asp:Label ID="lblDescripcionEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_ESTADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="COD CARGO" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblcodigocargo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CARGO") %>'></asp:Label>
                                            <asp:Label ID="lblDescripcionCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_cargo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="COD EMPL" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblcodigoempleado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPLEADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ant.Vacaciones" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAnticipaVacacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"anticipa_vacaciones") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Modificar" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                </Columns>
                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                            </asp:GridView>
                        </div>

                        <div class="col-10 txt-align-center">
                            <asp:Label ID="lblNumOpciones" runat="server" CssClass="txt-medium" ForeColor="#000099" Font-Bold="true"></asp:Label>
                        </div>

                    </div>

                </div>

                <!--LISTADO DE EMPLEADOS-->
                <div class="col-7 caja" style="display: none">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label19" runat="server" Text="Listado de Empleados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divRoles" onscroll="saveScrollPosRoles();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdListadoEmpleados" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdListadoEmpleados_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Apellido Paterno">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApePatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_PAT") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Apellido Materno">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApeMatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_MAT") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreGRD" runat="server" Text='<%# Eval("MCLI_NOMBRES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Num. Identificacion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdGRD" runat="server" Text='<%# Eval("NUMERO_IDENTIFICACION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo Empleado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cargo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoCargo" runat="server" Text='<%# Eval("CODIGO_CARGO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccionGrabarOp" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDesOpRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblfechaInicialVac" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblfechaFinalVac" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirSol" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
