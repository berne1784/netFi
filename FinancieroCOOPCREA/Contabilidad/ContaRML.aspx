<%@ Page Language="C#" Title="RML" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ContaRML.aspx.cs" Inherits="Contabilidad_ContaRML" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayLG(vari) {
            if (vari == 'GAR') {
                document.getElementById('<%=txtCodigoCalificacion.ClientID %>').value = document.getElementById('hidCodL').value;
            ////document.getElementById('<=TextBox1.ClientID %>').value = document.getElementById('hidNomL').value;
        }

        if (vari == 'EMI') {
            document.getElementById('<%=txtCalificacionEmisor.ClientID %>').value = document.getElementById('hidCodL').value;
                ////document.getElementById('<=TextBox1.ClientID %>').value = document.getElementById('hidNomL').value;
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="RML" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label19" runat="server" Text="Secuencial:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblSecuencia" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:Label ID="lblSecuenciaAUX" Visible="false" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Catálogo Cuentas:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodCatalogoCta" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlCatalogoCuentas" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCatalogoCuentas_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="RUC Ins.Finan:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodRucInfFinan" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlRUCInsFinanciera" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlRUCInsFinanciera_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label16" runat="server" Text="Fecha Emi.Ingresa:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaEmiIngresar" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaEmiIngresar" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaEmiIngresar_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaEmiIngresar" />
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label17" runat="server" Text="Fecha Venci.Ingresa:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaVenIngre" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaVenIngre" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaVenIngre_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVenIngre" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label20" runat="server" Text="Calificación Emi.:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtCalificacionEmisor" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-3">
                            <asp:Button ID="btnCaliEmisor" runat="server" Text="..." OnClick="btnCaliEmisor_Click" />

                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label21" runat="server" Text="Calificadora Cred. Emi:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodCalificadoraEmisor" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlCalificadoraEmisor" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCalificadoraEmisor_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>


                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Calificación Custodio:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtCodigoCalificacion" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-3">
                            <asp:Button ID="btnBuscaCalificacion" runat="server" Text="..." OnClick="btnBuscaCalificacion_Click" />
                            <input id="hidCodL" type="hidden" />
                            <input id="hidNomL" type="hidden" />
                        </div>
                    </div>


                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label18" runat="server" Text="ID-Custodio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtIDCustodio" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Calificadora Cred. Custodio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoCaliCred" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlCalificacionCred" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCalificacionCred_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Tipo ID Instrumento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoTipIDInstrumento" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoIDInstrumento" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoIDInstrumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Instrumento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoInstrumento" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlInstrumento" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlInstrumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="ID Instrumento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtIndentificacionIntrumento" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Países:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoPaises" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlPaises" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlPaises_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Monedas:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoMonedas" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlMonedas" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlMonedas_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Tasa Int.Cupon:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtTasaInteresCupon" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Periodo Pago:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtPeriodoPago" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Estado Instrumento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoEstInstrumento" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlEstadoInstrumento" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlEstadoInstrumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Tipo Emisión:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoTipoEmision" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoEmision" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoEmision_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Nuevo Emisor:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoNuevoEmisor" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlNuevoEmisor" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlNuevoEmisor_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>

                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="700px">
                        <asp:GridView ID="grdRML" CssClass="table" Width="100%" EmptyDataText="No existen datos..." OnRowCommand="grdRML_RowCommand"
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server">
                            <Columns>
                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-Width="100px">
                                    <ItemStyle Width="100px" CssClass="txt-medium" />
                                </asp:ButtonField>
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-Width="100px">
                                    <ItemStyle Width="100px" CssClass="txt-medium" ForeColor="#990000" />
                                </asp:ButtonField>

                                <asp:TemplateField HeaderText="Secuencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSecuenciaGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SECUENCIA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ID Emisor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIDEmisorGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "IDENTIFICACION_EMISOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificación Cred. Emi.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCaliCredEmisorGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALIFICACION_CRED_EMISOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificadora Cred. Emi.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalificadoraCredEmisorGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALIFICADORA_CRED_EMISOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ID Custodio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIDCustodioGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "IDENTIFICACION_CUSTODIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificación Cred. Custodio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalificacionCredCustodioGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALIFICACION_CRED_CUSTODIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificadora Cred. Custodio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalificadoraCredCustodioGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALIFICADORA_CRED_CUSTODIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Indent.Intrumento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdentInstrumentoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "IDENTIFICACION_INSTRUMENTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo ID Instrumento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoIDInstrumentoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_IDENTIFICADOR_INSTRUMENTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Instrumento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInstrumentoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INSTRUMENTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Emisión">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaEmisionGRDRML" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_EMISION")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vencimiento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaVencimientoGRDRML" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VENCIMIENTO")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificación Cred.Emisión">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalificacionCredEmisionGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALIFICACION_CRED_EMISION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calificadora Cred.Emisión">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalificadoraCredEmisionGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CALIFICADORA_CRED_EMISION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="País">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPaisGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PAIS_EMISION_DEPOSITARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Moneda">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMonedaGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MONEDA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cotización">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCotizacionGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COTIZACION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tasa Int.Cupon">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTasaInteresCuponGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA_INTERES_CUPON")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Periodo Pago">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPeriodoPagoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODO_PAGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Precio Compra" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrecioCompraGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRECIO_COMPRA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Precio Mercado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrecioMercadoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRECIO_MERCADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Saldo Valor Nominal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaldoValNominalGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SALDO_VALOR_NOMINAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor Mercado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorMercadoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_MERCADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor Contable" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorContableGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_CONTABLE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado Instrumento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoInstrumentoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO_INSTRUMENTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Emisión">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoEmisionGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_EMISION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="1ra Emisión Nuevo Emi.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrimEmiNuevoEmiGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIMERA_EMISION_NUEVO_EMISOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDRML" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:Button ID="Buttoncalificacion" runat="server" Text="Button" OnClick="Buttoncalificacion_Click" Style="display: none" />
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="Buttoni">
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
