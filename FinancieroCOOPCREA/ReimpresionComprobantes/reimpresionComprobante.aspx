<%@ Page Language="C#" Title="REIMPRESION COMPROBANTES" EnableEventValidation="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="~/ReimpresionComprobantes/reimpresionComprobante.aspx.cs" Inherits="ReimpresionComprobantes_reimpresionComprobante" UICulture="es" Culture="ex-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="../jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
        function AbrirGRD() {
            var input = document.getElementById('MainContent_TabContainer1_TabPanel1_claves');
            var divs = input.value.split(',');
            if (divs.length > 1) {
                divs.pop();
                divs.forEach(divname => {
                    var div = document.getElementById(divname);
                    var img = document.getElementById('img' + divname);
                    div.style.display = "inline";
                    img.src = "../Images/minus.gif";
                })
            }
        }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function divexpandcollapse(divname) {
            var input = document.getElementById('MainContent_TabContainer1_TabPanel1_claves');

            var div = document.getElementById(divname);
            var img = document.getElementById('img' + divname);
            if (div.style.display == "none") {
                input.value += divname + ',';
                div.style.display = "inline";
                img.src = "../Images/minus.gif";
            } else {
                var val = input.value;
                input.value = val.replace(divname + ',', '');
                div.style.display = "none";
                img.src = "../Images/plus.gif";
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>

    <script type="text/javascript">


        function check(e) {
            tecla = (document.all) ? e.keyCode : e.which;

            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }

            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z0-9 ]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }

        function letras(e) {
            tecla = (document.all) ? e.keyCode : e.which;

            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }

            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z ]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }

    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCabecera" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCara2" runat="server" />

            <div class="col-10 flex flex-just-center flex-align-content-center" >
                <asp:Label ID="Label1" runat="server" Text="REIMPRESION DE COMPROBANTES" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center flex-align-content-center" >
                <div class="col-4 caja" style="style="text-align: right; padding-right: 3%;">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblUsrReImpresion" CssClass="fa-text-width: 50%">Usuario: </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlUsuarioReImpresion" runat="server" AutoPostBack="true" Style="width: 100%;" CssClass="chzn-select input" OnSelectedIndexChanged="ddlUsuarioReImpresion_SelectedIndexChanged"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblBqdTransaccion">Busqueda Transaccion: </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlBqdTransaccion" runat="server" AutoPostBack="true" Style="width: 100%;" CssClass="chzn-select input" OnSelectedIndexChanged="ddlBqdTransaccion_SelectedIndexChanged"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="txtBqdTransaccion">Código: </asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtReferencia" CssClass="col-8" runat="server" style="width: 100%; margin-right:10%;"  ></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>

                            </td>
                            <td class="col-6">
                                <asp:Button ID="Button1" runat="server" Text="Consultar" CssClass="col-4 flex-align-content-center" OnClick="btnConsultar_Click"/>
                                <asp:Button ID="btnNuevo" runat="server" Text="Nueva Busqueda" CssClass="col-4 flex-align-content-center" OnClick="btnNuevo_Click"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>

            <div>
                <div style="display: none">
                    <asp:Label ID="lblURL" runat="server"></asp:Label>
                    <asp:Label ID="lblAdquiriente" runat="server"></asp:Label>
                    <asp:Label ID="lblterminal" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoTRXComisionOT" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoProdReverso" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoTransaReverso" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoConceptoReverso" runat="server"></asp:Label>
                    <asp:Label ID="lblCuentaDeposito" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoUsuarioTrx" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoSucursalTrx" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoAgenciaTrx" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoReverso" runat="server"></asp:Label>

                    <asp:Label ID="lblCodigoEntidad" runat="server"></asp:Label>
                    <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>
                    <asp:Label ID="lblTotalPagar" runat="server"></asp:Label>
                    <asp:Label ID="lblNombrePropietario" runat="server"></asp:Label>
                    <asp:Label ID="lblIdentificacionPropietario" runat="server"></asp:Label>
                    <asp:Label ID="lblServicioCancelado" runat="server"></asp:Label>
                    <asp:Label ID="lblDescripcionServicio" runat="server"></asp:Label>
                </div>

                <asp:GridView ID="grdSDTDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro."
                    OnRowCommand="grdSDTDATOS_RowCommand">

                    <Columns>
                        <asp:TemplateField HeaderText="FECHA Y HORA">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaHora" Text='<%# Bind ("fecha") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="NOMBRE TITULA DE LA PLANILLA">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreTitular" Text='<%# Bind ("propietarioDeuda") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="REFERENCIA">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoServicio" Text='<%# Bind ("referencia") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SERVICIO CANCELADO">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripcionCancelado" Text='<%# Bind ("descripcionServicio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="VALOR CANCELADO">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorCancelado" Text='<%# Bind ("valorCancelado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                                <asp:ButtonField CommandName="reimprimir" Text="Reimprimir">
                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>


                             <asp:TemplateField HeaderText="ENTIDAD" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblEntidad" Text='<%# Bind ("entidad") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SECUENCIA PAGO" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblSecuenciaPago" Text='<%# Bind ("secuenciaPago") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ID PROPIETARIO" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblIdPropietario" Text='<%# Bind ("idPropietario") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SERV PAGO AGIL" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblServPagoAgil" Text='<%# Bind ("servPagoAgil") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                    </Columns>
                </asp:GridView>
            </div>
            <div class="col-10 flex flex-wrap">
                                        <div class="col-5">
                                            <label class="checkbox">
                                                <input type="checkbox" id="useDefaultPrinter" checked="checked" /><strong>Impresora por defecto</strong>
                                            </label>
                                            <div id="loadPrinters">
                                                <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />
                                            </div>
                                        </div>
                                        <div class="col-5">
                                            <div id="installedPrinters" style="visibility: hidden">
                                                <br />
                                                <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                                <select name="installedPrinterName" id="installedPrinterName"></select>
                                            </div>
                                        </div>
                                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
