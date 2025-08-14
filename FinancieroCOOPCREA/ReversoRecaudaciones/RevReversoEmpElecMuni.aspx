<%@ Page Language="C#" Title="Reversos Emp.Elec. Municipios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="RevReversoEmpElecMuni.aspx.cs" Inherits="ReversoRecaudaciones_RevReversoEmpElecMuni" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancelEE() {
            window.parent.document.getElementById('btnCancelEE').click();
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
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Reverso Instituciones Públicas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-just-center">
                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label222" runat="server" Text="Instituciones: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlInstituciones" Font-Bold="true" CssClass="txt-medium col-9" AutoPostBack="true" OnSelectedIndexChanged="ddlInstituciones_SelectedIndexChanged" runat="server">
                                <asp:ListItem Selected="True" Value="EE">EMPRESA ELÉCTRICA</asp:ListItem>
                                <asp:ListItem Value="MP">MUNICIPIO PUCARA</asp:ListItem>
                                <asp:ListItem Value="MM">MUNICIPIO MACAS</asp:ListItem>
                                <asp:ListItem Value="EA">EMPRESA ELÉCTRICA AZOGUES</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRO DE PAGOS EMPRESA ELÉCTRICA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" id="divTipoBusquedaEMPELEC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Tipo busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusquedaEMPELEC" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaEMPELEC_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="S">Por sucursal</asp:ListItem>
                                            <asp:ListItem Value="U">Por sucursal y usuario</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10" id="divSucursalesEMPELEC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label22" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoSucursalEMPELEC" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursalesEMPELEC" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalesEMPELEC_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10" id="divUsuariosEMPELEC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label23" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoUsuarioAgenciaEMPELEC" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuariosAgenciasEMPELEC" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuariosAgenciasEMPELEC_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <asp:Button ID="btnConsultarEMPELEC" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultarEMPELEC_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8 caja">
                                <div id="Panel1" runat="server" class="col-10 tablaFija" style="max-height: 300px; overflow: auto;">
                                    <asp:GridView ID="grdTransaccionesEMPELEC" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha Realizado Ninguna Transaccion en el día... " OnRowCommand="grdTransaccionesEMPELEC_RowCommand"
                                        CssClass="table col-10"
                                        GridLines="None"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Contrato">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodContratoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONTRATO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.IP" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodIPGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_IP") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorRealGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_REAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Pagado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Valor Comision">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorComisionGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_COMISION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Usu.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodUsuarioGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Suc.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodSucursalGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Agen.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodAgenciaGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Forma Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFormaPagoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FORMA_PAGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ID.Transa.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodTransaIPGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION_IP") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cod.Movi.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodMoviTransaGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOVIMIENTO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Cheque" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumChequeGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CHEQUE") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Banco" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodBancoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_BANCO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Cta.Banco" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumCtaBancoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUM_CTA_BANCO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Pais.Banco" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodPaisBancoGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COD_PAIS_BANCO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="OBS" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ID Bene." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdBeneficiarioGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ID_BENEFICIARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Bene.Nom" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomBeneficiarioGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES_BENEFICIARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Socio" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodSocioBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio" Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSocioBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOCIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Telef.Bene." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTelefonoBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TELEFONO_BENEFICIARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Email Bene." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEmailBeneGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"EMAIL_BENEFICIARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Transa.Comi">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodTransaOTComiGRDTRANSAANULA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COD_TRANSA_OT_COMISION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="ver_pago" Text="Ver Pago"></asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="REGISTRO DE PAGOS MUNICIPIO PUCARA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" id="divTipoBusquedaMUNIPUC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label3" runat="server" Text="Tipo busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusquedaMUNIPUC" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaMUNIPUC_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="S">Por sucursal</asp:ListItem>
                                            <asp:ListItem Value="U">Por sucursal y usuario</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10" id="divSucursalesMUNIPUC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label4" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoSucursalMUNIPUC" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursalesMUNIPUC" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalesMUNIPUC_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10" id="divUsuariosMUNIPUC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label5" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoUsuarioAgenciaMUNIPUC" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuariosAgenciasMUNIPUC" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuariosAgenciasMUNIPUC_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <asp:Button ID="btnConsultarMUNIPUC" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultarMUNIPUC_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8 caja">
                                <asp:Panel ID="Panel2" runat="server">
                                    <asp:GridView ID="grdAnulacion" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay datos..." OnRowCommand="grdAnulacion_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Identificacion">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"IDENTIFICACION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nombres">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Clave Catastral">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdClavCatGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CLAVE_CATASTRAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Recaudado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorRecaudacionGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_recaudado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorComisionGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_comision") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Recaudación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL_TRANSACCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="# Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPagoGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_PAGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSucursalGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Movi.Rec">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMoviRecGRDMUNIPUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_movimiento_ot_rec") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtObservacionesGRDMUNIPUC" runat="server" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="anular" Text="Anular" ControlStyle-ForeColor="#990033"></asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:Label ID="lblNumFilaAnulacion" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblNumPago" runat="server" Visible="False"></asp:Label>
                                </asp:Panel>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="REGISTRO DE PAGOS MUNICIPIO MACAS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" id="divTipoBusquedaMUNIMAC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label6" runat="server" Text="Tipo busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusquedaMUNIMAC" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaMUNIMAC_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="S">Por sucursal</asp:ListItem>
                                            <asp:ListItem Value="U">Por sucursal y usuario</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10" id="divSucursalesMUNIMAC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label7" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoSucursalMUNIMAC" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursalesMUNIMAC" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalesMUNIMAC_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10" id="divUsuariosMUNIMAC" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label8" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoUsuarioAgenciaMUNIMAC" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuariosAgenciasMUNIMAC" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuariosAgenciasMUNIMAC_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <asp:Button ID="btnConsultarMUNIMAC" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultarMUNIMAC_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8 caja">
                                <asp:Panel ID="Panel3" runat="server">
                                    <asp:GridView ID="grdAnulacionMUNIMAC" runat="server" CssClass="table"
                                        AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay datos..." OnRowCommand="grdAnulacionMUNIMAC_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Identificacion">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdGrdAnulacionGRDMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"IDENTIFICACION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Nombres">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomGrdAnulacionGRDMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Clave Catastral">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdClavCatGrdAnulacionGRDMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CLAVE_CATASTRAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor Recaudado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorRecaudacionGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_recaudado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorComisionGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_comision") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValGrdAnulacionGRDMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL_TRANSACCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="# Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPagoGrdAnulacionGRDMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_PAGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSucursalGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Movi.Rec">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMoviRecGRDMUNIMAC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_movimiento_ot_rec") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtObservacionesGRDMUNIMAC" runat="server" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:ButtonField CommandName="anular" Text="Anular" ControlStyle-ForeColor="#990033"></asp:ButtonField>
                                        </Columns>
                                        <HeaderStyle CssClass="tableHeader table-header color-white bg-high-blue" />
                                    </asp:GridView>
                                    <asp:Label ID="Label31" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="Label32" runat="server" Visible="False"></asp:Label>
                                </asp:Panel>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="REGISTRO DE PAGOS EMPRESA ELÉCTRICA AZOGUES">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class="col-10" id="divTipoBusquedaEMPELECAZO" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label33" runat="server" Text="Tipo busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:RadioButtonList ID="rblTipoBusquedaEmpElecAzo" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaEmpElecAzo_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="S">Por sucursal</asp:ListItem>
                                            <asp:ListItem Value="U">Por sucursal y usuario</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10" id="divSucursalesEmpElecAzo" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label34" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoSucursalEmpElecAzo" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursalesEmpElecAzo" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalesEmpElecAzo_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10" id="divUsuariosEmpElecAzo" runat="server">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label35" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10" style="margin-top: 5px">
                                        <asp:TextBox ID="txtCodigoUsuarioEmpElecAzo" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuariosAgenciasEmpElecAzo" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuariosAgenciasEmpElecAzo_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-5 caja">
                                        <asp:Button ID="btnConsultaEmpElecAzo" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultaEmpElecAzo_Click" />
                                    </div>
                                </div>
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                                <asp:Label ID="lblCodCajaEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblCodEmpresaEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblPorcentajeIVAEmpElecAzo" runat="server"></asp:Label>

                                <asp:Label ID="lblCodigoProductoTN" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTransaccionTN" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoConceptoTN" runat="server"></asp:Label>
                                <asp:Label ID="lblCuentaEMPELEC" runat="server"></asp:Label>
                                <asp:Label ID="lblRUCEMPELEC" runat="server"></asp:Label>

                                <asp:Label ID="lblCodigoTransaccionOT" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoConceptoOT" runat="server"></asp:Label>

                                <asp:Label ID="lblAuxValorComisionEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblPidEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblCodOifIntCodCajaIntEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblNumGruSecEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblCodConcepIngreIPEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblPorcetejePagoEmpElecAzo" runat="server"></asp:Label>
                                <asp:Label ID="lblTipoPagoEmpElecAzo" runat="server"></asp:Label>

                                <asp:Label ID="lblPartyRef" runat="server"></asp:Label>

                                <asp:Label ID="lblCodigoProdReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTransaReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoConceptoReverso" runat="server"></asp:Label>

                                <asp:Label ID="lblCodigoMovimientoOT" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoMovimientoTN" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTransaIP" runat="server"></asp:Label>
                                <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>
                                <asp:Label ID="lblValorTransaccionAnula" runat="server"></asp:Label>
                                <asp:Label ID="lblMesPagoDet" runat="server"></asp:Label>
                            </div>
                            <div class="col-8 caja">
                                <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdRegistroPagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                        OnRowCommand="grdRegistroPagos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Secuencia Pago">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecuenciaPagoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("secuencia_pago") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cuenta Contrato">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaContratoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("Cuenta_Contrato") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Titular">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreTitularGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_titular") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Beneficiario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreBeneficiarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_beneficiario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoIDGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("tipo_identificacion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Número ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroIDGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("numero_identificacion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Es Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEsSocioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("es_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_socio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Telefono" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTelefonoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("telefono") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="E-mail" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEmailGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("email") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Direccion" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDireccionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("direccion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Planilla">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPlanillaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_planilla") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComisionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("comision") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Pagado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPagadoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_pagado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Transa. Ip">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoTransaIPGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_transa_ip") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Movimiento" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMovimientoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Movimiento OT" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoMovimientoOTGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("Codigo_Movimiento_Ot") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cuenta Activa" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaActivaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("cuenta_activa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Medidor" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMedidorGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("numero_medidor") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Direccion Servicio" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDireccionServicioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("direccion_servicio") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dir.Distrito Canton" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDirDistritoCantonGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("dir_distrito_canton") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Val Consumo kwh" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValConsumokwhGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("val_consumo_kwh") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Lectura Actual" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblLecturaActualGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("lectura_actual") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ClienteHorario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblClienteHorarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("cliente_horario") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MesesPendientes" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMesPendientesGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("meses_pendientes") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Monto Energia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoEnergiaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_energia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Monto Subsidios" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoSubsidiosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_subsidios") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoComercializacion" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoComercializacionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_comercializacion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoAlumbrado" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoAlumbradoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_alumbrado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="tot_ser_elec_alum_pub" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbltotSerElecAlumPubGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("tot_ser_elec_alum_pub") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TotalPendientes" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPendientesGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_pendientes") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoBomberos" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoBomberosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_bomberos") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoBasura" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoBasuraGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_basura") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TotalTerceros" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalTercerosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_terceros") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TotalElectricidad" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalElectricidadGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_electricidad") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TotalPagar" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPagarDetGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("total_pagar") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoCoccionElectrica" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoCoccionElectricaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_coccion_electrica") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoCalentamientoAgua" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoCalentamientoAguaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_calentamiento_agua") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoTarifaElectrica" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoTarifaElectricaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_tarifa_electrica") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MontoTarifaDignidad" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMontoTarifaDignidadGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("monto_tarifa_dignidad") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CedRealizaTransa" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCedRealizaTransaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("cedula_realiza_transa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="NomRealizaTransa" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomRealizaTransaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("nombre_realiza_transa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ValorRecaudacion" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorRercaudacionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("valor_recaudacion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo Sucursal" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo Agencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoAgenciaGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_agencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo Usuario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("codigo_usuario") %>'></asp:Label>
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
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:LinkButton ID="LinkButton1" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelEE" OkControlID="btnOkEE"
                PopupControlID="pnlDetallePagosEMPELEC"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkEE" value="Done" type="button" />
            </div>

            <asp:Panel ID="pnlDetallePagosEMPELEC" runat="server" CssClass="modal" Style="display: none">
                <div id="Div1" runat="server" class="modal-container col-8">
                    <div class="modal-header">
                        <h2>DETALLE PAGOS EMPRESA ELECTRICA</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancelEE();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label19" runat="server" Text="Información del Titular" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label9" runat="server" Text="Cod. Cli./Cuenta Contrato:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <div class="col-10">
                                            <asp:TextBox ID="txtCuentaContrato" runat="server" Font-Bold="True" Width="130px" AutoPostBack="True" CssClass="col-5"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Monto Total de Partidas Abiertas"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblMonTotPartAbiertas" runat="server" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label25" runat="server" Text="Nombre: "></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblNombre" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label26" runat="server" Text="Cuenta Contrato: "></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:Label ID="lblNumContrato" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label12" runat="server" Text="ID TRANSACCIÓN:"></asp:Label>
                                    </div>

                                    <div class="col-7">
                                        <asp:Label ID="lblNumTransa" runat="server"></asp:Label>

                                        <div style="display: none">
                                            <asp:TextBox ID="txtPid" runat="server" CssClass="EstiloCajaTextos" Width="45px" Enabled="False"></asp:TextBox>
                                            <asp:Label ID="Label16" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                            <asp:TextBox ID="txtOffiIntTransaCajInt" runat="server" CssClass="EstiloCajaTextos" Width="65px" Enabled="False"></asp:TextBox>
                                            <asp:Label ID="Label17" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                            <asp:TextBox ID="txtIDFechaTransa" runat="server" CssClass="EstiloCajaTextos" Width="95px" Enabled="False"></asp:TextBox>
                                            <asp:Label ID="Label18" runat="server" Text="-" CssClass="EstiloLabel1"></asp:Label>
                                            <asp:TextBox ID="txtNumPagoTransa" runat="server" CssClass="EstiloCajaTextos" Width="130px" AutoPostBack="True"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="lblEtiComiCoop" runat="server" Text="COMISION"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:Label ID="lblValorPor" runat="server" ForeColor="#000066"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="lblTotPagarComi" runat="server" Text="TOTAL A PAGAR:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblTotPagar" runat="server" ForeColor="Green"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label30" runat="server" Text="MONTO A PAGAR:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtMontoPagar" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="OBSERVACIONES:"></asp:Label>
                                    </div>

                                    <div class="col-7">
                                        <asp:TextBox ID="txtObsPagoEfec" runat="server" CssClass="col-9" Height="90px" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensajeEMPELEC" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAnulaEMPELEC" runat="server" Text="Anular" CssClass="col-10 bg-desire" OnClick="btnAnulaEMPELEC_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label20" runat="server" Text="Información del Beneficiario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label13" runat="server" Text="TIPO IDENTIFICACIÓN"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlTipoIdentificacion" CssClass="col-9" runat="server" AutoPostBack="True" BackColor="#FFFF66" Font-Bold="True" Font-Size="12pt" ForeColor="#000066">
                                            <asp:ListItem Value="05">CEDULA</asp:ListItem>
                                            <asp:ListItem Value="04">RUC</asp:ListItem>
                                            <asp:ListItem Value="06">PASAPORTE</asp:ListItem>
                                            <asp:ListItem Value="07">CONSUMIDOR FINAL</asp:ListItem>
                                            <asp:ListItem Value="08">ID EXTERIOR</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label14" runat="server" Text="CÉDULA/RUC:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtcedulaSocio" runat="server" CssClass="col-5" AutoPostBack="True" Width="145px"></asp:TextBox>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label15" runat="server" Text="NOMBRES:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNomBeneficiario" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label21" runat="server" Text="CÓDIGO SOCIO:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodSocioBene" runat="server" CssClass="col-2" placeholder="0"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="txtCodSocioBene_FilteredTextBoxExtender1" runat="server" TargetControlID="txtCodSocioBene" FilterType="Numbers" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label24" runat="server" Text="SOCIO:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlSocio" runat="server" BackColor="#FFFF66" Font-Bold="True" CssClass="col-4" Font-Size="12pt" ForeColor="#000066" Style="margin-left: 1px">
                                            <asp:ListItem Value="0">Seleccionar</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label28" runat="server" Text="TELÉFONO:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTelefonoSocio" runat="server" CssClass="col-4"></asp:TextBox>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label29" runat="server" Text="E-MAIL:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtEmailBeneficiario" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Label ID="lblMenCoop" runat="server" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Label ID="lblNewReg" runat="server" Visible="False"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div>
                        <input id="btnCancelEE" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                    </div>
                </div>
                <div style="display: none">
                    <asp:Label ID="lblNumCuentaIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodProIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodTransaIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConceptoIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodProRevIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodTransaRevIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConcepRevIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="Label10" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblID" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblTipValPor" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConcepIngreIP" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblBanAnula" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodMovimiento" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodProdRevComi" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodTransaReverComi" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodConcepReverComi" CssClass="col-10" Style="margin-bottom: 5px;" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblAuxValorComision" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodCaja" runat="server" Style="margin-left: 5px; color: #000066;" CssClass="txt-medium bold"></asp:Label>
                    <asp:Label ID="lblCodEmpresa" runat="server" Style="margin-left: 5px; color: #000066;" CssClass="txt-medium bold"></asp:Label>
                    <asp:Label ID="lblCodOifIntCodCajaInt" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblNumGruSec" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblPid" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodPais" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblPorcetejePago" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblTipoPago" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblCodTransaOTComi" runat="server" Visible="False"></asp:Label>

                    <asp:Label ID="lblCodigoUsuairoAnulaEMPELEC" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodigoSucursaAnulaEMPELEC" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblCodigoAgenciaANulaEMPELEC" runat="server" Visible="False"></asp:Label>
                </div>
            </asp:Panel>


            <!--DETALLE PAGOS EMPRESA ELECTRICA AZOGUES-->
            <asp:LinkButton ID="LinkButton2" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelEE" OkControlID="btnOkEEA"
                PopupControlID="pnlDetallePagoEmpElecAzo"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkEEA" value="Done" type="button" />
            </div>

            <asp:Panel ID="pnlDetallePagoEmpElecAzo" runat="server" CssClass="modal" Style="display: none">
                <div id="Div2" runat="server" class="modal-container col-6">
                    <div class="modal-header">
                        <h2>DETALLE PAGOS EMPRESA ELECTRICA AZOGUES</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancelEE();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-6 caja">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label37" runat="server" Text="Titular:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:Label ID="lblNombreTitular" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label38" runat="server" Text="Cuenta Contrato:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:Label ID="lblCuentaContrato" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                        <asp:Label ID="Label39" runat="server" Text="Datos del Beneficiario" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label40" runat="server" Text="Identificación:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlTipoIdentificacionEmpElecAzo" Enabled="false" AutoPostBack="true" CssClass="col-9" runat="server">
                                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                                <asp:ListItem Value="C">Cédula</asp:ListItem>
                                                <asp:ListItem Value="R">RUC</asp:ListItem>
                                                <asp:ListItem Value="P">Pasaporte</asp:ListItem>
                                                <asp:ListItem Value="F">Consumidor Final</asp:ListItem>
                                                <asp:ListItem Value="E">Id Exterior</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtIndetificacionBeneEmpElecAzo" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label41" runat="server" Text="Socio:"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:DropDownList ID="ddlSocioEmpElecAzo" Enabled="false" CssClass="col-9" runat="server">
                                                <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label42" runat="server" Text="Nombre:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodigoSocioEmpElecAzo" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtNmbreBeneEmpElecAzo" Enabled="false" CssClass="col-7" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label43" runat="server" Text="Teléfono:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtTelefonoBeneEmpElecAzo" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label44" runat="server" Text="E-mail:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtEmailBeneEmpElecAzo" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label45" runat="server" Text="Dirección:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtDireccionBeneEmpElecAzo" Enabled="false" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-4 caja">
                                    <div class="col-10">
                                        <asp:Label ID="Label50" runat="server" Text="Total Planilla"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtTotalPlanillaEmpElecAzo" Enabled="false" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="Label51" runat="server" Text="Comisión"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtComisionEmpElecAzo" Enabled="false" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="Label52" runat="server" Text="Total"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtTotalPagarEmpElecAzo" CssClass="col-3 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-10">
                                            <asp:Label ID="Label53" runat="server" Text="TOTAL A PAGAR"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtValorRecibidoEmpElecAzo" CssClass="col-3 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div id="divObservacionesAnula" runat="server" class="col-10" style="margin-top: 5px">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-10">
                                                <asp:Label ID="Label49" runat="server" Text="Observaciones:"></asp:Label>

                                                <asp:TextBox ID="txtObservacionesEmpElecAzo" CssClass="col-10" TextMode="MultiLine" Height="80px" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-2">
                                    <asp:Label ID="Label36" runat="server" Text="Nombre:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNombrePersonaTransa" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                <div class="col-2">
                                    <asp:Label ID="Label46" runat="server" Text="Cédula:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCedulaPersonaTransa" CssClass="col-6" runat="server"></asp:TextBox>
                                </div>
                                <asp:Label ID="lblCodigoSucursalAnulaEmElecAzo" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodigoAgenciaAnulaEmpElecAzo" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodigoUsuarioAnulaEmpElecAzo" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <asp:Label ID="lblMensajeAnulacionEmpElecAzo" runat="server"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnAnularPago" runat="server" Text="Anular Pago" OnClientClick="this.disabled = true ; this.value='Anulando...';" UseSubmitBehavior="false" CssClass="col-10 bg-desire" OnClick="btnAnularPago_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div>
                        <input id="btnCancelEEA" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
