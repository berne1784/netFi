<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ExoneracionRubros.aspx.cs" Inherits="Educativo_ExoneracionRubros" UICulture="es" Culture="es-MX" %>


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
                        <asp:Label ID="Label1" runat="server" Text="EXONERACIÓN DE RUBROS" CssClass="etiquetaCabeceraFormulario"></asp:Label>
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
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table>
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

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
