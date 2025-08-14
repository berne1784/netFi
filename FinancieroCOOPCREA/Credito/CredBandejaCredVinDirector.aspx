<%@ Page Language="C#" Title="Bandeja operaciones vinculadas director negocios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredBandejaCredVinDirector.aspx.cs" Inherits="Credito_CredBandejaCredVinDirector" UICulture="es" Culture="es-MX" %>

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
                <asp:Label ID="Label1" runat="server" Text="Bandeja operaciones vinculadas director negocios" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="400px">
                    <asp:GridView ID="grdDatos" runat="server" Width="100%"
                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        AutoGenerateColumns="False" EmptyDataText="No hay créditos por aprobar...">
                        <Columns>
                            <asp:TemplateField HeaderText="Num">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumCredito" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRD" Text='<%# Bind ("FECHA_CREDITO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Pro.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodProductoGRD" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Producto">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripProductoGRD" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Moneda">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodMonedaGRD" Text='<%# Bind ("descripcion_moneda") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Soc.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRD" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreSocioGRD" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Periocidad">
                                <ItemTemplate>
                                    <asp:Label ID="lblPeriodicidadSocioGRD" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cuota">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumCuotasGRD" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor">
                                <ItemTemplate>
                                    <asp:Label ID="lblValor" Text='<%# Bind ("CANT_SOLI") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tasa">
                                <ItemTemplate>
                                    <asp:Label ID="lblTasaGRD" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:DropDownList ID="cmbEstado" Enabled="false" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="200px">
                                        <asp:ListItem Value="V" Selected="True">Vinculado</asp:ListItem>
                                        <asp:ListItem Value="R">Revisión</asp:ListItem>
                                        <asp:ListItem Value="D">Devolucion</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Oficial">
                                <ItemTemplate>
                                    <asp:Label ID="lblOficialGRD" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Observacion">
                                <ItemTemplate>
                                    <asp:Label ID="lblObservacionesGRD" Text='<%# Bind ("obs") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoVinculadoGRD" Text='<%# Bind ("CAUSAL_VINCULACION") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Vinculado">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripVinculadoGRD" Text='<%# Bind ("DESC_CRED_VINC") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Observaciones">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesGRDTARVIN" Enabled="false" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSeleccionaGRDTARVIN" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDTARVIN_CheckedChanged" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>

            <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                </div>
                <div class="col-2 caja">
                    <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" CssClass="col-10" />
                    <asp:Label ID="lblSecuencia" runat="server" Visible="false"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
