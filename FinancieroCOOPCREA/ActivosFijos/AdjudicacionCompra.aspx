<%@ Page Language="C#" Title="Adjudicación para Compra" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdjudicacionCompra.aspx.cs" Inherits="ActivosFijos_AdjudicacionCompra" UICulture="es" Culture="es-MX" %>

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

        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = '#f3ec0a';
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdDetalleProformas.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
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
            setScrollPosSolicitudCompraDet();
            setScrollPosTramiteActFijos();
            setScrollPosTramiteProf();
            setScrollPosProformasTramitadas();
        }
        //*******************************
        function saveScrollPosSolicitudCompraDet() {
            try {
                document.getElementById("<%=scrollPosSolicitudCompraDet.ClientID%>").value = document.getElementById("divSolicitudCompraDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSolicitudCompraDet() {
            try {
                document.getElementById("divSolicitudCompraDet").scrollTop = document.getElementById("<%=scrollPosSolicitudCompraDet.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosTramiteActFijos() {
            try {
                document.getElementById("<%=scrollPosTramiteActFijos.ClientID%>").value = document.getElementById("divTramiteActFijos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTramiteActFijos() {
            try {
                document.getElementById("divTramiteActFijos").scrollTop = document.getElementById("<%=scrollPosTramiteActFijos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosTramiteProf() {
            try {
                document.getElementById("<%=scrollPosTramiteProf.ClientID%>").value = document.getElementById("divTramiteProf").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTramiteProf() {
            try {
                document.getElementById("divTramiteProf").scrollTop = document.getElementById("<%=scrollPosTramiteProf.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosProformasTramitadas() {
            try {
                document.getElementById("<%=scrollPosProformasTramitadas.ClientID%>").value = document.getElementById("divProformasTramitadas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosProformasTramitadas() {
            try {
                document.getElementById("divProformasTramitadas").scrollTop = document.getElementById("<%=scrollPosProformasTramitadas.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosSolicitudCompraDet" name="scrollPosSolicitudCompraDet" value="0" runat="server" />
    <input type="hidden" id="scrollPosTramiteActFijos" name="scrollPosTramiteActFijos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTramiteProf" name="scrollPosTramiteProf" value="0" runat="server" />
    <input type="hidden" id="scrollPosProformasTramitadas" name="scrollPosProformasTramitadas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Autorización y Seleccion de Proformas para Compra de Activos Fijos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="SELECCIÓN DE PROFORMA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" style="display:none">
                                    <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                            <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                            <asp:ListItem Value="CU">Por Usuario</asp:ListItem>
                                            <asp:ListItem Value="DEP">Por Departamento</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                        <div class="col-5">
                                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                        </div>
                                        <div class="col-5">
                                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="col-10" style="margin-top: 5px; display:none">
                                    <asp:Label ID="Label3" runat="server" Text="Procesos"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlDepartamento" CssClass="col-10" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="col-10" style="margin-top: 5px; display:none">
                                    <asp:Label ID="Label4" runat="server" Text="Usuarios"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlUsuarios" CssClass="col-10" runat="server"></asp:DropDownList>
                                </div>

                                <div class="col-10 caja" style="margin-top: 5px">
                                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                </div>

                                <div class="col-10 caja" style="margin-top: 5px">
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                </div>
                            </div>

                            <div class="col-8 caja">
                                <div class="col-10">
                                    <div id="divTramiteActFijos" onscroll="saveScrollPosTramiteActFijos();" class="tablaFija" style="height: 180px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdTramiteActFijos" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                            Width="100%" EmptyDataText="No se ha encontrado ningun registro con el tipo de busqueda seleccionado..." OnRowCommand="grdTramiteActFijos_RowCommand" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="# Trami.Compra">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroTramiteCompraGRDACT" Text='<%# Eval("act_codigo_tramite_comp") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Ingreso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIngresoGRDACT" Text='<%# Eval("fecha_ingreso") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDACT" Text='<%# Eval("estado_tramite_comp") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDACT" Text='<%# Eval("descripcion_trami_compra") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div style="display: none">
                                    <asp:Label ID="lblNumROW" runat="server"></asp:Label>
                                    <asp:Label ID="lblTramiteCompra" runat="server"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label5" runat="server" Text="Proformas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div id="divSolicitudCompraDet" onscroll="saveScrollPosSolicitudCompraDet();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdDetalleProformas" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                            Width="100%" EmptyDataText="No existen registros..." runat="server" OnRowCommand="grdDetalleProformas_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Proveedor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoProveedorGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROV_CODIGO")%> '></asp:Label>
                                                        <asp:Label ID="lblNombreProveedorGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROV_NOMBRES_RAZON_SOC")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="obs.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDDETPROF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtObservacionesUpdateGRDDETPROF" runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="S">
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="rbSeleccionaGRDDETPROF" OnClick="javascript:CheckOtherIsCheckedByGVID(this);" runat="server"></asp:RadioButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="proforma" Text="Proforma" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BUSQUEDA DE PROFORMAS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" style="display:none">
                                    <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label6" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblBusquedaProf" CssClass="txt-small" OnSelectedIndexChanged="rblBusquedaProf_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                            <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                            <asp:ListItem Value="CU">Por Usuario</asp:ListItem>
                                            <asp:ListItem Value="DEP">Por Departamento</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="pnlFechasProf" runat="server" CssClass="col-10 flex flex-wrap">
                                        <div class="col-5">
                                            <asp:Label ID="Label7" runat="server" Text="Fecha Inicial: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaInicialProf" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicialProf" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicialProf" />
                                        </div>
                                        <div class="col-5">
                                            <asp:Label ID="Label8" runat="server" Text="Fecha Final: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFinalProf" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinalProf" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                            <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalProf" />
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="col-10" style="margin-top: 5px; display:none">
                                    <asp:Label ID="Label9" runat="server" Text="Departamentos"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlDepartamentosProf" CssClass="col-10" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentosProf_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="col-10" style="margin-top: 5px; display:none">
                                    <asp:Label ID="Label10" runat="server" Text="Usuarios"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlUsuariosProf" CssClass="col-10" runat="server"></asp:DropDownList>
                                </div>

                                <div class="col-10 caja" style="margin-top: 5px">
                                    <asp:Button ID="btnBuscarProf" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarProf_Click" />
                                </div>
                            </div>

                            <div class="col-8 caja">
                                <div class="col-10">
                                    <div id="divTramiteProf" onscroll="saveScrollPosTramiteProf();" class="tablaFija" style="height: 180px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdTramiteProf" AutoGenerateColumns="false" CssClass="table"
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                            Width="100%" EmptyDataText="No se ha encontrado ningun registro con el tipo de busqueda seleccionado..." OnRowCommand="grdTramiteProf_RowCommand" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="# Trami.Compra">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroTramiteCompraGRDACTPROF" Text='<%# Eval("act_codigo_tramite_comp") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Ingreso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIngresoGRDACTPROF" Text='<%# Eval("fecha_ingreso") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDACTPROF" Text='<%# Eval("estado_tramite_comp") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDACTPROF" Text='<%# Eval("descripcion_trami_compra") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label11" runat="server" Text="Proformas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div id="divProformasTramitadas" onscroll="saveScrollPosProformasTramitadas();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdProformasTrami" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                            Width="100%" EmptyDataText="No existen registros..." runat="server" OnRowCommand="grdProformasTrami_RowCommand" OnRowDataBound="grdProformasTrami_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Proveedor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoProveedorGRDDETPROFTRA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROV_CODIGO")%> '></asp:Label>
                                                        <asp:Label ID="lblNombreProveedorGRDDETPROFTRA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROV_NOMBRES_RAZON_SOC")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDDETPROFTRA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="obs.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDDETPROFTRA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Obs.Proforma">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesProformaGRDDETPROFTRA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observaciones_actualiza")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDDETPROFTRA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="proforma" Text="Proforma" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LA DOCUMENTOLOGIA-->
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
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
