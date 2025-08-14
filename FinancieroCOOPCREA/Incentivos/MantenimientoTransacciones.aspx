<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoTransacciones.aspx.cs" Inherits="Incentivos_MantenimientoTransacciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

     <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = "";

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

    </script>

    <style type="text/css">
        .EstiloCajaTextos {
            font-weight: bold;
            Font-Size: 12pt;
            color: #000066;
            background: #FFFF66;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center" style="height: 40px">
                        <asp:Label ID="Label2" runat="server" Text="TRANSACCIONES DE INCENTIVOS" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td>

                        <asp:Label ID="Label17" runat="server" Text="SOCIO: "></asp:Label>

                    </td>
                    <td>

                        <asp:TextBox ID="txtCodigoSocio" runat="server" Width="80px" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged" CssClass="EstiloCajaTextos"></asp:TextBox>

                    </td>
                    <td>

                        <asp:TextBox ID="txtNombresSocio" runat="server" Width="380px" CssClass="EstiloCajaTextos"></asp:TextBox>

                    </td>
                    <td>

                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />

                        <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCanceli" OkControlID="btnOkayi"
                            PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                            TargetControlID="btnBuscaSocio">
                        </asp:ModalPopupExtender>

                        <div class="popup_Buttons" style="display: none">
                            <input id="btnOkay_1" value="Done" type="button" />
                            <input id="btnCancel_1" value="Cancel" type="button" />
                            <input id="btnCanceli" value="Cancel" type="button" />
                            <input id="btnOkayi" value="Cancel" type="button" />
                        </div>

                        <div id="Div1" style="display: none;">

                            <iframe id="Iframe4"
                                frameborder="0"
                                src="ListadoSocioPopupIngre.aspx?tipo=1"
                                scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                        </div>
                        <input id="Hiddeni" type="hidden" />
                        <input id="Nombre" type="hidden" />

                    </td>
                    <td>
                        <asp:Button ID="Button1" runat="server" Text="Button" Style="Display: none; height: 26px" OnClick="Button1_Click" />
                    </td>
                    <td>

                        <asp:Label ID="Label20" runat="server" Text="SALDO TRANSACCIÓN: "></asp:Label>

                    </td>
                    <td>

                        <asp:TextBox ID="txtSaldosIncentivos" runat="server" CssClass="EstiloCajaTextos" Enabled="False"></asp:TextBox>

                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td valign="top">
                        <fieldset style="width: 400px">
                            <legend class="etiquetaCabeceraFormulario">Ingreso de Información</legend>
                            <table>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label1" runat="server" Text="Cod. Movimiento: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtCodMovi" runat="server" Width="90px" Enabled="False" CssClass="EstiloCajaTextos"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label3" runat="server" Text="Cod. Incentivo: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtCodIncentivo" runat="server" Width="50px" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlIncentivos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlIncentivos_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label4" runat="server" Text="Num. Comprobante: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtNumComprobante" runat="server"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label5" runat="server" Text="Fecha: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtFechaTransa" runat="server" Width="70px" Enabled="False"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtFechaTransa_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFechaTransa">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" Visible="False" />

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label6" runat="server" Text="Ingreso/Egreso: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtCodIE" runat="server" Width="50px" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlIngresoEgreso" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlIngresoEgreso_SelectedIndexChanged">
                                            <asp:ListItem Value="I">Ingresos</asp:ListItem>
                                            <asp:ListItem Value="E">Egresos</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="lblEtiObsequio" runat="server" Text="Obsequio: "></asp:Label>
                                        <asp:DropDownList ID="ddlObsequio" runat="server" AutoPostBack="True" Width="100px" OnSelectedIndexChanged="ddlObsequio_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label7" runat="server" Text="Total. Transa: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtTotTransa" runat="server" AutoPostBack="True" OnTextChanged="txtTotTransa_TextChanged"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label8" runat="server" Text="Observaciones: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtObservaciones" runat="server" Height="70px" TextMode="MultiLine" Width="300px"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label9" runat="server" Text="Saldo : "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtSaldoTransa" runat="server" CssClass="EstiloCajaTextos" Enabled="False"></asp:TextBox>

                                    </td>
                                </tr>
                            </table>
                            <fieldset style="width: 400px">
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <table>
                                                <tr>
                                                    <td style="width: 100px" align="center">
                                                        <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" Width="26px" ToolTip="Nuevo" OnClick="ibNuevo_Click" />
                                                    </td>
                                                    <td style="width: 100px" align="center">
                                                        <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda_Click" ToolTip="Guardar" Width="26px" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                </table>
                            </fieldset>
                        </fieldset>
                    </td>
                    <td valign="top">
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Busqueda</legend>
                            <table>
                                <tr>
                                    <td>


                                        <table>
                                            <tr>
                                                <td>

                                                    <asp:Label ID="Label18" runat="server" Text="Fecha Inicial: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtFechaIni" runat="server" Width="70px"></asp:TextBox>
                                                    <asp:CalendarExtender ID="txtFechaIni_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaIni">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <asp:Label ID="Label19" runat="server" Text="Fecha Final: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtFechaFin" runat="server" Width="70px"></asp:TextBox>
                                                    <asp:CalendarExtender ID="txtFechaFin_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy" PopupButtonID="Imag2" TargetControlID="txtFechaFin">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Imag2" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="middle">
                                        <asp:Button ID="btnBuscarTransa" runat="server" CssClass="botonesFormularios" Height="35px" OnClick="btnBuscarTransa_Click" Text="BUSCAR" Width="100px" />
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="Panel1" runat="server" Width="650px" ScrollBars="Vertical" Height="200px">
                                <asp:GridView ID="grdTransacciones" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdTransacciones_RowCommand" EmptyDataText="No hay Registros que Mostrar...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Movi">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodMoviGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MOVIMIENTO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Socio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Incentivo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodIncentivo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_INCENTIVO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Comprobante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumComprobGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_COMPROB") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_TRANSA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="I/E">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIngresoEgresoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"INGRESO_EGRESO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tot. Transa.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_TRANSACCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodEmpresaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Sucursal" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Saldo Transa.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaldoTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SALDO_TRANSA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                            <ItemStyle ForeColor="Red" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </fieldset>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <label class="checkbox">
                                        <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                        <strong>Impresora por defecto</strong>
                                    </label>
                                    <div id="loadPrinters">
                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                        <br />
                                    </div>
                                </td>
                                <td>
                                    <div id="installedPrinters" style="visibility: hidden">
                                        <br />
                                        <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                        <select name="installedPrinterName" id="installedPrinterName"></select>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodSucursal" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodEmpresa" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodUsuElimina" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblEstado" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodObsequio" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
