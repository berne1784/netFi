<%@ Page Language="C#" Title="Bandeja Contratos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaContratos.aspx.cs" Inherits="AdministracionContratosProv_BandejaContratos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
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
            setScrollPosContratosPend();
            setScrollPosContratosCan();
            setScrollPosContratosAnu();
        }

        function saveScrollPosContratosPend() {
            try {
                document.getElementById("<%=scrollPosContratosPend.ClientID%>").value = document.getElementById("divScrollContratosPend").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosPend() {
            try {
                document.getElementById("divScrollContratosPend").scrollTop = document.getElementById("<%=scrollPosContratosPend.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/

        function saveScrollPosContratosCan() {
            try {
                document.getElementById("<%=scrollPosContratosCan.ClientID%>").value = document.getElementById("divScrollContratosCan").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosCan() {
            try {
                document.getElementById("divScrollContratosCan").scrollTop = document.getElementById("<%=scrollPosContratosCan.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/

        function saveScrollPosContratosAnu() {
            try {
                document.getElementById("<%=scrollPosContratosAnu.ClientID%>").value = document.getElementById("divScrollContratosAnu").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosAnu() {
            try {
                document.getElementById("divScrollContratosAnu").scrollTop = document.getElementById("<%=scrollPosContratosAnu.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosContratosPend" name="scrollPosContratosPend" value="0" runat="server" />
    <input type="hidden" id="scrollPosContratosCan" name="scrollPosContratosCan" value="0" runat="server" />
    <input type="hidden" id="scrollPosContratosAnu" name="scrollPosContratosAnu" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Contratos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="PENDIENTES">
                    <ContentTemplate>
                        <div id="divScrollContratosPend" onscroll="saveScrollPosContratosPend();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdContratosPendientes" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowCommand="grdContratosPendientes_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoSecuenciaGRDCONPEN" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorSecGRDCONPEN" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorSecGRDCONPEN" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionContratoGRDCONPEN" Text='<%# Eval("DESCRIPCION_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ter.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTerContratodGRDCONPEN" Text='<%# Convert.ToDateTime(Eval("FECHA_TERMINACION_CONTRATO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorTotalGRDCON" Text='<%# Eval("VALOR_TOTAL_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCONPEN" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CANCELADOS">
                    <ContentTemplate>
                        <div id="divScrollContratosCan" onscroll="saveScrollPosContratosCan();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdContratosCancelados" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoSecuenciaGRDCONCAN" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorSecGRDCONCAN" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorSecGRDCONCAN" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionContratoGRDCONCAN" Text='<%# Eval("DESCRIPCION_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ter.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTerContratodGRDCONCAN" Text='<%# Convert.ToDateTime(Eval("FECHA_TERMINACION_CONTRATO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorTotalGRDCONCAN" Text='<%# Eval("VALOR_TOTAL_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCONCAN" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DAR DE BAJA CONTRATOS">
                    <ContentTemplate>
                        <div id="divScrollContratosAnu" onscroll="saveScrollPosContratosAnu();" class="tablaFija" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdContratosBaja" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSeleccionaGRDCONBAJA" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDCONBAJA_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesGRDCONBAJA" TextMode="MultiLine" Height="50px" Enabled="false" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoSecuenciaGRDCONBAJA" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorSecGRDCONBAJA" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorSecGRDCONBAJA" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionContratoGRDCONBAJA" Text='<%# Eval("DESCRIPCION_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ter.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTerContratodGRDCONBAJA" Text='<%# Convert.ToDateTime(Eval("FECHA_TERMINACION_CONTRATO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorTotalGRDCONBAJA" Text='<%# Eval("VALOR_TOTAL_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCONBAJA" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardaBajaContratos" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardaBajaContratos_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div style="display: none">
                <asp:Label ID="lblNUMRegContratosPend" runat="server" Text="0"></asp:Label>
                <asp:Label ID="lblCodigoSecuenciaContrato" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoProveedor" runat="server"></asp:Label>
            </div>

            <asp:Panel ID="pnlActividad" runat="server" CssClass="modal">
                <div id="Div2" runat="server" class="modal-container col-9">
                    <div class="modal-header">
                        <h2>PAGOS DE CONTRATOS</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Pagos Pendientes" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel7" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 250px">
                                        <asp:GridView ID="grdPagosPendientes" runat="server" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-blue-horizon"
                                            AutoGenerateColumns="False" CssClass="table" EmptyDataText="No ha encontrado ninguna cuota pendiente...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod.Contrato">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoContratoGRDPAGPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_contrato_secuencia") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Orden">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrdenCuotaGRDPAGPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"orden_cuota") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaPagoGRDPAGPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_pago") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorPagoGRDPAGPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_pago") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Obs.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDPAGPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"observaciones") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDPAGPEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado_cuota") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtObservacionesGRDPAGPEN" TextMode="MultiLine" Height="50px" Enabled="false" runat="server"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 caja flex flex-just-center">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGuardarPagoPend" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarPagoPend_Click" />
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-just-center">
                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label3" runat="server" Text="Pagos Cancelados" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel1" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 250px">
                                        <asp:GridView ID="grdPagosCancelados" runat="server" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-blue-horizon"
                                            AutoGenerateColumns="False" CssClass="table" EmptyDataText="No ha encontrado ninguna cuota cancelada...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod.Contrato">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoContratoGRDPAGCAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_contrato_secuencia") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Orden">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrdenCuotaGRDPAGCAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"orden_cuota") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaPagoGRDPAGCAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_pago") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorPagoGRDPAGCAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_pago") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDPAGCAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"observaciones") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDPAGCAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado_cuota") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                        <div style="display: none">
                            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton1" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkLNA"
                PopupControlID="pnlActividad"
                TargetControlID="LinkButton1" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkLNA" value="Done" type="button" />
                <input id="Button5A" value="Cancel" type="button" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
