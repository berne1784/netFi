<%@ Page Language="C#" Title="Anulación de Solicitudes" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="HipotecasEliminaSolicitudes.aspx.cs" Inherits="Hipotecas_HipotecasEliminaSolicitudes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Anulación de Solicitudes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10">
                <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-5">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-1">
                                <label class="txt-small">Fecha Inicial</label>
                            </div>
                            <div class="col-2 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" Style="margin-right: 15px;" />
                                <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="True" />

                            </div>

                            <div class="col-1">
                                <label class="txt-small">Fecha Final</label>
                            </div>
                            <div class="col-2 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" Style="margin-right: 15px;" />
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" OnClick="btnBuscar_Click" Text="Ver Reporte" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 10px; padding: 10px;">
                <div id="divScrollPrin" class="tablaFija" onscroll="saveScrollPosPrin();" style="height: 500px; width: 100%; overflow-x: auto; overflow-y: auto; font-size: 13px;">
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

                            <asp:TemplateField HeaderText="Especificacion Minuta" Visible="false">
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

                            <asp:TemplateField HeaderText="Observaciones">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesEliminaGRDSOLICITUDES" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
