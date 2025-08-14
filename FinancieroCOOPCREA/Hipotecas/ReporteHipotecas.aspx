<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ReporteHipotecas.aspx.cs" Inherits="Hipotecas_ReporteHipotecas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancelREPORTE').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal">
                <div class="modal-container col-10">
                <div class="modal-header">
                    <label class="txt-big">Reporte de Hipotecas</label>
                </div>
                <div class="TitlebarRight" onclick="cancel();">
                    <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-6 flex flex-align-content-center" style="margin-top: 10px; padding: 10px;">
                            <label class="txt-small" style="width:80px;">Fecha Inicial</label>
                            <asp:TextBox ID="TxtFechaInicial" runat="server" style="max-width: 90px; margin-right:5px;" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" style="margin-right:15px;" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="True" />

                            <label class="txt-small" style="width:80px;">Fecha Final</label>
                            <asp:TextBox ID="txtFechaFinal" runat="server" style="max-width: 90px; margin-right:5px;" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" style="margin-right:15px;" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />

                            <asp:DropDownList ID="ddlTipoMinuta" style="max-width: 150px; margin-right: 15px;" runat="server">
                            </asp:DropDownList>

                            <asp:Button ID="btnBuscar" runat="server" OnClick="btnBuscar_Click" Text="Ver Reporte" />
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 10px; padding: 10px;">
                            <div id="divScrollPrin" class="tablaFija" onscroll="saveScrollPosPrin();" style="height: 400px; width: 100%; overflow-x: auto; overflow-y: auto; font-size: 13px;">
                                <asp:GridView ID="grdSolicitudes" Width="100%" runat="server" Font-Size="11px" AutoGenerateColumns="False" OnRowDataBound="grdSolicitudes_RowDataBound" OnRowCommand="grdSolicitudes_RowCommand"
                                    CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay registros.." AllowSorting="True">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Agencia" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodAgenciaGRDSOLICITUDES" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Agencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAgenciaGRDSOLICITUDES" Text='<%# Bind ("sucursal") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="No. Credito">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroCreditoGRDSOLICITUDES" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fec. Solicitud">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaSolicitudGRDSOLICITUDES" Text='<%# Convert.ToDateTime(Eval ("fecha_solicitud")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSocioGRDSOLICITUDES" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSocioGRDSOLICITUDES" Text='<%# Bind ("socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Codigo de Hipoteca" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoHipotecaGRDSOLICITUDES" Text='<%# Bind ("codigo_hipoteca") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>  

                                        <asp:TemplateField HeaderText="Tipo de Hipoteca">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoHipotecaGRDSOLICITUDES" Text='<%# Bind ("hipoteca") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Especificacion Minuta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEspecificacionGRDSOLICITUDES" Text='<%# Bind ("especificacion_minuta") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>   
                            
                                        <asp:TemplateField HeaderText="Obs. Jefe de Agencia">
                                            <ItemTemplate>
                                                <asp:Label ID="txtObservacionesGRDSOLICITUDES" Text='<%# Bind ("observaciones_jefe_age") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                                     

                                        <asp:TemplateField HeaderText="Estado Jefe Age.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRDSOLICITUDES" Text='<%# Bind ("codigo_estado_agencia") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:DropDownList Enabled="false" ID="cmbEstadoGRDSOLICITUDES" runat="server" Width="125px">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fec. Estado Jefe Age.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaEstadoGRDSOLICITUDES" Text='<%# Convert.ToDateTime(Eval ("fecha_estado")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                            

                                        <asp:TemplateField HeaderText="Estado Juridico">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoJuridicoGRDSOLICITUDES" Text='<%# Bind ("codigo_estado_juridico") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:DropDownList ID="cmbEstadoJuridicoGRDSOLICITUDES" Enabled="false" runat="server" Width="125px">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>   
                            
                                        <asp:TemplateField HeaderText="Obs. Juridico">
                                            <ItemTemplate>
                                                <asp:Label ID="txtObservacionesJuridicoGRDSOLICITUDES" Text='<%# Bind ("observaciones_asesor_juridico") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>  
                            
                                        <asp:TemplateField HeaderText="Documentacion">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDigitalizacionEstadoJefeAgeGRDSOLICITUDES" style="color: #182153;" CommandName="DigitEstadoJefeAge" Text="estados" runat="server" />
                                                <asp:LinkButton ID="lnkDigitalizacionGRDSOLICITUDES" CommandName="Digitalizacion" Text="solicitud" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>                        
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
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
            </div>
            </div>            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
