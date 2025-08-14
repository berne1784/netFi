<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="BandejaPrecancelacionPolizas.aspx.cs" Inherits="BandejaPrecancelacionPolizas" UICulture="es" Culture="es-MX" %>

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

            <contenttemplate>
                <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label7" runat="server" Text="BANDEJA DE POLIZAS A PRECANCELAR" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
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
                        <asp:GridView ID="grdBjaPolizaPrecancela" runat="server" CssClass="table" OnRowCommand="grdBjaPolizaPrecancela_RowCommand1" OnRowDataBound="grdBjaPolizaPrecancela_RowDataBound1"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="# Precancelación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumPrecancelacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "num_precancelacion")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucElabora" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "suc_elabora")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sucursal Elabora">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombSucElabora" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombsuc_elabora")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Código Certificado">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lblNumCertificado" CommandName="NumPrecancelacion" runat="server" Text='<%# Eval ("cod_certificado") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_socio")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombSocio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres_socio")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Monto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMonto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "monto")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tasa">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTasa" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tasa")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Plazo Días">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPlazoDias" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "dias_plazo")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaSolicitud" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_precancelacion")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Motivo Precancelación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMotivoPrecancela" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "motivo_precancela")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuSolicitud" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "usuario_solicitud")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario  Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombUsuSolicitud" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nomb_usuario_solicitud")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblClasePoliza" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "clase_poliza")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtObservacionesPoliza" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observacion")%> ' Height="50px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoBandejaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "estado_bandeja")%> ' Visible="false"></asp:Label>
                                        <asp:DropDownList ID="ddlEstadosGRD" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEstadosGRD_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Value="-1">--seleccionar--</asp:ListItem>
                                            <asp:ListItem Value="A">Aprobar</asp:ListItem>
                                            <asp:ListItem Value="N">Negar</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="guardar" Text="Guardar" ControlStyle-ForeColor="#000066" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </contenttemplate>


            <!--VERIFICACION DE CONDONACIONES-->
           <asp:LinkButton ID="LinkButton1" Style="display: none;" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
                OkControlID="btnOkay1" OnCancelScript="cancelAsigNumCuenta();"
                OnOkScript="OkayAsigNumCuenta();" PopupControlID="pnlAsigNumCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>-

           <asp:Panel ID="pnlAsigNumCuentas" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="top: 0px; left: 0px" class="modal-container col-7">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>Información de Certificado Depósito</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelAsigNumCuenta();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">

                        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="540px"
                            Width="100%" CssClass="tabs flex flex-wrap col-10" Style="margin-top: 5px">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Datos Socio">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-10 caja flex flex-wrap">
                                            <div class="col-10 flex flex-just-center">
                                                <asp:Label ID="Label3" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos Generales"></asp:Label>
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="Label4" runat="server" Text="Moneda: " CssClass="txt-small"></asp:Label><asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" TabIndex="2" Width="25px" CssClass="configuracionControles"></asp:TextBox><asp:DropDownList ID="lstMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="lstMoneda_SelectedIndexChanged" Width="90px" CssClass="configuracionControles"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label5" runat="server" Text="Actividad: " CssClass="txt-small"></asp:Label><br />
                                                <asp:TextBox ID="txtActividad" runat="server" TabIndex="3" ReadOnly="True" CssClass="col-1"></asp:TextBox><asp:TextBox ID="txtNombreActividad" runat="server" ReadOnly="True" CssClass="col-8"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label6" runat="server" Text="Producto: " CssClass="txt-small"></asp:Label><br />
                                                <asp:TextBox ID="txtProducto" runat="server" ReadOnly="True" TabIndex="4" CssClass="col-1"></asp:TextBox><asp:TextBox ID="txtNombreProducto" runat="server" CssClass="col-8"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label8" runat="server" Text="Secuencial: " CssClass="txt-small"></asp:Label><br />
                                                <asp:TextBox ID="txtSecuencial" ForeColor="#000066" Font-Bold="true" runat="server" ReadOnly="True" CssClass="txt-medium col-10"></asp:TextBox>

                                            </div>
                                            <div class="col-2 txt-align-center" style="margin-left: 5px; width: 15%">
                                                <asp:Label ID="Label9" runat="server" Text="Cod. del Certificado: " CssClass="txt-small"></asp:Label><br />
                                                <asp:TextBox ID="txtCodigoCertificado" ForeColor="#000066" Font-Bold="true" runat="server" ReadOnly="True" TabIndex="1" CssClass="txt-medium col-5"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label1" runat="server" Text="Estado: " CssClass="txt-small"></asp:Label><br />
                                                <asp:Label ID="lblEstadoPoliza" runat="server"  CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                                <asp:Label ID="lblOriginal" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblCopia" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblPagCopia" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblNumeroCuenta" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblCodProdSelec" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblTieneLicitud" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblSecuenciaLicitud" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblCambiaTasa" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblModificaBeneficiario" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblNumRegEdicion" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblCodigoUsuarioAsesor" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblEstadoImpDebito" runat="server" Style="display: none"></asp:Label>

                                                <asp:Label ID="lblCodSocioPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblCodPolizaPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblFechaPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblMotivoPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblClasePolizaPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblEstadoBandejaPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblObservacionPrecancela" runat="server" Style="display: none"></asp:Label>
                                                <asp:Label ID="lblNombSocioPrecancela" runat="server" Style="display: none"></asp:Label>

                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label39" runat="server" Text="Est.Auto."></asp:Label><br />
                                                <asp:LinkButton ID="lnkEstadoAtoriza" runat="server" CssClass="txt-medium" Font-Bold="true"></asp:LinkButton><asp:Label ID="lblEstadAutorizaAux" runat="server" Visible="false" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-wrap caja" style="margin-top: 10px">
                                            <div class="col-10 txt-align-center">
                                                <asp:Label ID="Label12" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true" Text="Datos del Socio"></asp:Label>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="Label10" runat="server" CssClass="txt-small" Text="Socio: "></asp:Label>
                                                <asp:TextBox ID="txtSocio" runat="server" TabIndex="5" OnBlur="CargarDatos()" CssClass="col-1" Enabled="false"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreSocio" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                            </div>
                                            <div class="col-3">
                                                <asp:Label ID="Label2" runat="server" Text="Numero ID: " CssClass="txt-small"></asp:Label><asp:TextBox ID="txtNumeroID" runat="server" Enabled="False" CssClass="col-4"></asp:TextBox><asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label13" runat="server" Text="Tipo Persona: " CssClass="txt-small"></asp:Label><asp:TextBox ID="txtTipoPersona" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                                <asp:Label ID="lblInsFinan" runat="server" Style="display: none"></asp:Label>
                                                <asp:TextBox ID="txtinstitucionfinanciera" runat="server" Style="display: none" CssClass="col-2"></asp:TextBox>
                                            </div>
                                            <div class="col-10 txt-medium txt-align-left" style="margin-top: 10px">
                                                <asp:Label ID="Label14" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Cuentas"></asp:Label>
                                            </div>
                                            <div class="col-10" style="margin-top: 10px">
                                                <div style="overflow-y: scroll; height: 150px" class="tablaFija">
                                                    <asp:GridView ID="grdCuentas" runat="server" AutoGenerateColumns="False" GridLines="None" Width="100%" EmptyDataText="El socio no tiene cuentas asigandadas..."
                                                        CssClass="table" HeaderStyle-CssClass="tableHeader tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Producto" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCodProd" Text='<%# Eval("codigo_producto") %>'
                                                                        ReadOnly="true" Width='80px' runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="#Cuenta" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtNumCuenta" Text='<%# Eval("cuen_numero_cuenta") %>'
                                                                        ReadOnly="true" Width='80px' runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="# Cuenta" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="cuen_nombre" HeaderText="Sinónimo" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="cuen_nombre_bene" HeaderText="Nombre Ben" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="cuen_saldo_disp" HeaderText="Saldo Act." ItemStyle-HorizontalAlign="Center" />
                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:RadioButton ID="optSeleccionar" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);"
                                                                        Text="Selec" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Negociación" >
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <asp:Panel ID="Panel2" runat="server">
                                            <div class="col-10 flex flex-just-center" style="display: none">
                                                <asp:Label ID="Label15" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big" Text="Negociación"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja flex flex-wrap" runat="server" id="divConfigTasas">
                                                    <%--<asp:Panel ID="pnlConfigTasas" CssClass="col-10 flex flex-wrap" runat="server">--%>
                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                            <div class="col-5">
                                                                <asp:Label ID="Label43" runat="server" Text="Tipo Poliza:"></asp:Label><br />
                                                                <asp:TextBox ID="txtCoditoTipoPoliza" CssClass="col-2" runat="server" Enabled="false"></asp:TextBox><asp:DropDownList ID="ddlTpoPoliza" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTpoPoliza_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                                                            </div>
                                                            
                                                            <div class="col-3" id="divDatosPolizaCancelada" runat="server">
                                                                <asp:Label ID="Label44" runat="server" Text="Poliza Nro:"></asp:Label><br />
                                                                <asp:TextBox ID="txtCodigoPolizaCancelada" runat="server" CssClass="col-4" Enabled="false" ></asp:TextBox>
                                                            </div>
                                                            <div class="col-2" id="divCapitalPoliza" runat="server" style="display: none">
                                                                <asp:Label ID="Label46" runat="server" Text="Capital Póliza"></asp:Label><br />
                                                                <asp:Label ID="lblCapitalPolizaANT" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="col-2" style="margin-right: 5px; margin-top: 5px">
                                                            <asp:Label ID="Label16" runat="server" Text="Capital" CssClass="txt-small"></asp:Label><br />
                                                            <asp:TextBox ID="txtCapital" runat="server" OnBlur="CargarDatos22()" TabIndex="6" CssClass="col-10" Enabled="false"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCapital"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:Button ID="btnCapiltal" runat="server" Text="Button" OnClick="btnCapiltal_Click" Style="display: none" />
                                                        </div>
                                                        <div class="col-2" style="margin-right: 5px; margin-top: 5px">
                                                            <asp:Label ID="Label17" runat="server" Text="Dias Plazo" CssClass="txt-small"></asp:Label><br />
                                                            <asp:TextBox ID="txtDiasPlazo" runat="server" OnBlur="CargarDatos2()" TabIndex="7" CssClass="col-10" Enabled="false"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtDiasPlazo"
                                                                FilterType="Custom, Numbers" runat="server">
                                                            </asp:FilteredTextBoxExtender>
                                                        </div>
                                                        <div id="divTasaInteres" runat="server" class="col-2" style="margin-right: 5px; margin-top: 5px">
                                                            <asp:Label ID="Label18" runat="server" Text="Tasa Interes" CssClass="txt-small"></asp:Label><br />
                                                            <asp:TextBox ID="txtTazaInteres" runat="server" CssClass="col-10" OnTextChanged="txtTazaInteres_TextChanged" AutoPostBack="True" Enabled="false"></asp:TextBox><br />
                                                        </div>
                                                        <div class="col-3" style="margin-top: 5px">
                                                            <asp:Label ID="lbltipo" runat="server" CssClass="txt-small">Forma de Pago Int:</asp:Label><br />
                                                            <asp:DropDownList ID="cmbTipo" runat="server" AutoPostBack="True"
                                                                OnSelectedIndexChanged="cmbTipo_SelectedIndexChanged" CssClass="col-10">
                                                            </asp:DropDownList><asp:TextBox ID="txtTipo" runat="server" AutoPostBack="True" Enabled="False"
                                                                OnTextChanged="txtTipo_TextChanged" Visible="False"></asp:TextBox>
                                                        </div>
                                                        <div class="col-10 flex flex-wrap" runat="server" id="divObsTasa">
                                                            <div class="col-5">
                                                                <asp:Label ID="Label38" runat="server" Text="Observaciones"></asp:Label><br />
                                                                <asp:TextBox ID="txtObservacionesCambioTasa" CssClass="col-9" TextMode="MultiLine" Height="40px" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="col-5" id="div_Exception" runat="server">
                                                                <asp:Label ID="Label42" runat="server" Text="Excepciones"></asp:Label><br />
                                                                <asp:DropDownList ID="ddlExcepciones" CssClass="col-9" runat="server"></asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:Label ID="Label19" runat="server" Text="Referido por" CssClass="txt-small"></asp:Label><br />
                                                            <asp:TextBox ID="txtCodRef" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodRef_TextChanged"></asp:TextBox>
                                                            <asp:DropDownList ID="cmbUsuarios" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="cmbUsuarios_TextChanged"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:Label ID="lblPorcentajes" runat="server" CssClass="txt-small" Text="Porcentajes"
                                                                Visible="False"></asp:Label><br />
                                                            <asp:TextBox ID="txtCodPorcentaje" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCodPorcentaje_TextChanged" Enabled="False" Visible="False"></asp:TextBox><asp:DropDownList ID="cmbPorcentajes" runat="server" AutoPostBack="True"
                                                                CssClass="col-7" OnSelectedIndexChanged="cmbPorcentajes_SelectedIndexChanged" OnTextChanged="cmbPorcentajes_TextChanged" Visible="False">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:CheckBox ID="chkRetencion" runat="server" Text="Con Retención" TextAlign="Left" AutoPostBack="True"
                                                                OnCheckedChanged="chkRetencion_CheckedChanged" TabIndex="8" CssClass="txt-small col-10" />
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:CheckBox ID="chkRenovacion" runat="server" CssClass="txt-small col-10" TabIndex="11" Text="Renovación" TextAlign="Left" />
                                                        </div>
                                                    <%--</asp:Panel>--%>
                                                </div>
                                                <div class="col-5 caja flex flex-wrap">
                                                    <div class="col-10 txt-align-left">
                                                        <asp:Label ID="Label26" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Parametros de Certificación"></asp:Label>
                                                    </div>
                                                    <div style="overflow-y: scroll; height: 120px; width: 100%" class="tablaFija">
                                                        <asp:GridView ID="grdParametros" Width="100%" runat="server" AutoGenerateColumns="False" GridLines="None"
                                                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                            <Columns>
                                                                <asp:BoundField DataField="codigo_capta_vista" HeaderText="Codigo" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="tasa" HeaderText="Tasa" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="periodicidad" HeaderText="Periocidad" ItemStyle-HorizontalAlign="Center" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div class="col-5 caja flex flex-wrap flex-just-s-between">
                                                    <div class="col-10 txt-align-left">
                                                        <asp:Label ID="Label25" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Total"></asp:Label>
                                                    </div>
                                                    <div class="col-4 flex flex-just-s-between">
                                                        <asp:Label ID="Label20" runat="server" Text="Interes" CssClass="txt-small"></asp:Label><asp:TextBox ID="txtTotalInteres" runat="server" ReadOnly="True" CssClass="col-6 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5 flex flex-just-s-between">
                                                        <asp:Label ID="Label21" runat="server" Text="Ret. Imp. Pago Int." CssClass="txt-small"></asp:Label><asp:TextBox ID="txtTotalRetImpPagoInt" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                    </div>

                                                    <div class="col-4 flex flex-just-s-between" style="margin-top: 5px">
                                                        <asp:Label ID="lblCertAportacion" runat="server" Text="Cert. Aportación:" CssClass="txt-small"></asp:Label>
                                                        <asp:TextBox ID="txtCertAportacion" runat="server" ReadOnly="True" CssClass="col-4 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5 flex flex-just-s-between" style="margin-top: 5px">
                                                        <asp:Label ID="lblIntMensual" runat="server" Text="Interes Mensual" CssClass="txt-small"></asp:Label><asp:TextBox ID="txtTotalIntMensual" runat="server" ReadOnly="True" CssClass="col-5 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-4 flex flex-just-s-between" style="margin-top: 5px">
                                                        <asp:Label ID="Label22" runat="server" Text="Total" CssClass="txt-small"></asp:Label>
                                                        <asp:TextBox ID="txtTotalTotal" runat="server" ReadOnly="True" CssClass="col-6 txt-medium" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                    </div>


                                                </div>
                                                <div class="col-5 caja flex flex-wrap">
                                                    <div class="col-10 txt-align-left">
                                                        <asp:Label ID="Label23" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Fecha de Captación y de Vencimiento"></asp:Label>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label24" runat="server" Text="Captación:" CssClass="txt-small"></asp:Label>
                                                        </div>
                                                        <div>
                                                            <asp:TextBox ID="txtFechaCaptacion" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label27" runat="server" Text="Vencimiento:" CssClass="txt-small"></asp:Label>
                                                        </div>
                                                        <div>
                                                            <asp:TextBox ID="txtFechaVencimiento" runat="server" ReadOnly="True" CssClass="txt-medium col-10" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                                                        </div>
                                                        <div style="margin-left: 10px">
                                                            <asp:Label ID="lblDia" runat="server" ForeColor="#000066" CssClass="txt-big" Font-Bold="true"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <div class="col-10 txt-align-left">
                                                        <asp:Label ID="Label28" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Otros Beneficiarios para el Certificado de Depósito"></asp:Label>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px"></div>
                                                    <div class="col-10 caja">
                                                        <div id="divScrollUsuPermisos" onscroll="saveScrollPosUsuPermisos();" class="tablaFija" style="max-height: 520px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                            <asp:GridView ID="grdbeneficiarios" Width="100%" runat="server" CssClass="table"
                                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False"
                                                                EmptyDataText="No existe registros..." >
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Cedula">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCedula" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cedula") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Nombres">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNombres" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Parentesco">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblParentesco" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"parentesco") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="CodParentesco">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCodigoParentesco" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cod_parentesco") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--<asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />--%>
                                                                    <%--<asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                                        <ItemStyle ForeColor="#CC0000" />
                                                                    </asp:ButtonField>--%>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 20px">
                            <div class="col-2 caja">
                                <input id="btnOkay1" style="display: none;" value="Aceptar" type="button" class="col-10" />
                                <asp:Button ID="bntOk11" runat="server" CssClass="col-10" Text="Aceptar" />
                            </div>
                            <div class="col-1 caja" style="display: none">
                                <input id="btnCancel1" value="Cancelar" type="button" />
                            </div>
                        </div>
                    </div>
                </div>
           </asp:Panel>

            <input id="btnCance33" value="Cancel" type="button" style="display: none" />


            <Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none"/>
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


    <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

    <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
    
</asp:Content>

