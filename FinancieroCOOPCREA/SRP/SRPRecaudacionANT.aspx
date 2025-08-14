<%@ Page Language="C#" Title="Recaudación ANT" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SRPRecaudacionANT.aspx.cs" Inherits="SRP_SRPRecaudacionANT" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="../jquery/jquery.min.js"></script>

    <script>
        ////////////IMPRESIONES NEO

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                // alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                // $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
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
            catch (ex) { };
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop =
                    document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Height="400px"
                Width="100%" AutoPostBack="True" CssClass="tabs col-10 flex flex-wrap" OnActiveTabChanged="TabContainer1_ActiveTabChanged">
                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="RECAUDACIÓN ANT">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label11" runat="server" Text="Datos del Titular" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label1" runat="server" Text="Identificador:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtClaveCatastral" CssClass="col-4" runat="server" BackColor="#FFFF66"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label15" runat="server" Text="Tipo Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlTipoIdentificacion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIdentificacion_SelectedIndexChanged" BackColor="#FFFF66" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Style="margin-left: 1px">
                                            <asp:ListItem Value="05">CEDULA</asp:ListItem>
                                            <asp:ListItem Value="04">RUC</asp:ListItem>
                                            <asp:ListItem Value="06">PASAPORTE</asp:ListItem>
                                            <asp:ListItem Value="07">CONSUMIDOR FINAL</asp:ListItem>
                                            <asp:ListItem Value="08">ID EXTERIOR</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="Identificacion:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtId" runat="server" BackColor="#FFFF66" OnTextChanged="txtId_OnTextChanged" CssClass="col-4" AutoPostBack="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2"></div>
                                    <div class="col-8"></div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Nombre:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNombre" runat="server" CssClass="col-6" BackColor="#FFFF66" Style="text-transform: uppercase"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label4" runat="server" Text="Codigo Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodSocio" runat="server" CssClass="col-4" BackColor="#FFFF66" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label5" runat="server" Text="Es Socio:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:RadioButtonList ID="rdSocio" runat="server">
                                            <asp:ListItem Value="S" Text="SI" Enabled="false" Selected="True"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="NO" Enabled="false"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Telefono:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-4" BackColor="#FFFF66"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="col-4" BackColor="#FFFF66"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label8" runat="server" Text="Persona que realiza la Transaccion" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Nombre:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNomPersonaTran" runat="server" BackColor="#FFFF66" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Cedula:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCedPersonaTran" runat="server" BackColor="#FFFF66" CssClass="col-4"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGrabar" runat="server" Text="GRABAR" CssClass="col-10 bg-high-blue" OnClick="btnGrabar_OnClick" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                    <div class="col-5">
                                        <label class="checkbox txt-small">
                                            <input type="checkbox" class="txt-small" id="useDefaultPrinter" checked="checked" /><strong class="txt-small">Impresora por defecto</strong>
                                        </label>
                                        <div id="loadPrinters">
                                            <input type="button" class="txt-small" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <div id="installedPrinters" style="visibility: hidden;" class="txt-small">
                                            <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                                            <select name="installedPrinterName" id="installedPrinterName" class="txt-small"></select>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Detalle">
                    <HeaderTemplate>DETALLE</HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-8 caja">
                                <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="width: 100%; height: 360px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                    <asp:GridView ID="grdDetalle" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        AutoGenerateColumns="False" EmptyDataText="No hay datos..." Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodGrdDetalle" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_RUBRO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodRubBCEGrdDetalle" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_RUBRO_BCE") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripcion">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescGrdDetalle" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="VALOR">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGrdDetalle" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaPend" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaPend_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-2 caja">
                                <div class="col-10 caja">
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Label ID="Label12" runat="server" Text="Valor Comision" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-just-center">
                                        <asp:TextBox ID="txtValComision" runat="server" CssClass="txt-medium col-10" Font-Size="16px" Enabled="False" Font-Bold="True"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 caja">
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Label ID="Label13" runat="server" Text="Total Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-just-center">
                                        <asp:TextBox ID="txtTotalRubros" runat="server" CssClass="txt-medium col-10" Font-Size="16px" Enabled="False" Font-Bold="True"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 caja">
                                    <div class="col-10 flex flex-just-center">
                                        <asp:Label ID="Label14" runat="server" Text="Total a pagar" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-just-center">
                                        <asp:TextBox ID="txtTotalPagar" runat="server" CssClass="txt-medium col-10" ForeColor="#336600" Enabled="False" Font-Size="16px" Font-Bold="True"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Anulacion">
                    <HeaderTemplate>ANULACION DE PAGOS RECAUDADOS</HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnCargarRecDiaria" runat="server" Text="CARGAR DATOS" CssClass="col-10" OnClick="btnCargarRecDiaria_OnClick" />
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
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
                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL_TRANSACCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="# Pago">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPagoGrdAnulacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_PAGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="anular" Text="Anular"></asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Label ID="lblNumFilaAnulacion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblNumPago" runat="server" Visible="False"></asp:Label>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Reimpresion">
                    <HeaderTemplate>REIMPRESION DE PAGOS</HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10">
                            <asp:Panel ID="panel" runat="server">
                                <asp:GridView ID="grdReimpresionPagos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay datos..." OnRowCommand="grdReimpresionPagos_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Identificacion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdGrdReimpresion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"IDENTIFICACION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nombres">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomGrdReimpresion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Clave Catastral">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdClavCatGrdReimpresion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CLAVE_CATASTRAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValGrdReimpresion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL_TRANSACCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="# Pago">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPagoGrdReimpresion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_PAGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="reimprimir" Text="Reimprimir" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
