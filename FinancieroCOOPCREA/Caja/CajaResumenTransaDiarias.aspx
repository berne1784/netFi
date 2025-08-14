<%@ Page Language="C#" Title="Resumen transacciones diarias" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CajaResumenTransaDiarias.aspx.cs" Inherits="Caja_CajaResumenTransaDiarias" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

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
            setScrollPosUsuApertura();
            setScrollPosUsuTransa();
        }

        function saveScrollPosUsuApertura() {
            try {
                document.getElementById("<%=scrollPosUsuApertura.ClientID%>").value = document.getElementById("divScrollUsuApertura").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPosUsuApertura() {
            try {
                document.getElementById("divScrollUsuApertura").scrollTop = document.getElementById("<%=scrollPosUsuApertura.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //************************************

        //************************************
        function saveScrollPosUsuTransa() {
            try {
                document.getElementById("<%=scrollPosUsuTransa.ClientID%>").value = document.getElementById("divScrollUsuTransa").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPosUsuTransa() {
            try {
                document.getElementById("divScrollUsuTransa").scrollTop = document.getElementById("<%=scrollPosUsuTransa.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPosUsuApertura" name="scrollPosUsuApertura" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuTransa" name="scrollPosUsuTransa" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Resumen transacciones diarias" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-just-center" style="margin-top:5px">
                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" RepeatDirection="Horizontal" CssClass="col-10 txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                            <asp:ListItem Selected="True" Value="NOM">Por Nombre</asp:ListItem>
                            <asp:ListItem Value="CED">Por Cédula</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaFiltro" runat="server"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollUsuApertura" class="tablaFija col-10" onscroll="saveScrollPosUsuApertura();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top:5px">
                        <asp:GridView ID="grdUsuarioAperturaCaja" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            EmptyDataText="No existe ningun registro..." OnRowCommand="grdUsuarioAperturaCaja_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDUSUAPCA" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucursalGRDUSUAPCA" Text='<%# Bind ("descripcion_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRDUSUAPCA" Text='<%# Bind ("codigo_usuario") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuarioGRDUSUAPCA" Text='<%# Bind ("nombres_usuarios") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoRolGRDUSUAPCA" Text='<%# Bind ("codigo_rol") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Rol">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionRolGRDUSUAPCA" Text='<%# Bind ("descripcion_rol") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaTransaGRDUSUAPCA" Text='<%# Bind ("fecha_sistema") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="TRANSA" Text="Transacciones">
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10 flex flex-just-center" style="margin-bottom:5px; border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="lblCodigoUsuario" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                        <asp:Label ID="lblNombreUsuario" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                    </div>
                    <div id="divScrollUsuTransa" class="tablaFija col-10" onscroll="saveScrollPosUsuTransa();" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdTransacciones" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            EmptyDataText="No existe ningun registro..." OnRowCommand="grdTransacciones_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Código Movimiento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoMovimientoGRDTRX" Text='<%# Bind ("codigo_movimiento") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuariosGRDTRX" Text='<%# Bind ("codigo_usuario") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuariosGRDTRX" Text='<%# Bind ("nombre_usuario") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario Cedula" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaUsuariosGRDTRX" Text='<%# Bind ("usu_cedula") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProductoGRDTRX" Text='<%# Bind ("codigo_producto") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Producto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionProductoGRDTRX" Text='<%# Bind ("descripcion_producto") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Abreviado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAbreviadoGRDTRX" Text='<%# Bind ("abreviado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Concepto" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoConceptoGRDTRX" Text='<%# Bind ("codigo_concepto") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción Concepto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionConceptoGRDTRX" Text='<%# Bind ("descripcion_concepto") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro. Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCuentaGRDTRX" Text='<%# Bind ("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDTRX" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número ID Socio" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroIDSocioGRDTRX" Text='<%# Bind ("numero_id_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Efectivo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalEfectivoGRDTRX" Text='<%# Bind ("movi_total_efec") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cheques">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalChequesGRDTRX" Text='<%# Bind ("movi_total_cheq") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Trasacción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalTransaccionGRDTRX" Text='<%# Bind ("movi_total_transa") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Transacción" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTransaccionGRDTRX" Text='<%# Bind ("codigo_transaccion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción Transa" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionTransaccionGRDTRX" Text='<%# Bind ("descripcion_trasaccion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta Destino" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaDestinoGRDTRX" Text='<%# Bind ("num_cuenta_d") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio Destino" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSocioDestinoGRDTRX" Text='<%# Bind ("nombre_socio_destino") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtObservacionesGRDTRX" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Id Socio Destino" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroIdSocioDestinoGRDTRX" Text='<%# Bind ("numero_id_socio_destino") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="transferencia" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTransferenciaGRDTRX" Text='<%# Bind ("trasferencia") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Sucursal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDTRX" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Agencia" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoAgenciaGRDTRX" Text='<%# Bind ("codigo_agencia") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="REV" Text="Reversar">
                                    <ItemStyle ForeColor="#cc0000" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblTipoTransaccion" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
