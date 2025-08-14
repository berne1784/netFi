<%@ Page Title="Solicitud de Credito" Language="C#" AutoEventWireup="true" CodeFile="SolicitudCredito.aspx.cs" MasterPageFile="~/principal.master" Inherits="ObligacionesFinancieras_SolicitudCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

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

        /*
        Busqueda Institucion
        **/
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function CancelarLN() {
        }

        function cancel2() {
            window.parent.document.getElementById('btnCancelS').click();
        }

        function CancelarS() {
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Style="min-height: calc(100% - 30px); height: auto; overflow: hidden;"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS GENERALES">
                        <ContentTemplate>
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label1" runat="server" Text="Ingreso de Información Solicitud de Credito" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex flex-just-center" style="margin-top: 10px;">                                
                                <div class="col-6 caja flex flex-wrap">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-bottom:15px;">
                                        <div class="col-2">
                                            <asp:Label ID="Label14" runat="server" Text="Num. Crédito:" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:Label ID="lblNumCredito" runat="server" Text="NEW" CssClass="txt-medium" Font-Bold="True"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label4" runat="server" Text="Institucion:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodInstitucion" runat="server" CssClass="col-2" OnTextChanged="txtCodInstitucion_TextChanged" Enabled="false"></asp:TextBox>
                                            <asp:Button ID="btnBuscarInstitucion" runat="server" Text="..." Style="margin-left: 5px; margin-right: 5px;" />
                                            <asp:ModalPopupExtender ID="ModalPopupExtender7"
                                                runat="server"
                                                BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCancelLC"
                                                OkControlID="btnOkLN"
                                                OnCancelScript="CancelarLN();"
                                                PopupControlID="pnlBusquedaInstitucion"
                                                TargetControlID="btnBuscarInstitucion">
                                            </asp:ModalPopupExtender>
                                            <div class="popup_Buttons" style="display: none">
                                                <input id="btnOkLN" type="button" value="Done" />
                                                <input id="btnCancelLN" type="button" value="Cancel" />
                                            </div>
                                            <asp:TextBox ID="txtNombreInstitucion" runat="server" CssClass="col-7" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px;">
                                        <div class="col-5">
                                            <asp:Label ID="Label2" runat="server" Text="Moneda:" CssClass="col-2"></asp:Label>
                                            <asp:DropDownList ID="cmbMoneda" runat="server" Width="120px"></asp:DropDownList>
                                        </div>                                        
                                    </div>
                                    <div class="col-10 flex flex-wrap" style="margin-top: 15px;">
                                        <asp:Label ID="Label22" runat="server" Text="Doc. Original Operación:" CssClass="col-2 txt-small" Font-Bold="True" ForeColor="#000066"></asp:Label>
                                        <asp:TextBox ID="txtNumOperacion" runat="server" Width="90px"></asp:TextBox>
                                    </div> 
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label21" runat="server" Text="Doc. Original Pagaré:" CssClass="col-2 txt-small" Font-Bold="True" ForeColor="#000066"></asp:Label>
                                        <asp:TextBox ID="txtNumPagare" runat="server" Width="90px"></asp:TextBox>
                                    </div>                                     
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label6" runat="server" Text="Cant. solicita:" CssClass="col-2"></asp:Label>
                                        <asp:TextBox ID="txtCantidadSolicita" runat="server"></asp:TextBox>
                                    </div> 
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label20" runat="server" Text="Plazo en Meses:" CssClass="col-2"></asp:Label>
                                        <asp:TextBox ID="txtPlazoMeses" runat="server"></asp:TextBox>
                                    </div>  
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label5" runat="server" Text="Periodicidad:" CssClass="col-2"></asp:Label>
                                        <asp:DropDownList ID="ddlPeriodicidad" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPeriodicidad_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:TextBox ID="txtDiasPlazo" runat="server" Enabled="false" Width="50px"></asp:TextBox>
                                    </div>                                              
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label7" runat="server" Text="Num. Cuotas:" CssClass="col-2"></asp:Label>
                                        <asp:TextBox ID="txtNumCuotas" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label23" runat="server" Text="Fecha Inicial Créd.:" CssClass="col-2"></asp:Label>
                                        <asp:TextBox ID="txtFechaInicialCred" runat="server" Width="90px" style="margin-right: 5px;"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaInicialCred" Mask="99/99/9999" MaskType="Date"
                                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                        <asp:ImageButton ID="ibTxtFechaInicialCred" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25px"/>
                                        <asp:CalendarExtender ID="ceTxtFechaInicialCred" PopupButtonID="ibTxtFechaInicialCred" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicialCred" Enabled="True" />
                                    </div>  
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label8" runat="server" Text="Tasa:" CssClass="col-2"></asp:Label>
                                        <asp:TextBox ID="txtTasa" runat="server"></asp:TextBox>
                                    </div> 
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label9" runat="server" Text="Tabla Amortizacion:" CssClass="col-2"></asp:Label>
                                        <asp:DropDownList ID="ddlTipoTablaAmort" runat="server">
                                            <asp:ListItem Value="P">Pago Fijo</asp:ListItem>
                                            <asp:ListItem Value="C">Capital Fijo</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>      
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <div class="col-2">
                                            <asp:Label ID="Label10" runat="server" Text="Cuenta Bancos:" CssClass="col-2"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodigoCuentaBancos" Enabled="false" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlCuentasBancos" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCuentasBancos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                        </div>
                                        
                                        <div class="col-2" style="display: none;">
                                            <asp:Label ID="Label11" runat="server" Text="Int. Fijo:"></asp:Label>
                                            <asp:CheckBox ID="chkInteresFijo" runat="server" />
                                        </div>
                                        <div class="col-1" style="display:none;">
                                            <asp:Label ID="Label12" runat="server" Text="Dia Fijo:"></asp:Label>
                                            <asp:CheckBox ID="chkMismoDia" runat="server" />
                                        </div>
                                    </div>                
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                        <asp:Label ID="Label13" runat="server" Text="Observaciones:" CssClass="col-2"></asp:Label>
                                        <asp:TextBox ID="txtObservaciones" runat="server" Width="300px" Rows="4"></asp:TextBox>
                                    </div>   
                                    <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 10px; margin-bottom: 10px;">                                        
                                        <div class="caja" style="margin-right: 5px;">
                                            <asp:Button ID="btnGenerarTablaAmort" runat="server" Text="Tabla de Amortizacion" OnClick="btnGenerarTablaAmort_Click" />
                                        </div>                                        
                                    </div>
                                </div>
                                <div class="col-2 caja flex flex-wrap flex-just-center">
                                    <div class="col-10 flex flex-wrap" style="margin-right: 5px; max-height: 80px;">
                                        <div class="caja col-10">
                                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                        </div>
                                        <div class="caja col-10">
                                            <asp:Button ID="btnGrabarSolicitud" runat="server" Text="Grabar Solicitud" CssClass="col-10" OnClick="btnGrabarSolicitud_Click" />
                                        </div> 
                                        <div class="caja col-10">
                                            <asp:Button ID="btnEliminarSolicitud" runat="server" Text="Eliminar Solicitud" CssClass="col-10" OnClick="btnEliminarSolicitud_Click" />
                                        </div>                                       
                                        <div class="caja col-10">
                                            <asp:Button ID="btnBuscarSolicitud" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarSolicitud_Click" />
                                            <asp:ModalPopupExtender ID="ModalPopupExtender1"
                                                runat="server"
                                                BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCancelS"
                                                OkControlID="btnOkS"
                                                OnCancelScript="CancelarS();"
                                                PopupControlID="pnlBusquedaSolicitud"
                                                TargetControlID="btnBuscarSolicitud">
                                            </asp:ModalPopupExtender>
                                            <div class="popup_Buttons" style="display: none">
                                                <input id="btnOkS" type="button" value="Done" />
                                                <input id="btnCancelSC" type="button" value="Cancel" />
                                            </div>
                                        </div>
                                        <div class="col-10" style="height: 235px;"></div>
                                        <div class="caja col-10">
                                            <asp:Button ID="btnLiquidarOperacion" runat="server" Text="Liquidar Operación" CssClass="col-10" OnClick="btnLiquidarOperacion_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <asp:Panel ID="pnlBusquedaInstitucion" runat="server" CssClass="modal">
                                <div class="modal-container col-8">
                                    <div class="modal-header">
                                        <h2>Busqueda Institucion Financiera</h2>
                                        <div class="TitlebarRight" onclick="cancel1();">
                                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                        </div>                                    
                                    </div>
                                    <div class="modal-content">
                                        <div style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server">
                                                <asp:GridView ID="grdBusquedaInstitucion" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBusquedaInstitucion_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodEmpresaGRDListaInst" Text='<%# Eval("CODIGO_EMPRESA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Codigo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodInstGRDListaInst" Text='<%# Eval("INS_CODIGO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Nom. Institucion">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNomInstGRDListaInst" Text='<%# Eval("INS_NOMBRE") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo Id." Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoIdInstGRDListaInst" Text='<%# Eval("INS_TIPO_IDENTIFICACION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Id">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblIdInstGRDListaInst" Text='<%# Eval("INS_RUC") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Direccion">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDirInstGRDListaInst" Text='<%# Eval("INS_DIRECCION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Ciudad">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCiudadInstGRDListaInst" Text='<%# Eval("INS_CIUDAD") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Telefono">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTelInstGRDListaInst" Text='<%# Eval("INS_TELEFONO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Contacto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblContInstGRDListaInst" Text='<%# Eval("INS_CONTACTO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Representante">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRepInstGRDListaInst" Text='<%# Eval("INS_REPRESENTE") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Id. Representante">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblIdRepInstoGRDListaInst" Text='<%# Eval("INS_CIREPRESENTANTE") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo. Institucion" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoInstGRDListaInst" Text='<%# Eval("TIPO_ENTIDAD_FINANCIERA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Estado" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEstadoGRDListaInst" Text='<%# Eval("INS_ESTADO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="col-10" style="display: none">
                                            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlBusquedaSolicitud" runat="server" CssClass="modal">
                                <div class="modal-container col-4">
                                    <div class="modal-header">
                                        <h2>Busqueda Solicitud Credito</h2>
                                        <div class="TitlebarRight" onclick="cancel2();">
                                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                        </div>                                    
                                    </div>
                                    <div class="modal-content">
                                        <div style="margin-top: 5px">
                                            <asp:Panel ID="Panel1" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server" Width="100%">
                                                <asp:GridView ID="grdBusquedaSolicitud" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBusquedaSolicitud_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Num. Credito">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumCredGRDListaSoli" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Institucion">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInstitucionGRDListaSoli" Text='<%# Eval("institucion") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha de Credito">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaCreditoGRDListaSoli" Text='<%# Eval("fecha_credito", "{0:d}") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Valor">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorCredGRDListaSoli" Text='<%# Eval("valor_credito") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="col-10" style="display: none">
                                            <input id="btnCancelS" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TABLA DE AMORTIZACION">
                        <ContentTemplate>
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label3" runat="server" Text="Tabla Generada" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex flex-just-center" style="margin-top: 10px;">
                                <div class="col-7 caja flex flex-wrap">
                                    <div style="overflow: auto; height: 300px;" class="tablaFija col-10">
                                        <asp:GridView ID="grdTablaAmortizacion" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Orden">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrdenCuotaGRDTA" Text='<%# Eval("ORDEN_CUOTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Fecha Vencimiento">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="lblFechaVenceGRDTA" Text='<%# Eval("FECHA_VENCE", "{0:d}") %>' runat="server" Width="90px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Saldo">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="lblSaldoGRDTA" Text='<%# Eval("SALDO") %>' runat="server" Width="100px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capital">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="lblCapitalGRDTA" Text='<%# Eval("CAPITAL") %>' runat="server" OnTextChanged="lblCapitalGRDTA_TextChanged" AutoPostBack="true" Width="100px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Interes">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="lblInteresGRDTA" Text='<%# Eval("INTERES") %>' runat="server" OnTextChanged="lblInteresGRDTA_TextChanged" AutoPostBack="true" Width="100px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="ddlEstadoGRDTA" DataSource='<%# ObtenerEstadosCredito() %>' DataTextField="DESCRIPCION" DataValueField="ESTADO" runat="server" Width="100px">
                                                        </asp:DropDownList>
                                                        <asp:Label ID="lblEstadoGRDTA" Text='<%# Eval("ESTADO") %>' runat="server" Visible="false"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPagoGRDTA" Text='<%# Eval("PAGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>                                                
                                                <asp:TemplateField HeaderText="Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalGRDTA" Text='<%# Eval("TOTAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rubros">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="lblRubrosGRDTA" Text='<%# Eval("RUBROS") %>' runat="server" Width="100px"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="col-10" style="margin-top: 10px; display: none;"></div>
                                <div class="col-7 caja flex flex-wrap">
                                    <asp:Label ID="Label15" runat="server" Text="Totales" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                                    <div class="col-10 flex flex-wrap flex-just-s-around" style="margin-top: 5px;">
                                        <div class="col-2 flex flex-wrap">
                                            <asp:Label ID="Label16" runat="server" Text="Capital" CssClass="col-10"></asp:Label>
                                            <asp:TextBox ID="txtCapital" runat="server" Width="100px" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-2 flex flex-wrap">
                                            <asp:Label ID="Label17" runat="server" Text="Interes" CssClass="col-10"></asp:Label>
                                            <asp:TextBox ID="txtInteres" runat="server" Width="100px" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-2 flex flex-wrap">
                                            <asp:Label ID="Label18" runat="server" Text="Pago" CssClass="col-10"></asp:Label>
                                            <asp:TextBox ID="txtPago" runat="server" Width="100px" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-2 flex flex-wrap">
                                            <asp:Label ID="Label19" runat="server" Text="Total" CssClass="col-10"></asp:Label>
                                            <asp:TextBox ID="txtTotal" runat="server" Width="100px" Enabled="false"></asp:TextBox>
                                        </div>
                                        <asp:Label ID="lblEstadoCred" runat="server" Text="P" Visible="false"></asp:Label>                                        
                                    </div>                                    
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>