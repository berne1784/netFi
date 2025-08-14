<%@ Page Title="Pagos de Créditos" Language="C#" ValidateRequest="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="pagosCredito.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script type="text/javascript">
        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = "";

        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNumeroCuenta.ClientID %>').value != '')
                __doPostBack("<%= Button3.UniqueID %>", "");

        }

        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }

        function cancel3() {
            window.parent.document.getElementById('btnCancel2').click();
        }

        function cancel2() {
            window.parent.document.getElementById('btnCancel3').click();
        }

        function NewExpanseOkay1() {

        }

        function cancel4() {
            window.parent.document.getElementById('btnCancel4').click();
        }

        function cancel5() {
            window.parent.document.getElementById('btnCancel5').click();
        }

        function cancelPC() {
            window.parent.document.getElementById('btnCancelPRECANCRED').click();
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

                //alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("Ninguna Impresora instalada en tu sistema.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("Ninguna impresora conectada a tu sistema.");
        }

        <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///////CODIGO AGREGADO ME PERMITE LIMPIAR LAS CAJAS DE TEXTO Y GRILLAS/////////
        ///////////////////////////////////////////////////////////////////////////////--%>
        function limpiar() {

               <%--document.getElementById('<%=lblNJS.ClientID%>').innerText = '1'; 
                document.getElementById('<%=txtNumeroCuenta.ClientID%>').value='';--%>
            document.getElementById('<%=txtCliente.ClientID%>').value = '';
            document.getElementById('<%=txtId.ClientID%>').value = '';
            document.getElementById('<%=txtNumero.ClientID%>').value = '';
            document.getElementById('<%=txtSaldoCuenta.ClientID%>').value = '0.00';
            document.getElementById('<%=txtTasaInteres.ClientID%>').value = '0.00';


            document.getElementById('<%=grdCreditos.ClientID%>').style.display = 'none';
            document.getElementById('<%=tdivi.ClientID %>').style.display = 'none';
            document.getElementById('<%=tgrilla.ClientID%>').style.display = 'none';
            document.getElementById('<%=tdatos.ClientID%>').style.display = 'none';
            document.getElementById('<%=tcalcula.ClientID%>').style.display = 'none';
            document.getElementById('<%=DivAmortaCal.ClientID%>').style.display = 'none';
            document.getElementById('<%=dvOriginal.ClientID%>').style.display = 'none';
            document.getElementById('<%=dvPagoCuotas.ClientID %>').style.display = 'none';
            document.getElementById('<%=dvPrecancelacion.ClientID %>').style.display = 'none';

            document.getElementById('<%=txtDet3.ClientID%>').value = '';
            document.getElementById('<%=txtDet4.ClientID %>').value = '';
            document.getElementById('<%=txtDet5.ClientID%>').value = '';
            document.getElementById('<%=txtDet6.ClientID %>').value = '';
            document.getElementById('<%=txtDet0.ClientID%>').value = '';
            document.getElementById('<%=txtValor.ClientID %>').value = '';
            document.getElementById('<%=txtDet2.ClientID%>').value = '';
            document.getElementById('<%=txtDet7.ClientID %>').value = '';
            document.getElementById('<%=txtDet8.ClientID%>').value = '';
            document.getElementById('<%=txtDet9.ClientID %>').value = '';

        }
        <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////--%>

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
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosPagoCuotas();
        }

        function saveScrollPosPagoCuotas() {
            try {
                document.getElementById("<%=scrollPosPagoCuotas.ClientID%>").value = document.getElementById("divScrollPagoCuotas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPagoCuotas() {
            try {
                document.getElementById("divScrollPagoCuotas").scrollTop = document.getElementById("<%=scrollPosPagoCuotas.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosPagoCuotas" name="scrollPosPagoCuotas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label4" runat="server" Text="Pagos de Créditos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-4">
                        <asp:Label ID="Label5" runat="server" Text="Socio"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2"  OnBlur="CargarDatos()" onClick="limpiar()"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                            runat="server" TargetControlID="txtNumeroCuenta">
                        </asp:FilteredTextBoxExtender>
                        <asp:TextBox ID="txtCliente" runat="server" CssClass="col-6" ForeColor="#0000CC"></asp:TextBox>

                        <!--Inicio Link-->
                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                        <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>

                        <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender"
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
                        <!-- Fin Link -->
                    </div>
                    <div class="col-1">
                        <br />
                        <asp:TextBox ID="txtId" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                    <div class="col-1">
                        <br />
                        <asp:CheckBox ID="Chkcancelados" runat="server" CssClass="txt-small" Text="Incluir Cancelados" AutoPostBack="True" OnCheckedChanged="Chkcancelados_CheckedChanged"></asp:CheckBox>
                    </div>
                    <div class="col-1">
                        <asp:Label ID="Label7" runat="server" Text="N°"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNumero" runat="server" CssClass="col-9" Font-Size="Large" BackColor="#FFFF66" ForeColor="#000099"></asp:TextBox>
                    </div>
                    <div class="col-1">
                        <asp:Label ID="Label8" runat="server" Text="Saldo Cuenta"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtSaldoCuenta" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                    <div class="col-1">
                        <asp:Label ID="Label9" runat="server" Text="Tasa Interés"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtTasaInteres" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>

                    </div>
                    <div class="col-1">
                        <asp:Button ID="btnRegEstEco" runat="server" Text="REGRESAR" Visible="False" OnClick="btnRegEstEco_Click" Font-Bold="True" CssClass="col-9" BorderColor="#000066" BorderStyle="Double" />
                    </div>
                </div>
                <div class="col-4" style="display: none;">
                    <label class="txt-small">Moneda:</label>
                    <asp:TextBox ID="txtMoneda0" runat="server" Width="25px" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="col-9"></asp:TextBox>
                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="col-9"></asp:DropDownList>
                </div>
            </div>

            <div class="col-10">
                <div id="tdivi" class="col-9 flex flex-wrap" runat="server">
                    <div class="col-10 flex flex-just-center" style="display: none;">
                        <div class="col-3">
                            <asp:Label ID="Label1" runat="server"></asp:Label>
                        </div>
                        <div class="col-3 flex flex-wrap">
                            <div class="col-10">
                                <asp:Label ID="Label2" runat="server"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Label ID="lblN" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Label ID="lblNumCuentaPC" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Label ID="lblFechaCon" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Label ID="lblPrecancelacion" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Label ID="lblTipoPago" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div style="display: none">
                    <asp:Label ID="lblNumeroLineaGrid" runat="server"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap" id="tgrilla" runat="server">
                    <div class="col-8 caja">
                        <div class="col-10">
                            <div id="pcred" runat="server" style="max-height: 99px; width: 100%; overflow: auto;" class="tablaFija">
                                <asp:GridView ID="grdCreditos"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table col-10"
                                    GridLines="None"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    Width="100%"
                                    OnRowCommand="grdCreditos_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Tip.Soc" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoCliGRDCRED" Text='<%# Eval ("CODIGO_TIPO_CLI") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Socio" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSocioGRDCRED" Text='<%# Eval ("DESCRIPCION_TIPO_SOCIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Prod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCRED" Text='<%# Eval ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Producto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProductoGRDCRED" Text='<%# Eval ("DESCRIPCION_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Moneda" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCRED" Text='<%# Eval ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Moneda" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMonedaDescripcionGRDCRED" Text='<%# Eval ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Credito">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroCreditoGRDCRED" Text='<%# Eval ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cant.Sol">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadSolicitadaGRDCRED" Text='<%# Eval ("CANT_SOLI") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDCRED" Text='<%# Eval ("FECHA_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuentaGRDCRED" Text='<%# Eval ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Notif.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNotificacionesGRDCRED" Text='<%# Eval ("NOTIFICACIONES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Costo Judi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCostoJudicialGRDCRED" Text='<%# Eval ("COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Gestion Cobro" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGestionCobroGRDCRED" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRDCRED" Text='<%# Eval ("ESTADO_CRED") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCRED" Text='<%# Eval ("OBSERVACION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px;">
                            <asp:Panel ID="Panel2" runat="server" Style="max-height: 99px; overflow: auto; margin-right: 0px; width: 100%;" CssClass="tablaFija">
                                <asp:GridView ID="grdCtas" runat="server"
                                    CssClass="table col-10"
                                    GridLines="None"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    Width="100%" AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:TemplateField HeaderText="CONCEPTO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConceptoGRDCTA" Text='<%# Eval ("CONCEPTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="FECHA REGISTRO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRegGRDCTA" Text='<%# Eval ("FECHA_REGISTRO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="VALOR">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRDCTA" Text='<%# Eval ("VALOR") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                    <div class="col-2 caja">
                        <div class="col-10">
                            <div class="col-10">
                                <asp:Label ID="lblError" runat="server"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label10" runat="server" Text="Total"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:TextBox ID="txtTotal" ReadOnly="true" CssClass="col-10 txt-align-right" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmbDevitaCtas" runat="server" CssClass="col-10" Text="Deb. Ctas x Cobrar" OnClick="cmbDevitaCtas_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="tdatos" runat="server" style="margin-top: 5px;" class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="1" Style="min-height: 350px; height: auto; overflow: hidden;"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS">
                        <HeaderTemplate>
                            DATOS DEL PAGO
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-just-center">
                                <div class="col-3 caja">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Tipo Pago:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:DropDownList ID="cmbTipoPago" CssClass="col-9" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoPago_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Cta Contable:</label>
                                        </div>
                                        <div class="col-6 flex">
                                            <asp:Label ID="lblCuentaPago" CssClass="col-9 txt-align-right" Style="margin-right: 10%" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Cuotas:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet0" runat="server" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtDet0_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Valor:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtValor" runat="server" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtValor_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Fecha:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet2" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Capital:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet3" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Interés:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet4" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Interés Distribuido:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtInteresDistribuido" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Mora:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet5" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Rubros:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet6" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Notificaciones:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet7" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Costo Judicial:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet8" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">Gestion Cobro x Mora:</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtDet9" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">&nbsp;</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtNumCrediSelec" runat="server" CssClass="col-9" AutoPostBack="True" ForeColor="#0000CC" OnTextChanged="txtDet0_TextChanged" Visible="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <label class="txt-small">&nbsp;</label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtCuentaSelec" runat="server" CssClass="col-9" AutoPostBack="True" ForeColor="#0000CC" OnTextChanged="txtDet0_TextChanged" Visible="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-3 caja">
                                    <div class="col-10" style="margin-bottom: 5px;">
                                        <asp:Label ID="lblCuotas" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-bottom: 5px;">
                                        <asp:Label ID="lblCuotasACancelar" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-bottom: 5px;">
                                        <asp:Label ID="lblCuotaVenceFecha" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                        <div class="col-4">
                                            <asp:Label ID="Label11" runat="server" Text="Valor Pago Total:" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="col-6">
                                            <asp:TextBox ID="txtPagoTotal" runat="server" CssClass="col-9 txt-medium" ForeColor="#0000CC" Font-Bold="true"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10">
                                        <label class="txt-small">Observaciones:</label>
                                        <br />
                                        <asp:TextBox ID="txtDet10" runat="server" Height="80px" CssClass="col-10" TextMode="multiline"></asp:TextBox>
                                    </div>

                                    <div id="tcalcula" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 20px">
                                        <div class="col-3">
                                            <label class="txt-small">Cuotas</label>
                                            <br />
                                            <asp:TextBox ID="txtNumCuotasACalc" runat="server" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtNumCuotasACalc_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="txtNumCuotasACalc_FilteredTextBoxExtender" FilterType="Numbers"
                                                runat="server" TargetControlID="txtNumCuotasACalc">
                                            </asp:FilteredTextBoxExtender>
                                        </div>

                                        <div class="col-3">
                                            <br />
                                            <asp:Button ID="cmdCalcula" runat="server" Text="Calcular" CssClass="col-9" OnClick="cmdCalcula_Click" />
                                        </div>
                                        <div class="col-4">
                                            <label class="txt-small">Valor</label>
                                            <br />
                                            <asp:TextBox ID="txtCuantoPaga" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                            <asp:Button ID="cmdvolv" runat="server" Text="<<" Height="25px" Width="30px" Style="display: none" CssClass="botonesFormularios" OnClick="cmdvolv_Click" />
                                        </div>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="col-10" style="border-bottom:1px solid #c2c2c2; margin-bottom:5px">
                                            <asp:Label ID="lblNumCuotasVencidas" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>
                                        <asp:Panel ID="pnlCuotasVencidas" ScrollBars="Vertical" CssClass="col-10" runat="server" Height="200px">
                                            <asp:GridView ID="grdCuotasVencidas" runat="server" AutoGenerateColumns="false" CssClass="table"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                                EmptyDataText="No se he encontrado ningun registro.">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Nro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOrdenCalGRDCUTASVEN" Text='<%# Bind ("ordencal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCreditoGRDCUTASVEN" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Total">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalGRDCUTASVEN" Text='<%# Bind ("total") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>

                                    <div class="col-1 flex flex-wrap" style="display: none">
                                        <div class="col-10">
                                            <asp:TextBox ID="TextBx1" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="TextBx2" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="TextBx3" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="TextBx4" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="TextBx5" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                    </div>


                                    <div class="col-10 flex flex-wrap" style="display: none">
                                        <div class="col-10">
                                            <asp:TextBox ID="oculto" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="oculto1" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="oculto2" runat="server" Visible="false">0</asp:TextBox>
                                        </div>
                                        <div class="col-10">
                                            <asp:TextBox ID="oculto3" runat="server" Visible="false"></asp:TextBox>
                                        </div>
                                        <div class="col-10" style="margin-bottom: 10px; display: none">
                                            <asp:Button ID="cmdOmitirNotifica" runat="server" Text="OMITIR NOTIFICACIONES" CssClass="botonesFormularios" Height="25px" Width="300px"></asp:Button>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-2 caja">
                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdRegistrarPago" runat="server" Text="REGISTRAR PAGO" CssClass="col-10" OnClick="cmdRegistrarPago_Click"></asp:Button>
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdRPagoTotal" runat="server" Text="SOLICITUD PRECANCELACIÓN" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true" UseSubmitBehavior="false" OnClick="cmdRPagoTotal_Click"></asp:Button>
                                        <asp:Button ID="cmdRegisPagoPDF" runat="server" CssClass="botonesFormularios" Height="25px" OnClick="cmdRegisPagoPDF_Click" Text="REGISTRA PAGO PDF" Visible="False" Width="260px" />
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdEstadoCuenta" runat="server" Text="ESTADO DE CUENTA" CssClass="col-10" OnClick="cmdEstadoCuenta_Click"></asp:Button>
                                    </div>
                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdReimprimir" runat="server" Text="REIMPRIMIR LIBRETA" CssClass="col-10" OnClick="cmdReimprimir_Click1"></asp:Button>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DATOS">
                        <HeaderTemplate>
                            PAGOS REALIZADOS
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap" id="dvPagoCuotas" runat="server">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label12" runat="server" Text="Tabla de Pago de Cuotas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px;">
                                            <div class="col-10 flex flex-wrap">
                                                <div id="divScrollPagoCuotas" class="tablaFija" onscroll="saveScrollPosPagoCuotas();" style="height: 200px; width: 100%; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                    <asp:GridView ID="grdPagoCuotas" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPagoCuotas_RowCommand"
                                                        CssClass="table col-10" GridLines="None"
                                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="N°">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumeroPagoGRDCUOTAS" Text='<%# Eval ("PAGO_NUMERO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Fecha">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFechaGRDCUOTAS" Text='<%# Eval ("FECHA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDCUOTAS" Text='<%# Eval ("VALOR") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Capital">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCapitalGRDCUOTAS" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Interés">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInteresGRDCUOTAS" Text='<%# Eval ("INTERES") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Interés Distribuido">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInteresDistriGRDCUOTAS" Text='<%# Eval ("INTERES_1") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Mora">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblMoraGRDCUOTAS" Text='<%# Eval ("MORA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Rubros">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRubrosGRDCUOTAS" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Notif.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNotificacionGRDCUOTAS" Text='<%# Eval ("NOTIFICACIONES") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="C. Judi">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCostoJudicialesGRDCUOTAS" Text='<%# Eval ("COSTOS_JUDICIALES") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="P x Mora">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblGestionCobroGRDCUOTAS" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccPG" Text="Seleccionar" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>

                                                <div class="col-10 flex flex-wrap" style="margin-top: 5px; margin-bottom: 5px;">
                                                    <div class="col-1">
                                                        <br />
                                                        <asp:Label ID="Label13" runat="server" Text="Totales:" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Valor</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1valor" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Capital</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1capital" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Interes</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1Interes" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Interes Distribuido</label>
                                                        <br />
                                                        <asp:TextBox ID="txtInteresDistriPagosTot" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Mora</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1mora" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Rubros</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1rubros" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">Notif.</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1notif" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">C. Judi</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1judi" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                    <div class="col-1">
                                                        <label class="txt-small">PxMora</label>
                                                        <br />
                                                        <asp:TextBox ID="txt1pxmora" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                    <asp:Label ID="Label14" runat="server" Text="Detalle del pago" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <div class="col-8 caja">
                                                        <div class="col-10">
                                                            <asp:Panel ID="pdetallecuota" runat="server" Style="width: 100%; height: 100px; overflow: auto;" CssClass="tablaFija">
                                                                <asp:GridView ID="grdDetalleCuotas" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Cuota">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblOrdenGRDDETCUOTA" Text='<%# Eval ("ORDEN") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Capital">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblCapitalGRDDETCUOTA" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Interés">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblInteresGRDDETCUOTA" Text='<%# Eval ("INTERES") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Interés Distribuido">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblInteresDistriGRDDETCUOTA" Text='<%# Eval ("INTERES_1") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Mora">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblMoraGRDDETCUOTA" Text='<%# Eval ("MORA") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Rubros">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblRubrosGRDDETCUOTA" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Gestion Cobro">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblGestionCobroGRDDETCUOTA" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Total">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblTotalGRDDETCUOTA" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </asp:Panel>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 10px">
                                                            <div class="col-1">
                                                                <br />
                                                                <asp:Label ID="Label15" runat="server" Text="Totales:" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                            </div>
                                                            <div class="col-1">
                                                                <label class="txt-small">Capital</label>
                                                                <br />
                                                                <asp:TextBox CssClass="col-9" ID="txt2capi" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                            </div>
                                                            <div class="col-1">
                                                                <label class="txt-small">Interés</label>
                                                                <br />
                                                                <asp:TextBox CssClass="col-9" ID="txt2intere" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                            </div>
                                                            <div class="col-1">
                                                                <label class="txt-small">Interés Distri.</label>
                                                                <br />
                                                                <asp:TextBox CssClass="col-9" ID="txtInteresDistriDetTot" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                            </div>
                                                            <div class="col-1">
                                                                <label class="txt-small">Mora</label>
                                                                <br />
                                                                <asp:TextBox CssClass="col-9" ID="txt2mora" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                            </div>
                                                            <div class="col-1">
                                                                <label class="txt-small">Rubros</label>
                                                                <br />
                                                                <asp:TextBox ID="txt2rubro" CssClass="col-9" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                            </div>
                                                            <div class="col-1">
                                                                <asp:Label ID="Label6" runat="server" Text="Gestion Cobro" CssClass="txt-small"></asp:Label>
                                                                <br />
                                                                <asp:TextBox ID="txtGestionCobroTot" CssClass="col-9" runat="server" ForeColor="#0000CC">0.0</asp:TextBox>
                                                            </div>
                                                            <div class="col-1">
                                                                <label class="txt-small">Total</label>
                                                                <br />
                                                                <asp:TextBox ID="txt2total" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-2 caja">
                                                        <div class="col-10 caja">
                                                            <asp:Button ID="cmdImprimeRec" runat="server" Text="Imprimir" CssClass="col-10" OnClick="cmdImprimeRec_Click" />
                                                        </div>
                                                        <div class="col-10 caja">
                                                            <asp:Button ID="cmdimprimeTRec" runat="server" CssClass="col-10" OnClick="cmdimprimeTRec_Click" Text="Imp Todos" />
                                                        </div>
                                                        <div class="col-10 caja">
                                                            <asp:Button ID="cmdImpPdfCuota" runat="server" CssClass="col-10" OnClick="cmdImpPdfCuota_Click" Text="Imp. PDF" />
                                                        </div>
                                                        <div class="col-10 caja">
                                                            <asp:Button ID="cmdImpPdfCuotaTod" runat="server" CssClass="col-10" OnClick="cmdImpPdfCuotaTod_Click" Text="Imp. Todo PDF" />
                                                        </div>
                                                        <div class="col-10 flex flex-wrap">
                                                            <div class="col-10 flex flex-wrap">
                                                                <div class="col-10">
                                                                    <asp:TextBox ID="txtFechaulPag" runat="server" Visible="false" Width="2px"></asp:TextBox>
                                                                    <asp:TextBox ID="txtTotPend" CssClass="input" runat="server" Text="0.0" Width="50px" ForeColor="#0000CC" Style="display: none"></asp:TextBox>
                                                                </div>
                                                                <div class="col-10">
                                                                    <asp:TextBox ID="txtNumpag" runat="server" Visible="false" Width="2px"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="cmdImpPdfCuota" />
                                    <asp:PostBackTrigger ControlID="cmdImpPdfCuotaTod" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DATOS">
                        <HeaderTemplate>
                            TABLA AMORTIZACIÓN ORIGINAL
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:UpdatePanel runat="server" ID="update">
                                <ContentTemplate>
                                    <div id="dvOriginal" class="col-10 flex flex-wrap" runat="server">
                                        <div class="col-8 caja">
                                            <asp:Panel ID="poriginal" runat="server" Style="max-height: 300px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                                <asp:GridView ID="grdOriginal" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="N°">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblOrdenGRDORI" Text='<%# Eval ("ORDEN") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaGRDORI" Text=' <%# Convert.ToDateTime(Eval ("FECHA")).ToShortDateString() %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Saldo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoGRDORI" Text='<%# Eval ("SALDO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Capital">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCapitalGRDORI" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Días">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiasGRDORI" Text='<%# Eval ("DIASI") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresGRDORI" Text='<%# Eval ("INTERES") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés Distribuido">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresDisOri" Text='<%# Eval ("INTERES_1") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Pago">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPagoGRDORI" Text='<%# Eval ("PAGO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Rubros">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRubrosGRDORI" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalGRDORI" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="caja col-2 flex flex-wrap">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px;">
                                                <asp:Label ID="Label16" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-3">
                                                    <label class="txt-small">Capital:</label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txt3capi" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-3">
                                                    <label class="txt-small">Interés:</label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txt3intere" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-3">
                                                    <label class="txt-small">Pago:</label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txt3pago" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-3">
                                                    <label class="txt-small">Rubros:</label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txt3rubro" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-3">
                                                    <label class="txt-small">Total:</label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txt3total" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 caja" style="margin-top: 5px">
                                                <asp:Button ID="cmdImpTabOriginal" runat="server" CssClass="col-10" Text="Imprimir" OnClick="cmdImpTabOriginal_Click" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImpTabOrig" runat="server" CssClass="col-10" OnClick="btnImpTabOrig_Click" Text="Imp. PDF" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnImpTabOrig" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="DATOS">
                        <HeaderTemplate>
                            TABLA AMORTIZACIÓN CALCULADA
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>
                                    <div id="DivAmortaCal" class="col-10 flex flex-wrap" runat="server">
                                        <div class="col-8 caja">
                                            <asp:Label ID="lbAvisoAmortaCal" runat="server" class="txt-small"></asp:Label>
                                            <asp:Panel ID="pAmorta" runat="server" Style="max-height: 400px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                                <asp:GridView ID="grdAmortaC" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="N°">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblOrdenGRDTABCAL" Text='<%# Eval ("ORDENCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Final">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaFinalGRDTABCAL" Text='<%# Convert.ToDateTime(Eval ("FECFINCAL")).ToShortDateString() %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Saldo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoGRDTABCAL" Text='<%# Eval ("SALDOCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Capital">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCapitalGRDTABCAL" Text='<%# Eval ("CAPITALCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Días">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiasGRDTABCAL" Text='<%# Eval ("DIASINTCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresGRDTABCAL" Text='<%# Eval ("INTERESCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés Distribuido">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresDistriGRDTABCAL" Text='<%# Eval ("INTERES_1") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Días Mora">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiasMoraGRDTABCAL" Text='<%# Eval ("DIASMORACAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Mora">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblMoraGRDTABCAL" Text='<%# Eval ("MORACAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Rubros">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRubrosGRDTABCAL" Text='<%# Eval ("RUBROSCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Gestion Cobro">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblGestionCobroGRDTABCAL" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalGRDTABCAL" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Estado">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEstadoGRDTABCAL" Text='<%# Eval ("ESTADOCAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>

                                            </asp:Panel>
                                        </div>

                                        <div class="caja col-2">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px;">
                                                <asp:Label ID="Label17" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Capital:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtVCapital" CssClass="col-9" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Interés:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtVInteres" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Interés Distri.:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtInteresDistribuidoTC" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.D.Mora</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtTotDiasMora" CssClass="col-9" runat="server" ForeColor="#0000CC">0.0</asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Mora:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtVMora" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Rubros:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtVRubros" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Gestion Cobro:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtTotalGestionCobros" CssClass="col-9" runat="server" ForeColor="#0000CC">0.0</asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">T.Totales:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtVTotales" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Total créditos pendientes:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtVTotalesTotales" CssClass="col-9" runat="server" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 caja" style="margin-top: 5px;">
                                                <asp:Button ID="cmdTabCal" runat="server" OnClick="cmdTabCal_Click" Text="Imprimir" CssClass="col-10" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImpPDFTabCal" runat="server" OnClick="btnImpPDFTabCal_Click" Text="Imp. PDF" CssClass="col-10" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnImpPDFTabCal" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="DATOS">
                        <HeaderTemplate>
                            TABLA ORIGINAL EMERGENCIA
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:UpdatePanel runat="server" ID="UpdatePanel4">
                                <ContentTemplate>
                                    <div id="Div1" class="col-10 flex flex-wrap" runat="server">
                                        <div class="col-10 flex flex-just-center" style="margin-bottom:5px">
                                            <asp:Label ID="lblTituloTabla" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-8 caja">
                                            <asp:Panel ID="Panel3" runat="server" Style="max-height: 300px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                                <asp:GridView ID="grdTabalOriginalEmergencia" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="N°">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblOrdenGRDTABORIEMER" Text='<%# Eval ("ORDEN") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaGRDTABORIEMER" Text='<%# Convert.ToDateTime(Eval ("FECHA")).ToShortDateString() %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Saldo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoGRDTABORIEMER" Text='<%# Eval ("SALDO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Capital">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCapitalGRDTABORIEMER" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Días">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiasGRDTABORIEMER" Text='<%# Eval ("DIASI") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresGRDTABORIEMER" Text='<%# Eval ("INTERES_CALCULA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés Distri.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresDistriGRDTABORIEMER" Text='<%# Eval ("INT_DISTRIBUYE") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés por Pagar">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblIntPorPagarGRDTABORIEMER" Text='<%# Eval ("INTERES_X_PAGAR") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Pago">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPagoGRDTABORIEMER" Text='<%# Eval ("PAGO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Rubros">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRubrosGRDTABORIEMER" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalGRDTABORIEMER" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="caja col-2">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px;">
                                                <asp:Label ID="Label18" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Capital:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtCapitalTabEmer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Interés:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtInteresTabEmer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Pago:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtPagoTabEmer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Rubros:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtRubrosTabEmer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-4">
                                                    <label class="txt-small">Total:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtTotalTabEmer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 caja" style="margin-top: 5px;">
                                                <asp:Button ID="btnImprimeTabOriginalEmergencia" runat="server" Text="Imprimir" OnClick="btnImprimeTabOriginalEmergencia_Click" CssClass="col-10" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImprimeTabOriEmergenciaPDF" runat="server" OnClick="btnImprimeTabOriEmergenciaPDF_Click" Text="Imp. PDF" CssClass="col-10" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnImprimeTabOriEmergenciaPDF" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="DATOS_ANT_CAP">
						<HeaderTemplate>
							TABLA ABONO CAPITAL
						</HeaderTemplate>
						<ContentTemplate>
							<asp:UpdatePanel runat="server" ID="UpdatePanel5">
								<ContentTemplate>
									<div id="AntCap" class="modal-content">
										<div class="col-10">
											<asp:Panel ID="Panel4" runat="server" CssClass="tablaFija" Height="150px" Width="100%" ScrollBars="Vertical">
												<asp:GridView ID="grdAnticipoCapital" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdAnticipoCapital_RowCommand"
													CssClass="table col-10" GridLines="None"
													HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
													<Columns>
														<asp:TemplateField HeaderText="N°">
															<ItemTemplate>
																<asp:Label ID="lblNumeroPagoGRDCUOTAS" Text='<%# Eval ("PAGO_NUMERO") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Fecha">
															<ItemTemplate>
																<asp:Label ID="lblFechaGRDCUOTAS" Text='<%# Eval ("FECHA") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Valor">
															<ItemTemplate>
																<asp:Label ID="lblValorGRDCUOTAS" Text='<%# Eval ("VALOR") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Capital">
															<ItemTemplate>
																<asp:Label ID="lblCapitalGRDCUOTAS" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Interés">
															<ItemTemplate>
																<asp:Label ID="lblInteresGRDCUOTAS" Text='<%# Eval ("INTERES") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Interés Distribuido">
															<ItemTemplate>
																<asp:Label ID="lblInteresDistriGRDCUOTAS" Text='<%# Eval ("INTERES_1") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Mora">
															<ItemTemplate>
																<asp:Label ID="lblMoraGRDCUOTAS" Text='<%# Eval ("MORA") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Rubros">
															<ItemTemplate>
																<asp:Label ID="lblRubrosGRDCUOTAS" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="Notif.">
															<ItemTemplate>
																<asp:Label ID="lblNotificacionGRDCUOTAS" Text='<%# Eval ("NOTIFICACIONES") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="C. Judi">
															<ItemTemplate>
																<asp:Label ID="lblCostoJudicialesGRDCUOTAS" Text='<%# Eval ("COSTOS_JUDICIALES") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="P x Mora">
															<ItemTemplate>
																<asp:Label ID="lblGestionCobroGRDCUOTAS" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:ButtonField CommandName="seleccPG" Text="Seleccionar" />
													</Columns>
												</asp:GridView>
											</asp:Panel>
										</div>

										<div class="col-10" style="border-bottom: 1px solid #c2c2c2">
											<asp:Label ID="Label33" runat="server" Text="Detalle del pago" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
										</div>

										<div class="col-10 flex flex-wrap">
											<div class="col-8 caja">
												<div class="col-10">
													<asp:Panel ID="Panel5" runat="server" CssClass="tablaFija" Height="80px" Width="100%" ScrollBars="Vertical">
														<asp:GridView ID="grdAnticipoCapDetalle" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
															HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
															<Columns>
																<asp:TemplateField HeaderText="Cuota">
																	<ItemTemplate>
																		<asp:Label ID="lblOrdenGRDDETCUOTA" Text='<%# Eval ("ORDENCAL") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>
																<asp:TemplateField HeaderText="F.Ini">
																	<ItemTemplate>
																		<asp:Label ID="lblFechaInicial" Text='<%# Convert.ToDateTime(Eval ("fecinical")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>
																<asp:TemplateField HeaderText="F.Fin">
																	<ItemTemplate>
																		<asp:Label ID="lblFechaFinal" Text='<%# Convert.ToDateTime(Eval ("fecfincal")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Capital">
																	<ItemTemplate>
																		<asp:Label ID="lblCapitalGRDDETCUOTA" Text='<%# Eval ("CAPITALCAL") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Interés">
																	<ItemTemplate>
																		<asp:Label ID="lblInteresGRDDETCUOTA" Text='<%# Eval ("INTERESCAL") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Interés Distribuido">
																	<ItemTemplate>
																		<asp:Label ID="lblInteresDistriGRDDETCUOTA" Text='<%# Eval ("INTERES_1") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Mora">
																	<ItemTemplate>
																		<asp:Label ID="lblMoraGRDDETCUOTA" Text='<%# Eval ("MORACAL") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Rubros">
																	<ItemTemplate>
																		<asp:Label ID="lblRubrosGRDDETCUOTA" Text='<%# Eval ("RUBROSCAL") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Gestion Cobro">
																	<ItemTemplate>
																		<asp:Label ID="lblGestionCobroGRDDETCUOTA" Text='<%# Eval ("GESTION_COBRO") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>

																<asp:TemplateField HeaderText="Total">
																	<ItemTemplate>
																		<asp:Label ID="lblTotalGRDDETCUOTA" Text='<%# Eval ("TOTALCAL") %>' runat="server"></asp:Label>
																	</ItemTemplate>
																</asp:TemplateField>
															</Columns>
														</asp:GridView>
													</asp:Panel>
												</div>
											</div>
											<div class="col-2 caja">
												<div class="col-10 caja">
													<asp:Button ID="cmdImpPdf" runat="server" CssClass="col-10" OnClick="cmdImpPdf_Click" Text="Imp. PDF" />
												</div>

											</div>
										</div>
									</div>
								</ContentTemplate>
								<Triggers>
									<asp:PostBackTrigger ControlID="cmdImpPdf" />
								</Triggers>
							</asp:UpdatePanel>
						</ContentTemplate>
					</asp:TabPanel>

                     <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="DATOS_ANT_CAP">
						<HeaderTemplate>
							TABLA DIFERIDA
						</HeaderTemplate>
                           <ContentTemplate>
                            <asp:UpdatePanel runat="server" ID="UpdatePanel6">
                                <ContentTemplate>
                                    <div id="Div2" class="col-10 flex flex-wrap" runat="server">
                                        <div class="col-10 flex flex-just-center" style="margin-bottom:5px">
                                            <asp:Label ID="Label22" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-8 caja">
                                            <asp:Panel ID="Panel6" runat="server" Style="max-height: 300px; width: 100%; overflow: auto;" CssClass="tablaFija">
                                                <asp:GridView ID="grdTablaDiferida" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="N°">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblOrdenGRDTABORIEMER" Text='<%# Eval ("ORDEN") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaGRDTABORIEMER" Text='<%# Convert.ToDateTime(Eval ("FECHA")).ToShortDateString() %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Saldo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSaldoGRDTABORIEMER" Text='<%# Eval ("SALDO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Capital">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCapitalGRDTABORIEMER" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Días">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiasGRDTABORIEMER" Text='<%# Eval ("DIASI") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresGRDTABORIEMER" Text='<%# Eval ("INTERES_CALCULA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés Distri.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInteresDistriGRDTABORIEMER" Text='<%# Eval ("INT_DISTRIBUYE") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Interés por Pagar">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblIntPorPagarGRDTABORIEMER" Text='<%# Eval ("INTERES_X_PAGAR") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Pago">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPagoGRDTABORIEMER" Text='<%# Eval ("PAGO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Rubros">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRubrosGRDTABORIEMER" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalGRDTABORIEMER" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="caja col-2">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px;">
                                                <asp:Label ID="Label23" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Capital:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtCapitalTabDifer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Interés:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtInteresTabDifer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Pago:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtPagoTabDifer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-4">
                                                    <label class="txt-small">Rubros:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtRubrosTabDifer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-4">
                                                    <label class="txt-small">Total:</label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtTotalTabDifer" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 caja" style="margin-top: 5px;">
                                                <asp:Button ID="btnImprimeTablaDiferida" runat="server" Text="Imprimir" OnClick="btnImprimeTablaDiferida_Click" CssClass="col-10" />
                                            </div>
                                            <div class="col-10 caja">
                                                <asp:Button ID="btnImprimeTablaDiferidaPDF" runat="server" OnClick="btnImprimeTablaDiferidaPDF_Click" Text="Imp. PDF" CssClass="col-10" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnImprimeTablaDiferidaPDF" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>

            <div class="col-9 flex flex-just-s-between" style="margin-top: 30px;">
                <label class="checkbox">
                    <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                    <strong>Impresora por defecto</strong>
                </label>

                <div id="loadPrinters">
                    <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" class="botonesFormularios" />

                    <br />
                </div>

                <div id="installedPrinters" style="visibility: hidden">
                    <br />
                    <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                    <select name="installedPrinterName" id="installedPrinterName"></select>
                </div>

                <br />
                <br />
                <input id="Button7" type="button" style="font-size: 1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="false" />
            </div>

            <input id="btnCance33" value="Cancel" type="button" style="display: none" />

            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie" CancelControlID="btnCancelPRECANCRED"
                PopupControlID="dvPrecancelacion" runat="server">
            </asp:ModalPopupExtender>

            <div id="dvPrecancelacion" style="display:none" class="modal" runat="server">
                <div class="modal-container col-5">
                    <div class="modal-header" id="Div4">
                        <div>
                            <h2>SOLICITUD DE PRECANCELACIÓN CRÉDITO</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelPC();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-just-s-around" style="margin: 5px 0;">
                                <input id="btnCancelPRECANCRED" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                                <div class="col-3">
                                    <asp:Label ID="Label19" runat="server" Text="Solicitud" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="Label20" runat="server" Text="Credito" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblNumeroCreditoSoli" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="Label21" runat="server" Text="Estado" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblCodigoEstado" Visible="false" runat="server"></asp:Label>
                                    <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                                <div class="col-2">
                                    <label class="txt-small">Concepto de Precancelación:</label>
                                </div>

                                <div class="col-8">
                                    <asp:TextBox ID="txtCodCeptoPrecancelacion" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                    <asp:DropDownList ID="ddlConceptoPrecancelacion" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlConceptoPrecancelacion_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div id="divSubConceptos" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                                <div class="col-2">
                                    <label class="txt-small">Subconceptos:</label>
                                </div>
                                
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodigoSubconceptos" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                    <asp:DropDownList ID="ddlSubConceptos" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlSubConceptos_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div id="divDatosInstituciones" runat="server" class="col-10 caja">
                                <div id="divTipoInstituciones" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label86" runat="server" Text="Tipo Inst. Finan:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodTipInsFinan" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTipInsFinan" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="ddlTipInsFinan_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="div7" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px; display:none">
                                    <div class="col-2">
                                        <asp:Label ID="Label87" runat="server" Text="Valor:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtValorInstitucion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValorInstitucion"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorInstitucion">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div id="div6" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label88" runat="server" Text="Nombre de la Institución:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon col-10" OnClick="btnBuscar_Click" Text="Buscar" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top:5px">
                                    <asp:Label ID="lblMensajeInstituciones" Font-Size="14px" runat="server"></asp:Label>
                                </div>
                                
                                <asp:Panel ID="Panel10" runat="server" CssClass="col-10" Style="height: 150px; margin-top:5px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdBusquedaInsituciones"
                                        runat="server"
                                        Width="100%"
                                        AutoGenerateColumns="False"
                                        GridLines="None"
                                        CssClass="table"
                                        Style="border-collapse: inherit;"
                                        HeaderStyle-CssClass="table-header color-white"
                                        OnRowCommand="grdBusquedaInsituciones_RowCommand" EmptyDataText="No Hay Datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cuenta Corriente" HeaderStyle-CssClass="table-header color-white">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCtaCorrienteGRDINS" Text='<%# Eval("CTA_CORRIENTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Ins.Financiera" HeaderStyle-CssClass="table-header color-white">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMovNumComGRD" Text='<%#Eval("NOMBRE_FINANCIERA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:ButtonField>

                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white" />
                                    </asp:GridView>
                                </asp:Panel>
                                <div style="display:none">
                                    <asp:Label ID="lblCuentaCorrienteIns" runat="server"></asp:Label>
                                    <asp:Label ID="lblAccion" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-s-around" style="margin: 5px 0;">
                                <label class="txt-small">Observaciones:</label>
                                <asp:TextBox ID="txtObsPrecancelacion" runat="server" Height="50px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                            </div>
                            <div class="col-10" style="margin-top:5px">
                                <asp:Label ID="lblMensajePrecancelaciones" CssClass="col-10 txt-align-center" Font-Bold="true" runat="server"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center" style="margin: 5px 0;">
                                <asp:Button ID="btnRegistrarPago" runat="server" Text="GUARDAR" OnClientClick="this.disabled = true ; this.value='Registrando...';" UseSubmitBehavior="false" CssClass="botonesGrandesFormularios" OnClick="btnRegistrarPago_Click" />
                            </div>
                        </div>
                    </div>

                </div>

            </div>


            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel4" value="Done" type="button" />
                <input id="btnCancel5" value="Done" type="button" />
                <input id="btnCancelPC" value="Done" type="button" />
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse"
                    frameborder="0"
                    src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=<%= txtMoneda0.Text %>&tipopersona=0"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

            <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none;" />

             
            <asp:TextBox ID="txtNumpagAntCap" runat="server" Visible="false" Width="2px"></asp:TextBox>
            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

