<%@ Page Language="C#" Title="Generación Masiva de Comprobantes" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ContaGeneracionMasivaComprobantes.aspx.cs" Inherits="Contabilidad_ContaGeneracionMasivaComprobantes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Generación Masiva de Comprobantes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="440px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Carga de Comprobantes">
                            <ContentTemplate>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label2" runat="server" Text="Código Carga: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblCodigoCarga" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="Tipo Documento:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTipoDoc" runat="server" Enabled="false" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="cmbTipoDoc" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Fecha:"></asp:Label>
                                            </div>
                                            <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:TextBox ID="txtFecha" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskFechaI" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Concepto: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtConcepto" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Archivo"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:FileUpload ID="fulArchivo" CssClass="col-9" runat="server" />
                                            </div>
                                        </div>

                                        
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2"></div>
                                            <div class="col-8">
                                                <asp:LinkButton ID="lnkBtnDescargarFormato" runat="server" CssClass="txt-small" OnClick="lnkBtnDescargarFormato_Click">Descargar formato</asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnContabilizar" runat="server" Text="Contabilizar" CssClass="col-10" OnClick="btnContabilizar_Click" />
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnGuardar" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Busqueda">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" RepeatDirection="Horizontal" CssClass="col-9 txt-small" runat="server">
                                        <asp:ListItem Selected="True" Value="N">Pendientes</asp:ListItem>
                                        <asp:ListItem Value="G">Generados</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                    </div>
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                        <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                    </div>
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                    </div>
                                </div>

                                <asp:Panel ID="Panel2" runat="server" Height="200px">
                                    <asp:GridView ID="grdCargas" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table"  EmptyDataText="No existe información." 
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCargas_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Carga">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoCargaGRD" Text='<%# Eval("codigo_conta_masiva") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoDocumentoGRD" Text='<%# Eval("tip_doc_codigo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Documento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripTipoDocumentoGRD" Text='<%# Eval("tip_doc_descripcion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRD" Text='<%# Convert.ToDateTime(Eval("com_fecha")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Concepto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConceptoGRD" Text='<%# Eval("com_concepto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRD" Text='<%# Eval("estado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="detalle" Text="Ver Detalle" />
                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                            <asp:ButtonField CommandName="generar" Text="Generar" ControlStyle-ForeColor="#009933" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>
                <div class="col-6 caja">
                    <asp:Panel ID="Panel1" runat="server" Height="300px">
                        <asp:GridView ID="grdDetalle" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table"  EmptyDataText="No existe detalle." 
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoCargaGRDDET" Text='<%# Eval("codigo_conta_masiva") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDDET" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDDET" Text='<%# Eval("nombre_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaGRDDET" Text='<%# Eval("cue_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Concepto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblConceptoGRDDET" Text='<%# Eval("com_concepto") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="D/C">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDebitoCreditoGRDDET" Text='<%# Eval("com_cred_deb") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDDET" Text='<%# Eval("com_valor") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número Comprobante">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroComprobateGRDDET" Text='<%# Eval("com_numero") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
