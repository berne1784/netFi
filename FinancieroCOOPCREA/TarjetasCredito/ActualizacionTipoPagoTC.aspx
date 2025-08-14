<%@ Page Title="Cambio Tipo de Pago" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ActualizacionTipoPagoTC.aspx.cs" Inherits="TarjetasCredito_ActualizacionTipoPagoTC" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery.min.js"></script>
    <script>
        function NewExpanseOkm() {
        }
        function Cancelarm() {
        }

        // INICIO - Abrir modal buscar socio
        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }
        // FIN - Abrir modal buscar socio

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <!-- INFO DE LA SESION -->
            <div class="col-10" style="display: none">
                <div>
                    <asp:Label ID="Label1" runat="server" Text="Moneda" Visible="false"></asp:Label><br />
                    <asp:TextBox ID="txtMoneda" Visible="false" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px"></asp:TextBox>
                    <asp:DropDownList ID="cmbMoneda" Visible="false" runat="server" Width="89px"
                        AutoPostBack="True" CssClass="configuracionControles">
                    </asp:DropDownList>
                </div>
            </div>


            <!-- FORMULARIO DATOS SOCIO -->
            <div class="col-10 caja" style="margin-bottom: 10px;">
                <div class="col-10 flex" style="margin-top: 5px; justify-content: center;">
                    <div>
                        <asp:Label ID="Label6" runat="server" Text="Nro.Socio"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNroSocio" runat="server" Width="90px" CssClass="configuracionControles" OnTextChanged="txtNroSocio_TextChanged" AutoPostBack="true"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Numbers"
                            runat="server" TargetControlID="txtNroSocio">
                        </asp:FilteredTextBoxExtender>

                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                            OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                        </asp:ModalPopupExtender>
                        <input id="hidCodigoSocio" type="hidden" />
                        <asp:Button ID="btnDatosSocio" runat="server" Text="Button" Style="display: none" OnClick="btnDatosSocio_Click" />
                    </div>

                    <div style="margin-left: 10px">
                        <asp:Label ID="Label7" runat="server" Text="Socio"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNombreSocio" runat="server" Width="300px" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                        <asp:Button ID="Button2" runat="server" Text="Button" Visible="False" />
                    </div>
                    <div style="margin-left: 10px">
                        <asp:Label ID="Label8" runat="server" Text="C.I."></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNorIdentificacion" runat="server" Width="100px" Enabled="False"></asp:TextBox>
                        <asp:Label ID="lblTipoPersona" runat="server" Visible="false"></asp:Label>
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
                        <asp:Label ID="lblCodigoTipoPago" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoTipoPagoAux" runat="server"></asp:Label>
                        <asp:Label ID="lblEstadoTarjeta" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <%--DATOS DEL SOCIO--%>
                <div class="col-5 caja" style="margin-top: 5px">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label3" runat="server" Text="Información Socio" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>
                    <asp:Panel ID="pnlListaSocio" ScrollBars="Vertical" Height="150px" runat="server">
                        <asp:GridView ID="grdDatosSocio" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListarSocio_RowCommand"
                            HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocioGRDSOCIO" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDSOCIO" Text='<%# Bind ("NOMBRE_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Num. ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdSocioGRDSOCIO" Text='<%# Bind ("MCLI_NUMERO_ID") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado TC">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstodTCGRDSOCIO" Text='<%# Bind ("ESTADO_TC") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo de Pago">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoPagoGRDSOCIO" Text='<%# Bind ("TIPO_PAGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="ConsultaTarjeta" Text="Seleccionar">
                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>

                <div class="col-5 caja" style="margin-top: 5px; margin-left: 2px">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label2" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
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

                                <asp:TemplateField HeaderText="Cuenta" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaGRDLSTTAR" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Saldo Disponible" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaldoDisponibleGRDLSTTAR" Text='<%# Bind ("CUEN_SALDO_DISP") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="ConsultaSaldos" Text="Seleccionar" Visible="false">
                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>

                    <asp:Panel ID="pnlDatosTipoPago" Height="150px" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; justify-content: space-evenly;">
                            <div class="col-2">
                                <asp:Label ID="Label4" CssClass="txt-medium" Font-Bold="true" runat="server" Text="TIPO DE PAGO:"></asp:Label>
                            </div>
                            <div class="col-2" id="divlblTipoPagoSocio" runat="server">
                                <asp:Label ID="lblTipoPagoTCSocio" Font-Bold="true" runat="server"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:LinkButton ID="btnCambiaTipoPago" Text="CAMBIAR TIPO DE PAGO" runat="server" OnClick="btnCambiaTipoPago_Click"></asp:LinkButton>
                            </div>
                            <div class="col-6"></div>
                        </div>

                        <div class="col-10 flex" style="margin-top: 10px; justify-content: center;">
                            <div>
                                <asp:Button ID="btnProcesar" runat="server" Text="PROCESAR" OnClick="btnProcesar_Click" style="width: 200px" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <%--ABRE EL MODAL DE BUSQUEDA SOCIO--%>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;" class="modal">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=26&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

