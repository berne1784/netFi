<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="SolicitudCondonaciones.aspx.cs" Inherits="SolicitudCondonaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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

        function cancelAsigNumCuenta() {
            window.parent.document.getElementById('btnOkay1').click();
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
            document.getElementById('<%=txtTasaInteres.ClientID%>').value = '0.00';


            document.getElementById('<%=grdCreditos.ClientID%>').style.display = 'none';
            document.getElementById('<%=tdivi.ClientID %>').style.display = 'none';
            document.getElementById('<%=tgrilla.ClientID%>').style.display = 'none';
            document.getElementById('<%=tdatos.ClientID%>').style.display = 'none';
            document.getElementById('<%=DivVistaPreliminar.ClientID %>').style.display = 'none';
            

            <%--document.getElementById('<%=txtDet3.ClientID%>').value = '';
            document.getElementById('<%=txtDet4.ClientID %>').value = '';
            document.getElementById('<%=txtDet5.ClientID%>').value = '';
            document.getElementById('<%=txtDet6.ClientID %>').value = '';
            document.getElementById('<%=txtDet0.ClientID%>').value = '';
            document.getElementById('<%=txtCuotAntCuota.ClientID%>').value = '';
            document.getElementById('<%=txtValor.ClientID %>').value = '';
            document.getElementById('<%=txtDet2.ClientID%>').value = '';
            document.getElementById('<%=txtDet7.ClientID %>').value = '';
            document.getElementById('<%=txtDet8.ClientID%>').value = '';
            document.getElementById('<%=txtDet9.ClientID %>').value = '';--%>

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

        function soloNumeros(e) {
            var tecla = e.charCode || e.keyCode; // Obtener la tecla presionada
            // Si la tecla no es un número (de 48 a 57 en el código ASCII), se bloquea la entrada
            if (tecla < 48 || tecla > 57) {
                return false;
            }
            return true;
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

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="740px"
                Width="100%" CssClass="tabs flex flex-wrap col-10" Style="margin-top: 5px">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="SOLICITUD CONDONACION">
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center">
                            <asp:Label ID="Label4" runat="server" Text="Solicitud Condonaciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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

                                <div class="col-1" style="display: none;">
                                    <asp:Label ID="Label9" runat="server" Text="Tasa Interés"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtTasaInteres" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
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
                                <div class="col-10 caja">
                                    <div class="col-10">
                                        <asp:Panel ID="pcred" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                            <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                                OnRowCommand="grdCreditos_RowCommand" ForeColor="#333333" GridLines="None"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Tip.Soc" DataField="CODIGO_TIPO_CLI" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Socio" DataField="DESCRIPCION_TIPO_SOCIO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Cod.Prod" DataField="CODIGO_PRODUCTO" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Prod" DataField="DESCRIPCION_PRODUCTO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Cod.Moned" DataField="CODIGO_MONEDA" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Moneda" DataField="DESCRIPCION_MONEDA" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Num.Cred" DataField="NUMERO_CREDITO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Cant.Sol" DataField="CANT_SOLI" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Fecha" DataField="FECHA_CREDITO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Cuenta#" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Notif" DataField="NOTIFICACIONES" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="C. Judi" DataField="COSTO_JUDICIAL" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Gestion Cobro" DataField="GESTION_COBRO" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Est.Cred" DataField="ESTADO_CRED" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Saldo Vencido" DataField="saldo_vencido" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Nro.Cuotas Vencidas" DataField="nro_cuotas_vencidas" ItemStyle-HorizontalAlign="Center">
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Nro.Dias Vencidos" DataField="nro_dias_vencidos" ItemStyle-HorizontalAlign="Center">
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
                                
                            </div>
                        </div>

                        <div id="tdatos" runat="server" style="margin-top: 5px;" class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-wrap flex-just-left">
                                <%--                    <div class="col-3 caja">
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
                    </div>--%>

                                <div class="col-5 caja">
                                    <contenttemplate>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label6" runat="server" Text="SOCIO : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-8 caja" style="background: #ffffff">
                                                <asp:Label ID="lblmonbresocio" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label8" runat="server" Text="CODIGO : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblCodSocio" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label27" runat="server" Text="CREDITO : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblNumCredito" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label12" runat="server" Text="AGENCIA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblagencia" runat="server" Text="" ForeColor="#000066"> </asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label29" runat="server" Text="FECHA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblFechaCredito" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label28" runat="server" Text="DIAS MORA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lbldiasMora" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label31" runat="server" Text="PROVISION PROYECTADA : " ForeColor="#000066" Font-Bold="true" CssClass="txt-small"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblprovProyect" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label30" runat="server" Text="PROV. INICIAL : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblprovInicial" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label33" runat="server" Text="PROVISION ACTUAL : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblprovActual" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="lbl1" runat="server" Text=" "></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label13" runat="server" Text="V. REAL" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label14" runat="server" Text="CONDONAR" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label15" runat="server" Text="A PAGAR" Font-Bold="true"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label32" runat="server" Text="CAPITAL : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #0094ff">
                                                <asp:Label ID="lblCapital" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #0094ff">
                                                <asp:Label ID="Label35" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #0094ff">
                                                <asp:Label ID="lblCapitalPagar" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label34" runat="server" Text="INTERES : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblinteres" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:TextBox ID="txtPorcentInteres" runat="server" CssClass="col-10 txt-align-right" ForeColor="#000066" Font-Bold="true" AutoPostBack="true" OnTextChanged="txtValorInteres_TextChanged" onkeypress="return soloNumeros(event);">  </asp:TextBox></td>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblinteresPagar" runat="server" Text="0.00" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"> </asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label40" runat="server" Text="MORA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblmora" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:TextBox ID="txtPorcentMora" runat="server" CssClass="col-10 txt-align-right" ForeColor="#000066" Font-Bold="true" AutoPostBack="true" OnTextChanged="txtValorMora_TextChanged" onkeypress="return soloNumeros(event);"></asp:TextBox></td>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblmoraPagar" runat="server" Text="0.00" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label41" runat="server" Text="RUBROS : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ff6a00">
                                                <asp:Label ID="lblrubros" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label45" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ff6a00">
                                                <asp:Label ID="lblrubrosPagar" runat="server" Text="0.00" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label44" runat="server" Text="GESTION POR MORA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #f6f105">
                                                <asp:Label ID="lblgestionMora" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label48" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #f6f105">
                                                <asp:Label ID="lblgestionMoraPagar" runat="server" Text="0.00" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="LblIntDis" runat="server" Text="INTERES DISTRI : " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ff6a00">
                                                <asp:Label ID="lbltotalintDis" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="LblIntDisPag" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ff6a00">
                                                <asp:Label ID="lbltotalintDisPagar" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                         <div class="col-10 flex flex-wrap">
                                             <div class="col-2 caja" style="background: #ffffff">
                                                 <asp:Label ID="lblNoti" runat="server" Text="NOTIFICACIONES : " Font-Bold="true"></asp:Label>
                                             </div>
                                             <div class="col-2 caja" style="background: #f6f105">
                                                 <asp:Label ID="lblNotificaciones" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                             </div>
                                             <div class="col-2 caja" style="background: #ffffff">
                                                 <asp:Label ID="lblNotiPag" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                             </div>
                                             <div class="col-4 caja" style="background: #f6f105">
                                                 <asp:Label ID="lblNotificacionesPagar" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                             </div>
                                         </div>

                                         <div class="col-10 flex flex-wrap">
                                             <div class="col-2 caja" style="background: #ffffff">
                                                 <asp:Label ID="lblJudi" runat="server" Text="JUDICIAL : " Font-Bold="true"></asp:Label>
                                             </div>
                                             <div class="col-2 caja" style="background: #ff6a00">
                                                 <asp:Label ID="lblJudicial" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                             </div>
                                             <div class="col-2 caja" style="background: #ffffff">
                                                 <asp:Label ID="lblJudipPag" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                             </div>
                                             <div class="col-4 caja" style="background: #ff6a00">
                                                 <asp:Label ID="lblJudicialPagar" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                             </div>
                                         </div>


                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label47" runat="server" Text="TOTAL : " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="lbltotalVReal" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label51" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #9cfd28">
                                                <asp:Label ID="lbltotalValorPagar" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                    </contenttemplate>

                                </div>

                                <div class="col-2 caja">

                                    <div class="col-10 caja">
                                        <asp:Button ID="cmdRegistrarPago" runat="server" Text="GUARDAR" CssClass="col-10 bg-blue-horizon" OnClientClick="this.disabled = true" UseSubmitBehavior="false" OnClick="cmdRegistrarPago_Click"></asp:Button>
                                    </div>

                                </div>
                                <div class="col-3 caja">
                                                                            
                                    <div class="col-8">
                                        <asp:Label ID="lblObservCondonancion" Visible="false" runat="server" Text="Observacion Devolucion:" ForeColor="#000066" Font-Bold="true" ></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtObservCondonacion" Visible="false" runat="server" CssClass="col-10" Height="148px" Width="514px" MaxLength="850" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:TextBox ID="oculto" runat="server" Visible="false"></asp:TextBox>
                            <asp:TextBox ID="oculto1" runat="server" Visible="false"></asp:TextBox>
                            <asp:TextBox ID="oculto2" runat="server" Visible="false">0</asp:TextBox>
                            <asp:TextBox ID="txtEstadoBandeja" runat="server" Visible="false"></asp:TextBox>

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

                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BANDEJA SOLICITUDES">
                    <ContentTemplate>
                        <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
                        <div class="col-10 flex flex-just-center">
                            <asp:Label ID="Label7" runat="server" Text="BANDEJA DE SOLICITUDES PARA CONDONAR" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged1" AutoPostBack="true" runat="server">
                                    <asp:ListItem Selected="True" Value="F">Por Fechas</asp:ListItem>
                                    <asp:ListItem Value="T">Todo</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                            <div class="col-2" id="idUsuarios" runat="server">
                            </div>

                            <div class="col-4">
                                <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </asp:Panel>
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <asp:Panel ID="Panel3" runat="server" Height="340px" ScrollBars="Vertical">
                                <asp:GridView ID="grdCredSoliCondonacion" runat="server" CssClass="table" OnRowCommand="grdCredSoliCondonacion_RowCommand" OnRowDataBound="grdCredSoliCondonacion_RowDataBound"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Credito">
                                            <%--<ItemTemplate>
                                    <asp:Label ID="lblNumCreditoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITO")%> '></asp:Label>
                                </ItemTemplate>--%>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lblNumCreditoGRD" CommandName="numero_credito" runat="server" Text='<%# Eval ("NUMERO_CREDITO") %>' CommandArgument='<%# Container.DataItemIndex %>'/>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_SOCIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Condonación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCondonacionGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_CONDONACION")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodUsuGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreUsuGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValInterCondGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_INTERES_CONDONAR")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="% Interes Condonar">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPorcInterCondGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PORC_INTERES_CONDONAR")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValMoraCondGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_MORA_CONDONAR")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="% Mora Condonar">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPorcMoraCondGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PORC_MORA_CONDONAR")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACION")%> ' Height="50px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado Bandeja">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoBandejaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO_BANDEJA")%> ' Visible="false"></asp:Label>
                                                <asp:DropDownList ID="ddlEstadosGRD" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEstadosGRD_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" Value="-1">--seleccionar--</asp:ListItem>
                                                    <%--<asp:ListItem Value="P">Pendiente</asp:ListItem>--%>
                                                    <asp:ListItem Value="A">Aprobar</asp:ListItem>
                                                    <asp:ListItem Value="N">Negar</asp:ListItem>
                                                    <asp:ListItem Value="D">Devolver</asp:ListItem>
                                                    <asp:ListItem Value="E">Eliminar</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="guardar" Text="Guardar" ControlStyle-ForeColor="#000066" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--VERIFICACION DE CONDONACIONES-->
            <asp:LinkButton ID="LinkButton1" Style="display: none;" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
                OkControlID="btnOkay1" OnCancelScript="cancelAsigNumCuenta();"
                OnOkScript="OkayAsigNumCuenta();" PopupControlID="pnlAsigNumCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlAsigNumCuentas" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="top: 0px; left: 0px" class="modal-container col-4">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>Información de Condonación</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelAsigNumCuenta();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label6Info" runat="server" Text="SOCIO : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-8 caja" style="background: #ffffff">
                                                <asp:Label ID="lblmonbresocioInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label8Info" runat="server" Text="CODIGO : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblCodSocioInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label27Info" runat="server" Text="CREDITO : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblNumCreditoInfo" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label12Info" runat="server" Text="AGENCIA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblagenciaInfo" runat="server" Text="" ForeColor="#000066"> </asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label29Info" runat="server" Text="FECHA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblFechaCreditoInfo" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label28Info" runat="server" Text="DIAS MORA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lbldiasMoraInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label31Info" runat="server" Text="PROVISION PROYECTADA : " ForeColor="#000066" Font-Bold="true" CssClass="txt-small"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblprovProyectInfo" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label30Info" runat="server" Text="PROV. INICIAL : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblprovInicialInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label33Info" runat="server" Text="PROVISION ACTUAL : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblprovActualInfo" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="lbl1Info" runat="server" Text=" "></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label13Info" runat="server" Text="V. REAL" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label14Info" runat="server" Text="CONDONAR" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label15Info" runat="server" Text="A PAGAR" Font-Bold="true"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label32Info" runat="server" Text="CAPITAL : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #0094ff">
                                                <asp:Label ID="lblCapitalInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #0094ff">
                                                <asp:Label ID="Label35Info" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #0094ff">
                                                <asp:Label ID="lblCapitalPagarInfo" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label34Info" runat="server" Text="INTERES : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblinteresInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:TextBox ID="txtPorcentInteresInfo" runat="server" CssClass="col-10 txt-align-right" ForeColor="#000066" Font-Bold="true"  Enabled="false" >  </asp:TextBox></td>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblinteresPagarInfo" runat="server" Text="0.00" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"> </asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label40Info" runat="server" Text="MORA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="lblmoraInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:TextBox ID="txtPorcentMoraInfo" runat="server" CssClass="col-10 txt-align-right" ForeColor="#000066" Font-Bold="true" Enabled="false" ></asp:TextBox></td>
                                            </div>
                                            <div class="col-4 caja" style="background: #ffffff">
                                                <asp:Label ID="lblmoraPagarInfo" runat="server" Text="0.00" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label41Info" runat="server" Text="RUBROS : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ff6a00">
                                                <asp:Label ID="lblrubrosInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label45Info" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ff6a00">
                                                <asp:Label ID="lblrubrosPagarInfo" runat="server" Text="0.00" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label44Info" runat="server" Text="GESTION POR MORA : " ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #f6f105">
                                                <asp:Label ID="lblgestionMoraInfo" runat="server" Text="" ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="Label48Info" runat="server" Text=" " ForeColor="#000066"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #f6f105">
                                                <asp:Label ID="lblgestionMoraPagarInfo" runat="server" Text="0.00" ForeColor="#000066"></asp:Label>
                                            </div>
                                        </div>
                                    
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="LblIntDisInfo" runat="server" Text="INTERES DISTRI : " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ff6a00">
                                                <asp:Label ID="lbltotalintDisInfo" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #ffffff">
                                                <asp:Label ID="LblIntDisPagInfo" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #ff6a00">
                                                <asp:Label ID="lbltotalintDisPagarInfo" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-2 caja" style="background: #ffffff">
                                                    <asp:Label ID="lblNotiInfo" runat="server" Text="NOTIFICACIONES : " Font-Bold="true"></asp:Label>
                                                </div>
                                                <div class="col-2 caja" style="background: #f6f105">
                                                    <asp:Label ID="lblNotificacionesInfo" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>
                                                <div class="col-2 caja" style="background: #ffffff">
                                                    <asp:Label ID="lblNotiPagInfo" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                                </div>
                                                <div class="col-4 caja" style="background: #f6f105">
                                                    <asp:Label ID="lblNotificacionesPagarInfo" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-2 caja" style="background: #ffffff">
                                                    <asp:Label ID="lblJudiInfo" runat="server" Text="JUDICIAL : " Font-Bold="true"></asp:Label>
                                                </div>
                                                <div class="col-2 caja" style="background: #ff6a00">
                                                    <asp:Label ID="lblJudicialInfo" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>
                                                <div class="col-2 caja" style="background: #ffffff">
                                                    <asp:Label ID="lblJudipPagInfo" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                                </div>
                                                <div class="col-4 caja" style="background: #ff6a00">
                                                    <asp:Label ID="lblJudicialPagarInfo" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>
                                            </div>

                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label47Info" runat="server" Text="TOTAL : " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="lbltotalVRealInfo" runat="server" Text="" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2 caja" style="background: #9cfd28">
                                                <asp:Label ID="Label51Info" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-4 caja" style="background: #9cfd28">
                                                <asp:Label ID="lbltotalValorPagarInfo" runat="server" Text=" " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                        </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 20px">
                                    <div class="col-2 caja">
                                        <input id="btnOkay1" style="display: none;" value="Aceptar" type="button" class="col-10" />
                                        <asp:Button ID="bntOk11" runat="server" CssClass="col-10" Text="Aceptar"  />
                                    </div>
                                    <div class="col-1 caja" style="display: none">
                                        <input id="btnCancel1" value="Cancelar" type="button" />
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </asp:Panel>

            <input id="btnCance33" value="Cancel" type="button" style="display: none" />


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

