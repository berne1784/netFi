<%@ Page Language="C#" Title="Levantar Demanda Judicial" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="LevantarDemanda.aspx.cs" Inherits="Credito_LevantarDemanda" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script type="text/javascript">
        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
         __doPostBack("<%= Button1.UniqueID %>", "");
     }

     function Cancelar() {
         document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = "";

        }

        function CargarDatos() {
            if (document.getElementById('<%=txtNumeroCuenta.ClientID %>').value != '')
                __doPostBack("<%= Button3.UniqueID %>", "");

        }

        function cancel1() {
            window.parent.document.getElementById('btnCancel1').click();
        }

        function cancel3() {
            window.parent.document.getElementById('btnCancel2').click();
        }

        function cancel2() {
            window.parent.document.getElementById('btnCancel3').click();
        }

        function NewExpanseOkay1() {

        }

        function cancel4() {
            window.parent.document.getElementById('btnCancel4').click();
        }

        function cancel5() {
            window.parent.document.getElementById('btnCancel5').click();
        }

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

                //alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("Ninguna Impresora instalada en tu sistema.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("Ninguna impresora conectada a tu sistema.");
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
            setScrollPosDatos();
        }

        function saveScrollPosDatos() {
            try {
                document.getElementById("<%=scrollPosDatos.ClientID%>").value = document.getElementById("divScrollDatos").scrollTop;
                }
                catch (ex) { };
            }
            function setScrollPosDatos() {
                try {
                    document.getElementById("divScrollDatos").scrollTop = document.getElementById("<%=scrollPosDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************

    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center">
                <asp:Label ID="Label1" runat="server" Text="Levantar Demanda Judicial" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 caja flex flex-wrap flex-align-content-center flex-align-items-center">
                <div class="col-2">
                    <asp:Label ID="Label2" runat="server" Text="Moneda:"></asp:Label>
                    <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="col-2"></asp:TextBox>
                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="col-4"></asp:DropDownList>
                </div>

                <div class="col-4">
                    <asp:Label ID="Label3" runat="server" Text="Socio:"></asp:Label>
                    <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCliente_TextChanged" OnBlur="CargarDatos()" onClick="limpiar()"></asp:TextBox><%--GREGADO EL ONCLICK--%>
                    <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                        runat="server" TargetControlID="txtNumeroCuenta">
                    </asp:FilteredTextBoxExtender>

                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                    <asp:TextBox ID="txtCliente" runat="server" CssClass="col-6" ForeColor="#0000CC"></asp:TextBox>

                    <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                    <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender"
                        runat="server"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel"
                        OkControlID="btnOkay"
                        TargetControlID="lnkSocio"
                        PopupControlID="Panel1"
                        Drag="true"
                        OnCancelScript="Cancelar();"
                        OnOkScript="NewExpanseOkay();">
                    </asp:ModalPopupExtender>

                    <input id="Hidden1" type="hidden" />
                </div>

                <div class="col-2">
                    <asp:Label ID="Label4" runat="server" Text="Cédula:"></asp:Label>
                    <asp:TextBox ID="txtId" runat="server" CssClass="col-6" ForeColor="#0000CC"></asp:TextBox>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-9 caja">
                    <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdCreditos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            AutoGenerateColumns="False" Width="100%" OnSelectedIndexChanged="grdCreditos_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Tip. Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodTipSocioGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TIPO_CLI") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Des. Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripSocioGRDCredito" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_TIPO_SOCIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Prod.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodProdGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Des. Prod.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesProdGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_PRODUCTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--<asp:TemplateField HeaderText="Cod. Moneda">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodMonedaGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Des. Moneda">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesMonedaGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MONEDA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="Num. Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCreditoGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CREDITO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCredGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_CREDITO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cantidad Soli.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCanSoliGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CANT_SOLI") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado Cred.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoCredGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO_CRED") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Notif.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNotifGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOTIFICACIONES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Costo Judi.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostoJudicialGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COSTO_JUDICIAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Gestion Cobro">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGestioCobroGRDCrditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GESTION_COBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Int. Fijo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIntFijoGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"INTERES_FIJO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tasa Int.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTasaIntGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TASA_INTERES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%-- <asp:TemplateField HeaderText="Cod. Prod. Cap">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodProdCaptaGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO_CAPTACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num. Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUEN_NUMERO_CUENTA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Saldo Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoCuentaGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SALDO_CUENTA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="Judicial">
                                    <ItemTemplate>
                                        <asp:Label ID="lblJudicialGRDCreditos" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"JUDICIAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnGarbar" runat="server" CssClass="col-10" OnClick="btnGarbar_Click" Text="GRABAR" />
                    </div>
                </div>

            </div>
            <div style="display: none">
                <asp:Label ID="lblNumCred" runat="server" Visible="False"></asp:Label>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel4" value="Done" type="button" />
                <input id="btnCancel5" value="Done" type="button" />
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=<%= txtMoneda0.Text %>&tipopersona=0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

            <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none;" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
