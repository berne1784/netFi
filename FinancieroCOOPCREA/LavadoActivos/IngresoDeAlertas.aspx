<%@ Page Language="C#" Title="Ingreso de Alertas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="IngresoDeAlertas.aspx.cs" Inherits="LavadoActivos_IngresoDeAlertas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodigoSocio.UniqueID %>", "");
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
            setScrollPosAlertas();
            setScrollPosBuscaAlertas();
        }

        //************************************************************************************
        function saveScrollPosAlertas() {
            try {
                document.getElementById("<%=scrollPosAlertas.ClientID%>").value = document.getElementById("divAlertas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosAlertas() {
            try {
                document.getElementById("divAlertas").scrollTop = document.getElementById("<%=scrollPosAlertas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************

        //************************************************************************************
        function saveScrollPosBuscaAlertas() {
            try {
                document.getElementById("<%=scrollPosBuscaAlertas.ClientID%>").value = document.getElementById("divBuscaAlertas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBuscaAlertas() {
            try {
                document.getElementById("divBuscaAlertas").scrollTop = document.getElementById("<%=scrollPosBuscaAlertas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosAlertas" name="scrollPosAlertas" value="0" runat="server" />
    <input type="hidden" id="scrollPosBuscaAlertas" name="scrollPosBuscaAlertas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="INGRESO DE ALERTAS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Número de Registro:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNumeroRegistro" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Fecha:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtFecha" runat="server" CssClass="col-2" Enabled="false" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" Visible="false" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="Tipo de Persona:"></asp:Label>
                                    </div>

                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoTipoPersona" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipoPersona" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoPersona_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="lblEtiquetaTipoPersona" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-8 flex flex-wrap">
                                        <div class="col-3">
                                            <asp:Label ID="Label8" runat="server" Text="Código"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodigoSocio" CssClass="col-6" runat="server" AutoPostBack="true" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label9" runat="server" Text="Cédula"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCedula" CssClass="col-10" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-5">
                                            <asp:Label ID="Label10" runat="server" Text="Nombres"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreSocio" CssClass="col-10" runat="server"></asp:TextBox>
                                            <input id="Hiddeni" type="hidden" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtObservaciones" TextMode="MultiLine" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label1" runat="server" Text="Alerta:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblCodigoAlerta" runat="server"></asp:Label>
                                        <asp:Label ID="lblDescripccionAlerta" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center">
                                    <div style="display: none">
                                        <asp:Label ID="lblNumRegAlerta" runat="server" Text="0"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="Label5" runat="server" Text="Alertas" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <div id="divAlertas" onscroll="saveScrollPosAlertas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 340px">
                                            <asp:GridView ID="grdAlertas" CssClass="table" Width="100%" AutoGenerateColumns="false" EmptyDataText="No se ha encontrado ningun registro..."
                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdAlertas_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="CodTipoPersona" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoTipoPersonaGRDALERTA" Text='<%# Eval("CODIGO_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Alerta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoAlertaGRDALERTA" Text='<%# Eval("CODIGO_ALERTA") %>' runat="server"></asp:Label>
                                                            <asp:Label ID="lblDescripcionAlertaGRDALERTA" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="Selecionar">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="BUSQUEDA">
                    <ContentTemplate>
                        <div class="col-10 caja flex flex-just-center">
                            <div class="col-5 flex flex-wrap">
                                <div class="col-4">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                </div>
                                <div class="col-4">
                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btBuscarAlertas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btBuscarAlertas_Click" />
                                </div>
                            </div>
                        </div>
                        <div style="display:none">
                            <asp:Label ID="lblNumeroRegBusca" runat="server" Text="0"></asp:Label>
                        </div>
                        <div class="col-10">
                            <div id="divBuscaAlertas" onscroll="saveScrollPosBuscaAlertas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 340px">
                                <asp:GridView ID="grdBuscaAlertas" CssClass="table" Width="100%" AutoGenerateColumns="false" EmptyDataText="No se ha encontrado ningun registro..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdBuscaAlertas_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Alerta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroAlertaGRDBUSALERTA" Text='<%# Eval("NUMERO_ALERTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Persona" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTipoPersonaGRDBUSALERTA" Text='<%# Eval("CODIGO_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDesTipoPersonaGRDBUSALERTA" Text='<%# Eval("DESC_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroIdGRDBUSALERTA" Text='<%# Eval("NUMERO_ID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombres" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigosSocioGRDBUSALERTA" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblNombreSocioGRDBUSALERTA" Text='<%# Eval("NOMBRES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Alerta" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoAlertaGRDBUSALERTA" Text='<%# Eval("CODIGO_ALERTA") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionAlertaGRDBUSALERTA" Text='<%# Eval("DESC_ALERTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDBUSALERTA" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDBUSALERTA" Text='<%# Eval("FECHA_SISTEMA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="select">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
