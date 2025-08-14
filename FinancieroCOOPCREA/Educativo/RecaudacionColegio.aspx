<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="RecaudacionColegio.aspx.cs" Inherits="Educativo_RecaudacionColegio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodAlumno.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            //document.getElementById('<=ddlInstitucion.ClientID %>').value = window.parent.document.getElementById('Hiddeni1').value;

            __doPostBack("<%= txtCodAlumno.UniqueID %>", "");
        }


        function botonok() {
            CalculoTotal()
        }

        function concatenar() {
            var col1;
            var col2;
            var col3;
            var totalcol1 = 0;

            var grid = document.getElementById('<%=grdBilletes.ClientID %>');
            for (i = 0; i < grid.rows.length; i++) {
                col1 = grid.rows[i].cells[2];
                col2 = grid.rows[i].cells[3];
                col3 = grid.rows[i].cells[4];
                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col2.childNodes[j].type == "text") {
                        if (!isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "") {
                            totalcol1 += Math.round(parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value) * 100) / 100;;
                            col3.childNodes[j].value = Math.round((parseFloat(col2.childNodes[j].value) * parseFloat(col1.childNodes[j].value)) * 100) / 100;;
                        }
                        else
                            col3.childNodes[j].value = "";
                    }
                }
            }
            document.getElementById('<%=TotalTotal.ClientID %>').value = Math.round(totalcol1 * 100) / 100;;
        }

        function CalculoTotal() {
            //alert('hola')
            var a1 = 0;
            var a2 = 0;
            if (document.getElementById('<%=txtMontoPagar.ClientID %>') != null) {
                document.getElementById('<%=txtMontoPagar.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value
            }

            if (!isNaN(parseFloat(document.getElementById('<%=txtMontoPagar.ClientID %>').value))) {
                a1 = parseFloat(document.getElementById('<%=txtMontoPagar.ClientID %>').value);

                /*if (document.getElementById('<=txtMontoAnular.ClientID %>').value == document.getElementById('<=txtMontoPagar.ClientID %>').value) {
                    document.getElementById('<=txtMontoAnular.ClientID %>').style.color = 'green';
                }
                else {
                    document.getElementById('<=txtMontoAnular.ClientID %>').style.color = 'red';
                }*/
            }
        }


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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="RECAUDACIÓN" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="450px"
                Width="100%" AutoPostBack="True"
                CssClass="MyTabStyle">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS" CssClass="PanelEst" Height="372px">
                    <HeaderTemplate>
                        RECAUDACION
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label3" runat="server" Text="Unidad Educativa: "></asp:Label>
                                                    </td>
                                                    <td>

                                                        <asp:DropDownList ID="ddlUnidadEducativa" runat="server" AutoPostBack="True">
                                                        </asp:DropDownList>

                                                    </td>
                                                    <td>

                                                        <asp:Label ID="Label5" runat="server" Text="Cuenta: "></asp:Label>

                                                    </td>
                                                    <td>

                                                        <asp:TextBox ID="txtCuentaUnidEduca" runat="server" Enabled="False" Width="90px"></asp:TextBox>

                                                    </td>
                                                    <td>

                                                        <asp:Label ID="Label6" runat="server" Text="Num.ID.: "></asp:Label>

                                                    </td>
                                                    <td>

                                                        <asp:TextBox ID="txtIdUnidEduca" runat="server" Enabled="False" Width="90px"></asp:TextBox>

                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label11" runat="server" Text="Periodo: "></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlPeriodo" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblCodProducto" runat="server" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table>
                                                <tr>
                                                    <td>

                                                        <asp:Label ID="Label2" runat="server" Text="ALUMNO: "></asp:Label>

                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtCodAlumno" runat="server" Width="70px" AutoPostBack="True" OnTextChanged="txtCodAlumno_TextChanged"></asp:TextBox>
                                                        <asp:TextBox ID="txtNomAlumno" runat="server" Width="200px"></asp:TextBox>
                                                        <asp:Button ID="btnListaAlumnos" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnListaAlumnos_Click" />
                                                        <input id="Hiddeni" type="hidden" /><input id="Hiddeni1" type="hidden" />
                                                    </td>
                                                    <td>

                                                        <asp:Label ID="Label15" runat="server" Text="Cédula: "></asp:Label>

                                                    </td>
                                                    <td>

                                                        <asp:TextBox ID="txtCedulaAlumno" runat="server" Enabled="False" Width="90px"></asp:TextBox>

                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label12" runat="server" Text="Cod.Curso: "></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtCodCurso" runat="server" Width="80px" Enabled="False"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label4" runat="server" Text="Fecha: "></asp:Label>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox ID="txtFechaRecuadacion" runat="server" AutoPostBack="True" CssClass="configuracionControles" Height="16px" Width="66px"></asp:TextBox>
                                                        <asp:CalendarExtender ID="txtFechaRecuadacion_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image4" TargetControlID="txtFechaRecuadacion">
                                                        </asp:CalendarExtender>
                                                        <asp:Image ID="Image4" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                        <asp:MaskedEditExtender ID="txtFechaRecuadacion_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaRecuadacion">
                                                        </asp:MaskedEditExtender>
                                                    </td>
                                                    <td>

                                                        <asp:Label ID="Label9" runat="server" Font-Size="12pt" Text="Nro. Comprobante: "></asp:Label>

                                                    </td>
                                                    <td>

                                                        <asp:Label ID="lblSecuencia" runat="server" Font-Size="12pt"></asp:Label>

                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                                                <asp:GridView ID="grdRecaudacion" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No existen registro de rubros a cancelar...">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Cod.Rubro">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoRubroGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_RUBRO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Descripcion">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripcionGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("DESCRIPCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Mes">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblMesAplicanGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("MES_APLICA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Nom.Mes">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNomMesGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE_MES") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="VAL.ORI.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorOriginalGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("VALOR_ORIGINAL") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Beca">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodBecaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_BECA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="VALOR">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblValorGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("VALOR") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Depositar" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkview" runat="server" AutoPostBack="true" OnCheckedChanged="chkview_CheckedChanged" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:Label ID="Label10" runat="server" Text="TOTAL: " Font-Size="13pt"></asp:Label>
                                            <asp:Label ID="lblTotal" runat="server" Font-Bold="True" Font-Size="13pt" ForeColor="#000066"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <table>
                                    <tr>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td>

                                                        <asp:Label ID="Label7" runat="server" Text="Observaciones: "></asp:Label>

                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" Width="250px"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <table>
                                                            <tr>
                                                                <td colspan="2" align="center">
                                                                    <asp:Label ID="Label17" runat="server" Text="Persona que Realiza la Transacción"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="etiquetaFormulario">
                                                                    <asp:Label ID="Label18" runat="server" Text="Nombre: "></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtNombreRealizaTransa" runat="server" Width="215px"></asp:TextBox>
                                                                </td>

                                                            </tr>

                                                            <tr>
                                                                <td class="etiquetaFormulario">
                                                                    <asp:Label ID="Label19" runat="server" Text="Cédula: "></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCedulaPersonaRealzaTransa" runat="server"></asp:TextBox>
                                                                </td>

                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label8" runat="server" Text="Total Cobro: "></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtMontoPagar" runat="server" TabIndex="5" CssClass="EstiloCajaTextos" Width="90px" Enabled="False"></asp:TextBox><asp:Button ID="LinkButton1"
                                                            CssClass="botonesAbrePopUp"
                                                            Text="..."
                                                            runat="server"
                                                            OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" /><asp:ModalPopupExtender ID="ModalPopupExtender2"
                                                                runat="server"
                                                                BackgroundCssClass="ModalPopupBG"
                                                                CancelControlID="btnCancel"
                                                                OkControlID="btnOkay"
                                                                OnOkScript="botonok()"
                                                                PopupControlID="pnlEfectivo1"
                                                                TargetControlID="LinkButton1" Enabled="True" DynamicServicePath="">
                                                            </asp:ModalPopupExtender>
                                                        <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                                            ControlToValidate="txtMontoPagar" ErrorMessage="Only Decimal Value"
                                                            SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" align="center">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" CssClass="botonesFormularios" Height="30px" OnClick="btnNuevo_Click" Width="100px" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnGuardar" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="btnGuardar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" Text="GUARDAR" UseSubmitBehavior="false" Width="100px" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnImprimir" runat="server" Text="IMPRIMIR" CssClass="botonesFormularios" Height="30px" OnClick="btnImprimir_Click" Width="100px" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnRegistrarBilletes" runat="server" Text="Reg.Billetes de 100" Height="30px" Width="120px" CssClass="botonesFormularios" OnClick="btnRegistrarBilletes_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>


                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <table>
                                    <tr>
                                        <td>
                                            <label class="checkbox">
                                                <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                                <strong>Impresora por defecto</strong>
                                            </label>
                                            <div id="loadPrinters">
                                                <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                            </div>
                                            <hr />
                                            <asp:CheckBox ID="chkImpD" runat="server" Checked="True" Enabled="False" Text="Impresión Directa" />
                                        </td>
                                        <td>
                                            <div id="installedPrinters" style="visibility: hidden">
                                                <br />
                                                <label for="installedPrinterName">
                                                    Seleccione una impresora instalada:</label>
                                                <select id="installedPrinterName" name="installedPrinterName">
                                                </select>
                                            </div>
                                            <br />
                                            <br />
                                            <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                                        </td>
                                    </tr>
                                </table>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                    <HeaderTemplate>
                        TRANSACCIONES
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <fieldset>
                                    <legend class="etiquetaCabeceraFormulario">LISTADO RECAUDACIONES</legend>
                                    <table width="100%">
                                        <tr>
                                            <td align="center">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label13" runat="server" Text="Fecha Inicial: "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True" Width="90px" Font-Bold="True"></asp:TextBox>
                                                            <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                                            </asp:CalendarExtender>
                                                            <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                            <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                                            </asp:MaskedEditExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label14" runat="server" Text="Fecha Final: "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="True" Width="90px" Font-Bold="True"></asp:TextBox>
                                                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                                            </asp:CalendarExtender>
                                                            <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                            <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                                            </asp:MaskedEditExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" align="center">
                                                            <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" CssClass="botonesFormularios" Height="30px" OnClick="btnBuscar_Click" Width="100px" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:Panel ID="Panel2" runat="server" Height="300px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdListaRecaudaciones" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdListaRecaudaciones_RowCommand" EmptyDataText="No existen registros de recaudación...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="#Compro.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumComprobanteGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("numero_comprobante") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Movi">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodMovimientoGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("codigo_movimiento") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Recau.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaRecaudaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("fecha_recauda") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Sis.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaSistemaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("fecha_sistema") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Alumno">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoAlumnoGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("codigo_alumno") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Alumno">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlumnoGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("alumno") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Curso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodCursoGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("codigo_curso") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor.Cob.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorCobradoGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("valor_cobrado") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Usu.Recau">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodUsuRecaudaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("cod_usu_recauda") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Usuario">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUsuarioGRDRECAU" runat="server" ReadOnly="true" Text='<%# Eval("usuario_recauda") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="imprimir" Text="IMPRIMIR" />

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </fieldset>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:Panel ID="pnlEfectivo1" runat="server" Width="600px">
                <div id="DivEfectivo" style="" class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader" style="width: 600px">
                        <div class="TitlebarLeft">
                            Desgloce de Efectivo
                        </div>
                        <%--<div class="TitlebarRight" onclick="cancel();">
                        </div>--%>
                    </div>

                    <table style="width: 58%; top: 115px; left: 23px; height: 170px;">
                        <tr>
                            <td>
                                <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <asp:GridView ID="grdBilletes"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    GridLines="None"
                                    CssClass="grids">
                                    <RowStyle CssClass="fila" />
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCodigo" Enabled="false" runat="server"
                                                    Text='<%# Eval("codigo_desglose") %>' Width="53px" CssClass="configuracionControles"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:TextBox ID="TextBox1" Enabled="false" runat="server" Text='<%# Eval("valor") %>' Width="87px" CssClass="configuracionControles"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtCantidad_FilteredTextBoxExtender" TargetControlID="txtCantidad"
                                                    FilterType="Numbers" runat="server">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTotal" Enabled="false" runat="server" CssClass="configuracionControles"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <HeaderStyle CssClass="cabeceraTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>

                            </td>
                        </tr>
                    </table>
                    <table width="100%">
                        <tr>
                            <td></td>
                            <td align="center">
                                <asp:TextBox ID="TotalTotal" runat="server" CssClass="EstiloCajaTextos" Enabled="False"></asp:TextBox>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                    <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" OnClick="btnAceptar_Click" class="botonesFormularios" />
                    <input id="btnOkay" value="Aceptar" type="button" style="display:none" class="botonesFormularios" />
                    <input id="btnCancel" value="Cancelar" type="button" class="botonesFormularios" />
                </div>
            </asp:Panel>

            <div id="divSerie" class="popup_Container" style="width: 450px">
                <div id="Div1Serie" style="width: 450px" class="popup_Container">
                    <div class="popup_Titlebar" id="Div3Serie" style="width: 450px">
                        <div class="TitlebarLeft">
                            Ingreso de Serie de Billetes
                        </div>
                        <%-- <div class="TitlebarRight" onclick="cancelB();">
                </div>--%>
                    </div>

                    <table width="100%">
                        <tr>
                            <td>
                                <asp:Label ID="lblMensajeDesglose" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label16" runat="server" Text="Nro.Billetes: "></asp:Label>
                                <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                    runat="server"
                                    TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                                <asp:Button ID="btnGenerarFilas" runat="server" Text="Generar" CssClass="botonesFormularios" OnClick="btnGenerarFilas_Click" Visible="False" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Panel ID="Panel3" runat="server" Height="200px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdSeries" runat="server" CssClass="mGrid" AutoGenerateColumns="False" EmptyDataText="No hay registros...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Denominación">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDenominacionGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Serie">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtSerieGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%> '></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">

                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="auto-style41" />
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblValorDesgloseSeries" Visible="true" runat="server"></asp:Label>
                                <asp:Label ID="lblCantidadBilletes" runat="server" Visible="false"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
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
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
