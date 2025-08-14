<%@ Page Title="Reimpresión de Libretas" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="reimpresionLibreta.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/jscript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono   

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

        function NewExpanseOkay() {

            document.getElementById('<%=txtCuenta1.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            //document.getElementById('<=txtCuenta1.ClientID %>').value = "";

        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

		function cancelAsigNumCuenta() {
			window.parent.document.getElementById('btnOkay2').click();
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

                 alert(options);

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
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCabecera" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCara1" runat="server" />
            <uc1:OKMessageBox ID="OKCartolaCara2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">

                <!--DATOS GENERALES-->
                <div class="col-4 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label1" runat="server" Text="Datos Generales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Moneda:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="col-2"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoneda0" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>

                            <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="col-4"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Producto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtProducto_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtProducto_FilteredTextBoxExtender" runat="server" TargetControlID="txtProducto" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>

                            <asp:DropDownList ID="cmbProducto" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="cmbProducto_TextChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCuenta1" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCuenta1_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCuenta1" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>

                            <asp:TextBox ID="txtCuenta2" runat="server" ForeColor="#0000CC" CssClass="col-6"></asp:TextBox>

                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />

                            <asp:ModalPopupExtender
                                runat="server"
                                CancelControlID="btnCancel"
                                OkControlID="btnOkay"
                                PopupControlID="Panel1"
                                Drag="true"
                                OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();"
                                ID="btnBuscaSocio_ModalPopupExtender"
                                TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Origen Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtOriCuenta1" runat="server" ForeColor="#0000CC" CssClass="col-1"></asp:TextBox>

                            <asp:TextBox ID="txtOriCuenta2" runat="server" CssClass="col-3" ForeColor="#0000CC"></asp:TextBox>

                            <asp:TextBox ID="txtOriCuenta3" runat="server" ForeColor="#0000CC" CssClass="col-1"></asp:TextBox>

                            <asp:TextBox ID="txtOriCuenta4" runat="server" CssClass="col-3" ForeColor="#0000CC"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Num. Libreta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumLibreta" runat="server" ForeColor="#0000CC" CssClass="col-3"></asp:TextBox>

                            <asp:Button ID="btnCargarLibretas" runat="server" OnClick="btnCargarLibretas_Click" Text="..." CssClass="botonesAbrePopUp" />

                            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
                            <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton4"
                                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar" OnCancelScript="btnCancelLC" CancelControlID="btnCancelLC"
                                PopupControlID="pnlCargarCuentas" runat="server">
                            </asp:ModalPopupExtender>
                        </div>
						
                    </div>
                    <br>
				<div id="divAsignacionLibreta" runat="server" class="col-10 caja">
					<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
						<div class="col-2">
							<asp:Label ID="lblNumLibAsigna" runat="server" Text="# Libreta Asignada:"></asp:Label>
						</div>
						<div class="col-8">
							<asp:LinkButton ID="LinkButton1" Style="display: none;" runat="server">......</asp:LinkButton>

							<asp:TextBox ID="txtNumLibAsigna" runat="server" ForeColor="#0000CC" CssClass="col-3"></asp:TextBox>
							<asp:Button ID="btnAsignaNumLib" runat="server" OnClick="btnAsignaNumLib_Click" Text="..." CssClass="botonesAbrePopUp" />

							<asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
								BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
								OkControlID="btnOkay2" OnCancelScript="cancelAsigNumCuenta();"
								OnOkScript="OkayAsigNumCuenta();" PopupControlID="pnlAsigNumCuentas"
								TargetControlID="LinkButton1">
							</asp:ModalPopupExtender>

							<!--ASIGANCION NUMERO DE LIBRESTAS-->
							<asp:Panel ID="pnlAsigNumCuentas" runat="server" CssClass="modal">
								<div id="DivEfectivo" style="top: 0px; left: 0px" class="modal-container col-4">
									<div class="modal-header" id="PopupHeader">
										<div class="TitlebarLeft">
											<h2>Asignación Número Libreta</h2>
										</div>
										<div class="TitlebarRight" onclick="cancelAsigNumCuenta();">
											<span class="fa fa-times-circle modal-close color-desire txt-big"></span>
										</div>
									</div>
									<div class="modal-content">
										<asp:UpdatePanel ID="UpdatePanel2" runat="server">
											<ContentTemplate>
												<div class="col-10 flex flex-just-s-between flex-align-items-center">
													<div class="col-2">
														<asp:Label ID="Label23" runat="server" Text="Número Libreta"></asp:Label>
													</div>
													<div class="col-2">
														<asp:TextBox ID="txtNumCuentaAsigLib" CssClass="col-9" runat="server"></asp:TextBox>
													</div>
													<div class="col-2">
														<asp:Label ID="Label24" runat="server" Text="Codigo Producto"></asp:Label>
													</div>
													<div class="col-2">
														<asp:TextBox ID="txtCodProdAsigLib" CssClass="col-9" runat="server"></asp:TextBox>
													</div>
												</div>

												<div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 20px">
													<div class="col-3">
														<asp:Label ID="Label25" runat="server" Text="Número de Libreta:"></asp:Label>
													</div>
													<div class="col-2">
														<asp:TextBox ID="txtNumLibAsignada" runat="server" CssClass="col-9"></asp:TextBox>
													</div>
												</div>

												<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
													<asp:Label ID="lblMensaje2" runat="server" ForeColor="Red" Style="font-size: large; font-weight: 700; font-family: 'Times New Roman', Times, serif"></asp:Label>
												</div>

												<div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 20px">
													<div class="col-2 caja">
														<input id="btnOkay2" style="display: none;" value="Aceptar" type="button" class="col-10" />
														<asp:Button ID="bntOk11" runat="server" CssClass="col-10" Text="Aceptar" OnClick="bntOk11_Click" />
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
						</div>
					</div>
				</div>

                </div>
                <!--DATOS DEL SOCIO Y DE LA CUENTA-->
                <div class="col-4 caja">
                    <div id="fsocio" runat="server" class="col-10">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label7" runat="server" Text="Datos del Socio y de la Cuenta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Socio:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNumeroCliente" runat="server" ForeColor="#0000CC" CssClass="col-2"></asp:TextBox>

                                <asp:TextBox ID="txtCliente" runat="server" AutoPostBack="True" CssClass="col-7" ForeColor="#0000CC"></asp:TextBox>
                                <asp:TextBox ID="esconde" runat="server" Width="10px" Visible="false" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Cédula/RUC:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtId" runat="server" CssClass="col-5" ForeColor="#0000CC"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtId_FilteredTextBoxExtender" runat="server" TargetControlID="txtId" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Sinónimo Cuenta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtSinomCuen" runat="server" CssClass="col-3" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Benef.Cuenta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtBenefCuenta" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Cédula/RUC B.:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCedulaBenef" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label13" runat="server" Text="Estado Cuenta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtEstadoCu" runat="server" CssClass="col-2" ForeColor="#0000CC"></asp:TextBox>
                                <asp:TextBox ID="txtEstadoCu2" runat="server" CssClass="col-7" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="flex flex-align-items-center flex-just-s-between col-10" style="margin-top: 10px">
                            <div class="col-2">
                                <asp:Label ID="Label26" runat="server" Text="Canal"></asp:Label>
                            </div>
                            <div class="col-8">
                                <div id="divCanal" runat="server" class="col-4 caja">
                                    <asp:Label ID="lblCanal" CssClass="col-10 flex flex-just-center" Font-Bold="true" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoCanal" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblEmail" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblNumeroCelular" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-2 caja">

                    <!--FIRMANTES-->
                    <div class="col-10" id="ffirma" runat="server">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label14" runat="server" Text="Firmantes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label15" runat="server" Text="Cédula:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCedulaFir" runat="server" CssClass="col-5"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtCedulaFir" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label16" runat="server" Text="Nombre:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNombresFir" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 caja" style="margin-top: 5px">
                            <div class="col-10">
                                <label class="checkbox">
                                    <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                    <strong class="txt-small">Impresora por defecto</strong>
                                </label>
                                <div id="loadPrinters" class="col-10">
                                    <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                </div>
                            </div>
                            <div class="col-10">

                                <div id="installedPrinters" style="visibility: hidden">
                                    <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                                    <select name="installedPrinterName" id="installedPrinterName"></select>
                                </div>

                                <input id="Button2" type="button" style="font-size: 1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="false" />
                            </div>
                        </div>

                    </div>
                </div>

                <div class="col-10 flex flex-wrap">
                    <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                    <br />
                    <div class="col-7 caja">
                        <asp:Panel ID="vegrill" runat="server" Height="240px" Width="100%" ScrollBars="Vertical" CssClass="tablaFija">
                            <asp:GridView ID="grdTransaCheq" runat="server" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                CssClass="table"
                                AutoGenerateColumns="False">
                                <Columns>
                                    <asp:BoundField DataField="FECHA_TRANSA" HeaderText="Fecha Trans" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ABREVIADO" HeaderText="Transacción" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="EFECTIVO_INGRESO" HeaderText="Efectivo I" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="CHEQUE_INGRESO" HeaderText="Cheques I" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="EFECTIVO_EGRESO" HeaderText="Efectivo E" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="CHEQUE_EGRESO" HeaderText="Cheques E" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="TOTAL" HeaderText="Total" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="SALDO" HeaderText="Saldo" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="CUEN_NUMERO_LIBRETA" HeaderText="# Libreta" ItemStyle-HorizontalAlign="Center" />

                                    <asp:TemplateField HeaderText="SL">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtImpLinea" runat="server" Width="25px" CssClass="configuracionControles" MaxLength="1"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6"
                                                runat="server"
                                                TargetControlID="txtImpLinea"
                                                ValidChars="UIFuif*"
                                                FilterType="Custom">
                                            </asp:FilteredTextBoxExtender>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="MOVI_NUM_LINEA" HeaderText="NL" />

                                </Columns>
                            </asp:GridView>

                        </asp:Panel>
                    </div>
                    <div class="col-3 caja">
                        <div class="col-10" id="treimp" runat="server">
                            <div class="col-10 txt-align-center caja">
                                <asp:Label ID="Label17" runat="server" Text="Opciones para ejecutar impresión (SL)"></asp:Label>
                            </div>
                            <div class="col-10 caja txt-align-left">
                                <asp:Label ID="Label18" runat="server" Text="U-Imprimir una sola linea"></asp:Label>
                                <br />
                                <asp:Label ID="Label19" runat="server" Text="I-Linea donde empieza la impresión"></asp:Label>
                                <br />
                                <asp:Label ID="Label20" runat="server" Text="F-Linea donde termina la impresión"></asp:Label>
                                <br />
                                <asp:Label ID="Label21" runat="server" Text="*-Imprime desde esta linea en adelante"></asp:Label>
                            </div>

                            <div class="col-10 caja txt-align-center">
                                <asp:Label ID="Label22" runat="server" Text="Pulse para Ejecutar impresión." Visible="false"></asp:Label>
                                <asp:Button ID="btnImprimir" runat="server" CssClass="col-10" Text="Imprimir" OnClick="btnImprimir_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:LinkButton ID="lnkbaja" runat="server" CssClass="txt-small" Text="bajar cliente de impresión..." OnClick="lnkbaja_Click"></asp:LinkButton>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
            <div style="display: none">
                <asp:TextBox ID="sComodinInO" runat="server" Width="10px" Visible="false"></asp:TextBox>
                <asp:TextBox ID="sNumLineaInO" runat="server" Width="10px" Visible="false"></asp:TextBox>
                <asp:TextBox ID="sComodinFiO" runat="server" Width="10px" Visible="false"></asp:TextBox>
                <asp:TextBox ID="sNumLineaFiO" runat="server" Width="10px" Visible="false"></asp:TextBox>
                <asp:TextBox ID="sUU" runat="server" Width="10px" Visible="false"></asp:TextBox>
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%=txtProducto.Text%>&moneda=<%= txtMoneda0.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />

            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

            <asp:Panel ID="pnlCargarCuentas" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-4">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Numero de Libretas</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                            <span class="modal-close fa fa-times-circle color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 tablaFija" style="overflow-y: scroll; height: 300px">
                            <asp:GridView ID="grdNumLibretas" runat="server" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                AutoGenerateColumns="False" CssClass="table" OnRowCommand="grdNumLibretas_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Datos" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumLibreta" Text='<%# Eval("CUEN_NUMERO_LIBRETA") %>' Visible="false" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CUEN_NUMERO_LIBRETA" HeaderText="Num.Libreta" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <input id="btnOkpnlBuscar" value="Cancelar" type="button" class="botonesFormularios" style="display: none" />
                        <input id="btnCancelLC" value="Cancelar2" type="button" class="botonesFormularios" style="display: none" />
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
