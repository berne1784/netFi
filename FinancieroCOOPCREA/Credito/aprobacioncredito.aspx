<%@ Page Title="Aprobación de Créditos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="aprobacioncredito.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function Cancelar1() {

        }

        function NuevaPestanaSoliCredito(sCU, sCodigoSocio, sCP, sNumeroCredito) {
            if (sCU.length != 0 && sCodigoSocio.length != 0 && sCP.length != 0 && sNumeroCredito.length != 0) {
                window.open('SolicitudCredito.aspx?valor1=' + (sCU) + '&sCodSocio=' + (sCodigoSocio) + '&sCodProducto=' + (sCP) + '&sNumCredito=' + (sNumeroCredito), '_ blank');
            }
            else {
                alert("No se puede cargar la Solicitud de Crédito del Socio... ")
            }
        }
    </script>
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
                <asp:Label ID="Label3" runat="server" Text="Aprobación de Créditos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Label ID="Label1" runat="server" Text="Numero de Creditos Aprobados"></asp:Label>
                        <asp:TextBox ID="txtNumCredAprobados" runat="server" Enabled="False" CssClass="col-10"></asp:TextBox>
                    </div>
                    <div class="col-10 caja">

                        <asp:Label ID="Label2" runat="server" CssClass="col-10" Text="Total de Creditos Aprobados"></asp:Label>
                        <asp:TextBox ID="txtTotalCredAprobados" runat="server" Enabled="False" CssClass="col-10"></asp:TextBox>
                    </div>

                    <div class="col-10">
                        <asp:Button ID="cmdActualizarCampos" runat="server" OnClick="cmdActualizarCampos_Click" Text="Actualizar Campos" CssClass="col-10" />
                    </div>
                </div>
                <div class="col-8 caja">
                    <asp:GridView ID="grdDatos" runat="server" Width="100%"
                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" EmptyDataText="No hay créditos por aprobar...">
                        <Columns>
                            <asp:TemplateField HeaderText="Num">
                                <ItemTemplate>
                                    <%--<asp:Label ID="lblNumCredito" Text='<%# Bind ("NUMERO_CREDITO") %>' runat="server"></asp:Label>--%>
                                    <asp:LinkButton ID="lnkNumCreditoGRDDAT" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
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
                                    <asp:DropDownList AutoPostBack="true" ID="cmbEstado" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="200px" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                        <asp:ListItem Value="N">Negado</asp:ListItem>
                                        <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                        <asp:ListItem Value="R">Revisión</asp:ListItem>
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

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="Hidden1" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancel11" Drag="true" OkControlID="btnOkay11" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="Panel11" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay11" value="Done" type="button" />
                <input id="btnCancel11" value="Cancel" type="button" />
            </div>
            <input id="hddCod" type="hidden" />
            <div id="Panel11" style="display: none;">
                <iframe id="Iframe3" frameborder="0" src="" runat="server"
                    height="650px" width="1150px" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

