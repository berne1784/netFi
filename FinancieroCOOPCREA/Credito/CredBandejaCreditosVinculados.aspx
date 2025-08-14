<%@ Page Language="C#" Title="Bandeja créditos vinculados" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredBandejaCreditosVinculados.aspx.cs" Inherits="Credito_CredBandejaCreditosVinculados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredVin();
        }

        function saveScrollPosCredVin() {
            try {
                document.getElementById("<%=scrollPosCredVin.ClientID%>").value = document.getElementById("divScrollCredVin").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredVin() {
            try {
                document.getElementById("divScrollCredVin").scrollTop = document.getElementById("<%=scrollPosCredVin.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosCredVin" name="scrollPosCredVin" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja créditos vinculados" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CRÉDITOS VINCULADOS">
                    <ContentTemplate>
                        <div id="divScrollCredVin" onscroll="saveScrollPosCredVin();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdCreditosVinculados" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito vinculados">
                                <AlternatingRowStyle CssClass="filaAlterna" />
                                <RowStyle CssClass="fila" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Número Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDVIN" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDVIN" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSocioGRDVIN" Text='<%# Bind ("nombres") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad Solicitado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadSolicitadaGRDVIN" Text='<%# Bind ("cant_soli") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDVIN" Text='<%# Eval ("obs") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDVIN" Text='<%# Bind ("estado_cred") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="cmbEstado" Enabled="false"  runat="server" Width="200px">
                                                <asp:ListItem Value="-1" Selected="True">Seleccionar</asp:ListItem>
                                                <asp:ListItem Value="A">Revisión</asp:ListItem>
                                                <asp:ListItem Value="D">Devolución</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesGRDVIN" Height="50px" Enabled="false" TextMode="MultiLine" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSeleccionaGRDCREDVIN" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDCREDVIN_CheckedChanged" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btNuevo_Click" />
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TARJETAS VINCULADOS">
                    <ContentTemplate>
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
                                            <asp:Label ID="lblNombreSocioGRDTARVIN" Text='<%# Bind ("nombres") %>' runat="server"></asp:Label>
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
                                            <asp:DropDownList ID="cmbEstadoVIN" Enabled="false"  runat="server" Width="200px">
                                                <asp:ListItem Value="-1" Selected="True">Seleccionar</asp:ListItem>
                                                <asp:ListItem Value="A">Revisión</asp:ListItem>
                                                <asp:ListItem Value="D">Devolución</asp:ListItem>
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
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
