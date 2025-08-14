<%@ Page Language="C#" Title="Bandeja de Solicitud de Suministros" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumBandejaSolicitudSuministros.aspx.cs" Inherits="Suministros_SumBandejaSolicitudSuministros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function CantidadStock() {
            __doPostBack("<%= btnVerifaExistencia.UniqueID %>", "");
        }

        function ValidarCantidad() {
            __doPostBack("<%= btnValidarCantidad.UniqueID %>", "");
        }

        function NewExpanseOkayBR() {
            document.getElementById('<%=txtCodigoRecepcionDev.ClientID %>').value = window.parent.document.getElementById('HiddenBR').value;
            __doPostBack("<%= txtCodigoRecepcionDev.UniqueID %>", "");
        }

        function verificaStock() {
            __doPostBack("<%= btnVerificarStockGrid.UniqueID %>", "");
        }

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
            setScrollPosSolicitud();
            setScrollPosDetalle();
            setScrollPosDevolucion();
            setScrollPosDevolucionesDet();
        }

        function saveScrollPosSolicitud() {
            try {
                document.getElementById("<%=scrollPosSolicitud.ClientID%>").value = document.getElementById("divSolicitud").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSolicitud() {
            try {
                document.getElementById("divSolicitud").scrollTop = document.getElementById("<%=scrollPosSolicitud.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //****************************

        //****************************
        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //****************************

        //****************************
        function saveScrollPosDevolucion() {
            try {
                document.getElementById("<%=scrollPosDevolucion.ClientID%>").value = document.getElementById("divDevolucion").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDevolucion() {
            try {
                document.getElementById("divDevolucion").scrollTop = document.getElementById("<%=scrollPosDevolucion.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //**********************

        //**********************
        function saveScrollPosDevolucionesDet() {
            try {
                document.getElementById("<%=scrollPosDevolucionesDet.ClientID%>").value = document.getElementById("divDevolucionesDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDevolucionesDet() {
            try {
                document.getElementById("divDevolucionesDet").scrollTop = document.getElementById("<%=scrollPosDevolucionesDet.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosSolicitud" name="scrollPosSolicitud" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <input type="hidden" id="scrollPosDevolucion" name="scrollPosDevolucion" value="0" runat="server" />
    <input type="hidden" id="scrollPosDevolucionesDet" name="scrollPosDevolucionesDet" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Solicitud de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="440px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="SOLICITUD DE SUMINISTROS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Solicitud" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divSolicitud" onscroll="saveScrollPosSolicitud();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <asp:GridView ID="grdSolicitud" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        EmptyDataText="No se ha encontrado ningun registro..." Width="100%" runat="server" OnRowCommand="grdSolicitud_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="# Solicitud">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroSolicitudGRDSOLI" Text='<%# Bind ("sum_codigo_solicitud") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioSoliGRDSOLI" Text='<%# Bind ("codigo_usu_solicitante") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Solicitante">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioSoliGRDSOLI" Text='<%# Bind ("nombres_usuairo_soli") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSucursalGRDSOLI" Text='<%# Bind ("nombre_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Prioridad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrioridadGRDSOLI" Text='<%# Bind ("descripcion_prioridad") %>' runat="server"></asp:Label>
                                                    (<asp:Label ID="lblDiasPrioridadGRDSOLI" Text='<%# Bind ("dias_prioridad") %>' runat="server"></asp:Label>)
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaSolicitudGRDSOLI" Text='<%# Convert.ToDateTime(Eval ("fecha_solicitud")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Detalle" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div style="display: none">
                                    <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                                    <asp:Label ID="lblNumeroSolicitud" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label3" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div style="display: none">
                                    <asp:Button ID="btnVerifaExistencia" runat="server" Text="Button" OnClick="btnVerifaExistencia_Click" />
                                    <asp:Button ID="btnValidarCantidad" runat="server" Text="Button" OnClick="btnValidarCantidad_Click" />
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-5"></div>
                                    <div class="col-3 caja" style="border:1px solid #c2c2c2">
                                        <asp:CheckBox ID="chkModCant" Text="Modificar cantidades" AutoPostBack="true" OnCheckedChanged="chkModCant_CheckedChanged" Font-Bold="true" CssClass="txt-medium" TextAlign="Right" runat="server" />
                                    </div>
                                </div>

                                <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <asp:GridView ID="grdDetalle" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        EmptyDataText="No se ha encontrado ningun registro..." Width="100%" runat="server" OnRowDataBound="grdDetalle_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroRegistroGRDDET" Text='<%# Bind ("num_registro") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Solicitud" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroSolicitudGRDDET" Text='<%# Bind ("sum_codigo_solicitud") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProductoSoliGRDDET" Text='<%# Bind ("prod_codigo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Suministro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionProductoSoliGRDDET" Text='<%# Bind ("prod_descripcion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Stock">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStockProductoSoliGRDDET" Text='<%# Bind ("ingresos") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad Solicitada">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadProductoSoliGRDDET" Visible="false" Text='<%# Bind ("cantidad") %>' runat="server"></asp:Label>
                                                    <asp:TextBox ID="txtCantidadProductoSoliGRDDET" OnBlur="verificaStock();" Enabled="false" CssClass="col-4 txt-align-right" Text='<%# Bind ("cantidad") %>' runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtCantidadProductoSoliGRDDET_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidadProductoSoliGRDDET" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Entregar">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtEntregarGRDDET" Text="0" onBlur="CantidadStock();" CssClass="col-6 txt-align-right" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtEntregarGRDDET_FilteredTextBoxExtender" runat="server" TargetControlID="txtEntregarGRDDET" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Realizar Compra" Visible="false">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRealizarCompraGRDDET" Text="0" CssClass="col-6 txt-align-right" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtRealizarCompraGRDDET_FilteredTextBoxExtender" runat="server" TargetControlID="txtRealizarCompraGRDDET" FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="col-10" style="display: none">
                                    <asp:Button ID="btnVerificarStockGrid" runat="server" Text="Button" OnClick="btnVerificarStockGrid_Click" Style="display: none" />
                                    <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                    <input id="sNumeroRegistro" type="hidden" />
                                </div>
                            </div>

                            <div class="col-1 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="RECEPCIÓN POR DEVOLUCIÓN">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label4" runat="server" Text="Lista Devolución" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div id="divDevolucion" onscroll="saveScrollPosDevolucion();" class="tablaFija" style="height: 330px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                            <asp:GridView ID="grdDevolucion" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                EmptyDataText="No se ha encontrado ningun registro..." Width="100%" runat="server" OnRowCommand="grdDevolucion_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod.Devolución">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoDevolucionSumiGRDRECSUM" Text='<%# Bind ("sum_codigo_devolucion") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Dev.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaDevolucionGRDRECSUM" Text='<%# Convert.ToDateTime(Eval ("fecha_devolucion")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoDevolucionGRDRECSUM" Text='<%# Eval ("descripcion_estado") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRDRECSUM" Text='<%# Bind ("observaciones") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoUsuarioDevuelveGRDRECSUM" Text='<%# Bind ("codigo_usuario") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Usuario Dev." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreUsuarioDevuelveGRDRECSUM" Text='<%# Bind ("nombre_usuario") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSucursalDevuelveGRDRECSUM" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sucursal Devuelve" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreSucursalDevuelveGRDRECSUM" Text='<%# Bind ("descripcion_sucursal") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Codigo Subdestino" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSubDestinoGRDRECSUM" Text='<%# Bind ("codigo_subdestino") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="detalle" Text="Detalle" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-5 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label6" runat="server" Text="Información de la Devolución" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Devolución #:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblCodigoDevolucion" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label8" runat="server" Text="Usuario Devuelve:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblUsuarioDevuelve" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Sucursal Devuelve:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblSucursalDevuelve" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                            <div class="col-2">
                                                <asp:Label ID="Label10" runat="server" Text="Motivo:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:Label ID="lblObservacionesDevuelve" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div style="display:none">
                                            <asp:Label ID="lblCodigoSubdestino" runat="server"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label11" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservacionesRecepcion" Height="50px" TextMode="MultiLine" CssClass="col-10" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label5" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-just-end">
                                            <div class="col-2">
                                                <asp:CheckBox ID="chkDevolverTodo" runat="server" Text="Recibir todo" CssClass="txt-small" TextAlign="Left" AutoPostBack="true" OnCheckedChanged="chkDevolverTodo_CheckedChanged" />
                                            </div>
                                        </div>
                                        <div id="divDevolucionesDet" onscroll="saveScrollPosDevolucionesDet();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                            <asp:GridView ID="grdDetalleDevolucion" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No se ha encontrado ningun registro...."
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" runat="server" OnRowCommand="grdDevolucion_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoRecepcionGRD" Text='<%# Eval("PROD_CODIGO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Producto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreProductoDETREGRD" Text='<%# Eval("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cantidad">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadDETREGRD" Text='<%# Eval("CANTIDAD") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Costo Uni.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCostoUnitarioDETREGRD" Text='<%# Eval("COSTO_UNITARIO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cantidad Recibe">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCantidadRecibeDETREGRD" OnBlur="ValidarCantidad();" CssClass="col-4 txt-align-right" runat="server"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txtCantidadRecibeDETREGRD_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidadRecibeDETREGRD" FilterType="Numbers">
                                                            </asp:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>

                                            <asp:GridView ID="grdDetalleRecepDev" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No se ha encontrado ningun registro...."
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" runat="server">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoRecepcionGRD" Text='<%# Eval("PROD_CODIGO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Producto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreProductoDETREGRD" Text='<%# Eval("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cantidad">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadDETREGRD" Text='<%# Eval("CANTIDAD_RECEP_DEV") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div style="display: none">
                                            <asp:Label ID="lblNumRowGRDDEV" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtCodigoRecepcionDev" runat="server" AutoPostBack="true" OnTextChanged="txtCodigoRecepcionDev_TextChanged" Style="display: none"></asp:TextBox>
                                            <input id="HiddenBR" type="hidden" />
                                        </div>
                                    </div>

                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnRecibir" runat="server" Text="Recibir" CssClass="col-10" OnClick="btnRecibir_Click" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnBuscarRecepDev" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarRecepDev_Click" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnImprimirDev" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimirDev_Click" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnImprimirDev" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelBR" Drag="true"
                OkControlID="btnOkayBR" PopupControlID="pnlBuscarRecepcion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayBR" value="Done" type="button" />
                <input id="btnCancelBR" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarRecepcion" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
