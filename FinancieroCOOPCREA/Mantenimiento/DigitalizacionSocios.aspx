<%@ Page Language="C#" Title="Digitalizacion Documentos Socios" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DigitalizacionSocios.aspx.cs" Inherits="DigitalizacionSocios" UICulture="es" Culture="es-MX" %>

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
					<asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DIGITALIZACION DOCUMENTOS SOCIOS">

						<HeaderTemplate>DOCUMENTOS DIGITALIZADOS DE SOCIOS</HeaderTemplate>
						<ContentTemplate>
							<asp:UpdatePanel ID="updCertificado" runat="server">
								<ContentTemplate>
									<div class="col-10 txt-align-center caja">
										<asp:Label ID="Label4" runat="server" Text="DIGITALIZACION DOCUMENTOS SOCIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>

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

											<div style="display: none">
												<asp:Button ID="btnBuscar" runat="server" OnClick="btnBuscar_Click" Text="Button" Style="display: none" />
											</div>
										</div>
                                        <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
                                            <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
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

												<div class="col-4 caja">
													<asp:Button ID="btnDocumentos" runat="server" Text="Digitalización Documentos Socios" CssClass="col-10" OnClick="btnDocumentos_Click" visible="false"/>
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
							</asp:UpdatePanel>
						</ContentTemplate>
					</asp:TabPanel>

				</asp:TabContainer>
			</div>

		</ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
