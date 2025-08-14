<%@ Page Language="C#" Title="Modificación Tabla de Amortización" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ModificarTablaAmortizacion.aspx.cs" Inherits="Credito_ModificarTablaAmortizacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= txtNumeroCuenta.UniqueID %>", "");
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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCreditos();
            setScrollPosTabla();
        }

        function saveScrollPosCreditos() {
            try {
                document.getElementById("<%=scrollPosCreditos.ClientID%>").value = document.getElementById("divScrollCreditos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCreditos() {
            try {
                document.getElementById("divScrollCreditos").scrollTop =
                   document.getElementById("<%=scrollPosCreditos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //***************************************

        //***************************************
        function saveScrollPosTabla() {
            try {
                document.getElementById("<%=scrollPosTabla.ClientID%>").value = document.getElementById("divScrollTabla").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTabla() {
            try {
                document.getElementById("divScrollTabla").scrollTop =
                   document.getElementById("<%=scrollPosTabla.ClientID%>").value;
            }
            catch (ex1) { };
        }


    </script>
    <input type="hidden" id="scrollPosCreditos" name="scrollPosCreditos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTabla" name="scrollPosTabla" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap flex-align-items-center">
                <div class="col-1">
                    <asp:Label ID="Label2" runat="server" Text="Socio:"></asp:Label>
                </div>
                <div class="col-4">
                    <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCliente_TextChanged"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                        runat="server" TargetControlID="txtNumeroCuenta">
                    </asp:FilteredTextBoxExtender>
                    <asp:TextBox ID="txtCliente" runat="server" CssClass="col-7" ForeColor="#0000CC"></asp:TextBox>

                    <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                    <asp:ModalPopupExtender ID="btnBuscaSocio_ModalPopupExtender"
                        runat="server"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel"
                        OkControlID="btnOkay"
                        TargetControlID="btnBuscaSocio"
                        PopupControlID="Panel1"
                        Drag="true"
                        OnCancelScript="Cancelar();"
                        OnOkScript="NewExpanseOkay();">
                    </asp:ModalPopupExtender>

                    <input id="Hidden1" type="hidden" />
                </div>
                <div class="col-1">
                    <asp:Label ID="Label3" runat="server" Text="ID/RUC:"></asp:Label>
                </div>
                <div class="col-2">
                    <asp:TextBox ID="txtId" runat="server" CssClass="col-10" ForeColor="#0000CC"></asp:TextBox>
                </div>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScrollCreditos" class="tablaFija" onscroll="saveScrollPosCreditos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                    <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" CssClass="table"
                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdCreditos_RowCommand" Width="100%">
                        <Columns>
                            <asp:TemplateField HeaderText="Tip.Soc">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoTipoCliGRDCRED" Text='<%# Bind ("CODIGO_TIPO_CLI") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripTipoSocioCliGRDCRED" Text='<%# Bind ("DESCRIPCION_TIPO_SOCIO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Prod">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodProductoGRDCRED" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Prod">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripProductoGRDCRED" Text='<%# Bind ("DESCRIPCION_PRODUCTO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Moned">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoMonedaGRDCRED" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Moneda">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripMonedaGRDCRED" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Num.Cred">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCreditoGRDCRED" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cant.Sol">
                                <ItemTemplate>
                                    <asp:Label ID="lblCantidadSolicitadoGRDCRED" Text='<%# Bind ("CANT_SOLI") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaCreditoGRDCRED" Text='<%# Bind ("FECHA_CREDITO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cuenta#">
                                <ItemTemplate>
                                    <asp:Label ID="lblCuentaNumeroGRDCRED" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblNotificacionesGRDCRED" Text='<%# Eval ("NOTIFICACIONES") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Notif">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtNotificacionesGRDCRED" Width="70px" CssClass="EstiloCajasNumeros" Text='<%# Eval ("NOTIFICACIONES") %>' runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNotificacionesGRDCRED_FilteredTextBoxExtender" runat="server" TargetControlID="txtNotificacionesGRDCRED" FilterType="Custom, Numbers" ValidChars=".">
                                    </asp:FilteredTextBoxExtender>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCostoJudicialGRDCRED" Text='<%# Eval ("COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="C. Judi">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtCostoJudicialGRDCRED" CssClass="EstiloCajasNumeros" Width="70px" Text='<%# Eval ("COSTO_JUDICIAL") %>' runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtCostoJudicialGRDCRED_FilteredTextBoxExtender" runat="server" TargetControlID="txtCostoJudicialGRDCRED" FilterType="Custom, Numbers" ValidChars=".">
                                    </asp:FilteredTextBoxExtender>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Gestion Cobro">
                                <ItemTemplate>
                                    <asp:Label ID="lblGestionCobroGRDCRED" Text='<%# Bind ("GESTION_COBRO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Est.Cred">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstadoCreditoGRDCRED" Text='<%# Bind ("ESTADO_CRED") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10">
                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                    <asp:Label ID="Label1" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="TABLA DE AMORTIZACIÓN CALCULADA"></asp:Label>
                </div>

                <div class="col-10">
                    <div id="divScrollTabla" class="tablaFija" onscroll="saveScrollPosTabla();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                        <asp:GridView ID="grdAmortaC" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="N°" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrdenCalGRDTABCAL" Text='<%# Eval ("ORDENCAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Final" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaFinalGRDTABCAL" Text=' <%# Convert.ToDateTime(Eval ("FECFINCAL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Saldo" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaldoCalGRDTABCAL" Text='<%# Eval ("SALDOCAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Capital" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCapitalCalGRDTABCAL" Text='<%# Eval ("CAPITALCAL")%>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Días" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiasGRDTABCAL" Text='<%# Eval ("DIASINTCAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Interés" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtInteresGRDTABCAL" CssClass="EstiloCajasNumeros" Width="70px" Text='<%# Eval ("INTERESCAL")%>' runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtInteresGRDTABCAL_FilteredTextBoxExtender" runat="server" TargetControlID="txtInteresGRDTABCAL" FilterType="Custom, Numbers" ValidChars=".">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Días Mora" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiasMoraGRDTABCAL" Text='<%# Eval ("DIASMORACAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Mora" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMoraGRDTABCAL" CssClass="EstiloCajasNumeros" Width="70px" Text='<%# Eval ("MORACAL") %>' runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtMoraGRDTABCAL_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoraGRDTABCAL" FilterType="Custom, Numbers" ValidChars=".">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Rubros" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRubrosGRDTABCAL" Text='<%# Eval ("RUBROSCAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Gestión Cobro" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtGestionCobroGRDTABCAL" CssClass="EstiloCajasNumeros" Width="70px" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtGestionCobroGRDTABCAL_FilteredTextBoxExtender" runat="server" TargetControlID="txtGestionCobroGRDTABCAL" FilterType="Custom, Numbers" ValidChars=".">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalGRDTABCAL" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Est." ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDTABCAL" Text='<%# Eval ("ESTADOCAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-3 caja">
                    <asp:Button ID="btnActualizar" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true ; this.value='Actualizando...';" UseSubmitBehavior="false" runat="server" Text="ACTUALIZAR" OnClick="btnActualizar_Click" />
                </div>
            </div>

            <div class="col-10" style="display: none">
                <asp:Label ID="lblNumeroCredito" runat="server" Visible="false"></asp:Label>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse"
                    frameborder="0"
                    src="../ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=1&tipopersona=0"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
