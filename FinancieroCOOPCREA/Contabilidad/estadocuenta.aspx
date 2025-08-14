<%@ Page Title="Estado de Cuenta" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="estadocuenta.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCtaInicial.ClientID %>').value = window.parent.document.getElementById('hdI').value;
            CargarDatosCTAI();
        }
        function Cancelar() {
            document.getElementById('<%=txtCtaInicial.ClientID %>').value = "";
            __doPostBack("<%= cmdCTAI.UniqueID %>", "");
        }

        function NewExpanseOkay1() {
            document.getElementById('<%=txtCtaFinal.ClientID %>').value = window.parent.document.getElementById('hdF').value;
            CargarDatosCTAF();
        }
        function Cancelar1() {
            document.getElementById('<%=txtCtaFinal.ClientID %>').value = "";
            __doPostBack("<%= cmdCTAF.UniqueID %>", "");
        }

        function CargarDatosCTAI() {
            if (document.getElementById('<%=txtCtaInicial.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAI.UniqueID %>", "");
        }

        function CargarDatosCTAF() {
            if (document.getElementById('<%=txtCtaFinal.ClientID %>').value != '')
                __doPostBack("<%= cmdCTAF.UniqueID %>", "");
        }

        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob.length != 0) {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('../Contabilidad/Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
                }
                else {
                    alert("No se puede recuperar el comprobante contable: " + sNumComprob + "de la Sucursal: " + sCodigoSucursal);
                }
            }
            else {
                alert("No se puede cargar el comprobante contable de la susursal seleccionada por que no se encuentra contabilizada.");
            }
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
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Estado de Cuenta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10 caja">

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label7" runat="server" Text="Sucursal:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="cmbSucursal" runat="server" AutoPostBack="True" CssClass="col-10"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label1" runat="server" Text="Moneda:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-9"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label3" runat="server" Text="Cuenta Inicial:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCtaInicial" CssClass="col-5" runat="server" OnBlur="CargarDatosCTAI()"></asp:TextBox>
                                <asp:Button ID="btnCtaI" runat="server" Text="..." OnClick="btnCtaI_Click" />
                                <input id="hdI" type="hidden" />
                                <asp:Label ID="lblNomCuentaPlanI" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label4" runat="server" Text="Cuenta Final:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCtaFinal" runat="server" CssClass="col-5" OnBlur="CargarDatosCTAF()"></asp:TextBox>
                                <asp:Button ID="btnCtaF" runat="server" Text="..." OnClick="btnCtaF_Click" />
                                <input id="hdF" type="hidden" />
                                <asp:Label ID="lblNomCuentaPlanF" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label5" runat="server" Text="Fecha Inicial:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFechaI" runat="server" CssClass="col-5"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image11" TargetControlID="txtFechaI">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label6" runat="server" Text="Fecha Final:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFecha" runat="server" CssClass="col-5"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" TargetControlID="txtFecha">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-center caja">
                        <asp:CheckBox ID="chkConsolidado" runat="server" CssClass="txt-small" Text="Consolidado" TextAlign="Left" />
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja">
                            <asp:RadioButtonList ID="optEstado" runat="server" CssClass="col-10 txt-small" RepeatDirection="Vertical">
                                <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                <asp:ListItem Value="M">Mayorizado</asp:ListItem>
                                <asp:ListItem Value="P">Pendientes</asp:ListItem>
                                <asp:ListItem Value="I">Incompletos</asp:ListItem>
                                <asp:ListItem Value="A">Anulados</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-5 caja">
                            <div class="col-10 caja">
                                <asp:Button ID="cmdVerPantalla" runat="server" OnClick="cmdVerPantalla_Click" Text="Ver Pantalla" CssClass="col-10" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdExcel" runat="server" Text="Excel" OnClick="cmdExcel_Click" CssClass="col-10" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdPDF" runat="server" OnClick="cmdPDF_Click" Text="PDF" CssClass="col-10" />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <asp:Panel ID="pnlVer" runat="server">
                        <div class="tablaFija col-10 scroll-y" style="max-height: 450px;">
                            <asp:DataList ID="dtlEstadoCta" runat="server" DataKeyField="cue_codigo" OnItemDataBound="dtlEstadoCta_ItemDataBound" Width="100%">
                                <ItemTemplate>
                                    <div class="col-10 flex flex-wrap" style="margin-bottom: 5px; margin-top:20px">
                                        <div style="margin-right: 20px;">
                                            <b style="margin-right: 5px; color:darkblue">Cuenta:</b>
                                            <asp:Label ID="lblNumCuenta" runat="server" Font-Bold="true" CssClass="txt-medium" Text='<%# Bind("cue_codigo") %>'></asp:Label>
                                        </div>

                                        <div style="margin-right: 20px;">
                                            <b style="margin-right: 5px; color:darkblue"">Saldo A:</b>
                                            <asp:Label ID="lblSaldoAnterior" runat="server" CssClass="txt-medium" Font-Bold="true" Text='<%# Bind("saldo_anterior") %>'></asp:Label>
                                        </div>

                                        <div>
                                            <b style="margin-right: 5px;">
                                                <asp:Label ID="lblDescripcion" Font-Bold="true" CssClass="txt-medium" runat="server" Text='<%# Bind("descripcion") %>'></asp:Label></b>
                                        </div>
                                    </div>

                                    <div class="tablaFija col-10 scroll-y" style="max-height: 300px;">
                                        <asp:GridView ID="grdEstadoCta" runat="server" CssClass="col-10 table" AutoGenerateColumns="False" OnRowDataBound="grdBalance_RowDataBound" ShowFooter="True" Width="100%" OnRowCommand="grdEstadoCta_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRD" runat="server" Text='<%# Bind("com_fecha") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Comprobante">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="linkButton1" CommandName="select" runat="server" Text='<%# Eval("com_numero") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="com_beneficiario" HeaderText="Beneficiario" />
                                                <asp:BoundField DataField="com_concepto" HeaderText="Concepto" />
                                                <asp:TemplateField HeaderText="Documento">
                                                    <FooterTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text="Totales ------&gt;"></asp:Label>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCheques" runat="server" Text='<%# Bind("com_cheque") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Débito">
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblTotalDebito" runat="server"></asp:Label>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDebito" runat="server" Text='<%# Bind("debito") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterStyle HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Crédito">
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblTotalCredito" runat="server"></asp:Label>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCredito" runat="server" Text='<%# Bind("credito") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterStyle HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Saldo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSaldoGRD" runat="server" Text='<%# Bind("saldo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Est">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblComEstadoGRD" runat="server" Text='<%# Bind("com_Estado") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSucursalGRD" runat="server" Text='<%# Bind("codigo_sucursal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionSucursalGRD" runat="server" Text='<%# Bind("nombre_sucursal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# Bind("movi_observac") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                        </asp:GridView>
                                    </div>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlImprimir" runat="server">
                        <div class="col-10">
                            <iframe id="IframeImprimir" runat="server" style="height: 400px;" class="col-10"></iframe>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <asp:Button ID="cmdCTAI" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAI_Click" />
            <asp:Button ID="cmdCTAF" runat="server" Text="Button" Style="display: none;" OnClick="cmdCTAF_Click" />
            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlPlanCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlPlanCuentas" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdPDF"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

