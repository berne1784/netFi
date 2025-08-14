<%@ Page Language="C#" AutoEventWireup="true" Title="Empresa Eléctrica Azogues" MasterPageFile="~/principal.master" CodeFile="EmpElecRecaudacionAzogues.aspx.cs" Inherits="EmpresaElectrica_EmpElecRecaudacionAzogues" UICulture="es" Culture="es-MX" %>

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

        function concatenar() {
            var col1;
            var col2;
            var col3;
            var totalcol1 = 0;

            var grid = document.getElementById('<%=grdBilletes.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                col2 = grid.rows[i].cells[3];
                col3 = grid.rows[i].cells[4];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col2.childNodes[j].type == "text") {
                        if (!isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "") {
                            totalcol1 += Math.round(parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value) * 100) / 100;;
                            col3.childNodes[j].value = Math.round((parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;;
                        }
                        else
                            col3.childNodes[j].value = "";
                    }
                }
            }
            document.getElementById('<%=TotalTotal.ClientID %>').value = Math.round(totalcol1 * 100) / 100;;
        }

        function CalculoTotal() {
            var a1 = 0;
            var a2 = 0;

            if (document.getElementById('<%=txtValorRecibido.ClientID %>') != null) {
                document.getElementById('<%=txtValorRecibido.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value;
            }

            if (!isNaN(parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value))) {
                a1 = parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value);
            }
        }

        function botonok() {
            CalculoTotal()
        }

        ////////////IMPRESIONES NEO

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                // alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                // $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox4" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox7" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox5" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Empresa Eléctrica Azogues" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRAR PAGOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="Cuenta Contrato:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtCuentaContrato" CssClass="col-9 txt-align-right" MaxLength="12" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultar_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Titular:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNombreTitular" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label4" runat="server" Text="Cuenta Contrato:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblCuentaContrato" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                    <asp:Label ID="Label5" runat="server" Text="Datos del Beneficiario" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlTipoIdentificacion" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoIdentificacion_SelectedIndexChanged" CssClass="col-9" runat="server">
                                            <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                            <asp:ListItem Value="C">Cédula</asp:ListItem>
                                            <asp:ListItem Value="R">RUC</asp:ListItem>
                                            <asp:ListItem Value="P">Pasaporte</asp:ListItem>
                                            <asp:ListItem Value="F">Consumidor Final</asp:ListItem>
                                            <asp:ListItem Value="E">Id Exterior</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtIndetificacionBene" AutoPostBack="true" OnTextChanged="txtIndetificacionBene_TextChanged" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:DropDownList ID="ddlSocio" Enabled="false" CssClass="col-9" runat="server">
                                            <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Nombre:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSocio" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:TextBox ID="txtNmbreBene" CssClass="col-7" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label8" runat="server" Text="Teléfono:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtTelefonoBene" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtEmailBene" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label17" runat="server" Text="Dirección:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtDireccionBene" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-7 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label11" runat="server" Text="Persona que Realiza la Transacción" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label12" runat="server" Text="Nombre:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombrePersonaTransa" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label13" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCedulaPersonaTransa" CssClass="col-6" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div id="divObservacionesAnula" runat="server" class="col-10" style="margin-top: 5px">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-10">
                                                    <asp:Label ID="Label25" runat="server" Text="Observaciones:"></asp:Label>
                                                
                                                    <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="80px" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-3 caja">
                                        <div class="col-10">
                                            <asp:Label ID="Label14" runat="server" Text="Total Planilla"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTotalPlanilla" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:Label ID="Label15" runat="server" Text="Comisión"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtComision" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:Label ID="Label16" runat="server" Text="Total"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTotalPagar" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label18" runat="server" Text="TOTAL A PAGAR"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:Button ID="LinkButton1"
                                                    CssClass="botonesAbrePopUp"
                                                    Text="..."
                                                    runat="server"
                                                    OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                                <asp:ModalPopupExtender ID="ModalPopupExtender1"
                                                    runat="server"
                                                    BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel"
                                                    OkControlID="btnOkay"
                                                    OnOkScript="botonok()"
                                                    PopupControlID="pnlEfectivo1"
                                                    TargetControlID="LinkButton1" Enabled="True" DynamicServicePath="">
                                                </asp:ModalPopupExtender>
                                                <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                                    ControlToValidate="txtValorRecibido" ErrorMessage="Only Decimal Value"
                                                    SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" OnClick="btnGuardar_Click" CssClass="col-10" />
                                        <asp:Button ID="btnAnularPago" runat="server" Text="Anular Pago" OnClientClick="this.disabled = true ; this.value='Anulando...';" UseSubmitBehavior="false" CssClass="col-10 bg-desire" OnClick="btnAnularPago_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnRegBilletes" runat="server" CssClass="col-10" Text="Reg billetes serie" OnClick="btnRegBilletes_Click" />
                                        <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-6 caja">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10">
                                        <input id="btnCancelDESGLOSE" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                    </div>

                                    <h3 class="col-10 flex flex-just-center bold" style="color: #000066; margin-bottom: 10px;">SUMINISTRO DEL SERVICIO ELÉCTRICO</h3>

                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-6 flex flex-wrap">
                                                <asp:Label ID="Label70" CssClass="col-3 txt-medium bold" runat="server" Text="Cuenta Activa: "></asp:Label>
                                                <asp:Label ID="lblCuentaActivaEmpElec" CssClass="txt-medium bold" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-6 flex flex-wrap">
                                                <asp:Label ID="Label23" CssClass="col-3 txt-medium bold" runat="server" Text="Direccion Servicio: "></asp:Label>
                                                <asp:Label ID="lblDirServicio" CssClass="txt-medium bold" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-6 flex flex-wrap">
                                                <asp:Label ID="Label30" CssClass="col-3 txt-medium bold" runat="server" Text="Dir. Distrito Cantón: "></asp:Label>
                                                <asp:Label ID="lblDirDistritoCanton" CssClass="txt-medium bold" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-start">
                                            <div class="col-6 flex flex-wrap">
                                                <asp:Label ID="Label36" CssClass="col-3 txt-medium bold" runat="server" Text="Cli. Horario: "></asp:Label>
                                                <asp:Label ID="lblCliHorario" CssClass="txt-medium bold" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                                            <h4 class="bold" style="color: #000066;">LECTURAS</h4>
                                        </div>

                                        <table class="table col-10" style="margin-bottom: 15px;">
                                            <tr class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <td>

                                                    <asp:Label ID="Label21" runat="server" Text="Número de Medidor: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="Label34" runat="server" Text="Lectura Actual: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="Label32" runat="server" Text="Val. Consumo KWH: "></asp:Label>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <asp:Label ID="lblNumMedidor" runat="server"></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="lblLecturaActual" runat="server"></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:Label ID="lblValConsumoKWH" runat="server"></asp:Label>

                                                </td>
                                            </tr>
                                        </table>

                                        <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                                            <h4 class="bold" style="color: #000066;">DETALLE DE PAGO</h4>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="caja col-4 flex flex-wrap">
                                                <div class="col-10 flex flex-just-center">
                                                    <h5 class="bold">SERVICIO ELÉCTRICO Y ALUMBRADO</h5>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Meses Pendiente:</label>
                                                    <asp:Label ID="lblMesesPendientes" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Monto Energía:</label>
                                                    <asp:Label ID="lblMontEnergia" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Monto de Subsidios:</label>
                                                    <asp:Label ID="lblMontoSubsidios" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Monto de Comercialización</label>
                                                    <asp:Label ID="lblMontoComercializacion" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Monto Alumbrado Público:</label>
                                                    <asp:Label ID="lblMontoAlumPub" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label48" runat="server" CssClass="txt-small EstiloLabelDet3 col-8" Text="Tot.  Ser. Elec. y Alum.:"></asp:Label>
                                                    <asp:Label ID="lblTotServiElecAlumPub" runat="server" CssClass="EstiloLabel2Det3"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label50" runat="server" CssClass="txt-small EstiloLabelDet3 col-8" Text="Tot. Valores Pendientes: "></asp:Label>
                                                    <asp:Label ID="lblTotValPendientes" runat="server" CssClass="EstiloLabel2Det3"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <asp:Label ID="Label58" runat="server" CssClass="EstiloLabelDet1 col-8" Text="TOTAL DE LOS RUBROS ELÉCTRICOS:"></asp:Label>
                                                    <asp:Label ID="lblTotRubElectricos" runat="server" CssClass="EstiloLabel2Det2"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="caja col-3 flex flex-wrap">
                                                <div class="col-10 flex flex-just-center">
                                                    <h5 class="bold">VALOR DE RECAUDACIÓN POR TERCEROS</h5>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Monto Contri. Bomberos:</label>
                                                    <asp:Label ID="lblMontoContriBomberos" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-8">Monto tasa Recolección de Basura:</label>
                                                    <asp:Label ID="lblMontoTasaRecoBasura" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-4 EstiloLabelDet1">TOTAL</label>
                                                    <asp:Label ID="lblTotValRecuaTerceros" runat="server" CssClass="EstiloLabel2Det2"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="caja col-3 flex flex-wrap">
                                                <div class="col-10 flex flex-just-center">
                                                    <h5 class="bold">SUBSIDIOS DEL ESTADO</h5>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-9">Monto Subsidio Cocción Eléctrica:</label>
                                                    <asp:Label ID="lblMontoSubsidiosCocELectrica" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-9">Monto Subsidio Calentamiento de Agua:</label>
                                                    <asp:Label ID="lblMontoSubCalenAgua" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-9">Monto Subsidio Tarifa Eléctrica:</label>
                                                    <asp:Label ID="lblMontoSubTariElec" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <label class="txt-small col-9">Monto Subsidio Tarifa Dignidad:</label>
                                                    <asp:Label ID="lblMontoSubTarifaDignidad" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center">
                                            <div class="flex flex-wrap" style="margin-top: 10px">
                                                <asp:Label ID="Label60" runat="server" CssClass="EstiloLabelDet1 txt-medium" Style="margin-right: 5px;" Text="Total (Rubros Electricos + Terceros + Comision): "></asp:Label>
                                                <asp:Label ID="lblTotPagarRubElecTerceros" runat="server" CssClass="EstiloLabel2"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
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
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="PAGOS REALIZADOS">
                    <ContentTemplate>
                        <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdRegistroPagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                OnRowCommand="grdRegistroPagos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Secuencia Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaPagoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("secuencia_pago") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaContratoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("Cuenta_Contrato") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Titular">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreTitularGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_titular") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Beneficiario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreBeneficiarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_beneficiario") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoIDGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("tipo_identificacion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Número ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroIDGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("numero_identificacion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Es Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEsSocioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("es_socio") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_socio") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Telefono" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTelefonoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("telefono") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="E-mail" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmailGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("email") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Direccion" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDireccionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("direccion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Planilla">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPlanillaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_planilla") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Comisión">
                                        <ItemTemplate>
                                            <asp:Label ID="lblComisionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("comision") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Pagado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPagadoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_pagado") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Transa. Ip">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoTransaIPGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_transa_ip") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Movimiento" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMovimientoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Movimiento OT" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMovimientoOTGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("Codigo_Movimiento_Ot") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta Activa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaActivaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("cuenta_activa") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Medidor" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMedidorGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("numero_medidor") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Direccion Servicio" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDireccionServicioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("direccion_servicio") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Dir.Distrito Canton" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDirDistritoCantonGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("dir_distrito_canton") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Val Consumo kwh" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValConsumokwhGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("val_consumo_kwh") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Lectura Actual" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLecturaActualGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("lectura_actual") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ClienteHorario" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblClienteHorarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("cliente_horario") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MesesPendientes" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMesPendientesGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("meses_pendientes") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto Energia" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoEnergiaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_energia") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto Subsidios" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoSubsidiosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_subsidios") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoComercializacion" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoComercializacionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_comercializacion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoAlumbrado" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoAlumbradoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_alumbrado") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="tot_ser_elec_alum_pub" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lbltotSerElecAlumPubGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("tot_ser_elec_alum_pub") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TotalPendientes" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPendientesGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_pendientes") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoBomberos" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoBomberosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_bomberos") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoBasura" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoBasuraGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_basura") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TotalTerceros" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalTercerosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_terceros") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TotalElectricidad" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalElectricidadGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_electricidad") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TotalPagar" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPagarDetGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_pagar") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoCoccionElectrica" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoCoccionElectricaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_coccion_electrica") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoCalentamientoAgua" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoCalentamientoAguaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_calentamiento_agua") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoTarifaElectrica" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoTarifaElectricaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_tarifa_electrica") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MontoTarifaDignidad" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoTarifaDignidadGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_tarifa_dignidad") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CedRealizaTransa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedRealizaTransaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("cedula_realiza_transa") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="NomRealizaTransa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomRealizaTransaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_realiza_transa") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ValorRecaudacion" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorRercaudacionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("valor_recaudacion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="verPago" Text="Ver Pago">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="CIERRE DE CAJA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center">
                            <div class="caja col-6">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label31" CssClass="txt-small bold" runat="server" Text="FECHA:"></asp:Label>
                                    </div>
                                    <div class="col-3 flex flex-wrap">
                                        <asp:TextBox ID="TxtFechaCierre" AutoPostBack="true" OnTextChanged="TxtFechaCierre_TextChanged" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="TxtFechaCierre" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="26" />
                                        <asp:CalendarExtender ID="TxtFechaCierre_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaCierre" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label28" CssClass="txt-small bold" runat="server" Text="TOTAL RECAUDADO:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblTotRecauda" runat="server" CssClass="txt-medium bold col-7" Style="color: #000066;"></asp:Label>
                                    </div>

                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label26" CssClass="col-2 txt-small bold" runat="server" Text="MONTO: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtMontoCierre" runat="server" CssClass="EstiloCajaTextos col-7" Width="90px"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px; margin-top:5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnCerrarCaja" runat="server" Text="CERRAR CAJA" CssClass="col-10" OnClick="btnCerrarCaja_Click" />
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px; margin-top:5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnMonAnuCierreCaja" runat="server" Text="ANULAR CIERRE CAJA" CssClass="col-10 bg-desire" OnClick="btnMonAnuCierreCaja_Click" />
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-bottom: 5px;">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGenerarTransacciones" runat="server" CssClass="col-10"  Text="GENERAR TRANSACCIONES" OnClick="btnGenerarTransacciones_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="AJUSTES">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-6 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label27" CssClass="txt-small bold" runat="server" Text="FECHA:"></asp:Label>
                                            </div>
                                            <div class="col-3 flex flex-wrap">
                                                <asp:TextBox ID="txtFechaArchivo" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaArchivo" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="imgPopup2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="26" />
                                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgPopup2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaArchivo" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label29" CssClass="txt-medium bold" runat="server" Text="Seleccionar Archivo: "></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:FileUpload ID="fupArchivo" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                            <div class="col-3 caja">
                                                <asp:Button ID="btnGenArchivo" runat="server" Text="Generar Archivo" CssClass="col-10" OnClick="btnGenArchivo_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnGenArchivo" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
            <div style="display: none">
                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                <asp:Label ID="lblCodCaja" runat="server"></asp:Label>
                <asp:Label ID="lblCodEmpresa" runat="server"></asp:Label>
                <asp:Label ID="lblPorcentajeIVA" runat="server"></asp:Label>
                <asp:Label ID="lblAuxValorComision" runat="server"></asp:Label>

                <asp:Label ID="lblCodigoProductoTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTransaccionTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoConceptoTN" runat="server"></asp:Label>
                <asp:Label ID="lblCuentaEMPELEC" runat="server"></asp:Label>
                <asp:Label ID="lblRUCEMPELEC" runat="server"></asp:Label>

                <asp:Label ID="lblCodigoTransaccionOT" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoConceptoOT" runat="server"></asp:Label>

                <asp:Label ID="lblCantidadBilletes" runat="server"></asp:Label>
                <asp:Label ID="lblCantidadBilletes50" runat="server"></asp:Label>

                <asp:Label ID="lblPid" runat="server"></asp:Label>
                <asp:Label ID="lblCodOifIntCodCajaInt" runat="server"></asp:Label>
                <asp:Label ID="lblNumGruSec" runat="server"></asp:Label>

                <asp:Label ID="lblPartyRef" runat="server"></asp:Label>
                <asp:Label ID="lblCodConcepIngreIP" runat="server"></asp:Label>

                <asp:Label ID="lblTipoPago" runat="server"></asp:Label>
                <asp:Label ID="lblPorcetejePago" runat="server"></asp:Label>

                <asp:Label ID="lblCodigoProdReverso" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTransaReverso" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoConceptoReverso" runat="server"></asp:Label>

                <asp:Label ID="lblCodigoMovimientoOT" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoMovimientoTN" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoTransaIP" runat="server"></asp:Label>
                <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>
                <asp:Label ID="lblValorTransaccionAnula" runat="server"></asp:Label>
                <asp:Label ID="lblMesPagoDet" runat="server"></asp:Label>
            </div>

            <asp:Panel ID="pnlEfectivo1" CssClass="modal" runat="server">
                <div id="DivEfectivo" class="modal-container col-5">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>DESGLOSE DE EFECTIVO</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10">
                                <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                            </div>

                            <div class="col-10">
                                <asp:GridView ID="grdBilletes"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table col-10"
                                    GridLines="None"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCodigo" Enabled="false" runat="server"
                                                    Text='<%# Eval("codigo_desglose") %>' Width="53px" CssClass="configuracionControles"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' Width="87px" CssClass="configuracionControles"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtCantidad_FilteredTextBoxExtender" TargetControlID="txtCantidad"
                                                    FilterType="Numbers" runat="server">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTotal" Enabled="false" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center" style="margin-top: 15px;">
                                <asp:TextBox ID="TotalTotal" runat="server" CssClass="EstiloCajaTextos" Enabled="False"></asp:TextBox>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" Style="margin-right: 5px;" class="botonesFormularios" OnClick="btnAceptar_Click" />
                                <input id="btnOkay" value="Aceptar" style="display: none" type="button" class="botonesFormularios" />
                                <input id="btnCancel" value="Cancelar" type="button" class="botonesFormularios" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <div id="divSerie" class="modal" style="display:none">
                <div id="Div1Serie" class="modal-container col-7">
                    <div class="modal-header" id="Div3Serie">
                        <div class="TitlebarLeft">
                            <h2>Ingreso de Serie de Billetes</h2>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10">
                            <asp:Label ID="lblMensajeDesglose" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <asp:Label ID="Label19" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label22" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel4" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                            <asp:GridView ID="grdSeries" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Denominación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDenominacionGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Serie">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtSerieGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%>'></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="eliminar100" Text="X" ItemStyle-Width="100px">
                                                        <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <asp:Label ID="Label20" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label24" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries50" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>
                                    <div>
                                        <asp:Button ID="btnGenerarFilas" runat="server" Text="Generar" CssClass="botonesFormularios" OnClick="btnGenerarFilas_Click" Visible="False" />
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel5" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                            <asp:GridView ID="grdSeries50" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries50_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Denominación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDenominacionGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Serie">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtSerieGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%> '></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="eliminar50" Text="X" ItemStyle-Width="100px">
                                                        <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center">
                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <div class="col-2 caja">
                                    <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="col-10" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnCancelar" CssClass="col-10" runat="server" Text="Cancelar" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
