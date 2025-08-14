<%@ Page Language="C#" AutoEventWireup="true" Title="Movimientos de Tarjetas" MasterPageFile="~/principal.master" CodeFile="TCTarjetasMovimientos.aspx.cs" Inherits="TarjetasCredito_TCTarjetasMovimientos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
        }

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
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Movimientos de Tarjetas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                            <input id="Hiddeni" type="hidden" />

                            <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click" />
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblURL" runat="server"></asp:Label>
                            <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                            <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                            <asp:Label ID="lblFechaInicial" runat="server"></asp:Label>
                            <asp:Label ID="lblFechaFinal" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Nombre: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Identificación: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblIdentificacion" runat="server"></asp:Label>
                            <asp:Label ID="lblMovimientos" runat="server" Visible="false"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label3" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>
                    <asp:Panel ID="pnlListaTarjetas" ScrollBars="Vertical" Height="150px" runat="server">
                        <asp:GridView ID="grdListaTarjetas" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaTarjetas_RowCommand"
                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                            <Columns>
                                <asp:TemplateField HeaderText="Id Tarjeta" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIDTarjetaGRDLSTTAR" Text='<%# Bind ("ID_TARJETA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Numero tarjeta real enmascaradas">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumTarRealEnmaGRDLSTTAR" Text='<%# Bind ("NUM_TARJETA_REAL_ENMASCARADA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado Plastico">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número de Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCuentaGRDLSTTAR" Text='<%# Bind ("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="movimientos" Text="Movimientos">
                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                <asp:Label ID="Label25" runat="server" Text="Cupo Tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label5" runat="server" Text="Número ID de la tarjeta:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblIDTarjeta" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label23" runat="server" Text="Cupo Asignado:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblCupoAsignado" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label26" runat="server" Text="Diferido:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoDiferido" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label27" runat="server" Text="Autorizaciones:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblAutorizaciones" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label28" runat="server" Text="Disponible:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblCupoDisponible" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-5 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px; margin-top: 10px">
                                <asp:Label ID="Label4" runat="server" Text="Información de la tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label7" runat="server" Text="Saldo Actual:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoPagar" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label8" runat="server" Text="Saldo mínimo a pagar:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoMinimo" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label21" runat="server" Text="SALDO TOTAL:" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoTotal" runat="server" Font-Bold="true"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label24" runat="server" Text="Fecha Tope Pago:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblFechaTopePago" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label6" runat="server" Text="Estado del plástico:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblEstadoPlastico" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="MOVIMIENTOS">
                            <ContentTemplate>
                                <asp:Panel ID="PnlFechaBusqueda" runat="server" >
                                    <div class="col-4">
                                    <asp:Label ID="lblMes" runat="server" Text="Mes:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:DropDownList ID="ddlMesBusqueda" runat="server" AutoPostBack="true" Style="width: 412px;" CssClass="chzn-select input"
                                        OnSelectedIndexChanged="ddlMesBusqueda_SelectedIndexChanged">
                                    </asp:DropDownList>          
                                </div>
                                </asp:Panel>
                                <asp:Panel ID="Panel1" runat="server" Height="500px" CssClass="tablaFija" ScrollBars="Vertical">
                                    <asp:GridView ID="grdMovimientos" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDMOVI" Text='<%# Bind ("FECHA_TRANSA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C/D">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoTrxGRDMOVI" Text='<%# Bind ("TIPO_TRX_CONTA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripcion Trx.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionTrxGRDMOVI" Text='<%# Bind ("DESCRIPCION_TRX") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorTrxGRDMOVI" Text='<%# Bind ("VALOR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Lote" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorTrxGRDMOVI" Text='<%# Bind ("LOTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Secuencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecuecianGRDMOVI" Text='<%# Bind ("SECUENCIA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="REGISTRO DE AUTORIZACIONES">
                            <ContentTemplate>
                                <asp:Panel ID="Panel2" ScrollBars="Vertical" CssClass="tablaFija" Height="500px" runat="server">
                                    <asp:GridView ID="grdMoviAutorizaciones" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDMOVAUT" Text='<%# Bind ("fecha") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tarjeta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroTarjetaGRDMOVAUT" Text='<%# Bind ("id_numero_tarjeta") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Número Autorización">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroAutorizacionGRDMOVAUT" Text='<%# Bind ("numero_autorizacion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDMOVAUT" Text='<%# Convert.ToDecimal(Eval ("valor")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDMOVAUT" Text='<%# Bind ("codigo_usuario") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioGRDMOVAUT" Text='<%# Bind ("nombre_usuario") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDMOVAUT" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSucursalGRDMOVAUT" Text='<%# Bind ("nombre_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoEstadoGRDMOVAUT" Text='<%# Bind ("estado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionEstadoGRDMOVAUT" Text='<%# Bind ("descripcion_estado") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDMOVAUT" Text='<%# Bind ("observaciones_modifica") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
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
    </asp:UpdatePanel>
</asp:Content>
