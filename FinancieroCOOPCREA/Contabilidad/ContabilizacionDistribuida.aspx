<%@ Page Title="Contabilización Distribuida" Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ContabilizacionDistribuida.aspx.cs" Inherits="Contabilidad_ContabilizacionDistribuida" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            CargarDatos();
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function CargarDatosOFI() {
            if (document.getElementById('<%=txtNumCuentaPlanOfi.ClientID %>').value != '')
                __doPostBack("<%= btnCargarCuentasOfi.UniqueID %>", "");
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'OFI18') {
                document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtNombreCuentaOFI18.ClientID %>').value = document.getElementById('hidNomL').value;
                __doPostBack("<%= txtNombreCuentaOFI18.UniqueID %>", "");
            }

            if (vari == 'OFI') {
                document.getElementById('<%=txtNumCuentaPlanOfi.ClientID %>').value = document.getElementById('hidCodOfi').value;
                document.getElementById('<%=txtNombreCuentaOfi.ClientID %>').value = document.getElementById('hidNomOfi').value;
                __doPostBack("<%= txtNombreCuentaOfi.UniqueID %>", "");
            }
        }

        function DatosDC() {
            __doPostBack("<%= btnCredDeb.UniqueID %>", "");
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtNumeroContabilizacion.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtNumeroContabilizacion.UniqueID %>", "");
        }

        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob.length != 0) {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
                }
                else {
                    alert("No se puede recuperar el comprobante contable: " + sNumComprob + "de la Sucursal: " + sCodigoSucursal);
                }
            }
            else {
                alert("No se puede cargar el comprobante contable de la susursal seleccionada por que no se encuentra contabilizada.");
            }
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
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
            setScrollPosSucursales();
            setScrollPosCuentaOficinas();
        }

        function saveScrollPostSucursales() {
            try {
                document.getElementById("<%=scrollPosSucursales.ClientID%>").value = document.getElementById("divSucursales").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosSucursales() {
            try {
                document.getElementById("divSucursales").scrollTop = document.getElementById("<%=scrollPosSucursales.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //******************************

        //******************************

        function saveScrollPostCuentaOficinas() {
            try {
                document.getElementById("<%=scrollPosCuentaOficinas.ClientID%>").value = document.getElementById("divCuentaOficinas").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosCuentaOficinas() {
            try {
                document.getElementById("divCuentaOficinas").scrollTop = document.getElementById("<%=scrollPosCuentaOficinas.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosSucursales" name="scrollPosSucursales" value="0" runat="server" />
    <input type="hidden" id="scrollPosCuentaOficinas" name="scrollPosCuentaOficinas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Contabilización Distribuida" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 flex flex-wrap flex-just-center">
                        <asp:Label ID="Label11" runat="server" Text="Nro. Conta." CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>

                    </div>
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="lblNumeroContabilizacion" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtNumeroContabilizacion" runat="server" AutoPostBack="True" Style="display: none" OnTextChanged="txtNumeroContabilizacion_TextChanged"></asp:TextBox>
                        <input id="Hiddeni" type="hidden" />
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label18" runat="server" Text="Estado" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="lblEstado" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnGuardar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnContabilizar" runat="server" Text="Contabilizar" OnClientClick="this.disabled = true ; this.value='Contabilizando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnContabilizar_Click" />
                    </div>
                </div>

                <div class="col-9 flex flex-wrap">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-2 caja">
                            <div class="col-10">
                                <asp:Label ID="Label12" runat="server" Text="Tipo Doc." CssClass="col-10"></asp:Label>

                                <asp:TextBox ID="txtTipoDoc" runat="server" CssClass="col-2" AutoPostBack="True"></asp:TextBox>
                                <asp:DropDownList ID="cmbTipoDoc" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-10">
                                <asp:Label ID="Label8" runat="server" Text="Fecha Comprobante" CssClass="col-10"></asp:Label>
                                <asp:TextBox ID="txtFecha" runat="server" CssClass="col-5"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                            </div>
                        </div>

                        <div class="col-8 caja">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 flex flex-just-center">
                                    <asp:Label ID="Label2" runat="server" Text="Administración General" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <div class="col-5">
                                        <asp:Label ID="Label19" runat="server" Text="Asiento Contable: " CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:LinkButton ID="lnkBtnAsientoContable" runat="server" CssClass="txt-medium" Font-Bold="true" OnClick="lnkBtnAsientoContable_Click"></asp:LinkButton>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-5">
                                    <asp:Label ID="Label3" runat="server" Text="Cuenta" CssClass="col-10"></asp:Label>
                                    <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                    <asp:Button ID="btnBuscaCuentas" runat="server" CssClass="botonesAbrePopUp" Text="..." OnClick="btnBuscaCuentas_Click" />
                                    <asp:Button ID="cmdCargarCuenta" runat="server" OnClick="cmdCargarCuenta_Click" Style="display: none;" Text="Cargar Cuenta" />
                                    <input id="hidCodL" type="hidden" />
                                    <input id="hidNomL" type="hidden" />

                                    <asp:Label ID="lblNombreCuenta" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtNombreCuentaOFI18" runat="server" OnTextChanged="txtNombreCuentaOFI18_TextChanged" Style="display: none" AutoPostBack="True"></asp:TextBox>
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label5" runat="server" Text="D/C"></asp:Label>
                                    <asp:RadioButtonList ID="rblDCOfi18" runat="server" CssClass="txt-small col-10" RepeatDirection="Horizontal" TextAlign="Left" AutoPostBack="True" OnSelectedIndexChanged="rblDCOfi18_SelectedIndexChanged">
                                        <asp:ListItem Selected="True">D</asp:ListItem>
                                        <asp:ListItem>C</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label6" runat="server" Text="Valor"></asp:Label>
                                    <asp:TextBox ID="txtValorOfi18" runat="server" OnBlur="DatosDC();" CssClass="txt-align-right col-9">0.00</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtValorOfi18_FilteredTextBoxExtender2"
                                        ValidChars="." runat="server"
                                        TargetControlID="txtValorOfi18"
                                        FilterType="Custom, Numbers"
                                        Enabled="True">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:Button ID="btnCredDeb" runat="server" Text="Button" Style="display: none" OnClick="btnCredDeb_Click" />
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="Label7" runat="server" Text="Observaciones"></asp:Label>
                                    <asp:TextBox ID="txtObservacionesOfi18" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-10" AutoPostBack="True" OnTextChanged="txtObservacionesOfi18_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-2 caja">
                            <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label20" runat="server" Text="Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <div id="divSucursales" onscroll="saveScrollPostSucursales();" class="col-10 tablaFija" style="overflow-y: scroll; height: 310px;">
                                    <asp:GridView ID="grdSucursales" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Sucursales que Mostrar"
                                        OnRowCommand="grdSucursales_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodEmpresaGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodSucursalGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSucursalGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SUCURSAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Agencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodAgenciaGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Agencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAgenciaGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"AGENCIA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView ID="grdSucursaleConta" runat="server" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay datos.."
                                        OnRowCommand="grdSucursaleConta_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Suc.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDSUCCONTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSucursalGRDSUCCONTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Asiento Conta.">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkBtnAsientoContaGRDSUCCONTA" CommandName="contable" runat="server" Text='<%# Eval("COM_NUMERO") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="col-8 caja">
                            <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label21" runat="server" Text="Cuenta Sucursales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="co-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-1">
                                    <asp:Label ID="Label9" runat="server" Text="Agencia"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblCodigoSucursal" runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreSucursal" runat="server"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:Label ID="Label10" runat="server" Text="Cuenta"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtNumCuentaPlanOfi" OnBlur="CargarDatosOFI()" runat="server" Width="100px"></asp:TextBox>
                                    <asp:Button ID="btnBuscarCtaOfi" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscarCtaOfi_Click" />
                                    <input id="hidCodOfi" type="hidden" />
                                    <input id="hidNomOfi" type="hidden" />

                                    <asp:Label ID="lblNombreCuentaOfi" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtNombreCuentaOfi" runat="server" AutoPostBack="True" Style="display: none" OnTextChanged="txtNombreCuentaOfi_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnCargarCuentasOfi" runat="server" Text="Button" Style="display: none" OnClick="btnCargarCuentasOfi_Click" />
                                </div>

                                <div class="col-1">
                                    <asp:Panel ID="Panel1" runat="server" Enabled="false">
                                        <asp:Label ID="Label13" runat="server" Text="D/C"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblDCOficinas" runat="server" CssClass="txt-small" RepeatDirection="Horizontal" TextAlign="Left" AutoPostBack="True">
                                            <asp:ListItem Selected="True">D</asp:ListItem>
                                            <asp:ListItem>C</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </asp:Panel>
                                </div>

                                <div class="col-1">
                                    <asp:Label ID="Label14" runat="server" Text="Valor"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtValorOficinas" runat="server" CssClass="txt-align-right col-9">0.00</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtValorOficinas_FilteredTextBoxExtender1"
                                        ValidChars="." runat="server"
                                        TargetControlID="txtValorOficinas"
                                        FilterType="Custom, Numbers"
                                        Enabled="True">
                                    </asp:FilteredTextBoxExtender>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label15" runat="server" Text="Observaciones"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtObservacionesOFI" runat="server" Height="40px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                </div>

                                <div class="col-1 caja">
                                    <asp:Button ID="bnrAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="bnrAgregar_Click" />
                                </div>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <div id="divCuentaOficinas" onscroll="saveScrollPostCuentaOficinas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px;">
                                    <asp:GridView ID="grdCuentasOficinas" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        Width="100%" EmptyDataText="No hay registro de comprobantes..." AutoGenerateColumns="False" OnRowCommand="grdCuentasOficinas_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Suc.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom.Suc.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSucursalGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroCuentaGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cuenta Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaDescripcionGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="D/C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDebitoCreditoGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CRE_DEB") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_VALOR") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDCUEOFI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CONCEPTO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:ButtonField CommandName="editar" ControlStyle-CssClass="txt-big color-orange-hibiscus fa fa-pencil" Text="">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                            <asp:ButtonField CommandName="eliminar" ControlStyle-CssClass="txt-small fa fa-trash-o txt-big" Text="">
                                                <ItemStyle ForeColor="#CC0000" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-10 caja" style="margin-top: 5px">
                                <div class="col-10 flex flex-just-end flex-align-content-center flex-align-items-center">
                                    <div class="col-1 flex flex-just-end">
                                        <asp:Label ID="Label16" runat="server" Text="Débito: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-1 flex flex-just-end">
                                        <asp:Label ID="lblDebito" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-1 flex flex-just-end">
                                        <asp:Label ID="Label17" runat="server" Text="Crédio: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-1 flex flex-just-end">
                                        <asp:Label ID="lblCredito" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-1 flex flex-just-end">
                                        <asp:Label ID="Label4" runat="server" Text="Diferencia: " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-1 flex flex-just-end">
                                        <asp:Label ID="lblDiferencia" runat="server" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblNEWComprobantes" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscaContaDis" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelB" Drag="true"
                OkControlID="btnOkayB" PopupControlID="pnlBuscarCD"
                TargetControlID="lnkBuscaContaDis">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayB" value="Done" type="button" />
                <input id="btnCancelB" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarCD" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonCOMP" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenCDOC" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderCOMP" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelCDOC" Drag="true" OkControlID="btnOkayCDOC" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelDOC" TargetControlID="LinkButtonCOMP">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCDOC" value="Done" type="button" />
                <input id="btnCancelCDOC" value="Cancel" type="button" />
            </div>
            <input id="hddCodCDOC1" type="hidden" />
            <div id="PanelDOC" style="display: none;">
                <iframe id="IframeCOMP" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
