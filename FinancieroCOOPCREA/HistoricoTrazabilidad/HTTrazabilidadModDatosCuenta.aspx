<%@ Page Language="C#" AutoEventWireup="true" Title="Trazabilidad de APP y WEB" EnableEventValidation="false" MasterPageFile="~/principal.master" CodeFile="HTTrazabilidadModDatosCuenta.aspx.cs" Inherits="HistoricoTrazabilidad_HTTrazabilidadModDatosCuenta" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Trazabilidad de APP y WEB" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="BUSQUEDA DE REPORTES">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10">
                                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                        <asp:ListItem Selected="True" Value="FEC">Por fechas</asp:ListItem>
                                        <asp:ListItem Value="CODS">Por socio</asp:ListItem>
                                        <asp:ListItem Value="LSTS">Por lista busqueda</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>

                                <div class="col-10">
                                    <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                        <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                        </div>
                                        <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div id="divSocio" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:RadioButton ID="rnom" runat="server" Text="por Nombre" Checked="True" GroupName="ban" CssClass="txt-small" />
                                        <br />
                                        <asp:RadioButton ID="rcod" runat="server" Text="por Código" GroupName="ban" CssClass="txt-small" />
                                        <br />
                                        <asp:RadioButton ID="rcedula" runat="server" Text="por Cédula" GroupName="ban" CssClass="txt-small" />
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Tipo: "></asp:Label>
                                        <asp:DropDownList ID="ddlTipo" CssClass="col-7" runat="server">
                                            <asp:ListItem Value="1">Natural</asp:ListItem>
                                            <asp:ListItem Value="2">Juridica</asp:ListItem>
                                            <asp:ListItem Value="3">Informal</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Button ID="btnBuscaSocio" runat="server" OnClick="btnBuscaSocio_Click" Text="Buscar" OnClientClick="this.disabled=true; this.value='Buscando...'" UseSubmitBehavior="false" CssClass="bg-high-blue col-9" />
                                    </div>
                                </div>

                                <div id="divGrdBusqueda" runat="server" style="overflow-y: scroll; height: 300px" class="tablaFija">
                                    <asp:GridView ID="grdBuscaSocio" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnRowCommand="grdBuscaSocio_RowCommand" EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDSOC" runat="server" Height="25px" ReadOnly="true" Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombre" HeaderText="Nombre" />

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div id="divListaSocios" runat="server" class="col-10" style="margin-top:5px">
                                    <div class="col-10" style="margin-top: 5px; margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Listas de socios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-2">
                                            <asp:RadioButtonList ID="rblListaBusqueda" CssClass="txt-small" runat="server">
                                                <asp:ListItem Selected="True" Value="DES">Por Descripción</asp:ListItem>
                                                <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div id="div5" runat="server" class="col-3">
                                            <asp:TextBox ID="txtFiltroBusquedaSocio" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnBuscaListaSocios" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscaListaSocios_Click" />
                                        </div>
                                    </div>

                                    <div style="display: none">
                                        <asp:Label ID="Label10" runat="server"></asp:Label>
                                    </div>

                                    <div id="div6" runat="server" style="overflow-y: scroll; height: 150px" class="tablaFija">
                                        <asp:GridView ID="grdCabListaSocios" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado." OnRowCommand="grdCabListaSocios_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Nro. Lista">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroListaGRDLSTSOC" runat="server" Text='<%# Eval("secuencia_lista") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDLSTSOC" runat="server" Text='<%# Eval("descripcion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRDLSTSOC" runat="server" Text='<%# Convert.ToDateTime(Eval("fecha_sistema")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                    <HeaderStyle Width="50px" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>
                            <div class="col-6 caja">
                                <div class="col-10" style="margin-top: 5px; margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label11" runat="server" Text="Reportes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label12" runat="server" Text="INFORMACIÓN DEL SOCIO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label16" runat="server" Text="Reportes a desacargar" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top:5px">
                                            <asp:RadioButtonList ID="rblReporteInfoSocio" CssClass="txt-small" AutoPostBack="true" OnSelectedIndexChanged="rblReporteInfoSocio_SelectedIndexChanged" runat="server">
                                                <asp:ListItem Value="INF">Información del socio</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                    <div class="col-3 caja">
                                        <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label13" runat="server" Text="BUSQUEDA APP Y WEB" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label15" runat="server" Text="CANAL: "></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:RadioButtonList ID="rblAppWeb" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblAppWeb_SelectedIndexChanged" CssClass="txt-small col-10" runat="server">
                                                    <asp:ListItem Value="MOVIL">APP</asp:ListItem>
                                                    <asp:ListItem Value="Web">WEB</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label17" runat="server" Text="Reportes a descargar" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top:5px">
                                            <asp:RadioButtonList ID="rblReporteAppWeb" AutoPostBack="true" OnSelectedIndexChanged="rblReporteAppWeb_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                                <asp:ListItem Value="IGC">Ingresos correctos</asp:ListItem>
                                                <asp:ListItem Value="IGI">Ingresos incorrectos</asp:ListItem>
                                                <asp:ListItem Value="MAIL">Mail</asp:ListItem>
                                                <asp:ListItem Value="SMS">SMS</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                    <div class="col-3 caja">
                                        <div class="col-10" style="margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label14" runat="server" Text="BUSQUEDA TRANSFERENCIAS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label18" runat="server" Text="Reportes a descargar" Font-Bold="true"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top:5px">
                                            <asp:RadioButtonList ID="rblReporteTransferencias" AutoPostBack="true" OnSelectedIndexChanged="rblReporteTransferencias_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                                <asp:ListItem Value="TRANS">Transferencias</asp:ListItem>
                                                <asp:ListItem Value="BENEF">Beneficiario</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                </div>
                                <div style="display:none">
                                    <asp:Label ID="lblTipoReporte" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="brnExportarExcel" runat="server" Text="Exportar Excel" CssClass="col-10" OnClick="brnExportarExcel_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="MANTENIMIENTO LISTAS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label5" runat="server" Text="Lista Nro.:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNumeroLista" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Descripción:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtDescripcionLista" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnListaNueva" runat="server" Text="Lista Nueva" CssClass="col-10" OnClick="btnListaNueva_Click" />
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGuardarLitas" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarLitas_Click" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top:5px; margin-bottom:5px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label7" runat="server" Text="Busqueda de socios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="div1" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:RadioButton ID="rbNombre" runat="server" Text="Por Nombre" Checked="True" GroupName="ban" CssClass="txt-small" />
                                        <br />
                                        <asp:RadioButton ID="rbCodigo" runat="server" Text="Por Código" GroupName="ban" CssClass="txt-small" />
                                        <br />
                                        <asp:RadioButton ID="rbCedula" runat="server" Text="Por Cédula" GroupName="ban" CssClass="txt-small" />
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label4" runat="server" Text="Tipo: "></asp:Label>
                                        <asp:DropDownList ID="ddlTipoPersona" CssClass="col-7" runat="server">
                                            <asp:ListItem Value="1">Natural</asp:ListItem>
                                            <asp:ListItem Value="2">Juridica</asp:ListItem>
                                            <asp:ListItem Value="3">Informal</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center">
                                            <asp:TextBox ID="txtFiltroPersona" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscaSocioLista" runat="server" OnClick="btnBuscaSocioLista_Click" Text="Buscar" OnClientClick="this.disabled=true; this.value='Buscando...'" UseSubmitBehavior="false" CssClass="bg-high-blue col-9" />
                                    </div>
                                </div>

                                <div id="div2" runat="server" style="overflow-y: scroll; height: 300px" class="tablaFija">
                                    <asp:GridView ID="grdSociosBuscaLista" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumCuentaGRDBUSSOLIST" runat="server" Height="25px" ReadOnly="true" Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombre" HeaderText="Nombre" />

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10" style="margin-top: 5px; margin-bottom: 5px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label8" runat="server" Text="Listas de socios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2">
                                        <asp:RadioButtonList ID="rblTipoBusquedaListas" CssClass="txt-small" runat="server">
                                            <asp:ListItem Selected="True" Value="DES">Por Descripción</asp:ListItem>
                                            <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div id="divCodBus" runat="server" class="col-3">
                                        <asp:TextBox ID="txtCodBusListas" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscarListas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarListas_Click" />
                                    </div>
                                </div>
                                <div style="display:none">
                                    <asp:Label ID="lblAuxNumeroSolicitud" runat="server"></asp:Label>
                                </div>
                                <div id="div3" runat="server" style="overflow-y: scroll; height: 150px" class="tablaFija">
                                    <asp:GridView ID="grdListaSocios" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado." OnRowCommand="grdListaSocios_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Nro. Lista">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroListaGRDLSTSOC" runat="server" Text='<%# Eval("secuencia_lista") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDLSTSOC" runat="server" Text='<%# Eval("descripcion") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDLSTSOC" runat="server" Text='<%# Convert.ToDateTime(Eval("fecha_sistema")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                <HeaderStyle Width="50px" />
                                            </asp:ButtonField>

                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-ForeColor="#800000">
                                                <HeaderStyle Width="50px" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10" style="margin-top:5px; border-bottom:1px solid #c2c2c2">
                                    <asp:Label ID="Label9" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="div4" runat="server" style="overflow-y: scroll; height: 300px" class="tablaFija">
                                    <asp:GridView ID="grdDetalleLista" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        EmptyDataText="No se ha encontrado ningun socio con tipo de busqueda seleccionado." OnRowCommand="grdDetalleLista_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Nro. Lista">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroListaGRDLSTSOC" runat="server" Text='<%# Eval("secuencia_lista") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDLSTDET" runat="server" Text='<%# Eval("codigo_socio") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSocioGRDLSTDET" runat="server" Text='<%# Eval("nombre_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDLSTDET" runat="server" Text='<%# Eval("descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Num.Reg." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroRegistroGRDLSTDET" runat="server" Text='<%# Eval("num_registro") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ItemStyle-ForeColor="#800000">
                                                <HeaderStyle Width="50px" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div class="col-10 flex flex-wrap">
                <div class="col-6 caja">
                </div>
                <div class="col-4 caja"></div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
