<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="PagosCreditoAntCap.aspx.cs" Inherits="PagosCreditoAntCap" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>


    <script type="text/javascript">
        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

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

        function cancel20() {
            window.parent.document.getElementById('btnCancelAntCap').click();
        }

        function NewExpanseOkay1() {

        }

        function cancel4() {
            window.parent.document.getElementById('btnCancel4').click();
        }

        function cancel5() {
            window.parent.document.getElementById('btnCancel5').click();
        }

        function cancel6() {
            window.parent.document.getElementById('btnCancelAntCap').click();
        }
        function cancel7() {
            window.parent.document.getElementById('btnCancelAntCapDet').click();
        }


        function cancelVistaPreliminar() {
            window.parent.document.getElementById('btnCancelVistaPreliminar').click();
        }

        function regresarVistaPreliminar() {
            window.parent.document.getElementById('btnCancelPreliminar').click();
        }

        function cancelBF() {
            window.parent.document.getElementById('btnCancelC').click();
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
            document.getElementById('<%=DivAnticipoCapital.ClientID %>').style.display = 'none';
            document.getElementById('<%=DivVistaPreliminar.ClientID %>').style.display = 'none';
            

            document.getElementById('<%=txtDet3.ClientID%>').value = '';
            document.getElementById('<%=txtDet4.ClientID %>').value = '';
            document.getElementById('<%=txtDet5.ClientID%>').value = '';
            document.getElementById('<%=txtDet6.ClientID %>').value = '';
            document.getElementById('<%=txtDet0.ClientID%>').value = '';
            document.getElementById('<%=txtCuotAntCuota.ClientID%>').value = '';
            document.getElementById('<%=txtValor.ClientID %>').value = '';
            document.getElementById('<%=txtDet2.ClientID%>').value = '';
            document.getElementById('<%=txtDet7.ClientID %>').value = '';
            document.getElementById('<%=txtDet8.ClientID%>').value = '';
            document.getElementById('<%=txtDet9.ClientID %>').value = '';

        }
        <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////--%>


        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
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
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label4" runat="server" Text="Anticipo de Capital" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-4">
                        <asp:Label ID="Label5" runat="server" Text="Socio"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCliente_TextChanged" OnBlur="CargarDatos()" onClick="limpiar()"></asp:TextBox><%--GREGADO EL ONCLICK--%>
                        <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                            runat="server" TargetControlID="txtNumeroCuenta">
                        </asp:FilteredTextBoxExtender>
                        <asp:TextBox ID="txtCliente" runat="server" CssClass="col-6" ForeColor="#0000CC"></asp:TextBox>
                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                        <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                        <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender"
                            runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCancel"
                            OkControlID="btnOkay"
                            TargetControlID="lnkSocio"
                            PopupControlID="Panel1"
                            Drag="true"
                            OnCancelScript="Cancelar();"
                            OnOkScript="NewExpanseOkay();">
                        </asp:ModalPopupExtender>

                        <input id="Hidden1" type="hidden" />
                    </div>
                    <div class="col-1">
                        <br />
                        <asp:TextBox ID="txtId" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                    <div class="col-1">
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
                        <asp:TextBox ID="txtSaldoCuenta" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                    <div class="col-1">
                        <asp:Label ID="Label9" runat="server" Text="Tasa Interés"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtTasaInteres" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                    <div class="col-1">
                        <asp:Button ID="btnRegEstEco" runat="server" Text="REGRESAR" Visible="False" OnClick="btnRegEstEco_Click" Font-Bold="True" CssClass="col-9" BorderColor="#000066" BorderStyle="Double" />
                    </div>
                    <div class="col-4" style="display: none;">
                        <asp:TextBox ID="txtMoneda0" runat="server" Width="25px" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="configuracionControles"></asp:TextBox>
                        <asp:DropDownList ID="cmbMoneda" runat="server" Width="80px" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="configuracionControles"></asp:DropDownList>
                    </div>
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
                                <asp:Label ID="Label3" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-10 flex flex-wrap" id="tgrilla" runat="server">
                    <div class="col-8 caja">
                        <div class="col-10">
                            <asp:CheckBox ID="chkRegPagoAdelantado" runat="server" Enabled="False" Text="Regenera tabla en pago adelantado" />
                            <asp:Panel ID="pcred" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                    OnRowCommand="grdCreditos_RowCommand" ForeColor="#333333" GridLines="None"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                    <Columns>
                                        <asp:BoundField HeaderText="Tip.Soc" DataField="CODIGO_TIPO_CLI" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Socio" DataField="DESCRIPCION_TIPO_SOCIO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cod.Prod" DataField="CODIGO_PRODUCTO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Prod" DataField="DESCRIPCION_PRODUCTO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cod.Moned" DataField="CODIGO_MONEDA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Moneda" DataField="DESCRIPCION_MONEDA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Num.Cred" DataField="NUMERO_CREDITO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cant.Sol" DataField="CANT_SOLI" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Fecha" DataField="FECHA_CREDITO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cuenta#" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Notif" DataField="NOTIFICACIONES" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="C. Judi" DataField="COSTO_JUDICIAL" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Gestion Cobro" DataField="GESTION_COBRO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Est.Cred" DataField="ESTADO_CRED" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <div class="col-10" style="margin-top: 5px;">
                            <asp:Panel ID="Panel2" runat="server" Style="max-height: 99px; overflow: auto; margin-right: 0px; width: 100%;" CssClass="tablaFija">
                                <asp:GridView ID="grdCtas" runat="server" CellPadding="4" ForeColor="#333333"
                                    GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                    <Columns>
                                        <asp:BoundField DataField="CONCEPTO" HeaderText="CONCEPTO" />
                                        <asp:BoundField DataField="FECHA_REGISTRO" HeaderText="FECHA REGISTRO" />
                                        <asp:BoundField DataField="VALOR" HeaderText="VALOR" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                    <div class="col-2 caja">
                        <div class="col-10">
                            <asp:Label ID="lblError" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-just-center">
                            <asp:Label ID="Label10" runat="server" Text="Total"></asp:Label>
                        </div>
                        <div class="col-10">
                            <asp:TextBox ID="txtTotal" ReadOnly="true" runat="server" CssClass="col-10 txt-align-right"></asp:TextBox></td>
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="cmbDevitaCtas" runat="server" Text="Deb. Ctas x Cobrar" OnClick="cmbDevitaCtas_Click" CssClass="col-10" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>

            <div id="tdatos" runat="server" style="margin-top: 5px;" class="col-10 flex flex-wrap">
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
                            <div class="col-6">
                                <asp:Label ID="lblCuentaPago" CssClass="col-9 txt-align-right" Style="margin-right: 10%" runat="server"></asp:Label>
                            </div>
                        </div>
                         <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-4">
                                <label class="txt-small" ForeColor="#000066" Font-Bold="true">Tipo de Anticipo :</label>
                            </div>
                            <div class="col-6">
                                <asp:RadioButtonList ID="rblTipoAnticipo" runat="server" CssClass="txt-small col-10" Font-Bold="true" ForeColor="#000066" RepeatDirection="Horizontal" TextAlign="Right" OnSelectedIndexChanged="rblTipoAnticipo_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Selected="True" Value="C">Capital</asp:ListItem>
                                    <asp:ListItem Value="N">Num. Cuotas</asp:ListItem>
                                </asp:RadioButtonList>

                            </div>
                        </div>

                        
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center color-blue-grey" style="margin-bottom: 10px; color:cyan" runat="server" id="AnticipoCuotas">
                            <div class="col-4">
                                <label class="txt-small" runat="server" style="font-weight:bold;" ># cuotas nueva tabla de amortización:</label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtCuotAntCuota" runat="server" Width="100px" CssClass="col-9" Font-Size="Large" BackColor="#ffcc99" ForeColor="#000099"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px; ">
                            <div class="col-4">
                                <label class="txt-small">Cuotas:</label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtDet0" runat="server" Width="100px" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtDet0_TextChanged"></asp:TextBox>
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
                                <label class="txt-small">P x Mora:</label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtDet9" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10" style="display:none">
                            <label class="txt-small">Motivo Anticipo:</label>
                            <br />
                            <div class="col-6">
                                <asp:DropDownList ID="DropDownList1" CssClass="col-9" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoPago_SelectedIndexChanged">
                                    <Items>
                                        <asp:ListItem Value="">Seleccione un motivo</asp:ListItem>
                                        <asp:ListItem Value="1">1 - Por préstamo en otras instituciones</asp:ListItem>
                                        <asp:ListItem Value="2">2 - Liquidación laboral</asp:ListItem>
                                        <asp:ListItem Value="3">3 - Mala atención</asp:ListItem>
                                        <asp:ListItem Value="4">4 - Jubilación</asp:ListItem>
                                        <asp:ListItem Value="5">5 - Préstamo de familiar</asp:ListItem>
                                        <asp:ListItem Value="6">6 - Ahorros</asp:ListItem>
                                        <asp:ListItem Value="7">7 - Nuevo crédito</asp:ListItem>
                                    </Items>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:TextBox ID="txtNumCrediSelec" runat="server" Width="100px"
                                CssClass="configuracionControles" AutoPostBack="True" ForeColor="#0000CC"
                                OnTextChanged="txtDet0_TextChanged" Visible="false"></asp:TextBox>

                            <asp:TextBox ID="txtCuentaSelec" runat="server" Width="100px"
                                CssClass="configuracionControles" AutoPostBack="True" ForeColor="#0000CC"
                                OnTextChanged="txtDet0_TextChanged" Visible="false"></asp:TextBox>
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
                                <asp:TextBox ID="txtPagoTotal" runat="server" CssClass="col-9 txt-medium" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10">
                            <label class="txt-small">Observaciones:</label>
                            <br />
                            <asp:TextBox ID="txtDet10" runat="server" Height="80px" Width="305px" TextMode="multiline"></asp:TextBox>
                        </div>

                        <div id="tcalcula" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 20px">
                            <div class="col-3">
                                <label class="txt-small">Cuotas</label>
                                <br />
                                <asp:TextBox ID="txtNumCuotasACalc" runat="server"
                                    CssClass="col-9" AutoPostBack="True"
                                    OnTextChanged="txtNumCuotasACalc_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtNumCuotasACalc_FilteredTextBoxExtender" FilterType="Numbers"
                                    runat="server" TargetControlID="txtNumCuotasACalc">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-4">
                                <br />
                                <asp:Button ID="cmdCalcula" runat="server" Text="Calcular"
                                    CssClass="col-10" OnClick="cmdCalcula_Click" />
                            </div>
                            <div class="col-3">
                                <label class="txt-small">Valor</label>
                                <br />
                                <asp:TextBox ID="txtCuantoPaga" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                                <asp:Button ID="cmdvolv" runat="server" Text="<<" Height="25px" Width="30px" Style="display: none"
                                    CssClass="botonesFormularios" OnClick="cmdvolv_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-2 caja">
                        <div class="col-10 caja">
                            <asp:Button ID="cmdVerPagosRealizados"
                                runat="server"
                                Text="VER PAGOS REALIZADOS"
                                CssClass="col-10"></asp:Button>
                            <asp:ModalPopupExtender ID="cmdVerPagosRealizados_ModalPopupExtender"
                                runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel3"
                                PopupControlID="dvPagoCuotas"
                                TargetControlID="cmdVerPagosRealizados">
                            </asp:ModalPopupExtender>
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="cmdAmortizaOriginal"
                                runat="server"
                                Text="TABLA DE AMORTIZACIÓN ORIGINAL"
                                CssClass="col-10"></asp:Button>
                            <asp:ModalPopupExtender ID="cmdAmortizaOriginal_ModalPopupExtender"
                                runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel2"
                                PopupControlID="dvOriginal"
                                TargetControlID="cmdAmortizaOriginal">
                            </asp:ModalPopupExtender>
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="cmdAmortizaCalculada"
                                runat="server"
                                Text="TABLA DE AMORTIZACIÓN CALCULADA"
                                CssClass="col-10"></asp:Button>
                            <asp:ModalPopupExtender ID="cmdAmortizaCalculada_ModalPopupExtender"
                                runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel1"
                                PopupControlID="DivAmortaCal"
                                TargetControlID="cmdAmortizaCalculada">
                            </asp:ModalPopupExtender>
                        </div>

						<div class="col-10 caja">
							<asp:Button ID="cmdAnticipoCapital"
								runat="server"
								Text="ANTICIPO DE CAPITAL"
								CssClass="col-10"></asp:Button>
							<asp:ModalPopupExtender ID="cmdAnticipoCapital_ModalPopupExtender"
								runat="server"
								BackgroundCssClass="ModalPopupBG"
								CancelControlID="btnCancelAntCap"
								PopupControlID="DivAnticipoCapital"
								TargetControlID="cmdAnticipoCapital">
							</asp:ModalPopupExtender>
						</div>

                        <div class="col-10 caja">
                            <asp:Button ID="cmdRegistrarPago" runat="server" Text="REGISTRAR PAGO" CssClass="col-10 bg-blue-horizon" OnClientClick="this.disabled = true" UseSubmitBehavior="false" OnClick="cmdRegistrarPago_Click"></asp:Button>
                        </div>

                        <div class="col-10 caja" style="display:none">
                            <asp:Button ID="cmdEstadoCuenta" runat="server" Text="ESTADO DE CUENTA"
                                CssClass="col-10"
                                OnClick="cmdEstadoCuenta_Click"></asp:Button>

                        </div>

                        <div class="col-10 caja" style="display:none">
                            <asp:Button ID="cmdReimprimir" runat="server" Text="REIMPRIMIR LIBRETA"
                                CssClass="col-10"
                                OnClick="cmdReimprimir_Click1"></asp:Button>
                        </div>

                      
                         <div class="col-10 caja">
                            <asp:Button ID="cmdVistaPreeliminar"
                                runat="server"
                                Text="VISTA PRELIMINAR ANTICIPO AL CAPITAL"
                                CssClass="col-10" OnClick="cmdVistaPreeliminar_Click"></asp:Button>
                        </div>

                    </div>
                </div>
            </div>
            <div style="display: none">
                <asp:TextBox ID="oculto" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="oculto1" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="oculto2" runat="server" Visible="false">0</asp:TextBox>
                <asp:TextBox ID="oculto3" runat="server" Visible="false"></asp:TextBox>

                <asp:TextBox ID="TextBx1" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="TextBx2" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="TextBx3" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="TextBx4" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="TextBx5" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="TextBx6" runat="server" Visible="false"></asp:TextBox>
                
                <asp:TextBox ID="txtDeudor" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtCoDeudor" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtGarante" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtConyGarante" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtApoderado" runat="server" Visible="false"></asp:TextBox>

            </div>

            <table style="width: 98%;">
                <tr>
                    <td>
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                            <strong>Impresora por defecto</strong>
                        </label>

                    </td>

                    <td>
                        <div id="loadPrinters">
                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />

                            <br />
                        </div>
                    </td>
                    <td class="auto-style44">

                        <div id="installedPrinters" style="visibility: hidden">
                            <br />
                            <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" id="installedPrinterName"></select>
                        </div>

                        <br />
                        <br />
                        <input id="Button7" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />

                    </td>
                </tr>
            </table>



            <input id="btnCance33" value="Cancel" type="button" style="display: none" />

            <div id="DivAmortaCal" style="" class="modal" runat="server">
                <div class="modal-container">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Tabla de Amortización Calculada</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-8 caja">
                                <asp:Label ID="lbAvisoAmortaCal" runat="server"></asp:Label>
                                <asp:Panel ID="pAmorta" runat="server" CssClass="tablaFija" Height="400px" Width="100%" ScrollBars="Vertical">
                                    <asp:GridView ID="grdAmortaC"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        Width="100%"
                                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdAmortaC_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="N°" DataField="ORDENCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fecha Final" DataField="FECFINCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Saldo" DataField="SALDOCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Capital" DataField="CAPITALCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Dias" DataField="DIASINTCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Interés" DataField="INTERESCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Dias Mora" DataField="DIASMORACAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Mora" DataField="MORACAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Rubros" DataField="RUBROSCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Total" DataField="TOTAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Estado" DataField="ESTADOCAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>

                                            <asp:BoundField HeaderText="F.Cancela" DataField="FECHA_CANCELA" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>

                                            <%--<asp:BoundField HeaderText="# Pago" DataField="NUMERO_PAGO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>--%>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                            <div class="col-2 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px;">
                                    <asp:Label ID="Label23" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                    <div class="col-4">
                                        <label class="txt-small">T.Capital:</label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtVCapital" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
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
                                        <asp:TextBox ID="txtVTotalesTotales" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 caja" style="margin-bottom: 5px;">
                                    <asp:Button ID="cmdTabCal" runat="server" CssClass="col-10" OnClick="cmdTabCal_Click" Text="Imprimir" />
                                </div>

                                <div class="col-10 caja" style="margin-bottom: 5px;">
                                    <asp:Button ID="btnImpPDFTabCal" runat="server" CssClass="col-10" OnClick="btnImpPDFTabCal_Click" Text="Imp. PDF" />
                                </div>

                                <div class="col-10 caja" style="margin-bottom: 5px;">
                                    <input id="btnCancel1" value="Regresar" type="button" class="col-10 bg-desire" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="dvPagoCuotas" style="" class="modal" runat="server">
                <div class="modal-container col-6">
                    <div class="modal-header" id="Div3">
                        <div class="TitlebarLeft">
                            <h2>Tabla Pago de Cuotas</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel2();">
                        </div>
                    </div>

                    <div id="cho1" class="modal-content">
                        <div class="col-10">
                            <asp:Panel ID="pPagosCuotas" runat="server" CssClass="tablaFija" Height="150px" Width="100%" ScrollBars="Vertical">
                                <asp:GridView ID="grdPagoCuotas"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    Width="100%"
                                    OnRowCommand="grdPagoCuotas_RowCommand"
                                    CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" CellPadding="4" ForeColor="#333333" GridLines="None">
                                    <Columns>
                                        <asp:BoundField HeaderText="N°" DataField="PAGO_NUMERO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Fecha" DataField="FECHA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Valor" DataField="VALOR" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Capital" DataField="CAPITAL" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Interés" DataField="INTERES" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Mora" DataField="MORA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Rubros" DataField="RUBROS" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Notif." DataField="NOTIFICACIONES" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="C. Judi" DataField="COSTOS_JUDICIALES" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="P x Mora" DataField="GESTION_COBRO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:ButtonField CommandName="seleccPG" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="TOTALES" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label12" runat="server" Text="Valor"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1valor" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label13" runat="server" Text="Capital"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1capital" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label14" runat="server" Text="Interés"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1Interes" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label15" runat="server" Text="Mora"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1mora" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label16" runat="server" Text="Rubros"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1rubros" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label17" runat="server" Text="Notif."></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1notif" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-1">
                                <asp:Label ID="Label18" runat="server" Text="C.Judi"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1judi" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label19" runat="server" Text="PxMora"></asp:Label>
                                <br />
                                <asp:TextBox ID="txt1pxmora" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label20" runat="server" Text="Detalle del pago" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>


                        <div class="col-10 flex flex-wrap">
                            <div class="col-8 caja">
                                <div class="col-10">
                                    <asp:Panel ID="pdetallecuota" runat="server" CssClass="tablaFija" Height="80px" Width="100%" ScrollBars="Vertical">
                                        <asp:GridView ID="grdDetalleCuotas"
                                            runat="server"
                                            AutoGenerateColumns="False"
                                            Width="100%"
                                            CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle CssClass="filaAlterna" BackColor="White" ForeColor="#284775" />
                                            <Columns>
                                                <asp:BoundField HeaderText="Cuota" DataField="ORDEN" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Capital" DataField="CAPITAL" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Interés" DataField="INTERES" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Mora" DataField="MORA" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Rubros" DataField="RUBROS" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Total" DataField="TOTAL" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 10px">
                                    <div class="col-1">
                                        <br />
                                        <asp:Label ID="Label21" runat="server" Text="Totales:" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-1">
                                        <label class="txt-small">Capital</label>
                                        <br />
                                        <asp:TextBox ID="txt2capi" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                    </div>

                                    <div class="col-1">
                                        <label class="txt-small">Interés</label>
                                        <br />
                                        <asp:TextBox ID="txt2intere" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                    </div>


                                    <div class="col-1">
                                        <label class="txt-small">Mora</label>
                                        <br />
                                        <asp:TextBox ID="txt2mora" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                    </div>

                                    <div class="col-1">
                                        <label class="txt-small">Rubros</label>
                                        <br />
                                        <asp:TextBox ID="txt2rubro" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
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
                                    <asp:Button ID="cmdimprimeTRec" runat="server" Text="Imprimir Todos" CssClass="col-10" OnClick="cmdimprimeTRec_Click" />
                                </div>
                                <div class="col-10 caja">
                                    <input id="btnCancel3" value="Regresar P" type="button" class="col-10 bg-desire" />
                                </div>
                                <div style="display: none">
                                    <asp:TextBox ID="txtFechaulPag" runat="server" Visible="false" Width="2px"></asp:TextBox>
                                    <asp:TextBox ID="txtNumpag" runat="server" Visible="false" Width="2px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="dvOriginal" style="" class="modal" runat="server">
                <div class="modal-container col-6">
                    <div class="modal-header" id="Div4">
                        <div class="TitlebarLeft">
                            <h2>Tabla de Amortización Original</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel3();">
                        </div>
                    </div>

                    <div id="cho" class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-8 caja">
                                <asp:Panel ID="poriginal" runat="server" CssClass="tablaFija col-10" Height="400px" Width="100%" ScrollBars="Vertical">
                                    <asp:GridView ID="grdOriginal"
                                        runat="server"
                                        AutoGenerateColumns="False"
                                        Width="100%"
                                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" CellPadding="4" ForeColor="#333333" GridLines="None">
                                        <Columns>
                                            <asp:BoundField HeaderText="N°" DataField="ORDEN" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Fecha" DataField="FECHA" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Saldo" DataField="SALDO" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Capital" DataField="CAPITAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Dias" DataField="DIASI" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Interés" DataField="INTERES" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Pago" DataField="PAGO" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Rubros" DataField="RUBROS" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Total" DataField="TOTAL" ItemStyle-HorizontalAlign="Center">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>

                            <div class="col-2 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px;">
                                    <asp:Label ID="Label22" runat="server" Text="Totales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom: 5px;">
                                    <div class="col-3">
                                        <label class="txt-small">Total:</label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txt3total" runat="server" CssClass="col-9" Text="0.0" ForeColor="#0000CC"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 caja">
                                    <asp:Button ID="cmdImpTabOriginal" runat="server" CssClass="col-10" Text="Imprimir" OnClick="cmdImpTabOriginal_Click" />
                                </div>

                                <div class="col-10 caja">
                                    <asp:Button ID="btnImpTabOrig" runat="server" CssClass="col-10" OnClick="btnImpTabOrig_Click" Text="Imp. PDF" />
                                </div>

                                <div class="col-10 caja">
                                    <input id="btnCancel2" value="Regresar" type="button" class="col-10 bg-desire" />
                                </div>
                                 
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="DivAnticipoCapital" style="" class="modal" runat="server">
                <div class="modal-container col-6">
                    <div class="modal-header" id="Div5">
                        <div class="TitlebarLeft">
                            <h2>Tabla Pago de Cuotas</h2>
                        </div>
                       <div class="TitlebarRight" onclick="cancel20();"></div>
                         <%--<span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel20();"></span>--%>
                    </div>

                    <div id="AntCap" class="modal-content">
                        <div class="col-10">
                            <asp:Panel ID="Panel3" runat="server" CssClass="tablaFija" Height="150px" Width="100%" ScrollBars="Vertical">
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
                            <asp:Label ID="Label24" runat="server" Text="Persona Que Realiza Pago" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div  id="DivPersRealizaAC" runat="server" class="col-10 flex flex-wrap" >
                            <div class="col-10 caja">
                                <div class="col-10">
                                    <asp:CheckBox ID="chkDeudor" runat="server" CssClass="txt-small" Text="Deudor" AutoPostBack="True" OnCheckedChanged="chkDeudor_CheckedChanged"></asp:CheckBox>
                                    <asp:CheckBox ID="chkCoDeudor" runat="server" CssClass="txt-small" Text="CoDeudor" AutoPostBack="True" OnCheckedChanged="chkCoDeudor_CheckedChanged"></asp:CheckBox>
                                    <asp:CheckBox ID="chkGarante" runat="server" CssClass="txt-small" Text="Garante" AutoPostBack="True" OnCheckedChanged="chkGarante_CheckedChanged"></asp:CheckBox>
                                    <asp:CheckBox ID="chkConyGarante" runat="server" CssClass="txt-small" Text="Conyuge Garante" AutoPostBack="True" OnCheckedChanged="chkConyGarante_CheckedChanged"></asp:CheckBox>
                                    <asp:CheckBox ID="chkApoderado" runat="server" CssClass="txt-small" Text="Apoderado" AutoPostBack="True" OnCheckedChanged="chkApoderado_CheckedChanged"></asp:CheckBox>
                                </div>
                            </div>
                        </div>

                        <div id="divMensajeAnticipoCapital" runat="server" class="col-10 caja flex flex-align-content-center flex-align-items-center flex-just-center">
                            <asp:Label ID="lblMensajeAnticipoCapital" runat="server" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label33" runat="server" Text="Detalle del pago" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-7 caja">
                                <div class="col-10">
									<asp:Panel ID="Panel4" runat="server" CssClass="tablaFija" Height="80px" Width="100%" ScrollBars="Vertical">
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
                            <div class="col-3 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdImpPdf" runat="server" CssClass="col-10" OnClick="cmdImpPdf_Click" Text="Imp. PDF" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="btnRegPersPago" runat="server" CssClass="col-10" OnClick="btnRegPersPago_Click" Text="Registra Persona Que Realiza Pago" Visible="false" />
                                </div>                                
                                <div class="col-10 caja">
                                    <input id="btnCancelAntCap" value="Regresar" type="button" class="col-10 bg-desire" />
                                </div>                                

                                <div style="display: none">
                                    <asp:TextBox ID="txtNumpagAntCap" runat="server" Visible="false" Width="2px"></asp:TextBox>
                                    <asp:TextBox ID="TextBox15" runat="server" Visible="false" Width="2px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton11" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender13" TargetControlID="LinkButton11"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                CancelControlID="btnCancelPreliminar"
                PopupControlID="DivVistaPreliminar" runat="server">
            </asp:ModalPopupExtender>

    

            <div id="DivVistaPreliminar" style="display: none" class="modal" runat="server">
                <div class="modal-container col-6">
                    <div class="modal-header" id="Div10">
                        <h2>Tabla de Amortización Preliminar</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="regresarVistaPreliminar();"></span>
                    </div>

                    <div id="Div20" class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-8 caja">
                                <asp:Panel ID="pnVistaPreliminar" runat="server" CssClass="tablaFija col-10" Height="400px" Width="100%" ScrollBars="Vertical">
                                    <asp:GridView ID="GrdVistaPreliminar" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" GridLines="None"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <Columns>
                                            <asp:TemplateField HeaderText="N°">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOrdenGrdVistaPreliminar" Text='<%# Eval ("ORDEN_cuota") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGrdVistaPreliminar" Text=' <%# Convert.ToDateTime(Eval ("FECHA_vence")).ToShortDateString() %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Saldo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSaldoGrdVistaPreliminar" Text='<%# Eval ("SALDO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Capital">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCapitalGrdVistaPreliminar" Text='<%# Eval ("CAPITAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                           <asp:TemplateField HeaderText="Interés">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInteresGrdVistaPreliminar" Text='<%# Eval ("INTERES") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPagoGrdVistaPreliminar" Text='<%# Eval ("PAGO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rubros">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRubrosGrdVistaPreliminar" Text='<%# Eval ("RUBROS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGrdVistaPreliminar" Text='<%# Eval ("TOTAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>

                        
                        </div>
                        
                    </div>
                </div>
                <div>
                    <input id="btnCancelBI" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                        <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" style="display:none" />
                    </div>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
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
                <iframe id="Iframe1" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>

        <Triggers>

            <asp:PostBackTrigger ControlID="btnImpPDFTabCal" />
            <asp:PostBackTrigger ControlID="btnImpTabOrig" />
            <asp:PostBackTrigger ControlID="cmdImpPdf" />

        </Triggers>

    </asp:UpdatePanel>
    <div class="popup_Buttons" style="display: none">
        <input id="btnOkay" value="Done" type="button" />
        <input id="btnCancel" value="Cancel" type="button" />
        <input id="btnOkay1" value="Done" type="button" />
        <input id="btnCancel4" value="Done" type="button" />
        <input id="btnCancel5" value="Done" type="button" />
        <input id="btnCancelAntCap" value="Done" type="button" />        
        <input id="btnCancelPreliminar" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
        <input id="btnCancelVistaPreliminar" value="Done" type="button" />
        
       
    </div>

    <div id="Panel1" style="display: none;">
        <iframe id="frameeditexpanse"
            frameborder="0"
            src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=<%= txtMoneda0.Text %>&tipopersona=0"
            scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
    </div>

    <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

    <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button1_Click"
        Style="display: none;" />
</asp:Content>

