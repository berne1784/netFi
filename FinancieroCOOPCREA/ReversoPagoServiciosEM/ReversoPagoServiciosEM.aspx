<%@ Page Language="C#" Title="Reverso Pago de Servicios EM" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ReversoPagoServiciosEM.aspx.cs" Inherits="ReversoPagoServiciosEM_ReversoPagoServiciosEM"  UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server"> 
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript"> 

</script>
    <input type="hidden" id="scrollPosPagos" name="scrollPosPagos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label47" runat="server" Text="Reverso Pagos de Servicios EM" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                <asp:Label ID="lblentidad" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lbltipoPago" runat="server" Visible="false"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-just-center">
                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-3">
                            <asp:Label ID="Label222" runat="server" Text="Instituciones: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlInstituciones" Font-Bold="true" CssClass="txt-medium col-9" runat="server" AppendDataBoundItems="true" style="width: 100%;">
                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRO DE PAGOS">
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
                                                    <asp:Label ID="lblSecuenciaPago" runat="server" ReadOnly="true" Text='<%# Eval("secuencia_pago") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo ID" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoID" runat="server" ReadOnly="true" Text='<%# Eval("tipo_id") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdentificacion" runat="server" ReadOnly="true" Text='<%# Eval("id_contribuyente") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreCntribuyente" runat="server" ReadOnly="true" Text='<%# Eval("nombre_contribuyente") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Es Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEsSocio" runat="server" ReadOnly="true" Text='<%# Eval("es_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocio" runat="server" ReadOnly="true" Text='<%# Eval("codigo_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Rubros">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalRubros" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("total_rubros")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComision" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("comision")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Pagado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPagado" runat="server" ReadOnly="true" Text='<%# Convert.ToDecimal(Eval("total_pagar")).ToString("####0.00") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nro. Autorización">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroAutorizacion" runat="server" ReadOnly="true" Text='<%# Eval("autorizacion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuario" runat="server" ReadOnly="true" Text='<%# Eval("codigo_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuario" runat="server" ReadOnly="true" Text='<%# Eval("nombre_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursal" runat="server" ReadOnly="true" Text='<%# Eval("codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSucursal" runat="server" ReadOnly="true" Text='<%# Eval("descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo Agencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoAgencia" runat="server" ReadOnly="true" Text='<%# Eval("codigo_agencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Movi.OT">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMovimientoOT" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento_ot") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                             <asp:TemplateField HeaderText="FechaSrp" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaSrp" runat="server" ReadOnly="" Text='<%# Eval("fecha_srp") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Entidad" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEntidad" runat="server" ReadOnly="true" Text='<%# Eval("id_entidad") %>'></asp:Label>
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
            </asp:TabContainer>

             <asp:Panel ID="pnlDetallePago" runat="server" CssClass="modal" Style="display: none">
                <div id="Div5" runat="server" class="modal-container col-8">
                    <div class="modal-header">
                        <h2>DETALLE PAGOS</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>
                    
                    <div class="modal-content">
                        <div style="display: none">
                                <asp:Label ID="lblURL" runat="server"></asp:Label>
                                <asp:Label ID="lblAdquiriente" runat="server"></asp:Label>
                                <asp:Label ID="lblterminal" runat="server"></asp:Label>
                                <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTRXComisionOT" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoProdReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTransaReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoConceptoReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCuentaDeposito" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoUsuarioTrx" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoSucursalTrx" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoAgenciaTrx" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoFechaSrp" runat="server"></asp:Label>                            
                                <asp:Label ID="lblCodigoEntidad" runat="server"></asp:Label>                            
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label26" runat="server" Text="Información del Contribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="Identificación/Clave Catastral:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtIdentificacion" CssClass="col-7" runat="server"></asp:TextBox>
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
                                        <asp:DropDownList ID="ddlSocio" Enabled="false" runat="server">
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
                                        <asp:TextBox ID="txtTelefono" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label38" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtEmail" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 caja" style="margin-top: 10px">
                                          <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label1" runat="server" Text="Persona dueña del servicio" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label3" runat="server" Text="Nombre"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtPropietario" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label4" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIdPropietario" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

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
                                                <asp:TextBox ID="txtNombrePerRealTRX" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label41" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIDPersonaRealiTRX" CssClass="col-5" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="div2" runat="server" class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label42" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex" style="margin-top: 5px">
                                        <asp:Label ID="lblMensajes" runat="server" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnAnularPago" runat="server" Text="Anular Pago" OnClientClick="this.disabled = true ; this.value='Anulando...';" UseSubmitBehavior="false" CssClass="col-10 bg-desire" OnClick="btnAnulaPago_Click"/>
                                    </div>
                                </div>

                                <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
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
                                            <asp:TemplateField HeaderText="Clave">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblClaveCatastralGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("referencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rubro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionRubroGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descuento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescuentoGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descuento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Multa">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMultaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("multa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="IVA">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIvaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("iva") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="TOTAL">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("valor_adeudado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SOLICITUD">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSolicitudIDGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("solicitud_id") %>'></asp:Label>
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
                                                <asp:TextBox ID="txtTotalRubros" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label44" runat="server" Text="Comisión"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorComision" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-10">
                                                <asp:Label ID="Label45" runat="server" Text="Total a Pagar"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotalPagar" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label46" runat="server" Text="Valor Recibido"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        
                    </div>
                </div>
                <div>
                    <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton10" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkExc"
                PopupControlID="pnlDetallePago"
                TargetControlID="LinkButton10">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkExc" value="Done" type="button" />
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
