<%@ Page Language="C#" Title="Devolución de cintas para destrucción" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdminDevolucionCintasDestruccion.aspx.cs" Inherits="AdministracionTarjetas_SumDevolucionCintasDestruccion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosSolicitudes();
        }

        function saveScrollPostSolicitudes() {
            try {
                document.getElementById("<%=scrollPosSolicitudes.ClientID%>").value = document.getElementById("divSolicitudes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSolicitudes() {
            try {
                document.getElementById("divSolicitudes").scrollTop = document.getElementById("<%=scrollPosSolicitudes.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosSolicitudes" name="scrollPosSolicitudes" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Devolución de cintas para destrucción" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Ingreso de Información" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Codigo Devolución:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoDevolucion" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtfechaDev" CssClass="col-2" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Sucursal:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSucursal" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" CssClass="col-7" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Stock:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtStock" CssClass="col-2 txt-align-right" Enabled="false" ForeColor="#000066" Font-Bold="true" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Nro. cintas devueltas:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumeroCintasDev" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtNumeroCintasDev"
                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNumeroCintasDev" Enabled="True">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="FE">Por fechas</asp:ListItem>
                                <asp:ListItem Value="CO">Por código</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaCodigo" runat="server" Text="Código"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodigoBusqueda" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>

                        <div id="divFechas" runat="server" class="col-4 flex flex-wrap" style="margin-top: 5px">
                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label9" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicial" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                    CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecInicial" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" />
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender1" PopupButtonID="ImgFecInicial" runat="server"
                                    Format="dd/MM/yyyy" TargetControlID="txtFechaInicial" Enabled="True" />
                            </div>
                            <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label10" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                    InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                    CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                <asp:ImageButton ID="ImgFecFinal" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" />
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImgFecFinal" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                            </div>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div id="divSolicitudes" onscroll="saveScrollPostSolicitudes();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top: 5px">
                        <asp:GridView ID="grdSolicitudes" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros." OnRowCommand="grdSolicitudes_RowCommand"
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSoliGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"adm_tar_cod_dev") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaSoliGRDSOLI" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_devolucion")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucSoliGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_suc_dev") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucSoliGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal_dev") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro. Cintas">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCintasGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_cintas_dev") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Obervaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"observaciones") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEstadoGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDSOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_estado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
