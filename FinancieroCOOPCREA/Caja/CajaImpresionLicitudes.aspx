<%@ Page Language="C#" AutoEventWireup="true" Title="Impresión Licitud de Fondos" MasterPageFile="~/principal.master" CodeFile="CajaImpresionLicitudes.aspx.cs" Inherits="Caja_CajaImpresionLicitudes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function Cancelar1() {
            __doPostBack("<%= btnBuscar.UniqueID %>", "");
        }
        function cargardatos() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
        function Cancelari() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = "";
        }
        function cargardatosImp() {
            __doPostBack("<%= ButtoniImprimir.UniqueID %>", "");
        }
        function NewExpanseOkayiImp() {
            document.getElementById('<%=txtImpCodSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= ButtoniImprimir.UniqueID %>", "");
        }
        function CancelariImp() {
            document.getElementById('<%=txtImpCodSocio.ClientID %>').value = "";
        }

    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />


            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Impresión Licitud de Fondos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanelBusqueda" runat="server" HeaderText="BUSQUEDAS">
                    <HeaderTemplate>
                        BUSQUEDAS
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10">
                            <div class="col-10 flex flex-wrap flex-just-center">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-3 caja">
                                        <div class="col-10">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label2" runat="server" Text="Estado de Licitudes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <asp:RadioButtonList ID="rblTipoLicitud" CssClass="txt-small col-10" RepeatDirection="Horizontal" runat="server">
                                                <asp:ListItem Selected="true" Value="N">Pendientes</asp:ListItem>
                                                <asp:ListItem Value="I">Impresas</asp:ListItem>
                                                <asp:ListItem Value="T">Todas</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label5" runat="server" Text="Tipo Sucursal" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:RadioButtonList ID="rblTipoBusquedaRol" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaRol_SelectedIndexChanged" runat="server">
                                                    <asp:ListItem Selected="True" Value="TS">Todas Agencias</asp:ListItem>
                                                    <asp:ListItem Value="PS">Por Agencia</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px" id="divSucursal" runat="server" visible="false">
                                                <div class="col-3">
                                                    <asp:Label ID="Label16" runat="server" Text="Nombre Sucursal:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodSucursal" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label3" runat="server" Text="Tipo de Búsqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10">
                                                <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small col-10"  RepeatDirection="Horizontal" runat="server">
                                                    <asp:ListItem Value="SO">Por Socio y Fechas</asp:ListItem>
                                                    <asp:ListItem Value="USU">Usuario</asp:ListItem>
                                                    <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                                    <asp:ListItem Value="TO">Todo</asp:ListItem>
                                                </asp:RadioButtonList>

                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <div id="divSocio" runat="server" class="col-10">
                                                <asp:Label ID="Label4" runat="server" Text="Socio:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                                                <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />

                                                <asp:TextBox ID="txtFiltro" CssClass="col-6" runat="server"></asp:TextBox>
                                            </div>

                                            <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                                <div class="col-5">
                                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" Enabled="false"/>
                                                    <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="true"/>
                                                </div>
                                                <div class="col-5">
                                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False" Enabled="false"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" Enabled="false" />
                                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="true"/>
                                                </div>
                                            </asp:Panel>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                                            </div>

                                        </div>
                                    </div>
                                    <div class="col-7 caja">
                                        <div id="divScrollLicitud" onscroll="saveScrollPosLicitud();" class="tablaFija" style="height: 320px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdLicitud" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdLicitud_RowCommand"
                                                EmptyDataText="No existe resgistro de Licitud de Fondos pendientes para el mes y periodo seleccionado...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Secuencia">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSecuenciaGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"secuencia") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProductoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_producto") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Producto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionProductoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_producto") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Concepto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConceptoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_concepto") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Socio">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSocioGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Abreviado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAbreviadoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"abrevi_transa") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaSistemaGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"movi_fecha_sistema") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Impresión">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaImpresionGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"movi_fecha_impresion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Modulo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblModuloGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"modulo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCuentaGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Saldo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"saldo_transa") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSucursalGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sucursal">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesripcionSucursalGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Digitalizado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDigitalizadoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"digitalizado") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="licitud" Text="IMPRIMIR LICITUD" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanelReporte" runat="server" HeaderText="REPORTE">
                    <HeaderTemplate>
                        REPORTE
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10">
                                    <div class="col-10 flex flex-wrap flex-just-center">
                                        <div class="col-5 caja">
                                            <div id="div1" runat="server" class="col-10">
                                                <asp:Label ID="Label6" runat="server" Text="Socio:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtImpCodSocio" runat="server" OnBlur="cargardatosImp()" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtImpCodSocio_TextChanged"></asp:TextBox>
                                                <asp:Button ID="btnImpBuscarSocio" runat="server" Text="..." OnClick="btnImpBuscarSocio_Click" />
                                                <%-- <input id="HiddeniImp" type="hidden" />
                                                <asp:LinkButton ID="lnkBuscarImp" runat="server" Text="..." Style="display: none"></asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceliImp" Drag="true"
                                                    OkControlID="btnOkayiImp" PopupControlID="pnlBuscar"
                                                    TargetControlID="lnkBuscarImp">
                                                </asp:ModalPopupExtender>
                                                <div class="popup_Buttons" style="display: none">
                                                    <input id="btnOkayiImp" value="Done" type="button" />
                                                    <input id="btnCanceliImp" value="Cancel" type="button" />
                                                </div>--%>
                                                <asp:Button ID="ButtoniImprimir" runat="server" Text="Button" OnClick="ButtoniImprimir_Click" Style="display: none" />

                                                <asp:TextBox ID="txtFiltroImp" CssClass="col-6" runat="server"></asp:TextBox>

                                            </div>
                                            <asp:Panel ID="Panel1" runat="server" CssClass="col-10 flex flex-wrap">
                                                <div class="col-5">
                                                    <asp:Label ID="Label7" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="TxtFechaInicialImp" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender2" runat="server" TargetControlID="TxtFechaInicialImp" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicialImp" />
                                                </div>
                                                <div class="col-5">
                                                    <asp:Label ID="Label8" runat="server" Text="Fecha Final: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaFinalImp" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinalImp" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalImp" />
                                                </div>
                                            </asp:Panel>
                                        </div>
                                        <div class="col-2 caja">
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImprimir" runat="server" Text="Imprimir PDF" OnClick="btnImprimir_Click" CssClass="col-10" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImprimireExcel" runat="server" Text="Imprimir Excel" OnClick="btnImprimireExcel_Click" CssClass="col-10" />
                                            </div>
                                        </div>
                                        <div>
                                        </div>
                                        <div class="col-8 flex flex-align-content-center flex-align-items-center">
                                        </div>

                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimir" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>


            <asp:Label runat="server" ID="lblRolUsuario" Text="" Visible="false"></asp:Label>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <input id="Hiddeni" type="hidden" />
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
