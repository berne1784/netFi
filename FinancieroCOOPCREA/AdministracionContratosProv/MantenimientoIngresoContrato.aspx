<%@ Page Language="C#" Title="Ingreso de Contrato" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoIngresoContrato.aspx.cs" Inherits="AdministracionContratosProv_MantenimientoIngresoContrato" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtCodigoIngreso.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodigoIngreso.UniqueID %>", "");
        }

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
            setScrollPosDetalle();
            setScrollPosDetalleFP();
        }

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************

        //*******************************************

        function saveScrollPosDetalleFP() {
            try {
                document.getElementById("<%=scrollPosDetalleFP.ClientID%>").value = document.getElementById("divScrollDetalleFP").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleFP() {
            try {
                document.getElementById("divScrollDetalleFP").scrollTop = document.getElementById("<%=scrollPosDetalleFP.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalleFP" name="scrollPosDetalleFP" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="INGRESO DE CONTRATO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscar_Click" />
                        <input id="Hiddeni" type="hidden" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" />
                    </div>
                    <div class="col-10 caja">
                        <div class="col-10" style="border-bottom: solid 1px #c2c2c2">
                            <asp:Label ID="Label24" runat="server" Text="Impresion de Contratos" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-10" style="margin-top:5px">
                            <asp:DropDownList ID="ddlTipoContrato" runat="server" CssClass="col-10">
                                <asp:ListItem Value="1">Contrato Servicios P. y Publicidad</asp:ListItem>
                                <asp:ListItem Value="2">Contrato de Obra</asp:ListItem>
                                <asp:ListItem Value="3">Contrato de Arriendo</asp:ListItem>
                                <asp:ListItem Value="4">Contrato Publicidad</asp:ListItem>
                                <asp:ListItem Value="5">Contrato de Producto</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-10" style="margin-top:5px">
                            <asp:Button ID="cmdImprContratos" runat="server" CssClass="col-10" Text="Imprimir Contrato" OnClick="cmdImprContratos_Click" />
                        </div>

                    </div>
                </div>
                <div class="col-8">
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="440px"
                        Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS DEL CONTRATO">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-6 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="Código:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblAbreviado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                                <asp:Label ID="lblCodigoIngreso" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                                <asp:Label ID="lblAbreviadoDep"  runat="server" Style="display: none"></asp:Label>
                                                <asp:TextBox ID="txtCodigoIngreso" runat="server" Style="display: none" AutoPostBack="True" OnTextChanged="txtCodigoIngreso_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="Proveedor:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                                <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                                <asp:Label ID="lblNombreProveedor" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                    BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel" Drag="true"
                                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                    OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                                                </asp:ModalPopupExtender>
                                                <input id="hidCodigoProv" type="hidden" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label25" runat="server" Text="Nombre Repre.Legal:"></asp:Label>
                                            </div>
                                            <div class="col-4">
                                                <asp:TextBox ID="txtNombreRepresentanteLegal" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label26" runat="server" Text="Cédula/RUC:"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:TextBox ID="txtCedulaRucRepreLegal" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Tipo Contrato:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodigoContrato" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:DropDownList ID="ddlContrato" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlContrato_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label13" runat="server" Text="Proceso:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodDep" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Fecha Contrato:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtFechaContrato" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskFechaI" runat="server" TargetControlID="txtFechaContrato" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="txtFechaContrato_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaContrato" />
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Fecha Termina Contrato:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtFechaTerminaContrato" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaTerminaContrato" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaTerminaContrato" />
                                            </div>

                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Periodicidad:"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:TextBox ID="txtCodigoPeriodicidad" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:DropDownList ID="ddlPeriodicidad" AutoPostBack="true" OnSelectedIndexChanged="ddlPeriodicidad_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label28" runat="server" Text="Nro.Cuotas:"></asp:Label>
                                            </div>
                                            <div class="col-1">
                                                <asp:TextBox ID="txtNumeroCuotas" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtNumeroCuotas"
                                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNumeroCuotas">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label27" runat="server" Text="Fecha Inicial Pago:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtFechaInicialPago" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender5" runat="server" TargetControlID="txtFechaInicialPago" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImageButton5" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                <asp:CalendarExtender ID="CalendarExtender5" PopupButtonID="ImageButton5" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicialPago" />
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label23" runat="server" Text="Tiempo de Duración:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTiempoDuracion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtTiempoDuracion"
                                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTiempoDuracion">
                                                </asp:FilteredTextBoxExtender>

                                                <asp:DropDownList ID="ddlTipoDuracion" CssClass="col-2" runat="server">
                                                    <asp:ListItem Selected="True" Value="DIAS">Días</asp:ListItem>
                                                    <asp:ListItem Value="MESES">Meses</asp:ListItem>
                                                    <asp:ListItem Value="AÑOS">Años</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Valor Anticipo:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtValroAnticipo" CssClass="txt-align-right col-2" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtValroAnticipo"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValroAnticipo">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Valor Total:"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:TextBox ID="txtValorTotal" CssClass="txt-align-right col-8" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValorTotal"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorTotal">
                                                </asp:FilteredTextBoxExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:CheckBox ID="chkIncluyeIva" Text="Incluye IVA:" CssClass="txt-small" TextAlign="Left" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Button ID="btnGenerarTabla" CssClass="col-10" runat="server" Text="Generar Tabla" OnClick="btnGenerarTabla_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <asp:Label ID="Label18" runat="server" Text="Antecedentes:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtAntecedentes" CssClass="col-9" TextMode="MultiLine" Height="100px" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <asp:Label ID="Label19" runat="server" Text="Objeto:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtObjeto" CssClass="col-9" TextMode="MultiLine" Height="100px" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                            <asp:Label ID="Label11" runat="server" Text="Observaciones:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="100px" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="FORMA DE PAGO">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div style="display: none">
                                        <asp:Label ID="lblNEWFORMAPAGO" runat="server"></asp:Label>
                                        <asp:Label ID="lblOrdenFormapago" runat="server" Text="0"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div id="divScrollDetalleFP" onscroll="saveScrollPosDetalleFP();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdFormasPago" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No existen resgistros de Formas de Pago..."
                                                runat="server">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Orden">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOrdenGRDFORPAGO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN_CUOTA") %> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaGRDFORPAGO" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_PAGO")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Documento">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddlTipoDumentosGRDFORPAGO" SelectedValue='<%# Bind ("TIPO_DOCUMENTO_PAGO") %>' runat="server" >
                                                                <asp:ListItem Selected="True" Value="A">Anticipo</asp:ListItem>
                                                                <asp:ListItem Value="F">Factura</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtValorGRDFORPAGO" runat="server" CssClass="col-3 txt-align-right" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txtValorGRDFORPAGO_FilteredTextBoxExtender" TargetControlID="txtValorGRDFORPAGO"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                            </asp:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionesGRDFORPAGO" TextMode="MultiLine" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES") %> ' Height="50px" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="GARANTIAS">
                            <ContentTemplate>
                                <div class="col-10">
                                    <div class="col-10 flex flex-wrap flex-align-items-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label12" runat="server" Text="Tipo Garantia"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodigoTipoGarantia" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlGarantia" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlGarantia_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label14" runat="server" Text="Fecha Ini.Garantia"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaIniGarantia" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIniGarantia" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniGarantia" />
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label15" runat="server" Text="Fecha Fin Garantia:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFinGarantia" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinGarantia" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinGarantia" />
                                        </div>

                                        <div class="col-1">
                                            <asp:Label ID="Label16" runat="server" Text="Valor"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtValorDetalle" CssClass="txt-align-right col-9" runat="server"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtValorDetalle"
                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorDetalle">
                                            </asp:FilteredTextBoxExtender>
                                        </div>

                                        <div class="col-2">
                                            <asp:Label ID="Label17" runat="server" Text="Observaciones"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtObservacionesDetalle" CssClass="col-9" TextMode="MultiLine" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="col-1 caja">
                                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                                        </div>
                                    </div>

                                    <div style="display: none">
                                        <asp:Label ID="lblNEWDet" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdDetalle" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                AutoGenerateColumns="false" Width="100%" OnRowCommand="grdDetalle_RowCommand" runat="server" EmptyDataText="No existe detalle...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Tipo Garantia">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoTipoGarantiaGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_TIPO_GARANTIA")%> '></asp:Label>
                                                            <asp:Label ID="lblDescripciionTipoGarantiaGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_TIPO_GARANTIA")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Ini">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaIniGarantiaGRDDET" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_INICIO_GARANTIA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Fin">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaFinGarantiaGRDDET" runat="server" Text='<%# Convert.ToDateTime (DataBinder.Eval(Container.DataItem, "FECHA_FINAL_GARANTIA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_GARANTIA")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>
            </div>

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../Compras/ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
