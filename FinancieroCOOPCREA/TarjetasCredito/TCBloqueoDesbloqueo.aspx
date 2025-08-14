<%@ Page Language="C#" Title="Bloqueo y Desbloqueo de Tarjetas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCBloqueoDesbloqueo.aspx.cs" Inherits="TarjetasCredito_TCBloqueoDesbloqueo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value.split("^")[0];
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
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
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <div style="display: none">
                <asp:Label ID="lblURL" runat="server"></asp:Label>
                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                <asp:Label ID="lblCedula" runat="server"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label39" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                                <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                <input id="Hiddeni" type="hidden" />
                                <asp:Label ID="Label2" runat="server"></asp:Label>
                                <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnBuscarTarjetas_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Nombre:"></asp:Label>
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
                            </div>
                        </div>

                        <asp:Panel ID="pnlListaTarjetas" ScrollBars="Vertical" Height="150px" runat="server" Style="margin-top: 5px">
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

                                    <asp:TemplateField HeaderText="Estado Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoCuentaGRDLSTTAR" Text='<%# Bind ("ESTADO_CUENTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado Plastico">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label40" runat="server" Text="Información de la tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-6 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label41" runat="server" Text="Número ID de la tarjeta:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblIDTarjeta" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label44" runat="server" Text="Saldo total a pagar:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoPagar" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label45" runat="server" Text="Saldo mínimo a pagar:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoMinimo" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label46" runat="server" Text="Estado del plástico:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblEstadoPlastico" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label6" runat="server" Text="Saldo Tot. Pagar:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoTotalPagar" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-4 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label7" runat="server" Text="Fecha tope pago:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblFechaTope" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label8" runat="server" Text="Cupo asignado:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblCupoAsignado" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label10" runat="server" Text="Saldo diferido:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSaldoDiferido" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label11" runat="server" Text="Autorizaciones:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblAutorizaciones" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label12" runat="server" Text="Cupo Disponible:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblCupoDisponible" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label3" runat="server" Text="Bloqueo y Desbloqueo de la tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Tipo Bloqueo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTipoBloqueo" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoBloqueo_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="BT">Temporal</asp:ListItem>
                                <asp:ListItem Value="BD">Definitivo</asp:ListItem>
                                <asp:ListItem Value="CT">Cancelación de Tarjeta</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div id="divTiposBloqueos" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Motivo de cancelación:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlListaBloqueo" CssClass="col-5" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservacionesBloq" Height="50px" TextMode="MultiLine" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div id="divBloqTemporal" runat="server" class="col-10" style="margin-top: 5px">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <asp:Button ID="btnBloquear" runat="server" CssClass="col-10" Text="Bloquear" Enabled="true" OnClick="btnBloquearTarjeta_Click" />
                            </div>
                            <div class="col-3 caja">
                                <asp:Button ID="btnDesbloquear" runat="server" CssClass="col-10" Text="Desbloquear" Enabled="false" OnClick="btnDesbloquearTarjeta_Click" />
                            </div>
                            <div class="col-3 caja">
                                <asp:Button ID="btnAutoBlqDesbPDF" runat="server" CssClass="col-10" Text="Documento PDF" Enabled="true" OnClick="btnAutoBlqDesbPDF_Click" />
                            </div>
                        </div>
                    </div>

                    <div id="divBloqDefinitivo" runat="server" class="col-10">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <asp:Label ID="lblAuxBloqueo" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblSecuenciaBloqueo" runat="server" Visible="false"></asp:Label>
                                <asp:Button ID="btnBloquearTarjeta" runat="server" CssClass="col-10" Text="Procesar" OnClick="btnBloquearTarjeta_Click1" />
                            </div>
                        </div>
                    </div>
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
                <asp:Label ID="lblBloqDesbloq" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnAutoBlqDesbPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
