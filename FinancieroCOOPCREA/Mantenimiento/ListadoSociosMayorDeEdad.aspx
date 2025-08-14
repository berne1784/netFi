<%@ Page Language="C#" Title="Listado de Socios Mayores y Menores de Edad" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ListadoSociosMayorDeEdad.aspx.cs" Inherits="ListadoSociosMayorDeEdad" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        function CancelarLG() {
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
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
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
	</script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Control Socios Mayores/Menores de Edad" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <asp:RadioButtonList ID="rblTpoConsulta" runat="server" RepeatDirection="Vertical" CssClass="col-10 txt-small" OnSelectedIndexChanged="rblTpoConsulta_SelectedIndexChanged" AutoPostBack="True">
                        <asp:ListItem Value="F" Selected="True">Consulta por Sucursal</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <div class="col-2 caja">
                    <asp:Panel ID="pnlSucursales" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
						<asp:DropDownList ID="ddlSucursales" runat="server" AutoPostBack="True"  Font-Bold="True" Font-Size="10pt" Style="margin-left: 1px">
						</asp:DropDownList><br />
                        </div>
						<div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
							<asp:CheckBox ID="chkTodasSuc" Text="Seleccinar Todos: " CssClass="txt-small" TextAlign="Left" AutoPostBack="true" OnCheckedChanged="chkTodasSuc_CheckedChanged" runat="server" />
						</div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <asp:Label ID="Label19" runat="server" Text="Fecha Inicial:" CssClass="col-3"></asp:Label>
                            <asp:TextBox ID="txtFecInicial" runat="server" CssClass="configuracionControles" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFecInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFecInicial">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <asp:Label ID="Label16" runat="server" Text="Fecha Final:"></asp:Label>
                            <asp:TextBox ID="txtFecFin" runat="server" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFecFin_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFecFin">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>

                    </asp:Panel>
                </div>

				<div class="col-2 caja">
					<div class="col-10 caja">
						<asp:Button ID="btnProcesar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="col-10 bg-high-blue" OnClick="btnProcesar_Click" />
					</div>
				</div>
				<div class="col-2 caja">
					<div class="col-10 caja">
						<asp:Button ID="btnPDF" runat="server" Text="Descarga PDF" CssClass="col-10 bg-high-blue" OnClick="btnPDF_Click" />
					</div>
				</div>
				<div class="col-2 caja">
					<div class="col-10 caja">
						<asp:Button ID="btnExcel" runat="server" Text="Descarga Excel" CssClass="col-10 bg-high-blue" OnClick="btnExcel_Click" />
					</div>
				</div>
			</div>

            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap">

                    <div class="col-3">
                        <asp:Label ID="Label10" runat="server" Text="Cambiar a: "></asp:Label>
						<asp:DropDownList ID="ddlEstadoDetalle" runat="server" AutoPostBack="True"  OnSelectedIndexChanged="ddlEstadoDetalle_SelectedIndexChanged" BackColor="#FFFF66" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Style="margin-left: 1px">
							<asp:ListItem Value="99">SELECCIONE</asp:ListItem>
							<asp:ListItem Value="1">PENDIENTE</asp:ListItem>
							<asp:ListItem Value="0">ACTUALIZADO</asp:ListItem>
						</asp:DropDownList><br />
                    </div>
                </div>

                <div class="col-10" style="margin-top:5px">
                    <div id="divScroll" class="tablaFija col-10" onscroll="saveScrollPos();" style="height: 300px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                        <asp:GridView ID="grdSocMayoMenorEdad" runat="server" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdSocMayoMenorEdad_RowCommand" EmptyDataText="No Existe Registros para el tipo de busqueda Seleccionado.." OnRowDataBound="grdSocMayoMenorEdad_RowDataBound">
                            <Columns>

                                <asp:TemplateField HeaderText="# Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocioGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Suc">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGrdMyMnEdad"  runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nomb.Suc" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomSucGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Menor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombMenorGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Nacimiento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaNacGrdMyMnEdad" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"mcli_fecnaci")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Dias > 18">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumDias18GrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tiempo_mayoria_edad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Edad Actual">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEdadActualGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"edad_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Celular">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCellGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_celular") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
								<asp:TemplateField HeaderText="email">
									<ItemTemplate>
										<asp:Label ID="lblEmailGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"email") %>'></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

								<asp:TemplateField HeaderText="# Cuenta">
									<ItemTemplate>
										<asp:Label ID="lblNumCtaGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

                                <asp:TemplateField HeaderText="Actualizacion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstActualizaGrdMyMnEdad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"habilitado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                        <asp:GridView ID="grdSocMayoMenorEdad1" runat="server" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False"  EmptyDataText="No Existe Registros para el tipo de busqueda Seleccionado.." >
                            <Columns>

                                <asp:TemplateField HeaderText="# Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocioGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Suc">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGrdMyMnEdad1"  runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nomb.Suc" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomSucGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Menor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombMenorGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Nacimiento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaNacGrdMyMnEdad1" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"mcli_fecnaci")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Dias > 18">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumDias18GrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tiempo_mayoria_edad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Edad Actual">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEdadActualGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"edad_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usu.actualiza">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuActGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"usuario_actualiza") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
								<asp:TemplateField HeaderText="Fecha Actualiza">
									<ItemTemplate>
										<asp:Label ID="lblFecActGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_actualiza") %>'></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

								<asp:TemplateField HeaderText="# Cuenta">
									<ItemTemplate>
										<asp:Label ID="lblNumCtaGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

                                <asp:TemplateField HeaderText="Actualizacion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstActualizaGrdMyMnEdad1" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"habilitado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Label ID="lblfiltroSuc" runat="server" Style="display: none"> </asp:Label>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
