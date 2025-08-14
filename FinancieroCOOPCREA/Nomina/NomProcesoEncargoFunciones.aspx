<%@ Page Language="C#" Title="Proceos de Encargo de Funciones" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="NomProcesoEncargoFunciones.aspx.cs" Inherits="Nomina_NomProcesoEncargoFunciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosEncargoFunciones();
        }

        //************************************************************************************
        function saveScrollPosEncargoFunciones() {
            try {
                document.getElementById("<%=scrollPosEncargoFunciones.ClientID%>").value = document.getElementById("divEncargoFunciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosEncargoFunciones() {
            try {
                document.getElementById("divEncargoFunciones").scrollTop = document.getElementById("<%=scrollPosEncargoFunciones.ClientID%>").value;
            }
            catch (ex1) { };
        }
        
    </script>
    <input type="hidden" id="scrollPosEncargoFunciones" name="scrollPosEncargoFunciones" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Proceso de Encargo de Funciones" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066"></asp:Label>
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
                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                    </div>
                </div>
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Información del Encargo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="# Solicitud:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Emp.Origen:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoEmpOrigen" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlEmpleadoOrigen" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlEmpleadoOrigen_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Emp.Encargado:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoEmpleadoEncargado" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlEmpleadoEncargado" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlEmpleadoEncargado_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Fecha Incial:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Motivo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMotivo" Height="50px" CssClass="col-9" TextMode="MultiLine" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-8">
                            <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaInicialBusca" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicialBusca" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicialBusca" />
                                </div>
                                <div class="col-5">
                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinalBusca" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinalBusca" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalBusca" />
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div id="divEncargoFunciones" onscroll="saveScrollPostdivEncargoFunciones();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                        <asp:GridView ID="grdEncargoFunciones" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros..."
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            OnRowCommand="grdEncargoFunciones_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="# Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroSolicitudGRDENCFUN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_solicitud") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEmpleadoGRDENCFUN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_empleado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Emp.Origen">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmpleadoOrigenGRDENCFUN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres_empleado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEmpleadoEncargoGRDENCFUN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Codigo_Empleado_Encargo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Emp.Encargo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmpleadoEncargoGRDENCFUN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres_empleado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Ini.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaIncialGRDENCFUN" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_inicial")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Final">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroAutorizacionGRDFACTPENDLST" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_final")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Obs" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDENCFUN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Motivo_Observaciones") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblNumRegistroGRD" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
