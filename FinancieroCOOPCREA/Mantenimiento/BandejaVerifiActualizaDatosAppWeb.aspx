<%@ Page Language="C#" Title="Bandeja de Actualizacion Datos App_Web" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="BandejaVerifiActualizaDatosAppWeb.aspx.cs" Inherits="Mantenimiento_BandejaVerifiActualizaDatosAppWeb" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function NuevaPestanaIngresoSocios(codigoSocio) {
            if (codigoSocio.length != 0) {
                window.open('../ingresosocios.aspx?valor1=1&sCodSocio=' + (codigoSocio) + '&sNumC=0' + '&sProd=0' + '&sSaldoTransa=0' + '&sConcepto=0' + '&sCodTransa=0' + '&sSecuenciaLicitud=0' + '&sEfectivo=0' + '&sCheque=0', '_ blank');
            }
            else {
                alert("INGRESO SOCIOS: No existe la información del socio.");
            }
        }

        function NuevaPestanaInformacionSocios(codigoSocio) {
            if (codigoSocio.length != 0) {
                window.open('../informaciosocio.aspx?sCodSocio=' + (codigoSocio), '_ blank');
            }
            else {
                alert("INFORMACIÓN SOCIOS: No existe la información del socio.");
            }
        }

        function NuevaPestanaCreacionPersonas(url,DirPag,codigoSocio) {
            if (codigoSocio.length != 0) {
                window.open(url + DirPag + (codigoSocio), '_ blank');
            }
            else {
                alert("CREACION DE PERSONAS: No existe la información de persona.");
            }
        }

        function cancelBI() {
            window.parent.document.getElementById('btnCancelBI').click();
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
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCuentasVerificar();
        }

        function saveScrollPostCuentasVerificar() {
            try {
                document.getElementById("<%=scrollPosCtaVerificar.ClientID%>").value = document.getElementById("divCuentasVerificar").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCuentasVerificar() {
            try {
                document.getElementById("divCuentasVerificar").scrollTop = document.getElementById("<%=scrollPosCtaVerificar.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosCtaVerificar" name="scrollPosCtaVerificar" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Verificación Actualización de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="440px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Cuentas por verificar">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class=" col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Busquedas" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                        <asp:ListItem Selected="True" Value="FE">Por fechas</asp:ListItem>
                                        <asp:ListItem Value="ES">Por estados</asp:ListItem>
                                        <asp:ListItem Value="CA">Por Canal</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>

                                <div id="divFechaInicial" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label4" runat="server" Text="Fecha Inicial:"></asp:Label>
                                    </div>
                                    <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                        <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                    </div>
                                </div>

                                <div id="divFechaFinal" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label5" runat="server" Text="Fecha Final:"></asp:Label>
                                    </div>
                                    <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </div>

                                <div id="divEstados" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Estados: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlEstados" runat="server">
                                            <asp:ListItem Selected="True" Value="1">PENDIENTE</asp:ListItem>
                                            <asp:ListItem Value="2">PENDIENTE(OBSERVACIONES)</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div id="divCanal" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Canal: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlCanal" runat="server">
                                            <asp:ListItem Selected="True" Value="WEB">WEB</asp:ListItem>
                                            <asp:ListItem Value="APP">APP</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div id="div1" runat="server" class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnBuscarCuentas" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarCuentas_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-8 caja">
                                <div id="divCuentasVerificar" onscroll="saveScrollPostCuentasVerificar();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                                    <asp:GridView ID="grdCuentasVerificar" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe registros."
                                        OnRowCommand="grdCuentasVerificar_RowCommand" OnRowDataBound="grdCuentasVerificar_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cuenta" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaGRDVERI" Text='<%# Eval("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProductoGRDVERI" Text='<%# Eval("codigo_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Producto" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionProductoGRDVERI" Text='<%# Eval("descripcion_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDVERI" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSocioGRDVERI" Text='<%# Eval("nombre_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdentificacionGRDVERI" Text='<%# Eval("mcli_numero_id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDVERI" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSucursalGRDVERI" Text='<%# Eval("descripcion_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDVERI" Text='<%# Eval("codigo_usuario") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCanalGRDVERI" Text='<%# Eval("canal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario Aper.Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuarioAperturaCuentaGRDVERI" Text='<%# Eval("nombres_usuario") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="ingreSocio" Text="Ingreso Socios" visible="false"/>

                                            <asp:ButtonField CommandName="infoSocio" Text="Información Socio" visible="false"/>

                                            <asp:ButtonField CommandName="creaCuentas" Text="Mantenimiento de Personas" />

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtObservacionesGRDVERI" Enabled="false" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                    <asp:LinkButton ID="lnkObservacionesGRDVERI" CommandName="observaciones" runat="server" Text="Ver Observaciones" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:DropDownList AppendDataBoundItems="true" ID="ddlEstadosGRDVERI" runat="server">
                                                        <asp:ListItem Selected="True" Value="P">PENDIENTE</asp:ListItem>
                                                        <asp:ListItem Value="F">VERIFICADO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div style="display:none">
                                <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                <input id="sNumeroRegistro" type="hidden" />
                                <asp:Button ID="Button1" runat="server" Text="Button" style="display:none" />
                            </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Cuentas Verificadas">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2 caja">
                                <div class=" col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label6" runat="server" Text="Busquedas" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:RadioButtonList ID="rblTipoBusquedaCtaVeri" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusquedaCtaVeri_SelectedIndexChanged" runat="server">
                                        <asp:ListItem Selected="True" Value="FE">Por fechas</asp:ListItem>
                                        <%--<asp:ListItem Value="ES">Por estados</asp:ListItem>--%>
                                        <asp:ListItem Value="CA">Por canal</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>

                                <div id="divFechaIniBusqueda" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label7" runat="server" Text="Fecha Inicial:"></asp:Label>
                                    </div>
                                    <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:TextBox ID="txtFechaIniVeri" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIniVeri" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="img1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                        <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="img1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniVeri" />
                                    </div>
                                </div>

                                <div id="divFechaFinBusqueda" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4">
                                        <asp:Label ID="Label8" runat="server" Text="Fecha Final:"></asp:Label>
                                    </div>
                                    <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <asp:TextBox ID="txtFechaFinVeri" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinVeri" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="img2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                        <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="img2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinVeri" />
                                    </div>
                                </div>

                                <%--<div id="divEstadosBusqueda" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Estados: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlEstadosBusqueda" runat="server">
                                            <asp:ListItem Selected="True" Value="1">Activa</asp:ListItem>
                                            <asp:ListItem Value="2">Cuenta Cerrada</asp:ListItem>
                                            <asp:ListItem Value="3">Inactiva</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>--%>

                                <div id="divCanalVerificados" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Canal: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlCanalVerificado" runat="server">
                                            <asp:ListItem Selected="True" Value="WEB">WEB</asp:ListItem>
                                            <asp:ListItem Value="APP">APP</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div id="div5" runat="server" class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnBusqueda" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBusqueda_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-8 caja">
                                <asp:Panel ID="pnlCtaVerificadas" runat="server" ScrollBars="Vertical" CssClass="col-10" Height="300px">
                                    <asp:GridView ID="grdCuentasVerificadas" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe registros."
                                        OnRowCommand="grdCuentasVerificadas_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cuenta" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaGRDCTA" Text='<%# Eval("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProductoGRDCTA" Text='<%# Eval("codigo_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Producto" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionProductoGRDCTA" Text='<%# Eval("descripcion_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDCTA" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreSocioGRDCTA" Text='<%# Eval("nombre_socio") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdentificacionGRDCTA" Text='<%# Eval("mcli_numero_id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRDCTA" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Sucursal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSucursalGRDCTA" Text='<%# Eval("descripcion_sucursal") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario Apertura">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuarioAperturaGRDCTA" Text='<%# Eval("nombres_usu_apertura") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombres Usuario Actualiza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuarioVerificaGRDCTA" Text='<%# Eval("nombres_usu_verificador") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Usuario Actualiza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaVerificaGRDCTA" Text='<%# Eval("fecha_sistema") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="observaciones" Text="Observaciones" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!-- CREA-->
            <asp:LinkButton ID="LinkButton11" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender13" TargetControlID="LinkButton11"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                CancelControlID="btnCancelBI"
                PopupControlID="pnlObservaciones" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlObservaciones" CssClass="modal" runat="server">
                <div id="Div1Ins" style="" class="modal-container col-5">
                    <div class="modal-header" id="Div2Ins">
                        <h3>OBSERVACIONES ACTUALIZACIóN DATOS</h3>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancelBI();"></span>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <input id="btnCancelBI" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                            <asp:Panel ID="pnlInstitucionesSelec" runat="server" CssClass="col-10" Style="height: 270px;" ScrollBars="Vertical">
                                <asp:GridView ID="grdObservaciones" runat="server" Width="100%" AutoGenerateColumns="False"
                                    CssClass="table" HeaderStyle-CssClass="table-header color-white" EmptyDataText="No Hay Datos.">
                                    <Columns>

                                        <asp:TemplateField HeaderText="" Visible="false" HeaderStyle-CssClass="table-header color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoVerificacionOBSGRD" Text='<%#Eval("codigo_solicitud") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" HeaderStyle-CssClass="table-header color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRD" Text='<%#Eval("observacion") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado" HeaderStyle-CssClass="table-header color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRD" Text='<%#Eval("descripcion_estado") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha de Actualización" HeaderStyle-CssClass="table-header color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfechaGRD" Text='<%#Eval("fecha_actualizacion") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="table-header color-white" />
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" style="display: none" />
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
