<%@ Page Language="C#" Title="Solicitud Pago de Sueldo y Pensión de Jubilación" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SolicitudPensionJubilacion.aspx.cs" Inherits="Mantenimiento_SolicitudPensionJubilacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
	<script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = "";

         }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
	<head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosServicios();
            setScrollPosServiciosContratados();
            setScrollPosServiciosDetalle();
        }

        function saveScrollPosServicios() {
            try {
                document.getElementById("<%=scrollPosServicios.ClientID%>").value = document.getElementById("divServicios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosServicios() {
            try {
                document.getElementById("divServicios").scrollTop = document.getElementById("<%=scrollPosServicios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************

        function saveScrollPosServiciosContratados() {
            try {
                document.getElementById("<%=scrollPosServiciosContratados.ClientID%>").value = document.getElementById("divServiciosContratados").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosServiciosContratados() {
            try {
                document.getElementById("divServiciosContratados").scrollTop = document.getElementById("<%=scrollPosServiciosContratados.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************

        function saveScrollPosServiciosDetalle() {
            try {
                document.getElementById("<%=scrollPosServiciosDetalle.ClientID%>").value = document.getElementById("divServiciosDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosServiciosDetalle() {
            try {
                document.getElementById("divServiciosDetalle").scrollTop = document.getElementById("<%=scrollPosServiciosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************
	</script>
    <input type="hidden" id="scrollPosServicios" name="scrollPosServicios" value="0" runat="server" />
    <input type="hidden" id="scrollPosServiciosContratados" name="scrollPosServiciosContratados" value="0" runat="server" />
    <input type="hidden" id="scrollPosServiciosDetalle" name="scrollPosServiciosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label7" runat="server" Text="Solicitud Pago de Sueldo y Pensión de Jubilación" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap caja flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                <div class="col-1">

                    <asp:Label ID="Label1" runat="server" Text="Socio : "></asp:Label>
                </div>

                <div class="col-3">
                    <div class="col-10">
                        <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCodigoSocio_FilteredTextBoxExtender" FilterType="Numbers"
                            runat="server" TargetControlID="txtCodigoSocio">
                        </asp:FilteredTextBoxExtender>

                        <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-6"></asp:TextBox>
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

                            <iframe id="Iframe4"
                                frameborder="0"
                                src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                        </div>
                        <input id="Hiddeni" type="hidden" />
                        <input id="Nombre" type="hidden" />
                    </div>
                </div>

                <div class="col-2 caja">
                    <asp:Button ID="cmdImpContrato" runat="server" Enabled="true" OnClick="cmdImpContrato_Click" Text="Solicitud PDF" CssClass="col-10" />
                </div>
                

            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label9" runat="server" Text="Instituciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div id="divServicios" onscroll="saveScrollPosServicios();" class="tablaFija" style="height: 540px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdServicios" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            AutoGenerateColumns="False" OnSelectedIndexChanged="grdServicios_SelectedIndexChanged" Width="100%" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoInstGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_INSTITUCION")%> '></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Width="50px" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInstDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
								<asp:TemplateField HeaderText="Cargo">
									<ItemTemplate>
										<asp:Label ID="lblInstCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CARGO")%> '></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>
								<asp:TemplateField HeaderText="Persona a Cargo" Visible="false">
									<ItemTemplate>
										<asp:Label ID="lblPersonCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERSONA_ENCARGADA")%> '></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

								<asp:TemplateField HeaderText="Ruc Institucion" Visible="false">
									<ItemTemplate>
										<asp:Label ID="lblInstRucGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RUC_INSTITUCION")%> '></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

								<asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-7 caja">

                    <div class="col-10 flex flex-wrap">
						<div class="col-1">
							<asp:Label ID="lblECod" runat="server" Text="Codigo"></asp:Label>
							<br />
							<asp:Label ID="lblCodInstitucion" runat="server"></asp:Label>
						</div>
						<div class="col-2">
							<asp:Label ID="Label5" runat="server" Text="Nombre Insititución"></asp:Label>
							<br />
							<asp:TextBox ID="txtNombreInstitucion" runat="server" CssClass="col-9"></asp:TextBox>
						</div>
						<div class="col-2">
							<asp:Label ID="Label8" runat="server" Text="Nombre Persona a Cargo"></asp:Label>
							<br />
							<asp:TextBox ID="TextPersonaAcargo" runat="server" CssClass="col-9"></asp:TextBox>
						</div>
						<div class="col-1">
							<asp:Label ID="Label2" runat="server" Text="Cargo"></asp:Label>
							<br />
							<asp:TextBox ID="txtCargoPersona" runat="server" CssClass="col-9"></asp:TextBox>
						</div>
						<div class="col-1">
							<asp:Label ID="Label10" runat="server" Text="Ruc/CI. Inst."></asp:Label>
							<br />
							<asp:TextBox ID="txtRucInstitucion" runat="server" CssClass="col-9"></asp:TextBox>
						</div>
						<div class="col-1 caja">
							<asp:Button ID="btnNuevo" runat="server" OnClick="btnNuevo_Click" Text="Nuevo" CssClass="col-10" />
						</div>

						<div class="col-1 caja">
							<asp:Button ID="btnGrabar" runat="server" OnClick="btnGrabar_Click" Text="Grabar" CssClass="col-10" />
						</div>

						<div class="col-1 caja">
							<asp:Button ID="btnEliminarSer" runat="server" Enabled="False" OnClick="btnEliminarSer_Click" Text="Eliminar" CssClass="col-10" />
						</div>

						<div class="col-1">
							<asp:Label ID="lblCedulaSocio" runat="server" Style="display: none;"></asp:Label>
							<br />
							<asp:Label ID="lblemailSocio" runat="server" Style="display: none;"></asp:Label>
						</div>
					</div>
					<div class="col-10 flex flex-wrap">
						<div class="col-2">
							<asp:Label ID="Label3" runat="server" Text="Tipo Empleado"></asp:Label>
							<br />
							<asp:DropDownList ID="ddlTipoEmpleado" runat="server" CssClass="configuracionControles" Width="150px">
								<asp:ListItem Selected="True" Value="EM">Empleado</asp:ListItem>
								<asp:ListItem Value="JB">Jubilado</asp:ListItem>
							</asp:DropDownList>
						</div>
						<div class="col-2">
							<asp:Label ID="Label4" runat="server" Text="Tipo Pago"></asp:Label>
							<br />
							<asp:DropDownList ID="ddlTipoPago" runat="server" CssClass="configuracionControles" Width="150px">
								<asp:ListItem Selected="True" Value="S">Sueldo</asp:ListItem>
								<asp:ListItem Value="P">Pension</asp:ListItem>
							</asp:DropDownList>
						</div>
						<div class="col-2">
							<asp:Label ID="Label6" runat="server" Text="Periodicidad"></asp:Label>
							<br />
							<asp:DropDownList ID="ddlPeriodicidad" runat="server" CssClass="configuracionControles" Width="150px">
								<asp:ListItem Selected="True" Value="SA">Semanal</asp:ListItem>
								<asp:ListItem Value="QU">Quincenal</asp:ListItem>
								<asp:ListItem Value="ME">Mensual</asp:ListItem>
								<asp:ListItem Value="BM">Bimensual</asp:ListItem>
								<asp:ListItem Value="TR">Trimestral</asp:ListItem>
								<asp:ListItem Value="CT">Cuatrimestral</asp:ListItem>
								<asp:ListItem Value="SE">Semestral</asp:ListItem>
								<asp:ListItem Value="AN">Anual</asp:ListItem>
							</asp:DropDownList>
						</div>
						<div class="col-3">
							<asp:Label ID="Label12" runat="server" Text="Cuentas a Escoger :"></asp:Label>
							<br />
							<asp:DropDownList ID="ddlCtasSocios" runat="server" CssClass="col-6">
							</asp:DropDownList>
						</div>

					</div>

					<div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                <asp:Label ID="Label13" runat="server" Text="Solicitudes Generadas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div id="divServiciosContratados" onscroll="saveScrollPosServiciosContratados();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdServiciosContratados" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    Width="100%" AutoGenerateColumns="False" EmptyDataText="No Hay Datos..." OnSelectedIndexChanged="grdServiciosContratados_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSocio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES_SOCIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

										<asp:TemplateField HeaderText="Cod-Institucion" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblCodigoInstitucion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_institucion")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>

										<asp:TemplateField HeaderText="Institucion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInstitucion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nomb_institucion")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

										<asp:TemplateField HeaderText="Ruc/CI-Institucion" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblRucInstitucion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ruc_institucion")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>

										<asp:TemplateField HeaderText="PersonaEncargada" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblPersonaEncargadaInst" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "persona_encargada")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>

										<asp:TemplateField HeaderText="Cargo" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblCargoInst" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cargo_institucion")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>

										<asp:TemplateField HeaderText="TipoEmpleado" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblTipoEmp" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_empleado")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="TipoPago" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblTipPagoInst" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_pago")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>
										<asp:TemplateField HeaderText="Periodicidad" Visible="false">
											<ItemTemplate>
												<asp:Label ID="lblPeriodicidadInst" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "periodicidad")%> '></asp:Label>
											</ItemTemplate>
										</asp:TemplateField>

										<asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFecha" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "estado")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUsuario" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "usuario")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sucursal" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "sucursal")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="100px" />
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-Width="100px" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>

                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblCodServicioContra" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccionDet" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCuenNumeroCta" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblSoloImprime" runat="server" Visible="False"></asp:Label>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none; height: 26px" OnClick="Button1_Click" />
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImpContrato" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
