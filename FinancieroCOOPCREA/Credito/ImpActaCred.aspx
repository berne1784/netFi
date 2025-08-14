<%@ Page Title="Impresión de Actas de Crédito" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ImpActaCred.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%-- Add Reference to jQuery at Google CDN --%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>


    <script language="javascript" type="text/javascript">
        //////IMPRESIONES NEO

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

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
            <uc1:OKMessageBox runat="server" ID="OKMessageBox1" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Impresión de Actas de Crédito" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Label ID="Label1" runat="server" Text="Creditos enviados a Comisión:"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtNumCredEnviados" runat="server" Enabled="False" CssClass="col-10"></asp:TextBox>
                    </div>

                    <div class="col-10 caja">
                        <asp:Label ID="Label2" runat="server" Text="Total Enviado:"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtTotalEnvi" runat="server" Enabled="False" CssClass="col-10"></asp:TextBox>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdActualiza" runat="server" Text="Guardar" OnClientClick="this.disabled=true; this.value='Guardando...'" UseSubmitBehavior="false"  CssClass="col-10 bg-high-blue" OnClick="cmdActualiza_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnImp" runat="server" CssClass="botonesFormularios" Text="Imprimir" Width="150px" OnClick="btnImp_Click" Visible="False" />
                    </div>
                    <div class="col-10">
                        <strong class="txt-small">En caso de NO seleccionar esta opción, el documento irá directamente a la impresora:
                                                        <br />
                            <asp:CheckBox ID="chkWord" runat="server" CssClass="txt-small" Text="Imprimir a Word" Checked="True" /></strong>

                    </div>

                    <div class="col-10">
                        <label class="checkbox">
                            <input type="checkbox" class="txt-medium" id="useDefaultPrinter" checked="checked" />
                            <strong class="txt-small">Impresora por defecto</strong>
                        </label>
                        <br />
                    </div>

                    <div class="col-10">
                        <div id="loadPrinters">
                            <input class="txt-small" type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />

                        </div>
                    </div>
                    <div class="col-10">
                        <div id="installedPrinters" style="visibility: hidden">
                            <br />
                            <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" id="installedPrinterName"></select>
                        </div>
                        <br />
                        <br />
                        <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="    javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="False" />&nbsp;&nbsp;</input>
                                                                  </input>
                    </div>
                </div>

                <div class="col-8 caja">
                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScroll" onscroll="saveScrollPos();" style="height: 400px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdDatos" runat="server" Width="100%"
                                CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelec"
                                                runat="server" AutoPostBack="true" OnCheckedChanged="ckbSeleccionar_CheckedChanged" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:DropDownList AutoPostBack="true" ID="cmbEstado" SelectedValue='<%# Bind ("ESTADO_CRED") %>' runat="server" Width="120px" Enabled="true">
                                                <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                <asp:ListItem Value="T">Técnico Aprobado</asp:ListItem>
                                                <asp:ListItem Value="R">Revisión</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesgrd" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Socio" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSociogrd" Text='<%# Eval ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSociogrd" Text='<%# Eval ("CLIENTE")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="#Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCredito" Text='<%# Eval ("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha.Cred." Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechagrd" Text='<%# Convert.ToDateTime(Eval ("FECHA_CREDITO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProductogrd" Text='<%# Eval ("descrip_producto")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Periocidad" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodicidadgrd" Text='<%# Eval ("PERIODICIDAD")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuota" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuotagrd" Text='<%# Eval ("NUM_CUOTAS")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Bind ("CANT_SOLI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasagrd" Text='<%# Eval ("TASA_INTERES")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ofi.Cod." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodOfiCreditogrd" Text='<%# Eval ("OFICRE")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Oficial" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOficialCreditogrd" Text='<%# Eval ("OFICIAL_CRED")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="OBS" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesgrd" Text='<%# Eval ("OBS")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Moneda" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMonedagrd" Text='<%# Eval ("descrip_moneda")%>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblCodSocio" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblNumeroCredito" runat="server" Visible="false"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

