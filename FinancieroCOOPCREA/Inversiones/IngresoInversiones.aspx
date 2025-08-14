<%@ Page Language="C#" Title="Ingreso de Inversiones" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="IngresoInversiones.aspx.cs" Inherits="Inversion_IngresoInversiones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function Cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtNumCompr.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'GAR') {
                document.getElementById('<%=txtidcalificaccion.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtdetcalificacion.ClientID %>').value = document.getElementById('hidNomL').value;
            }

            if (vari == 'EMI') {
                document.getElementById('<%=txtCalificacionEmisor.ClientID %>').value = document.getElementById('hidCodL1').value;
            }

            if (vari == 'CAL') {
                document.getElementById('<%=txtCodigoCalificacion.ClientID %>').value = document.getElementById('hidCodL1').value;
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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="700px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Ingreso de Inversiones">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label14" runat="server" Text="Fuente de Origen para la Transacción" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label2" runat="server" Text="Ins. Origen: "></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtCodInsOrigen" runat="server" CssClass="col-2"></asp:TextBox>
                                            <asp:DropDownList ID="ddlInsOrigen" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlInsOrigen_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label3" runat="server" Text="Valor: "></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:TextBox ID="txtValorInsOrigen" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnAgregar" runat="server" CssClass="col-10" Text="Agregar" OnClick="btnAgregar_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="100px">
                                            <asp:GridView ID="grdFuenteOrigen" runat="server" CssClass="table" HeaderStyle-CssClass="table tableHeader color-white bg-high-blue"
                                                Width="100%" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Código">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDFUEORIGEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGRDFUEORIGEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDFUEORIGEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>

                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 20px">
                                        <asp:Label ID="Label4" runat="server" Text="Comisiones e Impuestos" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label5" runat="server" Text="Impuestos : "></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtCodImpuesto" runat="server" CssClass="col-2"></asp:TextBox>
                                            <asp:DropDownList ID="ddlImpuestos" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlImpuestos_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label6" runat="server" Text="Valor : "></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:TextBox ID="txtValorImp" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnAgregarComiImp" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarComiImp_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="100px" CssClass="tablaFija">
                                            <asp:GridView ID="grdComiImpuestos" runat="server" CssClass="table" HeaderStyle-CssClass="table tableHeader color-white bg-high-blue"
                                                Width="100%" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Código">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDCOMIIMPUESTOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Codigo")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGRDCOMIIMPUESTOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Descripcion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDCOMIIMPUESTOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label8" runat="server" Text="Institución Destino: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtInstDest" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlInstitutoDestino" CssClass="col-7" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitutoDestino_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Cat.Inversión:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCatInst" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCatInver" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCatInver_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Tipo Instrumento: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtTipoInstrumento" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipoInst" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoInst_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Comprobante: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtComprobante" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label13" runat="server" Text="Nro: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtNumCompr" runat="server" OnTextChanged="txtNumCompr_TextChanged" AutoPostBack="True" Enabled="False" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label15" runat="server" Text="F. Emisión: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtFecEm" runat="server" CssClass="col-9"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtFecEm_CalendarExtender" runat="server" Format="dd/MM/yyyy" BehaviorID="txtFecEm_CalendarExtender" TargetControlID="txtFecEm">
                                        </asp:CalendarExtender>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label16" runat="server" Text="F. Compra: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtFechaCompra" runat="server" CssClass="col-9"></asp:TextBox>
                                        <asp:CalendarExtender ID="TxtFechaCompra_CalendarExtender" Format="dd/MM/yyyy" runat="server" BehaviorID="TxtFechaCompra_CalendarExtender" TargetControlID="TxtFechaCompra">
                                        </asp:CalendarExtender>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label17" runat="server" Text="Días Plazo: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtDiasPlazo" runat="server" AutoPostBack="True" OnTextChanged="TxtDiasPlazo_TextChanged" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label18" runat="server" Text="F. Vencimiento: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtFechaVenc" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                        <asp:CalendarExtender ID="TxtFechaVenc_CalendarExtender" Format="dd/MM/yyyy" runat="server" BehaviorID="TxtFechaVenc_CalendarExtender" TargetControlID="TxtFechaVenc">
                                        </asp:CalendarExtender>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label19" runat="server" Text="Cta. Cto. Mad.: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="TxtCtaCrrMad" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCtaCtoMad" runat="server" OnSelectedIndexChanged="ddlCtaCtoMad_SelectedIndexChanged" AutoPostBack="True" CssClass="col-7"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label20" runat="server" Text="Calif.Riesgo Normal: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="TxtCalRiesgoNormal" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCalRiesgoN" runat="server" OnSelectedIndexChanged="ddlCalRiesgoN_SelectedIndexChanged" AutoPostBack="True" CssClass="col-7"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label21" runat="server" Text="Tasa Base: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="TxtTasaBase" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTasaBase" runat="server" OnSelectedIndexChanged="ddlTasaBase_SelectedIndexChanged" AutoPostBack="True" CssClass="col-7"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label22" runat="server" Text="Tasa Interes: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtTasaInteres" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label23" runat="server" Text="Valor Nominal: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtValorDominal" runat="server" CssClass="col-9" AutoPostBack="True" OnTextChanged="TxtValorDominal_TextChanged"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label12" runat="server" Text="Base Calculo: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:DropDownList ID="ddlBaseCalculo" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlBaseCalculo_SelectedIndexChanged" AutoPostBack="True">
                                            <asp:ListItem Selected="True">360</asp:ListItem>
                                            <asp:ListItem>365</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label24" runat="server" Text="Valor Compra: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtValorCompra" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label25" runat="server" Text="Prov.Interes: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtProvInt" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label27" runat="server" Text="Fecha Calificacion: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="TxtFechaCalif" CssClass="col-9" runat="server"></asp:TextBox>
                                        <asp:CalendarExtender ID="TxtFechaCalif_CalendarExtender" Format="dd/MM/yyyy" runat="server" BehaviorID="TxtFechaCalif_CalendarExtender" TargetControlID="TxtFechaCalif">
                                        </asp:CalendarExtender>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Calificación"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtidcalificaccion" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                                        <asp:TextBox ID="txtdetcalificacion" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                                        <asp:Button ID="btnalificacion" runat="server" CssClass="botonesAbrePopUp" OnClick="btnalificacion_Click" Text="..." />
                                        <input id="hidCodL" type="hidden" />
                                        <input id="hidNomL" type="hidden" />
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label28" runat="server" Text="Calificadora Riesgo:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtidcaliriesgo" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                                        <asp:DropDownList ID="ddlcalificariesgo" runat="server" AutoPostBack="True" CssClass="col-6" Font-Bold="True" OnSelectedIndexChanged="ddlcalificariesgo_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label26" runat="server" Text="Estado Titulo: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtEstado" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlEstado" runat="server" OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged" AutoPostBack="True" CssClass="col-7">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Font-Bold="True" OnClick="btnNuevo_Click" Text="Nuevo" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGrabar" runat="server" CssClass="col-10" Font-Bold="True" Text="Grabar" OnClick="btnGrabar_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Font-Bold="True" OnClick="btnBuscar_Click" Text="Buscar" />
                                        <input id="Hiddeni" type="hidden" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="RML">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Secuencial:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblSecuencia" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        <asp:Label ID="lblSecuenciaAUX" Visible="false" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Catálogo Cuentas:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodCatalogoCta" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCatalogoCuentas" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCatalogoCuentas_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label31" runat="server" Text="RUC Ins.Finan:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodRucInfFinan" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlRUCInsFinanciera" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlRUCInsFinanciera_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label32" runat="server" Text="Fecha Emi.Ingresa:"></asp:Label>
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
                                        <asp:Label ID="Label33" runat="server" Text="Fecha Venci.Ingresa:"></asp:Label>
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
                                        <asp:Label ID="Label34" runat="server" Text="Calificación Emi.:"></asp:Label>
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
                                        <asp:Label ID="Label35" runat="server" Text="Calificadora Cred. Emi:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodCalificadoraEmisor" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCalificadoraEmisor" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCalificadoraEmisor_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label36" runat="server" Text="Calificación Custodio:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCodigoCalificacion" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-3">
                                        <asp:Button ID="btnBuscaCalificacion" runat="server" Text="..." OnClick="btnBuscaCalificacion_Click" />
                                        <input id="hidCodL1" type="hidden" />
                                        <input id="hidNomL1" type="hidden" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label37" runat="server" Text="ID-Custodio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtIDCustodio" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label38" runat="server" Text="Calificadora Cred. Custodio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoCaliCred" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCalificacionCred" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCalificacionCred_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label39" runat="server" Text="Tipo ID Instrumento:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoTipIDInstrumento" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipoIDInstrumento" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoIDInstrumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label40" runat="server" Text="Instrumento:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoInstrumento" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlInstrumento" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlInstrumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label41" runat="server" Text="ID Instrumento:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtIndentificacionIntrumento" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label42" runat="server" Text="Países:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoPaises" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlPaises" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlPaises_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label43" runat="server" Text="Monedas:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoMonedas" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlMonedas" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlMonedas_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label44" runat="server" Text="Tasa Int.Cupon:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtTasaInteresCupon" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label45" runat="server" Text="Periodo Pago:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtPeriodoPago" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label46" runat="server" Text="Estado Instrumento:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoEstInstrumento" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlEstadoInstrumento" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlEstadoInstrumento_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label47" runat="server" Text="Tipo Emisión:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoTipoEmision" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipoEmision" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoEmision_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label48" runat="server" Text="Nuevo Emisor:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoNuevoEmisor" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlNuevoEmisor" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlNuevoEmisor_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="Button2" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>

                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-6 caja">
                                <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Height="600px">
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
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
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

            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscarCalificacion"
                TargetControlID="Button1">
            </asp:ModalPopupExtender>
            <div id="pnlBuscarCalificacion" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
