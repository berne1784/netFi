<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="InformeVerificacionInSitu.aspx.cs" Inherits="Credito_InformeVerificacionInSitu" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkay3() {
            document.getElementById('<%=txtNumeroCredito.ClientID %>').value = window.parent.document.getElementById('txtNumCreditoOculto').value;
            document.getElementById('<%=txtCodigoProductoAUX.ClientID %>').value = window.parent.document.getElementById('txtCodigoProdOculto').value;
            document.getElementById('<%=txtCodigoSocioAUX.ClientID %>').value = window.parent.document.getElementById('txtCodigoSocioOculto').value;
        <%--__doPostBack("<%= cmdBuscarCredito.UniqueID %>", "");--%>
        }
        function Cancelar3() {
        }

        function previewFileD1() {

            var preview = document.querySelector('#<%=ImgFotoDeudor1.ClientID %>');
            var file = document.querySelector('#<%=fuFotoDeudor1.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileD2() {

            var preview = document.querySelector('#<%=ImgFotoDeudor2.ClientID %>');
            var file = document.querySelector('#<%=fuFotoDeudor2.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileD3() {

            var preview = document.querySelector('#<%=ImgFotoDeudor3.ClientID %>');
            var file = document.querySelector('#<%=fuFotoDeudor3.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileD4() {

            var preview = document.querySelector('#<%=ImgFotoDeudor4.ClientID %>');
            var file = document.querySelector('#<%=fuFotoDeudor4.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileG1() {

            var preview = document.querySelector('#<%=ImgFotoGarante1.ClientID %>');
            var file = document.querySelector('#<%=fuFotoGarante1.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileG2() {

            var preview = document.querySelector('#<%=ImgFotoGarante2.ClientID %>');
            var file = document.querySelector('#<%=fuFotoGarante2.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileG3() {

            var preview = document.querySelector('#<%=ImgFotoGarante3.ClientID %>');
            var file = document.querySelector('#<%=fuFotoGarante3.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        function previewFileG4() {

            var preview = document.querySelector('#<%=ImgFotoGarante4.ClientID %>');
            var file = document.querySelector('#<%=fuFotoGarante4.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

    </script>
    <style type="text/css">
        .EstiloEtiquetasCab {
            font-family: 'Roboto', sans-serif;
            font-size: 15px;
        }

        .EstiloContenidoCab {
            font-family: 'Roboto', sans-serif;
            font-size: 15px;
            color: darkblue;
        }

        .EstiloEtiquetasDet {
            font-family: 'Roboto', sans-serif;
            font-size: 14px;
        }

        .EstiloContenidoDet {
            font-family: 'Roboto', sans-serif;
            font-size: 12px;
            color: #191970;
        }

        h1 {
            color: black;
        }

        .EstiloInfoSocioEti {
            font-family: 'Roboto', sans-serif;
            font-size: 11px;
        }

        .EstiloInfoSocio {
            font-family: 'Roboto', sans-serif;
            font-size: 11px;
            color: #191970;
        }

        .EstiloTotalesEtiquetas {
            font-family: 'Roboto', sans-serif;
            font-size: 14px;
        }

        .EstiloTotales {
            font-family: 'Roboto', sans-serif;
            font-size: 20px;
            color: #191970;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Nro.Crédito: "></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtNumeroCredito" runat="server" Width="60px" OnTextChanged="txtNumeroCredito_TextChanged" AutoPostBack="True"></asp:TextBox>
                                    <asp:Button ID="btnBuscarCredito" runat="server" Text="..." OnClick="btnBuscarCredito_Click" />
                                    <input id="txtNumCreditoOculto" type="hidden" />
                                    <input id="txtCodigoProdOculto" type="hidden" />
                                    <input id="txtCodigoSocioOculto" type="hidden" />
                                    <asp:TextBox ID="txtCodigoProductoAUX" runat="server" Style="display: none"></asp:TextBox>
                                    <asp:TextBox ID="txtCodigoSocioAUX" runat="server" Style="display: none"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text="USUARIO: " CssClass="EstiloEtiquetasCab"></asp:Label>
                                    <asp:Label ID="lblNombreUsuario" runat="server" CssClass="EstiloContenidoCab"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="FECHA: " CssClass="EstiloEtiquetasCab"></asp:Label>
                                    <asp:Label ID="lblFechaCredito" runat="server" CssClass="EstiloContenidoCab"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label6" runat="server" Text="HORA: " Visible="False" CssClass="EstiloEtiquetasCab"></asp:Label>
                                    <asp:Label ID="lblHoraCredito" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label8" runat="server" Text="AGENCIA: " CssClass="EstiloEtiquetasCab"></asp:Label>
                                    <asp:Label ID="lblAgencia" runat="server" CssClass="EstiloContenidoCab"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6" align="center">
                                    <table>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" CssClass="botonesGrandesFormularios" OnClick="btnNuevo_Click" />
                                            </td>
                                            <td align="center">
                                                <asp:Button ID="btnImprimirInfo" runat="server" Text="IMPRIMIR INFORME" CssClass="botonesGrandesFormularios" OnClick="btnImprimirInfo_Click" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btnDigitalizacion" runat="server" Text="Digitalización Documentos" CssClass="botonesGrandesFormularios" OnClick="btnDigitalizacion_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <div class="col-10">
                <asp:TabContainer ID="TabContainer2" Font-Size="19px" runat="server" ActiveTabIndex="0" Height="600px"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabConCred" runat="server" HeaderText="Condiciones del Crédito">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-just-s-between">
                                <div class="col-3">
                                    <fieldset class="col-10">
                                        <legend>Negociación</legend>

                                        <div class="col-10 flex flex-just-s-between">
                                            <asp:Label ID="Label3" runat="server" Text="Capital Solicitado:" CssClass="txt-medium"></asp:Label>
                                            <asp:Label ID="lblCapitalSolicitada" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-s-between">
                                            <asp:Label ID="Label10" runat="server" Text="Plazo: " CssClass="txt-medium"></asp:Label>
                                            <asp:Label ID="lblPlazo" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-s-between">
                                            <asp:Label ID="Label12" runat="server" Text="Tasa de Interés: " CssClass="txt-medium"></asp:Label>
                                            <asp:Label ID="lblTasa" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-s-between">
                                            <asp:Label ID="Label14" runat="server" Text="Cuota: " CssClass="txt-medium"></asp:Label>
                                            <asp:Label ID="lblCuota" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-just-s-between">
                                            <span class="txt-medium">Tipo Tabla:</span>
                                            <asp:Label ID="lblTipoTabla" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                        </div>
                                    </fieldset>
                                </div>

                                <fieldset class="col-3 flex flex-wrap">
                                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                                        <asp:Label ID="Label5" runat="server" Text="Clasificación: " CssClass="txt-medium"></asp:Label>
                                        <asp:Label ID="lblClasificacion" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                                        <span class="txt-medium">Origen de Recursos:</span>
                                        <asp:Label ID="lblTipoFondos" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-just-s-between flex-wrap" style="margin-bottom: 10px;">
                                        <asp:Label ID="Label9" runat="server" CssClass="txt-medium col-10" Text="Destino: "></asp:Label>
                                        <asp:Label ID="lblDestino1" runat="server" CssClass="txt-medium color-blue-horizon col-10"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                                        <asp:Label ID="Label108" runat="server" CssClass="txt-medium" Text="Observaciones del Destino: "></asp:Label>
                                        <asp:Label ID="lblObsDestino" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-just-s-between">
                                        <asp:Label ID="Label109" runat="server" Text="Sector Economico: " CssClass="txt-medium"></asp:Label>
                                        <asp:Label ID="lblSectorEconomico" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                    </div>
                                </fieldset>

                                <div class="col-3">
                                    <fieldset class="col-10">
                                        <legend>Tipo de Garantía</legend>
                                        <asp:GridView ID="grdGarantias" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No se ha encontrado ningun registro de garantia...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGRDTIPGAR" Text='<%# Eval("TIGA_CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Descripción" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDTIPGAR" Text='<%# Eval("TIGA_DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </fieldset>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabInfoDeudor" runat="server" HeaderText="Info. Deudor" CssClass="scroll-y">
                        <ContentTemplate>
                            <table width="100%">
                                <tr>
                                    <td style="width: 150px">
                                        <asp:Label ID="Label11" runat="server" Text="DEUDOR: " Font-Bold="True" Font-Size="12pt"></asp:Label>
                                    </td>
                                    <td colspan="5">
                                        <asp:Label ID="lblCodigoSocio" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                        <asp:Label ID="lblNombreDeudor" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label47" runat="server" Text="CÉDULA: " Font-Bold="True" Font-Size="12pt"></asp:Label>
                                        <asp:Label ID="lblCedulaDeudor" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label13" runat="server" Text="DIRECCIÓN DOMICILIO: " CssClass="EstiloInfoSocioEti"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label15" runat="server" CssClass="EstiloInfoSocioEti">PROVINCIA: </asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblNombreProvincia" runat="server" CssClass="EstiloInfoSocio"></asp:Label>
                                    </td>
                                    <td>

                                        <asp:Label ID="Label16" runat="server" Text="CANTÓN: " CssClass="EstiloInfoSocioEti"></asp:Label>

                                    </td>
                                    <td>

                                        <asp:Label ID="lblNombreCanton" runat="server" CssClass="EstiloInfoSocio"></asp:Label>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label17" runat="server" Text="CALLE Nro.: " CssClass="EstiloInfoSocioEti"></asp:Label>

                                    </td>
                                    <td>

                                        <asp:Label ID="lblNombreCalle" runat="server" CssClass="EstiloInfoSocio"></asp:Label>

                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label18" runat="server" Text="CALLE PRINCIPAL: " CssClass="EstiloInfoSocioEti"></asp:Label>
                                    </td>
                                    <td colspan="6">
                                        <asp:Label ID="lblNomCallePrincipal" runat="server" CssClass="EstiloInfoSocio"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label19" runat="server" Text="CALLE SECUNDARIA:" CssClass="EstiloInfoSocioEti"></asp:Label>
                                    </td>
                                    <td colspan="6">
                                        <asp:Label ID="lblNomCalleSecundaria" runat="server" CssClass="EstiloInfoSocio"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label20" runat="server" Text="VIVIENDA: " CssClass="EstiloInfoSocioEti"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblNomtipoVivienda" runat="server" CssClass="EstiloInfoSocio"></asp:Label>
                                    </td>
                                    <td colspan="4"></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label22" runat="server" Text="OBSERVACIONES Y REFERENCIAS DEL DOMICILIO: " CssClass="EstiloInfoSocioEti"></asp:Label>
                                    </td>
                                    <td colspan="6">
                                        <asp:Label ID="lblRefObsDomicilio" runat="server" CssClass="EstiloInfoSocio"></asp:Label>
                                    </td>
                                </tr>
                            </table>

                            <br />
                            <div class="col-10" style="margin-bottom: 15px;">
                                <h2 class="col-10 txt-align-center bg-blue-horizon">SITUACIÓN FINACIERA ECONOMICA</h2>
                            </div>
                            <br />

                            <div class="col-10 flex flex-just-s-between">
                                <fieldset style="width: 23%;">
                                    <legend>ACTIVOS</legend>

                                    <asp:Panel ID="Panel6" runat="server" style="max-height: 160px;" class="scroll-y">
                                        <asp:GridView ID="grdActivos" runat="server" CssClass="table col-10" AutoGenerateColumns="False" EmptyDataText="No existe ningun registro de Activos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGRDACTIVOS" Text='<%# Eval("CUE_CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDACTIVOS" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDACTIVOS" Text='<%# Convert.ToDecimal(Eval("VALOR")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                            
                                    <br />
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <asp:Label ID="Label28" runat="server" Text="TOTAL ACTIVOS:" CssClass="color-blue-horizon txt-medium" Font-Bold="True"></asp:Label>
                                        <asp:Label ID="lblTotalActivosDeudor" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="True"></asp:Label>
                                    </div>
                                </fieldset>

                                <fieldset style="width: 23%;">
                                    <legend>PASIVOS</legend>

                                    <asp:Panel ID="Panel7" runat="server" style="max-height: 160px;" class="scroll-y">
                                        <asp:GridView ID="grdPasivos" runat="server" CssClass="table col-10" AutoGenerateColumns="False" EmptyDataText="No existe ningun registro de Pasivos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGRDPASIVOS" Text='<%# Eval("CUE_CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDPASIVOS" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDPASIVOS" Text='<%# Convert.ToDecimal(Eval("VALOR")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>

                                    <br />
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <asp:Label ID="Label30" runat="server" Text="TOTAL PASIVOS:" CssClass="color-blue-horizon txt-medium" Font-Bold="True"></asp:Label>
                                        <asp:Label ID="lblTotalPasivosDeudor" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="True"></asp:Label>
                                    </div>

                                    <br />
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <asp:Label ID="Label31" runat="server" Text="PATRIMONIO:" CssClass="color-blue-horizon txt-medium" Font-Bold="True"></asp:Label>
                                        <asp:Label ID="lblPatrimonioDeudor" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="True"></asp:Label>
                                    </div>
                                </fieldset>

                                <fieldset style="width: 23%;">
                                    <legend>INGRESOS</legend>

                                    <asp:Panel ID="Panel8" runat="server" style="max-height: 160px;" class="scroll-y">
                                        <asp:GridView ID="grdIngresos" runat="server" CssClass="table col-10" AutoGenerateColumns="False"  EmptyDataText="No existe ningun registro de Ingresos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGRDINGRE" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDPINGRE" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDINGRE" Text='<%# Convert.ToDecimal(Eval("VALOR_INGRESO")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>

                                    <br />
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <asp:Label ID="Label32" runat="server" Text="TOTAL INGRESOS:" CssClass="color-blue-horizon txt-medium" Font-Bold="True"></asp:Label>
                                        <asp:Label ID="lblTotalIngresosDeudor" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="True"></asp:Label>
                                    </div>
                                </fieldset>

                                <fieldset style="width: 23%;">
                                    <legend>EGRESOS</legend>

                                    <asp:Panel ID="Panel9" runat="server" style="max-height: 160px;" class="scroll-y">
                                        <asp:GridView ID="grdEgresos" runat="server" CssClass="table col-10" AutoGenerateColumns="False"  EmptyDataText="No existe ningun registro de Egresos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGRDEGRE" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDPEGRE" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor" HeaderStyle-Font-Bold="true" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDEGRE" Text='<%# Convert.ToDecimal(Eval("VALOR_EGRESO")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>

                                    <br />
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <asp:Label ID="Label29" runat="server" Text="TOTAL EGRESOS:" CssClass="color-blue-horizon txt-medium" Font-Bold="True"></asp:Label>
                                        <asp:Label ID="lblTotalEgresosDeudor" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="True"></asp:Label>
                                    </div>

                                    <br />
                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <asp:Label ID="Label33" runat="server" Text="TOTAL INGRESOS - EGRESOS:" CssClass="color-blue-horizon txt-medium" Font-Bold="True"></asp:Label>
                                        <asp:Label ID="lblTotalIngreMenosEgresos" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="True"></asp:Label>
                                    </div>
                                </fieldset>
                            </div>

                            <br />

                            <div class="col-10 flex flex-wrap flex-just-center">
                                <h3 class="col-10 txt-align-center">Observaciones y Motivos para Otorgar el Crédito</h3>
                                <div style="display: block; width: 100%; height: 22px;"></div>
                                <div class="col-10 flex flex-just-center flex-align-items-center" style="max-width: 600px;">
                                    <asp:TextBox ID="txtObsMotivoOtorCred" runat="server" style="max-height: 100px; max-width: 90%;" TextMode="MultiLine" class="col-9"></asp:TextBox>
                                    <asp:Button ID="btnGuardarObsInSitu" style="margin-left: 15px; display: block;" CssClass="btn bg-boy-zone" runat="server" Text="Guardar"  OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="False" OnClick="btnGuardarObsInSitu_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Info. Documentos">
                        <ContentTemplate>
                            <asp:Panel ID="Panel10" runat="server" style="max-height: 450px;" class="scroll-y">
                                <asp:GridView ID="grdDocumentos" Width="100%" runat="server" Font-Size="11px" AutoGenerateColumns="False" style="border-collapse: inherit;"
                                    CssClass="table" EmptyDataText="No hay registros.." AllowSorting="True">
                                    <Columns>
                                        <asp:TemplateField HeaderText="CHK" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Image ID="ImgGRD" Width="20px" runat="server" ImageUrl="~/icon/visto.png" Visible='<%# DataBinder.Eval(Container.DataItem, "EXISTE_CARGA").ToString() != "0"   ? true : false %> ' />
                                            </ItemTemplate>
                                            <HeaderStyle Width="20px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ORD." HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrdenGRDDOC" Text='<%# Eval("ORDEN") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Opción" Visible="False" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodOpcionGRDDOC" Text='<%# Eval("PROCESO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.SubOpción" Visible="False" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSubOpcionGRDDOC" Text='<%# Eval("SUB_PROCESO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Grupo" Visible="False" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoGRDDOC" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción Grupo" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDDOC" Text='<%# Eval("DESCRIPCION_GRUPO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Des.SubGrupo" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionSubGrupoGRDDOC" Text='<%# Eval("DESCRIPCION_SUBPROCESO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Documento" Visible="False" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoDocumentoGRDDOC" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción Docu." HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionDocumentoGRDDOC" Text='<%# Eval("DESCRIPCION_DOCUMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Validez" HeaderStyle-CssClass="table-header bg-high-blue color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasValidezGRDDOC" Text='<%# Eval("DIAS_VALIDEZ_DOCU") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabAnexoInfoDeudor" runat="server" HeaderText="Imagenes del Deudor">
                        <ContentTemplate>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <div id="divImagenesDeudor" style="height: 500px; overflow: auto;">
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label51" runat="server" Font-Bold="True" Font-Size="12pt" Text="DEUDOR: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblNombreDeudorImagen" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" align="center">
                                                    <asp:Button ID="btnGuardar" runat="server" Text="GUARDAR" CssClass="botonesFormularios" OnClick="btnGuardar_Click" Width="100px" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" />
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td valign="top" align="center">
                                                    <table border="1px">
                                                        <tr>
                                                            <td>
                                                                <asp:FileUpload ID="fuFotoDeudor1" onchange="previewFileD1(this)" runat="server" />
                                                            </td>
                                                            <td>
                                                                <asp:FileUpload ID="fuFotoDeudor2" onchange="previewFileD2(this)" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" style="height: 200px; width: 350px">
                                                                <asp:Image ID="ImgFotoDeudor1" runat="server" Width="350px" Height="200px" />
                                                            </td>
                                                            <td align="center" style="height: 200px; width: 250px">
                                                                <asp:Image ID="ImgFotoDeudor2" runat="server" Width="350px" Height="200px" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">

                                                                <asp:TextBox ID="txtObsImgDeudor1" runat="server" Height="70px" TextMode="MultiLine" Width="350px"></asp:TextBox>
                                                                <asp:Button ID="btnEliminaIMG1" runat="server" Text="ELIMINAR" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" OnClick="btnEliminaIMG1_Click" />
                                                            </td>
                                                            <td align="center">

                                                                <asp:TextBox ID="txtObsImgDeudor2" runat="server" Height="70px" TextMode="MultiLine" Width="350px"></asp:TextBox>
                                                                <asp:Button ID="btnEliminaIMG2" runat="server" Text="ELIMINAR" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" OnClick="btnEliminaIMG2_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:FileUpload ID="fuFotoDeudor3" onchange="previewFileD3(this)" runat="server" />
                                                            </td>
                                                            <td>
                                                                <asp:FileUpload ID="fuFotoDeudor4" onchange="previewFileD4(this)" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" style="height: 200px; width: 250px">
                                                                <asp:Image ID="ImgFotoDeudor3" runat="server" Width="350px" Height="200px" />
                                                            </td>
                                                            <td align="center" style="height: 200px; width: 250px">
                                                                <asp:Image ID="ImgFotoDeudor4" runat="server" Width="350px" Height="200px" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <asp:TextBox ID="txtObsImgDeudor3" Width="350px" Height="70px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                                <asp:Button ID="btnEliminaIMG3" runat="server" Text="ELIMINAR" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" OnClick="btnEliminaIMG3_Click" />
                                                            </td>
                                                            <td align="center">
                                                                <asp:TextBox ID="txtObsImgDeudor4" Width="350px" Height="70px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                                <asp:Button ID="btnEliminaIMG4" runat="server" Text="ELIMINAR" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" OnClick="btnEliminaIMG4_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnGuardar" />
                                </Triggers>
                            </asp:UpdatePanel>

                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabInfoGar" runat="server" HeaderText="Info. Garante" CssClass="col-10">
                        <ContentTemplate>
                            <div class="col-10" style="margin-bottom: 20px;">
                                <asp:Panel ID="Panel1" runat="server" style="max-height: 100px;" CssClass="scroll-y">
                                    <asp:GridView ID="grdGarantesInfo" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdGarantesInfo_RowCommand" EmptyDataText="No se ha encontrado ningun registro de garante...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGarGRDGAR" Text='<%# Eval("CODIGO_SOCIO_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Formalización">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumFormalizacionGRDGAR" Text='<%# Eval("NUM_FORMALIZA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ID Garante">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdGaranteGRDGAR" Text='<%# Eval("NUMERO_ID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Garante">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreGaranteGRDGAR" Text='<%# Eval("NOMBRE_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Est.Civil.Cod">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoCivCodGaranteGRDGAR" Text='<%# Eval("ESTADO_CIVIL_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado Civil">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoCivGaranteGRDGAR" Text='<%# Eval("NOMBRE_ESTADO_CIVIL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Firma Cony.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoCivGaranteConyGRDGAR" Text='<%# Eval("FIRMA_CONY_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Ape.Cony.Gar">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblApellidoConyGaranteGRDGAR" Text='<%# Eval("APELLIDOS_CONY_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom.Cony.Gar">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreConyGaranteGRDGAR" Text='<%# Eval("NOMBRES_CONY_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ID Cony.Gar." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdConyGaranteGRDGAR" Text='<%# Eval("CEDULA_CONY_GARANTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tot.Activos" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalActivosGRDGAR" Text='<%# Eval("TOTAL_ACTIVOS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tot.Pasivos" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPasivosGRDGAR" Text='<%# Eval("TOTAL_PASIVOS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Patrimonio" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPatrimonioGRDGAR" Text='<%# Eval("PATRIMONIO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tot.Ingresos" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalIngresosGRDGAR" Text='<%# Eval("TOTAL_INGRESOS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tot.Egresos" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalEgresosGRDGAR" Text='<%# Eval("TOTAL_EGRESOS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Ingre. - Egre." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIngreMenosEgresosGRDGAR" Text='<%# Eval("ING_MENOS_EGR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="informacion" Text="Info.Garante">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>

                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Height="450px"
                                Width="100%" CssClass="tabs col-10 flex flex-wrap">
                                <asp:TabPanel ID="TabGarInfo" runat="server" HeaderText="Información del Garante">
                                    <ContentTemplate>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 150px">
                                                    <asp:Label ID="Label42" runat="server" Text="GARANTE: " Font-Bold="True" Font-Size="12pt"></asp:Label>
                                                </td>
                                                <td colspan="3">
                                                    <asp:Label ID="lblCodigoSocioGarante" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                                    <asp:Label ID="lblNombreGarante" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label44" runat="server" Text="CÉDULA: " Font-Bold="True" Font-Size="12pt"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCedulaGarante" runat="server" Font-Bold="True" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label45" CssClass="EstiloInfoSocioEti" runat="server" Text="DIRECCIÓN DOMICILIO: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label46" CssClass="EstiloInfoSocioEti" runat="server">PROVINCIA: </asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblNomProvinGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>
                                                </td>
                                                <td>

                                                    <asp:Label ID="Label48" CssClass="EstiloInfoSocioEti" runat="server" Text="CANTON: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="lblNomCantGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="Label50" CssClass="EstiloInfoSocioEti" runat="server" Text="CALLE No: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="lblNumeroCalleGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label52" CssClass="EstiloInfoSocioEti" runat="server" Text="CALLE PRINCIPAL: "></asp:Label>
                                                </td>
                                                <td colspan="6">
                                                    <asp:Label ID="lblNomCallePrinGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label54" CssClass="EstiloInfoSocioEti" runat="server" Text="CALLE SECUNDARIA:"></asp:Label>
                                                </td>
                                                <td colspan="6">
                                                    <asp:Label ID="lblNomCalleSecuGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label56" CssClass="EstiloInfoSocioEti" runat="server" Text="VIVIENDA: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblNomTipoViviendaGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>
                                                </td>
                                                <td colspan="4">&nbsp;</td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label60" CssClass="EstiloInfoSocioEti" runat="server" Text="OBSERVACIONES Y REFERENCIAS DEL DOMICILIO: "></asp:Label>
                                                </td>
                                                <td colspan="6">
                                                    <asp:Label ID="lblObsRefDomiGarante" CssClass="EstiloInfoSocio" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>

                                        <br />

                                        <div class="col-10 flex flex-wrap flex-just-s-between">
                                            <h3 class="bg-blue-horizon col-10 txt-align-center">SITUACIÓN FINACIERA ECONOMICA</h3>
                                            <br />

                                            <fieldset style="width: 23%;">
                                                <legend>ACTIVOS</legend>

                                                <asp:Panel ID="Panel2" runat="server" style="max-height: 160px;" CssClass="scroll-y">
                                                    <asp:GridView ID="grdActivosGar" runat="server" CssClass="table col-10" AutoGenerateColumns="False"  EmptyDataText="No existe ningun registro de Activos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDACTIVOSGAR" Text='<%# Eval("CUE_CODIGO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDACTIVOSGAR" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDACTIVOSGAR" Text='<%# Convert.ToDecimal(Eval("VALOR")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Right" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                                <br />
                                                <div class="col-10 flex flex-just-s-between">
                                                    <asp:Label ID="Label39" runat="server" Text="TOTAL ACTIVOS:" CssClass="txt-medium color-blue-horizon" Font-Bold="true"></asp:Label>
                                                    <asp:Label ID="lblTotalActivosGar" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="true"></asp:Label>
                                                </div>
                                            </fieldset>

                                            <fieldset style="width: 23%;">
                                                <legend>PASIVOS</legend>

                                                <asp:Panel ID="Panel3" runat="server" style="max-height: 160px;" CssClass="scroll-y">
                                                    <asp:GridView ID="grdPasivoGar" runat="server" CssClass="table col-10" AutoGenerateColumns="False"  EmptyDataText="No existe ningun registro de Pasivos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDPASIVOSGAR" Text='<%# Eval("CUE_CODIGO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDPASIVOSGAR" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDPASIVOSGAR" Text='<%# Convert.ToDecimal(Eval("VALOR")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Right" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>

                                                <br />

                                                <div class="col-10 flex flex-just-s-between">
                                                    <asp:Label ID="Label41" runat="server" Text="TOTAL PASIVOS:" CssClass="txt-medium color-blue-horizon" Font-Bold="true"></asp:Label>
                                                    <asp:Label ID="lblTotalPasivoGar" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="true"></asp:Label>
                                                </div>
                                                <br />
                                                <div class="col-10 flex flex-just-s-between">
                                                    <asp:Label ID="Label65" runat="server" CssClass="txt-medium color-blue-horizon" Font-Bold="true" Text="PATRIMONIO:"></asp:Label>
                                                    <asp:Label ID="lblTotalPatrimonioGar" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="true"></asp:Label>
                                                </div>
                                            </fieldset>

                                            <fieldset style="width: 23%;">
                                                <legend>INGRESOS</legend>

                                                <asp:Panel ID="Panel4" runat="server" style="max-height: 160px;" CssClass="scroll-y">
                                                    <asp:GridView ID="grdIngresosGar" runat="server" CssClass="table col-10" AutoGenerateColumns="False"  EmptyDataText="No existe ningun registro de Ingresos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDINGREGAR" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDPINGREGAR" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDINGREGAR" Text='<%# Convert.ToDecimal(Eval("VALOR")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Right" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>

                                                <br />

                                                <div class="col-10 flex flex-just-s-between">
                                                    <asp:Label ID="Label43" runat="server" CssClass="txt-medium color-blue-horizon" Font-Bold="true" Text="TOTAL INGRESOS:"></asp:Label>
                                                    <asp:Label ID="lblTotalIngresosGar" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="true"></asp:Label>
                                                </div>
                                            </fieldset>

                                            <fieldset style="width: 23%;">
                                                <legend>EGRESOS</legend>

                                                <asp:Panel ID="Panel5" runat="server" style="max-height: 160px;" CssClass="scroll-y">
                                                    <asp:GridView ID="grdEgresosGar" runat="server" CssClass="table col-10" AutoGenerateColumns="False"  EmptyDataText="No existe ningun registro de Egresos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código" Visible="False" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDEGREGAR" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDPEGREGAR" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor" HeaderStyle-CssClass="table-header color-white bg-high-blue">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDEGREGAR" Text='<%# Convert.ToDecimal(Eval("VALOR")).ToString("###,##0.00") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Right" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>

                                                <br />

                                                <div class="col-10 flex flex-just-s-between">
                                                    <asp:Label ID="Label63" runat="server" CssClass="txt-medium color-blue-horizon" Font-Bold="true" Text="TOTAL EGRESOS:"></asp:Label>
                                                    <asp:Label ID="lblTotalEgresosGar" runat="server" CssClass="color-algal-fuel txt-medium" Font-Bold="true"></asp:Label>
                                                </div>

                                                <br />

                                                <div class="col-10 flex flex-just-s-between">
                                                    <asp:Label ID="Label67" runat="server" CssClass="txt-medium color-blue-horizon" Font-Bold="true" Text="TOTAL INGRESOS - EGRESOS:"></asp:Label>
                                                    <asp:Label ID="lblTotalIngresoMenosEgresosGar" CssClass="color-algal-fuel txt-medium" Font-Bold="true" runat="server"></asp:Label>
                                                </div>
                                            </fieldset>
                                        </div>
                                    </ContentTemplate>
                                </asp:TabPanel>

                                <asp:TabPanel ID="TabAnexoInfoGarante" runat="server" HeaderText="Imagenes del Garante">
                                    <ContentTemplate>
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                            <ContentTemplate>
                                                <div id="divImgGarantes" style="height: 345px; overflow: auto">
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="center">
                                                                <asp:Button ID="btnGuardarImagenGarante" runat="server" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" Text="GUARDAR" OnClick="btnGuardarImagenGarante_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table width="100%">
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <table border="1px">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:FileUpload ID="fuFotoGarante1" onchange="previewFileG1(this)" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:FileUpload ID="fuFotoGarante2" onchange="previewFileG2(this)" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center" style="height: 200px; width: 350px">
                                                                            <asp:Image ID="ImgFotoGarante1" runat="server" Width="350px" Height="200px" />
                                                                        </td>
                                                                        <td align="center" style="height: 200px; width: 350px">
                                                                            <asp:Image ID="ImgFotoGarante2" runat="server" Width="350px" Height="200px" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center">
                                                                            <asp:TextBox ID="txtObsImgGarante1" Width="350px" Height="70px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                                            <asp:Button ID="btnEliminarIMGGar1" runat="server" Text="ELIMINAR" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" OnClick="btnEliminarIMGGar1_Click" style="left: -1px; top: 0px" />
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:TextBox ID="txtObsImgGarante2" Width="350px" Height="70px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                                            <asp:Button ID="btnEliminarIMGGar2" runat="server" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" Text="ELIMINAR" OnClick="btnEliminarIMGGar2_Click" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:FileUpload ID="fuFotoGarante3" onchange="previewFileG3(this)" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:FileUpload ID="fuFotoGarante4" onchange="previewFileG4(this)" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center" style="height: 200px; width: 350px">
                                                                            <asp:Image ID="ImgFotoGarante3" runat="server" Width="350px" Height="200px" />
                                                                        </td>
                                                                        <td align="center" style="height: 200px; width: 350px">
                                                                            <asp:Image ID="ImgFotoGarante4" runat="server" Width="350px" Height="200px" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center">
                                                                            <asp:TextBox ID="txtObsImgGarante3" Width="350px" Height="70px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                                            <asp:Button ID="btnEliminarIMGGar3" runat="server" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" Text="ELIMINAR" OnClick="btnEliminarIMGGar3_Click" />
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:TextBox ID="txtObsImgGarante4" Width="350px" Height="70px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                                            <asp:Button ID="btnEliminarIMGGar4" runat="server" CssClass="botonesFormularios" Width="100px" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" Text="ELIMINAR" OnClick="btnEliminarIMGGar4_Click" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnGuardarImagenGarante" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </ContentTemplate>
                                </asp:TabPanel>
                            </asp:TabContainer>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>

            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server"
                CancelControlID="btnCancel3" Drag="true" OkControlID="btnOkay3" OnCancelScript="Cancelar3();"
                OnOkScript="NewExpanseOkay3();" PopupControlID="Panel33" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay3" value="Done" type="button" />
                <input id="btnCancel3" value="Cancel" type="button" />
            </div>
            <div id="Panel33" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="ListadoCreditoSocio.aspx?producto=1&moneda=1&tipopersona=1"
                    style="position: fixed; width: 100%; height: 100vh; top: 0; left: 0;" scrolling="auto"></iframe>
            </div>

            <!--CARGA LA DIGITALIZACION DE DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" style="position: fixed; width: 100%; height: 100vh; top: 0; left: 0;" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirInfo" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
