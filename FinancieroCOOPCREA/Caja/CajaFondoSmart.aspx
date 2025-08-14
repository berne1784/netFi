<%@ Page Language="C#" AutoEventWireup="true" Title="Fondo Smart" MasterPageFile="~/principal.master" CodeFile="CajaFondoSmart.aspx.cs" Inherits="Caja_CajaFondoSmart" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }

        function cargardatos() {
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }

        function ConsultaPatametros() {
            var sPlazo = document.getElementById('<%=txtPlazo.ClientID %>').value;
            var sMonto = document.getElementById('<%=txtMonto.ClientID %>').value;

            if (sPlazo.length != 0 && sMonto.length != 0) {
                __doPostBack("<%= btnConsutaParametros.UniqueID %>", "");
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
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Fondo Smart" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Ahorro Número:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNumeroAhorroSmart" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label26" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                            <input id="Hiddeni" type="hidden" />
                            <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                            <asp:Button ID="btnDatosSocio" runat="server" Text="Button" style="display:none" OnClick="btnDatosSocio_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Cédula\RUC:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedulaRUC" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNumeroCuentaAhorroVista" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top:5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="100px" Width="100%">
                            <asp:GridView ID="grdCuentasSocio" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No existen datos..." OnRowCommand="grdCuentasSocio_RowCommand"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaGRDSOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreCuentaGRDSOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_nombre")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Beneficiario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreBeneficiarioGRDSOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_nombre_bene")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SALDO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoGRDSOC" Font-Bold="true" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "saldo")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-Width="100px">
                                    <ItemStyle Width="100px" CssClass="txt-medium" />
                                </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Plazo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtPlazo" OnBlur="ConsultaPatametros();" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtPlazo_FilteredTextBoxExtender1" runat="server"
                                FilterType="Custom, Numbers" ValidChars="." TargetControlID="txtPlazo">
                            </asp:FilteredTextBoxExtender>
                            <asp:Label ID="Label3" runat="server" Text="meses"></asp:Label>
                            <asp:Button ID="btnConsutaParametros" OnClick="btnConsutaParametros_Click" runat="server" Text="Button" Style="display: none" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Monto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMonto" OnBlur="ConsultaPatametros();" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                FilterType="Custom, Numbers" ValidChars="." TargetControlID="txtMonto">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Tasa Interes:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblTasaInteres" runat="server"></asp:Label>
                            <asp:Label ID="Label6" runat="server" Text="%"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Fecha Vencimiento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblFechaVencimiento" Visible="false" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                            <asp:Label ID="lblFechaVencimientoDescrip" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="bnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="bnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                        </div>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblCodigoProducto" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="300px" Width="100%">
                        <asp:GridView ID="grdContratos" AutoGenerateColumns="false" CssClass="table" Width="100%" 
                            EmptyDataText="No existen datos..." OnRowCommand="grdContratos_RowCommand"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Secuencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSecuenciaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_secuencia")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_numero_cuenta_av")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Plazo Meses">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPazoMesesGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "plazo_meses")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "monto_apertura")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vencimiento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaVencimientoGRDCON" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_vencimiento")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "estado")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-Width="100px">
                                    <ItemStyle Width="100px" CssClass="txt-medium" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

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
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
