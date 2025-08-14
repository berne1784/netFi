<%@ Page Language="C#" Title="Reversos EMOV - GAD CUENCA" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="RevRecaudaciones.aspx.cs" Inherits="EMOV_RevRecaudaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function cancelMCUE() {
            window.parent.document.getElementById('btnCancelMCUE').click();
        }

        function divexpandcollapse(divname) {
            var div = document.getElementById(divname);
            var img = document.getElementById('img' + divname);
            if (div.style.display == "none") {
                div.style.display = "inline";
                img.src = "../Images/minus.gif";
            } else {
                div.style.display = "none";
                img.src = "../Images/plus.gif";
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosPagos();
        }
        //**********
        function saveScrollPosPagos() {
            try {
                document.getElementById("<%=scrollPosPagos.ClientID%>").value = document.getElementById("divScrollPagos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPagos() {
            try {
                document.getElementById("divScrollPagos").scrollTop = document.getElementById("<%=scrollPosPagos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //****************

        //****************
        function saveScrollPosPagosMCUE() {
            try {
                document.getElementById("<%=scrollPosPagosMCUE.ClientID%>").value = document.getElementById("divScrollPagosMCUE").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPagosMCUE() {
            try {
                document.getElementById("divScrollPagosMCUE").scrollTop = document.getElementById("<%=scrollPosPagosMCUE.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosPagos" name="scrollPosPagos" value="0" runat="server" />
    <input type="hidden" id="scrollPosPagosMCUE" name="scrollPosPagosMCUE" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label47" runat="server" Text="Reverso Instituciones Públicas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-just-center">
                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-3">
                            <asp:Label ID="Label222" runat="server" Text="Instituciones: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlInstituciones" Font-Bold="true" CssClass="txt-medium col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlInstituciones_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="EM">EMOV</asp:ListItem>
                                <asp:ListItem Value="GC">GAD - CUENCA</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRO DE PAGOS EMOV">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" id="divTipoBusqueda" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Tipo busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="S">Por sucursal</asp:ListItem>
                                            <asp:ListItem Value="U">Por sucursal y usuario</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10" id="divSucursales" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label22" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoSucursal" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursales" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10" id="divUsuarios" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label23" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoUsuarioAgencia" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuarisoAgencias" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarisoAgencias_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultar_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8 caja">
                                <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdRegistroPagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                        OnRowCommand="grdRegistroPagos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Secuencia Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecuenciaPagoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA_PAGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Secuencia Consulta" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecuenciaConsultaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA_CONSULTA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEsSocioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("es_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdentificacionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("IDENTIFICACION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreContribuyenteGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Rubros">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalRubrosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("TOTAL_RUBROS")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComisionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("COMISION")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Pagado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPagadoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("TOTAL_PAGAR")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoPagoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("TIPO_PAGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Número Váucher">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorVaucherGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_VAUCHER") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Tarjeta Crédito">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorTarjetaCreditoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("VALOR_TARJETA_CREDITO")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoAgenciaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_agencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Agencia">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionAgenciaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("descripcin_agencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSucursalGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("descripcion_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Movi. Transa." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMovimientoTNGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Movi. Comisión" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMovimientoOTGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO_OT") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Ot Transacción" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoOTTransaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_ot_transaccion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Concepto Ot" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoCocenptoOTGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_concepto_ot") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="verPago" Text="Ver Pago">
                                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                        </Columns>
                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoTransaOTAnula" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoOTAnula" runat="server"></asp:Label>
                            <asp:Label ID="lblUsuarioTransaccion" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoSucursalTransaccion" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoAgenciaTransaccion" runat="server"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="REGISTRO DE PAGOS MUNICIPIO DE CUENCA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" id="divTipoBusquedaMCUE" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label1" runat="server" Text="Tipo busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusquedaMCUE" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaMCUE_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="S">Por sucursal</asp:ListItem>
                                            <asp:ListItem Value="U">Por sucursal y usuario</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>

                                <div class="col-10" id="divScursalesMCUE" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label24" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoSucursalMCUE" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursalesMCUE" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalesMCUE_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10" id="divUsuarioMCUE" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label25" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoUsuariosMCUE" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuarioMCUE" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarioMCUE_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <asp:Button ID="btnConsultarMCUE" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultarMCUE_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8 caja">
                                <div id="divScrollPagosMCUE" onscroll="saveScrollPosPagosMCUE();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdRegistroPagosMCUE" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                        OnRowCommand="grdRegistroPagosMCUE_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Secuencia Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecuenciaPagoGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("secuencia_pago") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo ID" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoIDGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("tipo_id") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdentificacionGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("id_contribuyente") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreCntribuyenteGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("nombre_contribuyente") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Es Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEsSocioGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("es_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("codigo_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Rubros">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalRubrosGRDMCUE" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("total_rubros")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComisionGRDMCUE" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("comision")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Pagado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPagadoGRDMCUE" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("total_pagar")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nro. Autorización">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroAutorizacionGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("autorizacion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("codigo_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("nombre_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSucursalGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo Agencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoAgenciaGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("codigo_agencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Movi.OT">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMovimientoOTGRDMCUE" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento_ot") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="verPagoMCUE" Text="Ver Pago">
                                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                        </Columns>
                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>


            <asp:Panel ID="pnlDetallePago" runat="server" CssClass="modal" Style="display: none">
                <div id="Div5" runat="server" class="modal-container col-8">
                    <div class="modal-header">
                        <h2>DETALLE PAGOS EMOV</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label3" runat="server" Text="Información del Contribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label10" runat="server" Text="Referencia:"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtReferencia" CssClass="col-8" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label20" runat="server" Text="Tipo ID"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlTipoIdentificacion" Enabled="false" CssClass="col-9" runat="server">
                                            <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                            <asp:ListItem Value="CED">Cédula</asp:ListItem>
                                            <asp:ListItem Value="RUC">RUC</asp:ListItem>
                                            <asp:ListItem Value="PAS">Pasaporte</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="Label5" runat="server" Text="Cédula:"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtIdentificacion" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>

                                    <div class="col-2 caja">
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-5">
                                                <asp:Label ID="Label12" runat="server" Text="Es Socio"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlSocio" Enabled="false" CssClass="col-9" runat="server">
                                                    <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                                    <asp:ListItem Value="N">NO</asp:ListItem>
                                                    <asp:ListItem Value="S">SI</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="Label11" runat="server" Text="Código"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodigoSocio" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Label ID="Label14" runat="server" Text="Nombres"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreSocio" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Label ID="Label15" runat="server" Text="Apellidos"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtApellidos" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Label ID="Label16" runat="server" Text="Teléfono"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTelefono" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtTelefono"
                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTelefono">
                                            </asp:FilteredTextBoxExtender>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Label ID="Label18" runat="server" Text="Celular"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCelular" CssClass="col-9" MaxLength="10" Enabled="false" runat="server"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCelular"
                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCelular">
                                            </asp:FilteredTextBoxExtender>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Label ID="Label17" runat="server" Text="E-mail"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtEmail" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <asp:Label ID="Label19" runat="server" Text="Dirección"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDireccion" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                    <div class="col-2">
                                        <asp:Label ID="Label13" runat="server" Text="IVA:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlPorcentajeIVA" CssClass="col-4" Enabled="false" runat="server"></asp:DropDownList>
                                    </div>
                                </div>



                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 caja" style="margin-top: 10px">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label34" runat="server" Text="Persona que realiza la transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label32" runat="server" Text="Nombre"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombrePerRealTRX" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label33" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIDPersonaRealiTRX" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="divObservacionesReverso" runat="server" class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-9">
                                                <asp:Label ID="Label35" runat="server" Text="Observaciones:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservaciones" CssClass="col-10" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-10 flex" style="margin-top: 5px">
                                        <asp:Label ID="lblMensajes" runat="server" Font-Bold="true"></asp:Label>
                                    </div>

                                    <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                        <div class="col-3 caja">
                                            <asp:Button ID="btnAnularPago" runat="server" Text="Anular Pago" OnClientClick="this.disabled = true ; this.value='Anulando...';" UseSubmitBehavior="false" CssClass="col-10 bg-desire" OnClick="btnAnularPago_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-6 caja">
                                <asp:Panel ID="Panel1" runat="server">
                                    <asp:GridView ID="grdSDTDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Secuencia">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecunciaGRDDATOS" Text='<%# Bind ("secuencia_consulta") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre1">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre1GRDDATOS" Text='<%# Bind ("nombre1") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre2">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre2GRDDATOS" Text='<%# Bind ("nombre2") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TOTAL">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDDATOS" Font-Bold="true" Style="font-size: 15px !important" Text='<%# Bind ("total") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>

                                <div style="margin-top: 5px">
                                    <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="200px"
                                        Width="100%" CssClass="tabs flex flex-wrap col-10">
                                        <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="RUBROS">
                                            <ContentTemplate>
                                                <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="150px">
                                                    <asp:GridView ID="grdSDTCABSERV" runat="server" Width="100%" AutoGenerateColumns="false" CssClass="table" Font-Bold="true" OnRowDataBound="grdSDTCABSERV_RowDataBound"
                                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" RowStyle-BackColor="#ffff99" EmptyDataText="No se ha encontrado ningun registro.">
                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-Width="20px">
                                                                <ItemTemplate>
                                                                    <a href="JavaScript:divexpandcollapse('div<%# Eval("clave") %>');">
                                                                        <img id="imgdiv<%# Eval("clave") %>" width="9px" border="0" src="../Images/plus.gif"
                                                                            alt="" /></a>
                                                                </ItemTemplate>
                                                                <ItemStyle Width="20px" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDCABSER" Font-Bold="true" Text='<%# Bind ("codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDCABSER" Font-Bold="true" Text='<%# Bind ("descrip") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Rubro">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRubroGRDCABSER" Font-Bold="true" Text='<%# Bind ("rubro") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Total">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTotalGRDCABSER" Font-Bold="true" Style="font-size: 15px !important" Text='<%# Bind ("total") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Secuencia" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSecuenciaConsultaGRDCABSER" Font-Bold="true" Text='<%# Bind ("secuencia_consulta") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td colspan="100%">
                                                                            <div id="div<%# Eval("clave") %>" style="overflow: auto; display: none; position: relative; left: 15px; overflow: auto">
                                                                                <asp:GridView ID="grdSDTDETSERV" runat="server" Width="95%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" DataKeyNames="rubro"
                                                                                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue">
                                                                                    <Columns>
                                                                                        <asp:TemplateField HeaderText="Descripción">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblDescripcionGRDDETSERV" Text='<%# Bind ("descrip") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Fecha">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblFechaGRDDETSERV" Text='<%# Bind ("fecha") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Item">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblItemGRDDETSERV" Text='<%# Bind ("item") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Iva">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblIvaGRDDETSERV" Text='<%# Bind ("iva") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Otros">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblOtrosGRDDETSERV" Text='<%# Bind ("otros") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Placa">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblPlacaGRDDETSERV" Text='<%# Bind ("placa") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Referencia">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblReferenciaGRDDETSERV" Text='<%# Bind ("refere") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Valor">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblValorGRDDETSERV" Text='<%# Bind ("valor") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                                        <asp:TemplateField HeaderText="Total">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblTotalGRDDETSERV" Text='<%# Bind ("total") %>' runat="server"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <HeaderStyle BackColor="#0063A6" ForeColor="White" />
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:TabPanel>

                                        <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="RECAUDACIÓN ESPECIES">
                                            <ContentTemplate>
                                                <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Height="150px">
                                                    <asp:GridView ID="grdRubrosManuales" runat="server" Width="100%" AutoGenerateColumns="false" CssClass="table" Font-Bold="true"
                                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDRUBMAN" Text='<%# Bind ("codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcionGRDDRUBMAN" Text='<%# Bind ("descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRubroGRDDRUBMAN" Text='<%# Bind ("valor") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cantidad">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCantidadGRDRUBMAN" OnBlur="CalcularRubros();" Enabled="false" Text='<%# Bind ("cantidad") %>' CssClass="col-6 txt-align-right" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Total">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtTotalGRDRUBMAN" Enabled="false" Text='<%# Bind ("total") %>' CssClass="col-6 txt-align-right" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Placa">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtPlacaGRDRUBMAN" Enabled="false" Text='<%# Bind ("placa") %>' CssClass="col-9" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:TabPanel>
                                    </asp:TabContainer>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label4" runat="server" Text="Tipo de pago" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex flex-just-center" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoPago" Enabled="false" RepeatDirection="Horizontal" CssClass="col-5 txt-small" OnSelectedIndexChanged="rblTipoPago_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                            <asp:ListItem Selected="True" Value="E">Efectivo</asp:ListItem>
                                            <asp:ListItem Value="T">Tarjeta</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>

                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px; margin-bottom: 5px">
                                        <asp:Label ID="Label21" runat="server" Text="TOTALES" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <div class="col-5">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label6" runat="server" Text="Total Rubros"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotalRubros" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label8" runat="server" Text="Comisión"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorComision" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                <asp:Label ID="lblAuxValorComision" runat="server" Visible="false"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label9" runat="server" Text="Total a Pagar"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotalPagar" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="lblEtiquetaVaucher" runat="server" Text="Número váucher"></asp:Label>
                                            </div>
                                            <div class="col-10">
                                                <asp:TextBox ID="txtNumeroVaucher" CssClass="col-7 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="lblEtiquetaValTarCred" runat="server" Text="Valor Tarjeta Crédito"></asp:Label>
                                            </div>
                                            <div class="col-10">
                                                <asp:TextBox ID="txtValorTarjetaCredito" CssClass="col-7 txt-align-right" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label7" runat="server" Text="Valor Recibido"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblSecuenciaConsulta" runat="server"></asp:Label>
                            <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoTRXComision" runat="server"></asp:Label>
                            <asp:Label ID="lblURL" runat="server"></asp:Label>
                            <asp:Label ID="lblXKEY" runat="server"></asp:Label>
                            <asp:Label ID="lblUsuarioEMOV" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoProductoTN" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoTransaccionTN" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoTN" runat="server"></asp:Label>
                            <asp:Label ID="lblCuentaDeposito" runat="server"></asp:Label>
                            <asp:Label ID="lblRucEMOV" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoProdReverso" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoTransaReverso" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoReverso" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoTransaccionOT" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoOT" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
                <div>
                    <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton10" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender12"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkExc"
                PopupControlID="pnlDetallePago"
                TargetControlID="LinkButton10">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkExc" value="Done" type="button" />
            </div>

            <asp:Panel ID="pnlDetallePagoMCUE" runat="server" CssClass="modal" Style="display: none">
                <div id="Div1" runat="server" class="modal-container col-8">
                    <div class="modal-header">
                        <h2>DETALLE PAGOS MUNICIPIO DE CUENCA</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancelMCUE();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div style="display: none">
                                <asp:Label ID="lblURLMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblAdquiriente" runat="server"></asp:Label>
                                <asp:Label ID="lblterminal" runat="server"></asp:Label>
                                <asp:Label ID="lblSecuenciaPagoMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTRXComisionOT" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoProdReversoMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTransaReversoMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoConceptoReversoMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblCuentaDepositoMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblRucGAD" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoUsuarioTrxMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoSucursalTrxMCUE" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoAgenciaTrxMCUE" runat="server"></asp:Label>
                            </div>
                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label26" runat="server" Text="Información del Contribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="Identificación/Clave Catastral:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtIdentificacionMCUE" CssClass="col-7" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label28" runat="server" Text="Contribuyente:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNombreContribuyente" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblIdentificacionContribuyente" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Código:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblCodigoSocio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label31" runat="server" Text="Es Socio:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlSocioMCUE" Enabled="false" runat="server">
                                            <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label37" runat="server" Text="Teléfono:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtTelefonoMCUE" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label38" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtEmailMCUE" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 caja" style="margin-top: 10px">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label39" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label40" runat="server" Text="Nombre"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombrePerRealTRXMCUE" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label41" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIDPersonaRealiTRXMCUE" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="div2" runat="server" class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label42" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservacionesMCUE" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnAnulaPagoMCUE" runat="server" Text="Anular Pago" OnClientClick="this.disabled = true ; this.value='Anulando...';" UseSubmitBehavior="false" CssClass="col-10 bg-desire" OnClick="btnAnulaPagoMCUE_Click" />
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensajeMCUE" runat="server"></asp:Label>
                                </div>
                            </div>

                            <input id="claves" runat="server" value="" style="display: none" />

                            <input id="ClaveCatastralGRD" runat="server" value="" style="display: none" />
                            <input id="CodigoRubroGRD" runat="server" value="" style="display: none" />

                            <div class="col-6 caja">
                                <div id="divRubros" onscroll="saveScrollPostRubros();" class="col-10" style="overflow-y: scroll; height: 260px">
                                    <asp:GridView ID="grdDetallePagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna registro..."
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Clave Catastral">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblClaveCatastralGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("clavecatastral") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoRubroGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigorubro") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rubro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionRubroGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombrerubro") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Titulo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTituloGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("titulo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("fechaemision") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Año">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAnioGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("anio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Dirección">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDireccionGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("direccion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComisionGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("valoremision") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descuento" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescuentoGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descuento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Recargo" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRecargoGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("recargo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Interes" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInteresGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("intereses") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Abonos" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAbonosGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("abonos") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TOTAL">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("totalapagar") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label36" runat="server" Text="TOTALES" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label43" runat="server" Text="Total Rubros"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotalRubrosMCUE" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label44" runat="server" Text="Comisión"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorComisionMCUE" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label45" runat="server" Text="Total a Pagar"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotalPagarMCUE" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label46" runat="server" Text="Valor Recibido"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorRecibidoMCUE" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div>
                    <input id="btnCancelMCUE" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton1" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelMCUE" OkControlID="btnOkMECUE"
                PopupControlID="pnlDetallePagoMCUE"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkMECUE" value="Done" type="button" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
