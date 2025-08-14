<%@ Page Language="C#" Title="Ingreso de Bienes de Control" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="IngresoBienesControl.aspx.cs" Inherits="ActivosFijos_IngresoBienesControl" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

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

        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = document.getElementById('Hidden1').value;
            CargarDatos();
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function CalcularValorUnitario() {
            __doPostBack("<%= btnCalValUni.UniqueID %>", "");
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
            setScrollPosBienes();
        }
        //*******************************
        function saveScrollPosBienes() {
            try {
                document.getElementById("<%=scrollPosBienes.ClientID%>").value = document.getElementById("divBienes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienes() {
            try {
                document.getElementById("divBienes").scrollTop = document.getElementById("<%=scrollPosBienes.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosBienes" name="scrollPosBienes" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div id="divNumeroCompra" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Nro.Compra:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNumeroCompra" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoBien" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Activo/Bien de Control:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlActivoBienControl" CssClass="col-4" runat="server">
                                <asp:ListItem Selected="True" Value="A">Activo</asp:ListItem>
                                <asp:ListItem Value="B">Bien de Control</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="Es Software:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:RadioButtonList ID="rblEsSoftware" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblEsSoftware_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                <asp:ListItem Value="S">Si</asp:ListItem>
                                <asp:ListItem Selected="True" Value="N">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div id="divPrograma" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Programa:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtPrograma" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div id="divVersion" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Versión:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtVersion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div id="divNombreVersion" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Nombre Versión:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombreVersion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div id="divLicencia" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Licencia:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtLicencia" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div id="divFechaSoftware" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label18" runat="server" Text="Fecha Compra:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="TxtFechaCompra" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaCompra" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaCompra_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaCompra" />
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label19" runat="server" Text="Fecha Vencimiento:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaVencimiento" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaVencimiento" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaVencimiento_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVencimiento" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Serie:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtSerie" runat="server" CssClass="col-5"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label16" runat="server" Text="Tipo Vida Util:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTipoVidaUtil" CssClass="col-2" runat="server">
                                <asp:ListItem Selected="True" Value="A" Text="Años"></asp:ListItem>
                                <asp:ListItem Value="M" Text="Meses"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label17" runat="server" Text="Vida Util:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtVidaUtil" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Número Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscaCuenta" runat="server" Text="..." />
                            <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                TargetControlID="btnBuscaCuenta">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkay" value="Done" type="button" />
                                <input id="btnCancel" value="Cancel" type="button" />
                            </div>
                            <div id="pnlListado" style="display: none;">
                                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=1&codigocuenta=18&textoretorno=Hidden1"
                                    style="height: 500px; width: 900px;"></iframe>
                            </div>
                        </div>
                        <div style="display: none">
                        <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                    </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Valor Total:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtValor" CssClass="col-2 txt-align-right" OnBlur="CalcularValorUnitario();" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValor"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValor">
                            </asp:FilteredTextBoxExtender>
                            <asp:Button ID="btnCalValUni" runat="server" Text="Button" Style="display: none" OnClick="btnCalValUni_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label20" runat="server" Text="Cantidad:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCantidad" CssClass="col-2 txt-align-right" OnBlur="CalcularValorUnitario();" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCantidad"
                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCantidad">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label21" runat="server" Text="Valor Unitario:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtValorUnitario" Enabled="false" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtValorUnitario"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorUnitario">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>                        
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label2" runat="server" Text="Tipo de Busqueda"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlFiltro" runat="server" CssClass="col-9">
                                <asp:ListItem Value="T">TODOS</asp:ListItem>
                                <asp:ListItem Value="C">CÓDIGO</asp:ListItem>
                                <asp:ListItem Value="D">DESCRIPCIÓN</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-3">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>

                    </div>

                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Activos y Bienes de Control" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div style="display:none">
                            <asp:Label ID="lblNumROWGRD" runat="server"></asp:Label>
                        </div>
                        <div id="divBienes" onscroll="saveScrollPosBienes();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdBienes" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" 
                                AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBienes_RowCommand">
                                <Columns>
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>

                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="A/B">
                                        <ItemTemplate>
                                            <asp:Label ID="lblASBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_AS")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Software">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEsSoftwareCodigoGRD" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ES_SOFTWARE")%> '></asp:Label>
                                            <asp:Label ID="lblEsSoftwareDescripcionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ES_SOFTWARE").Equals("S") ? "SI" : "NO"%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Programa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProgramaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "programa")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Versión">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVersionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "version")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom.Versión">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreVersionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_version")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Licencia">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLicenciaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "licencia")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fec.Compra">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCompraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_compra")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fec.Ven.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaVencimientoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_vencimiento")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nro.Compra">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCompraGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ccom_documento")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Serie">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSerieGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_SERIE")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DI_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Baja" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBajaBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_BAJA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Vida Util">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVidaUtilGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VIDAUTIL")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Vida Util">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoVidaUtilGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_VIDA_UTIL")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
