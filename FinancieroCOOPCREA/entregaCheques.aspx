<%@ Page Title="Retiro en Cheques(Entrega)" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="entregaCheques.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/jscript">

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

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono   

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

        function NewExpanseOkay() {

            document.getElementById('<%=txtCuenta1.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtCuenta1.ClientID %>').value = "";

       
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
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosFactPend();
        }

         function saveScrollPostFactPend() {
            try {
                document.getElementById("<%=scrollPosFactPend.ClientID%>").value = document.getElementById("divFactPendientes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosFactPend() {
            try {
                document.getElementById("divFactPendientes").scrollTop = document.getElementById("<%=scrollPosFactPend.ClientID%>").value;
            }
            catch (ex1) { };
        }

        </script>
    <input type="hidden" id="scrollPosFactPend" name="scrollPosFactPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <!--DATOS DEL SOCIO-->
            <div class="col-10 caja flex flex-wrap">
                <div class="col-10 txt-align-left">
                    <asp:Label ID="Label1" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-1">
                        <asp:Label ID="Label2" runat="server" Text="Código del Socio:"></asp:Label>
                    </div>

                    <div class="col-3">
                        <asp:TextBox ID="txtCuenta1" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCuenta1_TextChanged"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="txtCuenta1_FilteredTextBoxExtender"
                            FilterType="Numbers"
                            runat="server" TargetControlID="txtCuenta1">
                        </asp:FilteredTextBoxExtender>

                        <asp:TextBox ID="txtCuenta2" runat="server" ForeColor="#0000CC" CssClass="col-6" AutoPostBack="True"></asp:TextBox>

                        <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />

                        <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender" runat="server"
                            runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCancel"
                            OkControlID="btnOkay"
                            PopupControlID="Panel1"
                            Drag="true"
                            OnCancelScript="Cancelar();"
                            OnOkScript="NewExpanseOkay();"
                            TargetControlID="lnkSocio">
                        </asp:ModalPopupExtender>
                        <input id="Hidden1" type="hidden" />
                    </div>

                    <div class="col-1">
                        <asp:Label ID="Label3" runat="server" Text="Moneda:"></asp:Label>
                    </div>

                    <div class="col-2">
                        <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" CssClass="col-1"></asp:TextBox>
                        <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-8"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                    <div class="col-1">
                        <asp:Label ID="Label4" runat="server" Text="Cédula:"></asp:Label>
                    </div>

                    <div class="col-2">
                        <asp:TextBox ID="txtId" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                </div>
            </div>

            <div class="col-10 caja">
          

                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="440px"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Cheques Pendientes por Entregar">
                        <ContentTemplate>
                            <div class="col-10">

                                <asp:Panel ID="pan" runat="server" Width="100%">

                                    <div id="divFactPendientes" onscroll="saveScrollPostFactPend();" class="col-10 tablaFija" style="overflow-y: scroll; height: 270px">

                                        <asp:GridView ID="grdCheques" runat="server" AutoGenerateColumns="False" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            CssClass="table" OnRowCommand="grdCheques_RowCommand">
                                            <Columns>

                                                <asp:TemplateField HeaderText="" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCODIGO_SUCURSAL" Text='<%# Eval ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="SUCURSAL" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDESC_SUCURSAL" Text='<%# Eval ("DESC_SUCURSAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCODIGO_AGENCIA" Text='<%# Eval ("CODIGO_AGENCIA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="AGENCIA" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDESC_AGENCIA" Text='<%# Eval ("DESC_AGENCIA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCODIGO_BANCO" Text='<%# Eval ("CODIGO_BANCO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField HeaderText="BANCO" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDESC_BANCO" Text='<%# Eval ("DESC_BANCO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="#CTA.BANCO" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCUENTA_BANCO" Text='<%# Eval ("CUENTA_BANCO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="#CHEQUE" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNUMERO_CHEQUE" Text='<%# Eval ("NUMERO_CHEQUE") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="VALOR" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblVALOR" Text='<%# Eval ("VALOR") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="BENEFICIARIO" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNOMBRE_BENEFICIARIO_CH" Text='<%# Eval ("NOMBRE_BENEFICIARIO_CH") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="CTA.SOCIO" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCUEN_NUMERO_CUENTA" Text='<%# Eval ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="CODIGO_SOCIO" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCODIGO_SOCIO" Text='<%# Eval ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCEDULA_RUC" Text='<%# Eval ("CEDULA_RUC") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCODIGO_PRODUCTO" Text='<%# Eval ("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNUM_COMPROBANTE" Text='<%# Eval ("NUM_COMPROBANTE") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Ent. Chq.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ChkCheque"
                                                            AutoPostBack="true"
                                                            runat="server" OnCheckedChanged="ChkCheque_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                               <%-- <asp:ButtonField HeaderText="Imp. Chq." CommandName="imprime" Text="Imprime Chq." ControlStyle-CssClass="txt-small" />
                                                <asp:ButtonField HeaderText="Comprobantes" CommandName="comprobante" Text="Comprobante" ControlStyle-CssClass="txt-small" />--%>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </asp:Panel>
                                <div class="col-10 flex flex-wrap caja flex-just-center" id="botonet" runat="server">
                                    <div class="col-2 caja">
                                        <asp:Button ID="cmdEntrega" runat="server" Text="Entrega Cheque" OnClientClick="this.disabled = true" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="cmdEntrega_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="cmdCancelar" runat="server" Text="Cancelar" CssClass="col-10" OnClick="cmdCancelar_Click" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Cheques Entregados">
                        <ContentTemplate>
                            <div class="col-10">

                                <asp:Panel ID="Panelentregados" runat="server" Width="100%">

                                          <asp:GridView ID="grdChequesEntregados" runat="server" AutoGenerateColumns="False" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            CssClass="table" OnRowCommand="grdChequesEntregados_RowCommand">
                                            <Columns>
                                                <asp:BoundField HeaderText="" DataField="CODIGO_SUCURSAL" />
                                                <asp:BoundField HeaderText="SUCURSAL" DataField="DESC_SUCURSAL" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="" DataField="CODIGO_AGENCIA" />
                                                <asp:BoundField HeaderText="AGENCIA" DataField="DESC_AGENCIA" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="" DataField="CODIGO_BANCO" />
                                                <asp:BoundField HeaderText="BANCO" DataField="DESC_BANCO" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="#CTA.BANCO" DataField="CUENTA_BANCO" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="#CHEQUE" DataField="NUMERO_CHEQUE" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="VALOR" DataField="VALOR" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="BENEFICIARIO" DataField="NOMBRE_BENEFICIARIO_CH" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="CTA.SOCIO" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center" />
                                                <%--<asp:BoundField HeaderText="CUENTA" DataField="CUENTA_BANCO" ItemStyle-HorizontalAlign="Center" />--%>
                                                <asp:BoundField HeaderText="CODIGO_SOCIO" DataField="CODIGO_SOCIO" />
                                                <asp:BoundField HeaderText="" DataField="CEDULA_RUC" />
                                                <asp:BoundField HeaderText="" DataField="CODIGO_PRODUCTO" />
                                                <asp:BoundField HeaderText="" DataField="NUM_COMPROBANTE" />   
                                                <asp:BoundField HeaderText="N.SOCIO" DataField="N_SOCIO" ItemStyle-HorizontalAlign="Center" />                                    
                                                <asp:BoundField HeaderText="OBSERVA." DataField="Observacion" ItemStyle-HorizontalAlign="Center" Visible="false" /> 
                                                <asp:ButtonField HeaderText="Imp. Chq." CommandName="imprime" Text="Imprime Chq." ControlStyle-CssClass="txt-small" />
                                                <asp:ButtonField HeaderText="Comprobantes" CommandName="comprobante" Text="Comprobante" ControlStyle-CssClass="txt-small" />
                                            </Columns>
                                        </asp:GridView>
                                    
                                </asp:Panel>
                                </div>
                            
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </div>
          

            <div style="display: none">
                <asp:Label ID="lblCodSocio" runat="server"></asp:Label>
                <asp:Label ID="lblCodProducto" runat="server"></asp:Label>
                <asp:Label ID="lblNumCuenta" runat="server"></asp:Label>
                <asp:Label ID="lblvalor" runat="server"></asp:Label>
                <asp:Label ID="lblConcepto" runat="server"></asp:Label>
                <asp:Label ID="lblCodbanco" runat="server"></asp:Label>
                <asp:Label ID="lblLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoProdLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblValorLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblCuentaLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoSocioLicitud" runat="server"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap caja flex-align-items-center">
                <div class="col-2">
                    <label class="checkbox">
                        <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                        <strong class="txt-small">Impresora por defecto</strong>
                    </label>
                    <div id="loadPrinters">
                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                    </div>
                </div>
                <div class="col-2">
                    <asp:CheckBox ID="chkImpD" runat="server" Text="Impresión Directa" Checked="True" Enabled="False" CssClass="txt-small" />
                </div>
                <div class="col-2">
                    <div id="installedPrinters" style="visibility: hidden">
                        <br />
                        <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                        <select name="installedPrinterName" id="installedPrinterName"></select>
                    </div>
                    <input id="Button2" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                </div>
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=<%= txtMoneda0.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

            <!--------------MODAL PARA LICITUD DE FONDOS------------------>
            <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCL" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>

            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4"
                runat="server"
                BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC"
                OkControlID="btnOkayCL"
                PopupControlID="pnlConcep"
                Drag="true"
                OnCancelScript="Cancelar1L();"
                OnOkScript="NewExpanseOkay1L();"
                TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>
            <!--------------------------------------------->

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

