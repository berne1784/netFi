<%@ Page Language="C#" Title="Bandeja operaciones vinculadas TC director negocios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCBandejaTCVinculadosDirector.aspx.cs" Inherits="TarjetaCredito_CredBandejaTCVinculadosDirector" UICulture="es" Culture="es-MX" %>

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
                <asp:Label ID="Label1" runat="server" Text="Bandeja operaciones vinculadas TC Dirección de Servicios Electrónicos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div id="divScrollTarVin" onscroll="saveScrollPosCredVin();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                <asp:GridView ID="grdTarjetasVinculadas" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe tarjetas vinculadas">
                    <AlternatingRowStyle CssClass="filaAlterna" />
                    <RowStyle CssClass="fila" />
                    <Columns>
                        <asp:TemplateField HeaderText="Número Solicitud">
                            <ItemTemplate>
                                <asp:Label ID="lblNumeroSolicitudGRDTARVIN" Text='<%# Bind ("numero_solicitud") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:Label ID="lblCodigoSocioGRDTARVIN" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Socio">
                            <ItemTemplate>
                                <asp:Label ID="lblNombreSocioGRDTARVIN" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Cupo Solicitado">
                            <ItemTemplate>
                                <asp:Label ID="lblCupoSolicitadoGRDTARVIN" Text='<%# Bind ("cupo_solicitado") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Cupo Aprobado">
                            <ItemTemplate>
                                <asp:Label ID="lblCupoAprobadoGRDTARVIN" Text='<%# Eval ("cupo_aprobado") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Observaciones">
                            <ItemTemplate>
                                <asp:Label ID="lblObservacionesGRDTARVIN" Text='<%# Bind ("OBSERVACION") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:DropDownList ID="cmbEstadoVINTC" Enabled="false" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="200px">
                                    <asp:ListItem Value="V" Selected="True">Vinculado</asp:ListItem>
                                    <asp:ListItem Value="R">Revisión</asp:ListItem>
                                    <asp:ListItem Value="D">Devolucion</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Observaciones">
                            <ItemTemplate>
                                <asp:TextBox ID="txtObservacionesGRDTARVIN" Enabled="false" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSeleccionaGRDTARVIN" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDTARVIN_CheckedChanged1" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnGuardarTarVin" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarTarVin_Click" />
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
