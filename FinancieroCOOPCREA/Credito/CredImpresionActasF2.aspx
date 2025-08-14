<%@ Page Language="C#" Title="Impresion de Actas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredImpresionActasF2.aspx.cs" Inherits="Credito_CredImpresionActasF2" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function ImprimePDF() {
            __doPostBack("<%= btnGenPdf.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Impresión Actas de Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div id="divGuardadoBusqueda" class="col-4 caja" runat="server">
                    <div id="divBusquedaActas" runat="server" class="col-10" style="margin-top: 5px">
                        <asp:RadioButtonList ID="rblBusquedaActas" OnSelectedIndexChanged="rblBusquedaActas_SelectedIndexChanged" CssClass="col-10 txt-small" AutoPostBack="true" runat="server">
                            <asp:ListItem Selected="True" Value="NA">Por Número Acta</asp:ListItem>
                            <asp:ListItem Value="NC">Por Número Crédito</asp:ListItem>
                            <asp:ListItem Value="FE">Por Fechas</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div id="divReferencia" class="col-10" style="margin-top: 10px" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label6" runat="server" CssClass="txt-small" Text="Referencia:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtReferencia" CssClass="col-5" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div id="divFechas" class="col-10" style="margin-top: 10px" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="lblEtiFechaIni" runat="server" CssClass="txt-small" Text="Fecha Inicial Aprobación:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="True" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="lblEtiFechaFin" runat="server" CssClass="txt-small" Text="Fecha Final Aprobación: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="TxtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        </div>
                    </div>

                    <div id="divBA" runat="server" class="col-10" style="margin-top:5px">
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-3 caja">
                                <asp:Button ID="btnBuscaActas" CssClass="col-10" OnClick="btnBuscaActas_Click" runat="server" Text="Buscar" />
                            </div>

                            <div class="col-3 caja" style="display:none">
                                <asp:Button ID="btnGenPdf" runat="server" Text="PDF" CssClass="col-10" OnClick="btnGenPdf_Click" />
                            </div>

                            <div class="col-3 caja">
                                <asp:Button ID="btnFirmarDocumento" CssClass="col-10" runat="server" Text="Firma Doc." OnClick="btnFirmarDocumento_Click" />
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoActa" runat="server"></asp:Label>
                            <asp:Label ID="lblFirma1" runat="server"></asp:Label>
                            <asp:Label ID="lblFirma2" runat="server"></asp:Label>
                            <asp:Label ID="lblFirma3" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoUsuarioF1" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoUsuarioF2" runat="server"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <asp:Panel ID="Panel1" CssClass="col-10" Height="200px" ScrollBars="Vertical" runat="server">
                                <asp:GridView ID="grdListaActas" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito aprobado..." OnRowCommand="grdListaActas_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Num. Acta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroActaGRDLSTACT" Text='<%# Bind ("numero_acta") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaActaGRDLSTACT" Text='<%# Bind ("fecha_acta") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesActaGRDLSTACT" Text='<%# Bind ("observaciones") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioGRDLSTACT" Text='<%# Bind ("codigo_usuario") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreUsuarioGRDLSTACT" Text='<%# Bind ("nombre_usuario") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuDirectosNegoGRDLSTACT" Text='<%# Bind ("codigo_usu_director") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="F1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFirma1GRDLSTACT" Text='<%# Bind ("firma_1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="F2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFirma2GRDLSTACT" Text='<%# Bind ("firma_2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="F3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFirma3GRDLSTACT" Text='<%# Bind ("firma_3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="detalle" Text="Detalle" />
                                        <asp:ButtonField CommandName="pdf" Text="PDF" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                </div>

                <div id="divCreditosAprobados" runat="server" class="col-6 caja">
                    <div id="divScrollCredAprob" onscroll="saveScrollPosCredAprob();" class="tablaFija" style="height: 520px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdListaCreditoActa" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun registro." OnRowCommand="grdListaCreditoActa_RowCommand">
                            <AlternatingRowStyle CssClass="filaAlterna" />
                            <RowStyle CssClass="fila" />
                            <Columns>
                                <asp:TemplateField HeaderText="Fecha Acta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaActaGRDCREDACT" Text='<%# Convert.ToDateTime(Eval ("fecha_acta")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro. Acta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroActaGRDCREDACT" Text='<%# Eval ("numero_acta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número Crédito">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkNumCreditoGRDCREDACT" CommandName="NumCredito" runat="server" Text='<%# Eval("numero_credito") %>' />
                                        <asp:Label ID="lblNumeroCreditoGRDCREDACT" Visible="false" Text='<%# Eval ("numero_credito") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Crédito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoCreditoGRDCREDACT" Text='<%# Eval ("tipo_credito") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDCREDACT" Text='<%# Eval ("codigo_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDCREDACT" Text='<%# Eval ("nombre_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucuralGRDCREDACT" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSucuralGRDCREDACT" Text='<%# Eval ("sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDCREDACT" Text='<%# Eval ("observaciones") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalificacionGRDCREDACT" Text='<%# Eval ("calificacion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ofi.Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOficialCreditoGRDCREDACT" Text='<%# Eval ("oficre") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnRegresar" runat="server" Text="Regresar" OnClick="btnRegresar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>

                <div style="height: 480px" id="td_ImgDoc" runat="server" class="col-10">
                    <div class="col-10 flex flex-wrap flex-just-center flex-just-s-between">
                        <div class="txt-align-center">
                            <asp:Label ID="Label3" runat="server" Font-Size="9pt" Text="Fecha de Carga"></asp:Label>
                            <br />
                            <asp:Label ID="lblFechaCarga" runat="server" Font-Bold="False" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                        </div>
                        <div class="txt-align-center">
                            <asp:Label ID="Label4" runat="server" Font-Size="9pt" Text="Fecha Vigencia"></asp:Label>
                            <br />
                            <asp:Label ID="lblFechaVigencia" runat="server" Font-Bold="False" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                        </div>
                        <div class="txt-align-center">

                            <asp:Label ID="Label5" runat="server" Font-Size="9pt" Text="Nombre del Documento"></asp:Label>
                            <br />
                            <asp:Label ID="lblNombreDocumento" runat="server" Font-Bold="False" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                        </div>
                        <div class="txt-align-center">
                            <asp:ImageButton ID="imgBtnFullScreem" ImageUrl="../icon/Completa.png" OnClick="imgBtnFullScreem_Click" runat="server" Width="30px" ToolTip="Maximizar" />
                            <asp:ImageButton ID="ImgBtnExitFullScreem" runat="server" ImageUrl="../icon/Media.png" OnClick="ImgBtnExitFullScreem_Click" ToolTip="Minimizar" Width="30px" />
                        </div>
                    </div>

                    <div style="background: url('../Images/bg-pdfarchive.png'); height: 480px; background-size: cover;" class="col-10">
                        <iframe id="IframePDF" runat="server" style="height: 520px;" class="col-10"></iframe>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGenPdf" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
