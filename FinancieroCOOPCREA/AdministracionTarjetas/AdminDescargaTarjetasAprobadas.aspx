<%@ Page Language="C#" Title="Descargas de tarjetas aprobadas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdminDescargaTarjetasAprobadas.aspx.cs" Inherits="AdministracionTarjetas_AdminDescargaTarjetasAprobadas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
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
                <asp:Label ID="Label1" runat="server" Text="Descargas de tarjetas aprobadas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="440px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INFORMACIÓN">
                            <ContentTemplate>
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Información" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label6" runat="server" Text="Código Descarga:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCodigoDescarga" CssClass="col-9 txt-align-right txt-medium" Font-Bold="true" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label12" runat="server" Text="Estado:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblEstadoDescarga" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label3" runat="server" Text="Solicitudes Aprobadas:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSoliAprobadas" CssClass="col-3 txt-align-right txt-medium" Font-Bold="true" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label4" runat="server" Text="Cantidad Entregada:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCantEntrega" CssClass="col-3 txt-align-right txt-medium" Font-Bold="true" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label5" runat="server" Text="Cantidad Daño:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCantidadDanio" CssClass="col-3 txt-align-right txt-medium" Font-Bold="true" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label7" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGenDescarga" runat="server" Text="Procesar" CssClass="col-10 bg-blue-horizon" OnClick="btnGenDescarga_Click" />
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BUSQUEDA">
                            <ContentTemplate>
                                <div class="col-10">
                                    <asp:Label ID="Label8" runat="server" Text="Tipo Busqueda"></asp:Label>
                                    <br />
                                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                        <asp:ListItem Selected="True" Value="FEC">Por fechas</asp:ListItem>
                                        <asp:ListItem Value="COD">Por Codigo</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>

                                <div id="divCodigoBusqueda" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Código"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoDesBusqueda" CssClass="col-2" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div id="divFechas" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:Label ID="Label10" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>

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
                                        <asp:Label ID="Label11" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>

                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder=""
                                            CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder=""
                                            CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="ImgFecFinal" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImgFecFinal" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="True" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdBusquedaDescargas" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdBusquedaDescargas_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Nro.Des.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroDescargaGRDBD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ADM_TAR_DES_CODIGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDBD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEstadoGRDBD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRDBD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_SISTEMA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                    <ItemStyle ForeColor="#006600" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>
                <div style="display: none">
                    <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                    <input id="sNumeroRegistro" type="hidden" />
                </div>
                <div class="col-7 caja">
                    <div id="divSolicitudes" onscroll="saveScrollPostSolicitudes();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px; margin-top: 5px">
                        <asp:GridView ID="grdSolicitudesTC" runat="server" CssClass="table" Width="100%" EmptyDataText="No existe registros."
                            OnRowDataBound="grdSolicitudesTC_RowDataBound"
                            AutoGenerateColumns="false" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Nro">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeracionGRDSOLITC" runat="server" Text='<%# (grdSolicitudesTC.PageSize * grdSolicitudesTC.PageIndex) + Container.DisplayIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroSolicitudGRDSOLITC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_solicitud") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaSolicitudGRDSOLITC" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_solicitud")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDSOLITC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDSOLITC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Impresión">
                                    <ItemTemplate>
                                        <asp:Label ID="lblImpresionSINOGRDSOLITC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"impresion_si_no") %>' Visible="false"></asp:Label>
                                        <asp:DropDownList ID="ddlImpresionGRDSOLITC" CssClass="col-9" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlImpresionGRDSOLITC_SelectedIndexChanged" AppendDataBoundItems="true" runat="server">
                                            <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlObservacionesGRDSOLITC" CssClass="col-9" Enabled="false" AutoPostBack="True" OnSelectedIndexChanged="ddlObservacionesGRDSOLITC_SelectedIndexChanged" AppendDataBoundItems="true" runat="server"></asp:DropDownList>
                                        <asp:Label ID="lblCodigoObsGRDSOLITC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_observaciones") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSeleccionaPend" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaPend_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
