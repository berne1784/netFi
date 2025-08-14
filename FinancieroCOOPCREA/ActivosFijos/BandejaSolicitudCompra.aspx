<%@ Page Language="C#" Title="Bandeja Solicitud de Compra" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="BandejaSolicitudCompra.aspx.cs" Inherits="ActivosFijos_BandejaSolicitudCompra" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function Cancelar1() {
            __doPostBack("<%= btnBuscar.UniqueID %>", "");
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
            setScrollPosDatosSolicitud();
        }

        function saveScrollPosDatosSolicitud() {
            try {
                document.getElementById("<%=scrollPosDatosSolicitud.ClientID%>").value = document.getElementById("divDatosSolicitud").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatosSolicitud() {
            try {
                document.getElementById("divDatosSolicitud").scrollTop = document.getElementById("<%=scrollPosDatosSolicitud.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDatosSolicitud" name="scrollPosDatosSolicitud" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja Solicitud de Compra" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 flex flex-just-center" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Búsqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10" style="margin-top:5px">
                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" Enabled="false" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                            <asp:ListItem Selected="True" Value="T">Todas las Sucursales</asp:ListItem>
                            <%--<asp:ListItem Value="S">Por Sucursal</asp:ListItem>--%>
                        </asp:RadioButtonList>
                    </div>

                    <div class="col-10" style="margin-top:5px">
                        <asp:Label ID="Label3" runat="server" Text="Sucursales"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlSucursales" CssClass="col-10" runat="server"></asp:DropDownList>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label4" runat="server" Text="Fecha Incial"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Size="11px" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                        <div class="col-5">
                            <asp:Label ID="Label5" runat="server" Text="Fecha Final"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Size="11px" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                    </div>

                    <div class="col-10 caja" style="margin-top:5px">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>
                </div>

                <div class="col-8 caja">
                    <div id="divDatosSolicitud" onscroll="saveScrollPosDatosSolicitud();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdListaSolicitudCompra" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdListaSolicitudCompra_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Tipo Documento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoDocumentoGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_DOC_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Solicitante">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioElaboraGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO_ELABORA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Motivo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMotivoSolicitudGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MOTIVO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoSolicitudGRDSOLICOM" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                        <asp:Label ID="lblDescripcionEstadoGRDSOLICOM" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ESTADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="detalle" Text="Ver Detalle" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <!--CARGA EL DETALLE-->
            <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenDET" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderDET" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelDET" Drag="true" OkControlID="btnOkayDET" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelDET" TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDET" value="Done" type="button" />
                <input id="btnCancelDET" value="Cancel" type="button" />
            </div>
            <input id="hddCodDET" type="hidden" />
            <div id="PanelDET" style="display: none;">
                <iframe id="IframeDET" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
