<%@ Page Language="C#" Title="Créditos con Excepción" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="CreditosExcepciones.aspx.cs" Inherits="Credito_CreditosExcepciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function NuevaPestanaCredito(sNumeroCredito, sCodigoProducto, sCodigoSocio) {
            if (sNumeroCredito.length != 0) {
                if (sNumeroCredito.length != 0 && sCodigoSocio.length != 0 && sCodigoProducto.length != 0) {
                    window.open('SolicitudCredito.aspx?sNumCredito=' + (sNumeroCredito) + '&sCodSocio=' + (sCodigoSocio) + '&sCodProducto=' + (sCodigoProducto), '_ blank');
                }
                else {
                    alert("No se puede recuperar el Crédito Nro.: " + sNumeroCredito + " debido a que no estan completos los datos Por Favor revisar la información.");
                }
            }
            else {
                alert("No se puede cargar el Crédito por que no existe el número.");
            }
        }

        function NuevaPestanaInfoSocio(sCodigoSocio) {
            if (sCodigoSocio.length != 0) {
                window.open('../InformacioSocio.aspx?sCodSocio=' + (sCodigoSocio), '_ blank');
            }
            else {
                alert("No se puede verificar la información del socio debido a que no existe el código.")
            }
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
            setScrollPos();
        }
        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Listado de Créditos con Excepciones"></asp:Label>
            </div>
            <div class="col-10">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="500px"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CRÉDITOS CON EXCEPCIONES">
                        <ContentTemplate>
                            <div id="divScroll" class="tablaFija col-10" onscroll="saveScrollPos();" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCreditosExcepciones" runat="server" Font-Size="11px" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    EmptyDataText="No existe ningun crédito con excepciones..." OnRowCommand="grdCreditosExcepciones_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Excepciones">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkExcepcionesGRDCREDEXCEP" CommandName="ListaExcepciones" Text="Excepciones" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" ID="cmbEstadoGRDCREDTECAPRO" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px">
                                                    <asp:ListItem Value="X">Excepcion</asp:ListItem>
                                                    <asp:ListItem Value="R">Revisión</asp:ListItem>
                                                    <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="N">Negado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDCREDEXCEP" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fec.Excep.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDCREDEXCEP" Text='<%# Bind ("FECHA_EXCEPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDCREDEXCEP" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Suc">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRDCREDEXCEP" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Credito">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkNumCreditoGRDCREDEXCEP" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDCREDEXCEP" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRDCREDEXCEP" Font-Size="12px" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                            <ControlStyle ForeColor="#208120" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cuota">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuotasGRDCREDEXCEP" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tasa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDCREDEXCEP" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCREDEXCEP" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCREDEXCEP" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCREDEXCEP" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCREDEXCEP" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkCodigoSocioGRDCREDEXCEP" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSocioGRDCREDEXCEP" Style="min-width: 200px" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle ForeColor="Blue" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCedulaSocioGRDCREDEXCEP" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periocidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDCREDEXCEP" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOficialCreditoGRDCREDEXCEP" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOficialCreditoGRDCREDEXCEP" Style="min-width: 150px" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="obs">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCREDEXCEP" Style="min-width: 200px" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardar" runat="server" Text="GUARDAR DATOS" CssClass="col-10" OnClick="btnGuardar_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CRÉDITOS CON EXCEPCIONES(PLAZO)">
                        <ContentTemplate>
                            <div id="divScrollP" class="tablaFija col-10" onscroll="saveScrollPos();" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCredExcepcionesPlazo" runat="server" Font-Size="11px" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    EmptyDataText="No existe ningun crédito con excepciones..." OnRowCommand="grdCredExcepcionesPlazo_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Excepciones">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkExcepcionesGRDCREDEXPLAZO" CommandName="ListaExcepciones" Text="Excepciones" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:DropDownList AutoPostBack="true" ID="cmbEstadoGRDCREDEXPLAZO" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="125px">
                                                    <asp:ListItem Value="X">Excepcion</asp:ListItem>
                                                    <asp:ListItem Value="B">Aprobado</asp:ListItem>
                                                    <asp:ListItem Value="N">Negado</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDCREDEXPLAZO" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fec.Excep.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaRevisionGRDCREDEXPLAZO" Text='<%# Bind ("FECHA_EXCEPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRDCREDEXPLAZO" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Suc">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRDCREDEXPLAZO" Text='<%# Bind ("NOMBRE_SUCURSAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Credito">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkNumCreditoGRDCREDEXPLAZO" CommandName="NumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaCreditoGRDCREDEXPLAZO" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Soli.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRDCREDEXPLAZO" Font-Size="12px" Text='<%# Convert.ToDecimal(Eval ("CANT_SOLI")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                            <ControlStyle ForeColor="#208120" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cuota">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCuotasGRDCREDEXPLAZO" Text='<%# Bind ("NUM_CUOTAS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tasa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasaInteresGRDCREDEXPLAZO" Text='<%# Bind ("TASA_INTERES") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMonedaGRDCREDEXPLAZO" Text='<%# Bind ("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Mon." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMonedaGRDCREDEXPLAZO" Text='<%# Bind ("DESCRIPCION_MONEDA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDCREDEXPLAZO" Text='<%# Bind ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Desc.Prod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDCREDEXPLAZO" Text='<%# Bind ("descrip_producto") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod.Socio">
                                            <ItemTemplate>
                                                <asp:Label  ID="lnkCodigoSocioGRDCREDEXPLAZO" CommandName="CodigoSocio" runat="server" Text='<%# Eval("CODIGO_SOCIO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSocioGRDCREDEXPLAZO" Style="min-width: 200px" Text='<%# Bind ("nombre_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle ForeColor="Blue" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ced.Socio" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCedulaSocioGRDCREDEXPLAZO" Text='<%# Bind ("cedula_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periocidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDCREDEXPLAZO" Text='<%# Bind ("PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ofi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOficialCreditoGRDCREDEXPLAZO" Text='<%# Bind ("OFICRE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nom.Ofi.Cred.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomOficialCreditoGRDCREDEXPLAZO" Style="min-width: 150px" Text='<%# Bind ("OFICIAL_CREDITO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="obs">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRDCREDEXPLAZO" Style="min-width: 200px" Text='<%# Bind ("OBS") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardarExPlazo" runat="server" Text="GUARDAR DATOS" CssClass="col-10" OnClick="btnGuardarExPlazo_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
                <iframe id="Iframe3" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <input id="HiddenEx" type="hidden" />
            <asp:ModalPopupExtender ID="ModalPopupExtenderEx" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelEx" Drag="true" OkControlID="btnOkayEx" OnCancelScript="Cancelar1();"
                OnOkScript="NewExpanseOkay1();" PopupControlID="PanelEx" TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayEx" value="Done" type="button" />
                <input id="btnCancelEx" value="Cancel" type="button" />
            </div>
            <input id="hddCodEx" type="hidden" />
            <div id="PanelEx" style="display: none;">
                <iframe id="IframeEx" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
