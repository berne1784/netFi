<%@ Page Language="C#" Title="Bandeja Devolución de Bienes" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ActBandejaDevolucionBienes.aspx.cs" Inherits="ActivosFijos_ActBandejaDevolucionBienes" UICulture="es" Culture="es-MX" %>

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="BANDEJA DEVOLUCIÓN DE BIENES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2">
                    <asp:Label ID="Label2" runat="server" Text="Tipo de Busqueda"></asp:Label>
                    <br />
                    <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="true" runat="server">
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
                <asp:Panel ID="Panel1" runat="server" Height="340px" ScrollBars="Vertical">
                    <asp:GridView ID="grdDocumentos" runat="server" CssClass="table" OnRowCommand="grdDocumentos_RowCommand" 
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay Datos...">
                        <Columns>
                            <asp:TemplateField HeaderText="# Devolución">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumDocumentoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_DEVOLUCION")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "AB_FECHA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodUsuGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USU_DEVUELVE")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usuario">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreUsuGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Observaciones">
                                <ItemTemplate>
                                    <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_OBSERVACIONES")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblDepCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Departamento">
                                <ItemTemplate>
                                    <asp:Label ID="lblDepDescripcionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Observaciones">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesGRD" runat="server" Text="" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlEstadosGRD" runat="server">
                                        <asp:ListItem Selected="True" Value="-1">--seleccionar--</asp:ListItem>
                                        <asp:ListItem Value="A">ACEPTAR</asp:ListItem>
                                        <asp:ListItem Value="N">NEGAR</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="guardar" Text="Guardar" ControlStyle-ForeColor="#000066" />
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
