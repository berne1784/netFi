<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupActivosAutorizados.aspx.cs" Inherits="ActivosFijos_PopupActivosAutorizados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me, id, sIdAsignacion, sCodigoUsuario) {
            window.parent.document.getElementById('HiddenNS').value = me;
            window.parent.document.getElementById('Hiddenid').value = id;
            window.parent.document.getElementById('HiddenIDA').value = sIdAsignacion;
            window.parent.document.getElementById('HiddenCU').value = sCodigoUsuario;

            window.parent.document.getElementById('btnOkayA').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelA').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox" runat="server" />

            <div class="modal-container col-7">
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>BUSQUEDA DE ACTIVOS FIJOS AUTORIZADOS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                <asp:ListItem Value="FEC" Selected="True">Por Fecha</asp:ListItem>
                                <asp:ListItem Value="COD">Por # Solicitud</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-3">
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

                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Número de Solicitud"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtNumeroSolicitud" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" Text="Buscar" />
                        </div>
                    </div>
                </div>

                <div class="col-10" style="margin-top: 5px">
                    <asp:Panel ID="Panel1" runat="server" Height="300px" CssClass="tablaFija" ScrollBars="Vertical">
                        <asp:GridView ID="grDetalleSolicitud" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grDetalleSolicitud_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolicitudGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario Origen">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioGRDDEP" Visible="true" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                            <asp:Label ID="lblDescripcionUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES_ORIGEN")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Asigna">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaAsignaGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_INGRESO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID ASIG." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIDAsignaGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_ASIGNACION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Usu.Asignado" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioAsigGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_ASIGNADO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
