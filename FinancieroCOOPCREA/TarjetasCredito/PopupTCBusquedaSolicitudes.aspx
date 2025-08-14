<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupTCBusquedaSolicitudes.aspx.cs" Inherits="TarjetasCredito_PopupTCBusquedaSolicitudes" Culture="es-ES" UICulture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(numcred, codigosocio, tipoSoli, estadoSoli) {

            //alert(estadoSoli);
            window.parent.document.getElementById('txtNumeroSolcitud').value = numcred;
            /*window.parent.document.getElementById('txtCodigoProdOculto').value = codgigoprod;*/
            window.parent.document.getElementById('txtCodigoSocioOculto').value = codigosocio;
            window.parent.document.getElementById('txtTipoSolicitud').value = tipoSoli;
            window.parent.document.getElementById('txtEstadoSolicitud').value = estadoSoli;

            window.parent.document.getElementById('btnOkay3').click();
        }
        //function mostrarMensajeM(codigosocio, tipoSoli) {
        //    /*window.parent.document.getElementById('txtCodigoProdOculto').value = codgigoprod;*/
        //    window.parent.document.getElementById('txtCodigoSocioOculto').value = codigosocio;
        //    window.parent.document.getElementById('txtTipoSolicitud').value = tipoSoli;

        //    window.parent.document.getElementById('btnOkay3').click();
        //}
        function cancel() {
            window.parent.document.getElementById('btnCancel3').click();
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = document.getElementById('Hidden1').value;
            __doPostBack("<%= txtNroSocio.UniqueID %>", "");
        }     

    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal col-8">
                <div class="modal-container col-6">
                    <div class="modal-header">
                        <h2>BUSQUEDA SOLICITUDES</h2>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label1" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                </div>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="lblcodigoSocio" runat="server" Visible="false"></asp:Label>
                                </div>

                                <div style="margin-top: 5px"></div>
                                <asp:RadioButtonList ID="rblTiposBusqueda" runat="server" AutoPostBack="True" CssClass="txt-small" OnSelectedIndexChanged="rblTiposBusqueda_SelectedIndexChanged" RepeatDirection="Vertical">
                                    <asp:ListItem Value="F" Selected="True">Por Fechas</asp:ListItem>
                                    <asp:ListItem Value="E">Por Estados</asp:ListItem>
                                    <asp:ListItem Value="N">Por Número de Solicitud</asp:ListItem>
                                    <asp:ListItem Value="C">Por Socio</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                            <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="lblEtiquetaEstado" runat="server" Text="Estados"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="cmbEstado" CssClass="col-9" runat="server">
                                        <%--<asp:ListItem Selected="True" Value="ALL">Todos</asp:ListItem>
                                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                        <asp:ListItem Value="D">Devolución</asp:ListItem>
                                        <asp:ListItem Value="R">Revisión</asp:ListItem>
                                        <asp:ListItem Value="N">Negado</asp:ListItem>
                                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                        <asp:ListItem Value="E">Entregada</asp:ListItem>--%>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-3">
                                    <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                </div>

                                <div class="col-3">
                                    <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>

                                <div id="divCanal" runat="server" class="col-2 flex flex-wrap">
                                    <asp:Label ID="Label2" runat="server" Text="Canal"></asp:Label>
                                    <asp:DropDownList ID="ddlCanal" CssClass="col-10" runat="server"></asp:DropDownList>
                                </div>

                                <div class="col-5 flex flex-wrap">
                                    <asp:Label ID="lblEiquetaNumCred" runat="server" Text="Número Solicitud: "></asp:Label>
                                    <asp:TextBox ID="txtNumCredito" runat="server" CssClass="col-5"></asp:TextBox>
                                </div>

                                <div class="col-10">
                                    <asp:Label ID="lblEtiquetaSocio" runat="server" Text="Socio: "></asp:Label>
                                    <asp:TextBox ID="txtNroSocio" runat="server" Width="90px" AutoPostBack="True" OnTextChanged="txtNroSocio_TextChanged"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreSocio" runat="server" Width="300px" ReadOnly="True"></asp:TextBox>
                                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                        OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                                    </asp:ModalPopupExtender>
                                    <input id="hidCodigoSocio" type="hidden" />
                                    <input id="Hidden1" type="hidden" />
                                </div>
                            </div>

                            <div class="col-2">
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdBuscar0" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="bg-high-blue color-white col-10" OnClick="cmdBuscar_Click" />
                                </div>
                                <asp:LinkButton ID="lnkExcel" CssClass="txt-small col-10 flex flex-just-center caja" Font-Bold="true" ForeColor="#009933" runat="server" OnClick="lnkExcel_Click">Exportar Excel</asp:LinkButton>
                            </div>
                        </div>

                        <div class="col-10 flex" style="margin-top: 5px">

                            <div style="width: 100%">
                                <asp:Panel ID="Panel2" runat="server" Width="100%" Height="300px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdCreditos"
                                        Style="border-collapse: inherit;"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        OnRowCommand="grdCreditos_RowCommand"
                                        GridLines="None" Width="100%"
                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                        OnPageIndexChanging="grdCreditos_PageIndexChanging" CssClass="table"
                                        EmptyDataText="No se ha encontrado ningun crédito con el tipo de busqueda seleccionado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Numero Solicitud" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblnumeroSolicitudGRD" Text='<%# Eval("numero_solicitud") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod Socio" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocio" Text='<%# Eval("codigo_socio") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSocioGRD" Text='<%# Eval("NOMBRES") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRD" Text='<%# Eval("ESTADO") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cupo Solicitado" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCupoSoliGRD" Text='<%# Eval("cupo_solicitado") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cupo Aprobado" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCupoAprobadoGRD" Text='<%# Eval("cupo_aprobado") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRD" Text='<%# Convert.ToDateTime(Eval("fecha_solicitud")).ToString("dd/MM/yyyy") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Agencia" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSucursalGRD" Text='<%# Eval("descripcion_sucursal") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Canal" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCanalGRD" Text='<%# Eval("canal") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Calificación Equifax" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSegmentacionGRD" Text='<%# Eval("segmentacion") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Seguimiento TC" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSeguimientoTCGRD" Text='<%# Eval("seguimiento_tc") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Seguimiento TC" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoTCGRD" Text='<%# Eval("TIPO_SOLICITUD") %>' runat="server" ReadOnly="True"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        


                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="popup_Buttons" style="display: none">
                            <input id="btnOkay" value="Done" type="button" />
                            <input id="btnCancel" value="Cancel" type="button" />
                        </div>
                        <div id="Panel1" style="display: none;">
                            <iframe id="frameeditexpanse" frameborder="0" src="../Credito/ListadoSocioPopupC.aspx?tipo=1&producto=1&moneda=1&tipopersona=1"
                                scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                        </div>
                    </div>
                </div>
            </div>







        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
