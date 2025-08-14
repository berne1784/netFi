<%@ Page Language="C#" Title="Socios Recompensas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCSociosRecompensas.aspx.cs" Inherits="TarjetasCredito_TCSociosRecompensas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Socios Recompensas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                            <input id="Hiddeni" type="hidden" />
                            <asp:Label ID="Label2" runat="server"></asp:Label>
                            <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Nombre:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblURL" runat="server"></asp:Label>
                        <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                        <asp:Label ID="lblContrasena" runat="server"></asp:Label>

                        <asp:Label ID="lblIDTarjPago" runat="server"></asp:Label>
                        <asp:Label ID="lblNombTarjPago" runat="server"></asp:Label>
                        <asp:Label ID="lblValorTarjPago" runat="server"></asp:Label>
                        <asp:Label ID="lblRespuestaTarjPago" runat="server"></asp:Label>
                        <asp:Label ID="lblAuxNumeroTarjeta" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label3" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div style="display:none">
                            <asp:Label ID="lblNumeroTarjeta" runat="server"></asp:Label>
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

                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaGRDLSTTAR" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Saldo Disponible">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoDisponibleGRDLSTTAR" Text='<%# Bind ("CUEN_SALDO_DISP") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="consultar" Text="Consultar">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label25" runat="server" Text="Cupo Tarjeta" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Código Recompensa:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoRecompensa" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label28" runat="server" Text="Cupo Disponible:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCupoDisponible" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Valor Plan:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtValorPlan" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Fecha Vigencia:"></asp:Label>
                        </div>
                        <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:TextBox ID="txtFechaVigencia" runat="server" CssClass="col-2" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaVigencia" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" Visible="false" />
                            <asp:CalendarExtender ID="txtFechaVigencia_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigencia" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnImprimirPDF" runat="server" Text="Imprimir" OnClick="btnImprimirPDF_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <asp:Panel ID="Panel1" ScrollBars="Vertical" Height="150px" runat="server">
                        <asp:GridView ID="grdRecompensas" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdRecompensas_RowCommand"
                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Recompensas">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoRecompensasGRD" Text='<%# Bind ("codigo_recompensa") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRD" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRD" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Id Tarjeta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdTarejtaGRD" Text='<%# Bind ("id_numero_tarjeta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Tarjeta" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoTarjetaGRD" Text='<%# Bind ("tipo_tarjeta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor Plan">
                                    <ItemTemplate>
                                        $<asp:Label ID="lblValorPlanGRD" Text='<%# Convert.ToDecimal(Eval ("valor_plan")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vigencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaVigenciaGRD" Text='<%# Convert.ToDateTime(Eval ("fecha_vigencia")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucusalGRD" Text='<%# Eval ("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucusalGRD" Text='<%# Eval ("descripcion_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRD" Text='<%# Eval ("codigo_usuario") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuarioGRD" Text='<%# Eval ("nombre_usuario") %>' runat="server"></asp:Label>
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
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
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
            <asp:PostBackTrigger ControlID="btnImprimirPDF"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
