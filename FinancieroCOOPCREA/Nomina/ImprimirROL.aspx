<%@ Page Language="C#" Title="Imprimir Rol de Pagos" AutoEventWireup="true" ValidateRequest="false" MasterPageFile="~/principal.master" CodeFile="ImprimirROL.aspx.cs" Inherits="Nomina_ImprimirROL" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script type="text/javascript" src="../jquery/jquery-1.8.2.js"></script>
    <script src="../jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayLG(vari) {
            if (vari == 'SI') {
                document.getElementById('<%=txtCodigoEmpInicial.ClientID %>').value = document.getElementById('hidCodI').value;
                __doPostBack("<%=btnBuscaEmpleado.UniqueID%>", "")
                ////document.getElementById('<=txtNombreEmpInicial.ClientID %>').value = document.getElementById('hidNomI').value;
            }

            if (vari == 'SF') {
                document.getElementById('<%=txtCodigoEmpFinal.ClientID %>').value = document.getElementById('hidCodF').value;
                __doPostBack("<%=btnBuscaEmpleadoFinal.UniqueID%>", "")
                //document.getElementById('<=txtNombreEmpFinal.ClientID %>').value = document.getElementById('hidNomF').value;
            }
        }
        function CancelarLG() {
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
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosRubros();
            setScrollPosTipoEmpleado();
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
        //**********************

        //**********************

        function saveScrollPosTipoEmpleado() {
            try {
                document.getElementById("<%=scrollPosTipoEmpleado.ClientID%>").value = document.getElementById("divScrollTipoEmpleado").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosTipoEmpleado() {
            try {
                document.getElementById("divScrollTipoEmpleado").scrollTop = document.getElementById("<%=scrollPosTipoEmpleado.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //**********************


        //**********************
        function saveScrollPosRubros() {
            try {
                document.getElementById("<%=scrollPosRubros.ClientID%>").value = document.getElementById("divScrollRubros").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosRubros() {
            try {
                document.getElementById("divScrollRubros").scrollTop = document.getElementById("<%=scrollPosRubros.ClientID%>").value;
            }
            catch (ex2) { }
        }

    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTipoEmpleado" name="scrollPosTipoEmpleado" value="0" runat="server" />
    <input type="hidden" id="scrollPosRubros" name="scrollPosRubros" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label9" runat="server" Text="Imprimir Rol de Pagos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label10" runat="server" Text="Lista de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 160px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdTipoRol" runat="server" AutoGenerateColumns="False" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdTipoRol_RowCommand" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="T.Rol">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoRolGRDTIPOROL" Text='<%# Eval("TIPO_ROL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDTIPOROL" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.P.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPeriodicidadGRDTIPOROL" Text='<%# Eval("CODIGO_PERIODICIDAD") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Ultimo Rol">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaGRDTIPOROL" Text='<%# Convert.ToDateTime(Eval("FECHA_ULTIMO_ROL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dias">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiasGRDTIPOROL" Text='<%# Eval("DIAS") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Rol Calcular">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaRolGeneraGRDTIPOROL" Text='<%# Convert.ToDateTime(Eval("fecha_rol_a_calcular")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="selec." />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <asp:Label ID="lblTipoRol" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblDias" runat="server" Visible="False"></asp:Label>
                </div>

                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label11" runat="server" Text="Lista Tipo de Empleados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollTipoEmpleado" class="tablaFija" onscroll="saveScrollPosTipoEmpleado();" style="height: 160px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdTipoEmpleado" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%" OnRowCommand="grdTipoEmpleado_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="T.Emp.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoEmpleasoGRDTIPOEMP" Text='<%# Eval("TIPO_EMPLEADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDTIPOEMP" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />

                            </Columns>
                        </asp:GridView>
                    </div>
                    <asp:Label ID="lblCodTipoEmpl" runat="server" Visible="False"></asp:Label>
                </div>

                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" Text="Lista Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollRubros" onscroll="saveScrollPosRubros();" style="height: 160px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdRubros" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodRubroGRDRubros" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="T. Rub">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoGRDRubros" Text='<%# Eval("rub_tipo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDRubros" Text='<%# Eval("rub_descripcion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>

                    <asp:Label ID="lblCodRub" runat="server" Text="" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="col-10 caja">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label1" runat="server" Text="FECHA DEL ROL" Font-Bold="True" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-10 flex flex-just-center">
                    <asp:TextBox ID="txtFechaRol" runat="server" Font-Bold="True" Font-Size="15pt" CssClass="col-1"></asp:TextBox>
                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                    <asp:MaskedEditExtender
                        ID="MaskFechaI" runat="server" TargetControlID="txtFechaRol" Mask="99/99/9999" MaskType="Date"
                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" BehaviorID="_content_MaskFechaI" Century="2000" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" />
                    <asp:CalendarExtender ID="txtFechaRol_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaRol" BehaviorID="_content_txtFechaRol_CalendarExtender" />
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label3" runat="server" Text="Tipo de ROL"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-just-center">
                        <asp:RadioButtonList ID="rblTipoRol" runat="server" CssClass="txt-small" AutoPostBack="True" OnSelectedIndexChanged="rblTipoRol_SelectedIndexChanged">
                            <asp:ListItem Value="I" Selected="True">INDIVIDUAL</asp:ListItem>
                            <asp:ListItem Value="G">GENERAL</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>

                <div class="col-5 caja">
                    <asp:Panel ID="pnlEmpleados" runat="server">
                        <div class="col-10">
                            <asp:Label ID="Label6" runat="server" Text="Empleados"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Cod.Emp.Incial: "></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoEmpInicial" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNombreEmpInicial" runat="server" CssClass="col-7"></asp:TextBox>
                                <asp:Button ID="btnBuscaEmpInicial" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaEmpInicial_Click" />
                                <input id="hidCodI" type="hidden" />
                                <input id="hidNomI" type="hidden" />
                                <asp:Button ID="btnBuscaEmpleado" style="display:none" runat="server" Text="Button" OnClick="btnBuscaEmpleado_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Cod.Emp.Final: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoEmpFinal" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNombreEmpFinal" runat="server" CssClass="col-7"></asp:TextBox>
                                <asp:Button ID="btnBuscaEmpFinal" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaEmpFinal_Click" />
                                <input id="hidCodF" type="hidden" />
                                <input id="hidNomF" type="hidden" />
                                <asp:Button ID="btnBuscaEmpleadoFinal" style="display:none" runat="server" Text="Button" OnClick="btnBuscaEmpleadoFinal_Click" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>

                <div class="col-2 caja">
                    <asp:Label ID="Label2" runat="server" Text="Observaciones"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtObservaciones" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                </div>

                <div class="col-2 caja">
                    <asp:Panel ID="pnlImpresion" runat="server">
                        <div class="col-10 caja">
                            <asp:Button ID="btnImpresionDirecta" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImpresionDirecta_Click" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnDescargarPDF" runat="server" Text="Imprimir PDF" OnClick="btnDescargarPDF_Click" CssClass="col-10" />
                        </div>
                    </asp:Panel>

                    <div class="col-10">
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" checked="checked" class="col-10 txt-small" /><strong>Impresora por defecto</strong>
                        </label>
                        <div id="loadPrinters" class="col-10 txt-small">
                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" class="col-10" />
                        </div>
                    </div>
                    <div class="col-10">
                        <div id="installedPrinters" style="visibility: hidden" class="col-10 txt-small">
                            <br />
                            <label for="installedPrinterName" class="txt-small col-10">Seleccione una impresora instalada:</label>
                            <select name="installedPrinterName" id="installedPrinterName" class="col-10 txt-small"></select>
                        </div>
                    </div>
                </div>

                <div>
                    <asp:Label ID="lblNombreTablaROL" runat="server"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-just-center caja">
                <div class="col-2 caja">
                    <asp:Button ID="btnImprimirROL" OnClientClick="this.disabled = true ; this.value='Imprimiendo Rol...';" UseSubmitBehavior="false" runat="server" Text="IMPRIMIR ROL" CssClass="col-10 bg-high-blue" OnClick="btnImprimirROL_Click" />
                </div>
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnDescargarPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
