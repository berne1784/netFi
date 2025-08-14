<%@ Page Language="C#" Title="Certificado para Socio" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="CertificadoSocios.aspx.cs" Inherits="CertificadoSocios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%=txtCodSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnBuscar.UniqueID %>", "");
        }

        function Cancelari() {
            //document.getElementById('<= txtCodSocio.ClientID %>').value = "";
        }

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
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
                alert("Ninguna impresora instalada en su sistema.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
             alert("Ninguna impresora instalada en su sistema.");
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
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
			<div>
				<asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="0" Style="height: auto;"
					Width="100%" CssClass="tabs flex flex-wrap col-10">
					<asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CERTIFICADOS PARA SOCIOS">

						<HeaderTemplate>CERTIFICADOS PARA SOCIOS</HeaderTemplate>
						<ContentTemplate>
							<asp:UpdatePanel ID="updCertificado" runat="server">
								<ContentTemplate>
									<div class="col-10 txt-align-center caja">
										<asp:Label ID="Label4" runat="server" Text="CERTIFICADO PARA SOCIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>

										<div class="col-10 flex flex-wrap caja">
											<div class="col-1">
												<asp:Label ID="Label2" runat="server" Text="SOCIO: "></asp:Label>
											</div>
											<div class="col-4">
												<asp:TextBox ID="txtCodSocio" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodSocio_TextChanged" Font-Bold="True"></asp:TextBox>

												<asp:TextBox ID="txtNomSocio" runat="server" CssClass="col-7" Font-Bold="True"></asp:TextBox>

												<asp:Button ID="btnBuscaSocio" runat="server" Text="..." />

												<asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
													BackgroundCssClass="ModalPopupBG"
													CancelControlID="btnCanceli" OkControlID="btnOkayi"
													PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
													TargetControlID="btnBuscaSocio">
												</asp:ModalPopupExtender>


												<div class="popup_Buttons" style="display: none">
													<input id="btnOkay_1" value="Done" type="button" />
													<input id="btnCancel_1" value="Cancel" type="button" />
													<input id="btnCanceli" value="Cancel" type="button" />
													<input id="btnOkayi" value="Cancel" type="button" />
												</div>

												<div id="Div1" style="display: none;">
													<iframe id="Iframe4" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
												</div>
												<input id="Hiddeni" type="hidden" />
												<input id="Nombre" type="hidden" />
											</div>
											<div class="col-2">
												<asp:Button ID="btnRegresar" runat="server" CssClass="col-10" OnClick="btnRegresar_Click" Text="REGRESAR" Visible="False" />
											</div>
											<div style="display: none">
												<asp:Button ID="btnBuscar" runat="server" OnClick="btnBuscar_Click" Text="Button" Style="display: none" />
											</div>
										</div>

										<div class="col-10 flex flex-wrap">
											<div class="col-5 caja">
												<asp:GridView ID="grdDatosSocio" runat="server" CssClass="table" PageSize="5" Width="100%"
													AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
													<Columns>
														<asp:BoundField DataField="codigo_socio" HeaderText="Cod. Socio" />
														<asp:BoundField DataField="MCLI_NUMERO_ID" HeaderText="Id./Ruc" />
														<asp:BoundField DataField="NOMBRES" HeaderText="Nombres Socio" />
														<asp:BoundField DataField="EMAIL" HeaderText="Email" />
														<asp:BoundField DataField="Telefono" HeaderText="Celular" />
													</Columns>
													<PagerSettings FirstPageImageUrl="~/imagenes/control_start_blue.png" LastPageImageUrl="~/imagenes/control_end_blue.png" Mode="NextPreviousFirstLast" NextPageImageUrl="~/imagenes/control_fastforward_blue.png" PageButtonCount="20" PreviousPageImageUrl="~/imagenes/control_rewind_blue.png" />
												</asp:GridView>
											</div>

											<div class="col-5 caja">
												<div class="col-10 flex flex-wrap flex-align-items-center">
													<div class="col-2">
														<asp:Label ID="Label1" runat="server" Text="Tipo de Certifcado:"></asp:Label>
													</div>
													<div class="col-6">
														<asp:DropDownList ID="ddlTipoCertificado" runat="server" CssClass="col-4" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoCertificado_SelectedIndexChanged">
															<asp:ListItem Value="1">SALDOS</asp:ListItem>
															<asp:ListItem Value="2">CUENTA ACTIVA</asp:ListItem>
															<asp:ListItem Value="3">CREDITO</asp:ListItem>
														</asp:DropDownList>
													</div>
												</div>

												<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
													<div class="col-2">
														<asp:Label ID="Label3" runat="server" Text="Periodicidad:"></asp:Label>
													</div>
													<div class="col-6">
														<asp:DropDownList ID="ddlPeriodicidad" runat="server" CssClass="col-4">
															<asp:ListItem Value="0">Seleccionar</asp:ListItem>
															<asp:ListItem Value="M">MENSUAL</asp:ListItem>
															<asp:ListItem Value="B">BIMENSUAL</asp:ListItem>
															<asp:ListItem Value="T">TRIMESTRAL</asp:ListItem>
															<asp:ListItem Value="S">SEMESTRAL</asp:ListItem>
															<asp:ListItem Value="A">ANUAL</asp:ListItem>
														</asp:DropDownList>
													</div>
												</div>

												<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
													<div class="col-2">
														<asp:Label ID="Label5" runat="server" Text="Cuentas a Escoger para Débito:" Visible="false"></asp:Label>
														<asp:Label ID="Label6" runat="server" Text="Cuentas a Escoger :" Visible="false"></asp:Label>
														<asp:Label ID="lblCedEscoger" runat="server" Text="Escoger C.I. Socio:" Style="display: none"></asp:Label>
													</div>
													<div class="col-6">
														<asp:DropDownList ID="ddlCtasSocios" runat="server" CssClass="col-4" AutoPostBack="true" OnSelectedIndexChanged="ddlCtasSocios_SelectedIndexChanged" Visible="false">
														</asp:DropDownList>

													</div>
													<div class="col-2 flex flex-wrap flex-align-content-start" style="margin-top: 5px">
														<asp:Label ID="lblTipoCta" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
													</div>
												</div>

												<div class="col-10 flex flex-just-center" style="margin-top: 5px">
													<div class="caja col-3">
														<asp:Button ID="btnImpCertificado" runat="server" CssClass="col-10 bg-high-blue" OnClick="btnImpCertificado_Click" Text="Imprimir Certificado" Visible="False" />
													</div>
													<div class="caja col-3">
														<asp:Button ID="Button5" runat="server" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" OnClick="Button5_Click" Text="Guardar" Visible="False" />
													</div>
												</div>
											</div>

											<div style="display: none">
												<asp:Label ID="lblMensaje" runat="server"></asp:Label>
												<asp:Label ID="lblCodRamdom" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblCedula" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblCodEncriptado" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblTelef" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblEmail" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblTipoPersona" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblNombreMenorEdad" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblCedulaMenorEdad" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblCuenFechaApertura" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblCodigoProducto" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblSucSocio" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblNumTransaccion" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblFecha" runat="server" Visible="False"></asp:Label>
												<asp:Label ID="lblContadorImpresion" runat="server" Visible="False"></asp:Label>
											</div>
										</div>
									</div>
								</ContentTemplate>
								<Triggers>
									<asp:PostBackTrigger ControlID="btnImpCertificado" />
								</Triggers>
							</asp:UpdatePanel>
						</ContentTemplate>
					</asp:TabPanel>

					<asp:TabPanel ID="TabPanel2" runat="server" HeaderText="RE-IMPRESIÓN CERTIFICADOS">
						<HeaderTemplate>
							RE-IMPRESIÓN CERTIFICADOS SOCIOS
						</HeaderTemplate>

						<ContentTemplate>
							<asp:UpdatePanel ID="UpdReimpCertifcado" runat="server">
								<ContentTemplate>
									<div class="col-10 txt-align-center caja">
										<asp:Label ID="Label7" runat="server" Text="Re-Impresión Certificados para Socios" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
										<div class="col-2 txt-align-center caja">
											<asp:Button ID="btnReImpCert" runat="server" CssClass="col-10" Text="Imp.Certificado" OnClick="btnReImpCert_Click" />
										</div>
										<div class="col-10 flex flex-wrap caja">
											<div id="divOpciones" onscroll="saveScrollPosOpSis();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
												<asp:GridView ID="grdCertificadosImpresos" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
													HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay registros..." >
													<Columns>
														<asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
															<ItemTemplate>
																<asp:CheckBox ID="chkSelec"
																	runat="server" AutoPostBack="true" />
															</ItemTemplate>
															<ItemStyle HorizontalAlign="Center" />
														</asp:TemplateField>

														<asp:TemplateField HeaderText="CUENTA">
															<ItemTemplate>
																<asp:Label ID="lblNumCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUEN_NUMERO_CUENTA") %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>
														<asp:TemplateField HeaderText="#MOVIMIENTO">
															<ItemTemplate>
																<asp:Label ID="lblMovimiento" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOVIMIENTO") %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="SOLICITANTE">
															<ItemTemplate>
																<asp:Label ID="lblnombempleado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_SOCIO") %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="ID.SOLICITANTE">
															<ItemTemplate>
																<asp:Label ID="lblSolicitante" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CEDULA_SOCIO") %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="FECHA TRANSACCIÓN" SortExpression="dd/mm/yyyy">
															<ItemTemplate>
																<asp:Label ID="lblfechaTransa" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"MOVI_FECHA_TRANSA")).ToShortDateString() %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="FECHA SISTEMA" SortExpression="dd/mm/yyyy">
															<ItemTemplate>
																<asp:Label ID="lblfechaSis" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"MOVI_FECHA_SISTEMA")).ToShortDateString() %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="VALOR">
															<ItemTemplate>
																<asp:Label ID="lblValor" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MOVI_TOTAL_TRANSA") %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="OBSERVACIÓN" >
															<ItemTemplate>
																<asp:Label ID="lblObservacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MOVI_OBSERVAC") %>'></asp:Label>
															</ItemTemplate>
														</asp:TemplateField>

														<asp:TemplateField HeaderText="TIPO CERTIFICADO">
															<ItemTemplate>
																<asp:DropDownList AutoPostBack="true" ID="cmbTipoCertificado" OnSelectedIndexChanged="cmbTipoCertificado_SelectedIndexChanged" runat="server" Width="120px" Enabled="true">
																	<asp:ListItem Value="1">SALDOS</asp:ListItem>
																	<asp:ListItem Value="2">CUENTA ACTIVA</asp:ListItem>
																	<asp:ListItem Value="3">CREDITO</asp:ListItem>
																</asp:DropDownList>
															</ItemTemplate>
														</asp:TemplateField>
													</Columns>
													<HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
												</asp:GridView>
											</div>
										</div>
								</ContentTemplate>
								<Triggers>
									<asp:PostBackTrigger ControlID="btnReImpCert" />
								</Triggers>
							</asp:UpdatePanel>
						</ContentTemplate>
					</asp:TabPanel>
				</asp:TabContainer>
			</div>

		</ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
