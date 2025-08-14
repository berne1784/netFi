<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupBusquedaContratos.aspx.cs" Inherits="AdministracionContratosProv_PopupBusquedaContratos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"></uc1:OKMessageBox>
            <div class="modal-container col-7">
                <div id="PopupHeader" class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>BUSQUEDA DE CONTRATOS</h2>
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
                                <asp:ListItem Value="T" Selected="True">Todos</asp:ListItem>
                                <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                <asp:ListItem Value="PROV">Por Proveedor</asp:ListItem>
                                <asp:ListItem Value="CON">Por Tipo Contrato</asp:ListItem>
                                <asp:ListItem Value="DEP">Por Departamento</asp:ListItem>
                                <%--<asp:ListItem Value="FCON">Por Fecha de Contrato</asp:ListItem>
                                <asp:ListItem Value="FTER">Por Fecha de Terminación</asp:ListItem>--%>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Código"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2">
                            <br />
                            <asp:Panel ID="pnlProveedor" runat="server">
                                <asp:Label ID="Label2" runat="server" Text="Proveedor: "></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-6"></asp:TextBox>
                                <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="PanelProv" TargetControlID="btnBuscarProveedor">
                                </asp:ModalPopupExtender>
                                <input id="hidCodigoProv" type="hidden" />
                            </asp:Panel>
                            <asp:Label ID="lblProveedor" runat="server" Font-Bold="True" Font-Size="8pt" ForeColor="#000066"></asp:Label>
                        </div>

                        <div class="col-1">
                            <br />
                            <asp:DropDownList ID="ddlContratoDepartemento" CssClass="col-10" AutoPostBack="true" OnSelectedIndexChanged="ddlContratoDepartemento_SelectedIndexChanged" runat="server"></asp:DropDownList>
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

                        <div class="col-1 caja">
                            <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" Text="Buscar" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" Height="300px" CssClass="tablaFija" ScrollBars="Vertical">
                            <asp:GridView ID="grdContratos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowCommand="grdContratos_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoSecGRDCON" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorSecGRDCON" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorSecGRDCON" Text='<%# Eval("nombre_proveedor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoTipoContratoGRDCON" Text='<%# Eval("CODIGO_TIPO_CONTRATO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripcionTipoContratoGRDCON" Text='<%# Eval("DESCRIPCION_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proceso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoDepartamentoGRDCON" Text='<%# Eval("DEP_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripcionDepartamentoGRDCON" Text='<%# Eval("nombre_departamento") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaContratoGRDCON" Text='<%# Convert.ToDateTime(Eval("FECHA_CONTRATO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Periodicidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPeriodicidadGRDCON" Text='<%# Eval("PERIODICIDAD_PAGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripcionPeriodicidadGRDCON" Text='<%# Eval("descripcion_periodicidad") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ter.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTerContratodGRDCON" Text='<%# Convert.ToDateTime(Eval("FECHA_TERMINACION_CONTRATO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Forma Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFormaPagoGRDCON" Text='<%# Eval("FORMA_PAGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Ant.Contra.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorAntContratoGRDCON" Text='<%# Eval("VALOR_ANTICIPO_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorTotalGRDCON" Text='<%# Eval("VALOR_TOTAL_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="PanelProv" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../Compras/ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
