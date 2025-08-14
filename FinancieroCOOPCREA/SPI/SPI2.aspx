<%@ Page Language="C#" Title="Carga y Acreditación SPI2" AutoEventWireup="true" MasterPageFile="~/principal.master" EnableEventValidation="false" CodeFile="SPI2.aspx.cs" Inherits="SPI_SPI2" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCabecera();
            setScrollPosDetalle();
        }

        function saveScrollPosCabecera() {
            try {
                document.getElementById("<%=scrollPosCabecera.ClientID%>").value = document.getElementById("divScrollCabecera").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCabecera() {
            try {
                document.getElementById("divScrollCabecera").scrollTop = document.getElementById("<%=scrollPosCabecera.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //************************************

        //************************************
        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosCabecera" name="scrollPosCabecera" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center caja">
                <asp:Label ID="Label1" runat="server" Text="CARGA Y ACREDITACIÓN SPI2" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Cargar Archivo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Seleccionar Archivo: "></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:FileUpload CssClass="col-9" ID="fuplArchivo" runat="server" />
                        </div>
                        <div class="col-4 caja">
                            <asp:Button ID="btnSubirArchivo" CssClass="col-10" runat="server" Text="Subir Archivo" OnClick="btnSubirArchivo_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Descarga de Archivos" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:CheckBox ID="chkHabilitaDescarga" runat="server" AutoPostBack="True" OnCheckedChanged="chkHabilitaDescarga_CheckedChanged" CssClass="txt-small" Text="Habilitar Descarga de Archivo" />
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:GridView ID="grdSecuencia" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            OnSelectedIndexChanged="grdSecuencia_SelectedIndexChanged" EmptyDataText="No existe resgistros de SPI...">
                            <Columns>
                                <asp:TemplateField HeaderText="SECUENCIA">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSecuenciaGRDSEC" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SECUENCIA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCargaGRDSEC" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Val.Tot.Opi" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorTotalOpiGRDSEC" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"VALOR_TOTAL_OPI") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Corte" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCorteGRDSEC" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_CORTE") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>

                                <asp:CommandField SelectText="DECARGAR .ZIP" ShowSelectButton="True">
                                    <ControlStyle ForeColor="#000066" />
                                </asp:CommandField>
                            </Columns>
                            <SelectedRowStyle BackColor="#CCCC00" />
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Cabecera" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollCabecera" onscroll="saveScrollPosCabecera();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdCabecera" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdCabecera_SelectedIndexChanged">
                                <Columns>
                                    <asp:TemplateField HeaderText="Fec. Compensa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecCompensaGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FECHA_COMPENSA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Opi.Acredita">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumOpiAcredGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUM_OPI_ACREDITAR") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Val.Tot.Opi.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValTotOpiGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"VALOR_TOTAL_OPI") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Corte">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCorteGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_CORTE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodUsuarioGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Secuencia">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SECUENCIA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fec. Carga">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaCargaGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Entregado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEntregadoGRDCAB" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ENTREGADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True">
                                        <ControlStyle ForeColor="#000066" />
                                    </asp:CommandField>
                                </Columns>
                                <SelectedRowStyle BackColor="Yellow" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 caja">
                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                    <asp:Label ID="Label6" runat="server" Text="Detalle" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                </div>

                <div class="col-10" style="margin-top: 5px">
                    <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 160px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdDetalle" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            Width="100%" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="Fec.Reg.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecRegGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FECHA_REGISTRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Compro.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumComproGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_COMPROBANTE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Iden." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodIdenGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_IDENTIFICA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Moneda" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMonedaGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Val.Trans.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValTransGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"VALOR_TRANSFERIDO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Concep." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodConceptoGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuen.Corri.Recep." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCenCorriRecepGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CUENTA_CORRIENTE_RECEPTORA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Cuenta" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCuentapGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_CUENTA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Cuenta" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoCuentapGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TIPO_CUENTA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Bene.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBeneficiarioGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BENEFICIARIO_ORDENANTE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Localidad">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLocalidadGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"LOCALIDAD") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuen.Locali.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCuenLocalidadGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_CUENTA_LOCAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tip.Cuen.Localidad" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipCuenLocalidadGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TIPO_CUENTA_LOCAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Bene.Opi">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBeneficiarioOPIGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BENEFICIARIO_OPI") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Obser.Opi" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesOPIGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"OBSERVACIONES_OPI") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ced.Bene.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedBeneOPIGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CEDULA_BENEF_OPI") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Ref.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumReferenciaGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_REFERENCIA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Sec." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumSecuencialGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_SECUENCIAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fec.Compensa" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecCompensaGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FECHA_COMPENSA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuen.Corrien.Orde." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaCorrienteOrdeGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CUENTA_CORRIENTE_ORDENANTE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuarioGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sec." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSecuenciaGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SECUENCIA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fec.Carga">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecCargaGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FECHA_CARGA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Acredita">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAcreditaGRDDET" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ACREDITA1") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
            <div class="col-10 caja flex flex-just-center">
                <div class="col-3 caja">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                </div>
                <div class="col-3 caja">
                    <asp:Button ID="btnDescargarZip" runat="server" Text="Descargar" CssClass="col-10" OnClick="btnDescargarZip_Click" />
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblNumSecuencia" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblMensajeIni" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCuenta" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubirArchivo" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
