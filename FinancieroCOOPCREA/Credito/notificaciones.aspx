<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="notificaciones.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

   <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="../jquery/jquery.min.js"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscaCredito.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCredito.ClientID %>').value = window.parent.document.getElementById('hidCodigoCredito').value;
            __doPostBack("<%= cmdBuscaCredito.UniqueID %>", "");
        }

		function CargarDatosExJud() {
			__doPostBack("<%= cmdBuscaCreditoExJud.UniqueID %>", "");
		}
		function NewExpanseOkayExJud() {
			document.getElementById('<%=txtNumeroCreditoExjud.ClientID %>').value = window.parent.document.getElementById('hidCodigoCreditoExJud').value;
			__doPostBack("<%= cmdBuscaCreditoExJud.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNumeroCredito.ClientID %>').value = "";
            __doPostBack("<%= cmdBuscaCredito.UniqueID %>", "");
        }

		function CancelarExJud() {
			document.getElementById('<%=txtNumeroCreditoExjud.ClientID %>').value = "";
			__doPostBack("<%= cmdBuscaCreditoExJud.UniqueID %>", "");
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
  
    <style type="text/css">
        .tablaOculta tr td, .tablaOculta tr th {
            display: none;
        }

        .tablaOculta tr .mostrarTabla {
            display: table-cell !important;
        }

        .sizeMod a {
            font-size: 13px;
        }
    </style>
  
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

     <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

         <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
  
                <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
    
                <div>
                    <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="0" Style="height: auto;"
                        Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS">
                            <HeaderTemplate>
                                Datos
                            </HeaderTemplate>
                            <ContentTemplate>
                                <fieldset>
                                    <legend class="etiquetaCabeceraFormulario">NOTIFICACIONES</legend>

                                    <div class="col-10 flex flex-wrap flex-just-s-between">
                                        <div class="col-6">
                                            <div class="flex flex-just-s-between col-10" style="margin-bottom: 20px;">
                                                <div class="flex flex-align-items-center">
                                                    <p style="margin-right: 5px;">Crédito:</p>
                                                    <asp:TextBox ID="txtNumeroCredito" runat="server" CssClass="configuracionControles" OnBlur="CargarDatos()" Width="60px"></asp:TextBox>
                                                    <asp:LinkButton ID="lnkSocio" runat="server"><i class="fa fa-ellipsis-h txt-big color-blue-horizon" style="margin-left: 3px;"></i></asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel" Drag="True" OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="lnkSocio" DynamicServicePath="" Enabled="True">
                                                    </asp:ModalPopupExtender>
                                                    <input id="hidCodigoCredito" type="hidden" />
                                                </div>

                                                <div class="flex flex-align-items-center">
                                                    <p style="margin-right: 5px;">Valor:</p>
                                                    <asp:TextBox ID="txtValor" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnTextChanged="txtValor_TextChanged" Width="60px"></asp:TextBox>
                                                </div>

                                                <div class="flex flex-align-items-center">
                                                    <p style="margin-right: 5px;">No. Notificación:</p>
                                                    <asp:TextBox ID="txtNotificacion" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="80px"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 caja" style="margin-bottom: 20px;">
                                                <div class="flex flex-align-items-center" style="margin-bottom: 10px;">
                                                    <p style="margin-right: 5px; width: 170px;">Socio:</p>
                                                    <div class="flex" style="width: calc(100% - 175px);">
                                                        <asp:TextBox ID="txtCodigoSocio" runat="server" ReadOnly="True" Width="90px" style="margin-right: 5px;"></asp:TextBox>
                                                        <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="flex flex-align-items-center" style="margin-bottom: 10px;">
                                                    <p style="margin-right: 5px; width: 170px;"># Archivo y dirección:</p>
                                                    <div class="flex" style="width: calc(100% - 175px);">
                                                        <asp:TextBox ID="txtNumArchivo" runat="server" ReadOnly="True" Width="90px" style="margin-right: 5px;"></asp:TextBox>
                                                        <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="flex flex-align-items-center">
                                                    <p style="margin-right: 5px; width: 170px;"># Celular y Cédula:</p>
                                                    <div class="flex" style="width: calc(100% - 175px);">
                                                        <asp:TextBox ID="txtCelular" runat="server" ReadOnly="True" style="margin-right: 5px;" Width="90px"></asp:TextBox>
                                                        <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" Width="112px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 caja" style="margin-bottom: 20px;">
                                                <div class="col-10 flex flex-just-s-between">
                                                    <div style="margin-bottom: 8px;">
                                                        <p style="margin-right: 5px;">Tipo Notificación:</p>
                                                        <asp:TextBox ID="txtCodTipoNotifica" runat="server" AutoPostBack="True" style="margin-right: 4px;" OnTextChanged="txtCodTipoNotifica_TextChanged" ReadOnly="True" Width="25px"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbTiposNotificaciones" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTiposNotificaciones_SelectedIndexChanged" Width="256px"></asp:DropDownList>
                                                    </div>

                                                    <div>
                                                        <p style="margin-right: 5px;">Fecha:</p>
                                                        <asp:TextBox ID="txtFecha" runat="server" CssClass="configuracionControles" Width="90px"></asp:TextBox>
                                                    </div>
                                                </div>
                        
                                                <div class="col-10 flex flex-just-s-between">
                                                    <div style="margin-bottom: 8px;">
                                                        <p style="margin-right: 5px;">Producto:</p>
                                                        <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" style="margin-right: 5px;" ReadOnly="True" Width="25px"></asp:TextBox>
                                                        <asp:TextBox ID="txtNombreProducto" runat="server" ReadOnly="True"></asp:TextBox>
                                                    </div>

                                                    <div>
                                                        <p style="margin-right: 5px;">Moneda:</p>
                                                        <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" style="margin-right: 5px;" ReadOnly="True" Width="25px"></asp:TextBox>
                                                        <asp:TextBox ID="txtNomMoneda" runat="server" CssClass="configuracionControles" ReadOnly="True"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <table class="col-10" style="margin-bottom: 8px;">
                                                    <tr>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Capital Mora:</td>
                                                        <td>
                                                            <asp:TextBox ID="txtCapitaMora" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
                                                        </td>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Saldo Capital:</td>
                                                        <td>
                                                            <asp:TextBox ID="txtSaldoCapital" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
                                                        </td>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Valor Capital:</td>
                                                        <td>
                                                            <asp:TextBox ID="txtValorCapital" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Dias Mora:</td>
                                                        <td>
                                                            <asp:TextBox ID="txtDiasMora" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
                                                        </td>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Costos Judiciales:</td>
                                                        <td>
                                                            <asp:TextBox ID="txtCostosJudiciales" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
                                                        </td>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Valor Mora:</td>
                                                        <td>
                                                            <asp:TextBox ID="txtValorMora" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="etiquetaFormulario" style="text-align:right;">Fecha Compromiso Pago: </td>
                                                        <td>
                                                         <asp:TextBox ID="txtFechComproPago" runat="server" CssClass="configuracionControles" Width="90px"  AutoPostback="True" OnTextChanged="txtFechComproPago_TextChanged"></asp:TextBox>
                                                         <asp:CalendarExtender ID="txtFechComproPago_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechComproPago">
                                                         </asp:CalendarExtender>
                                                         <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                        </td>
                                                        <td align="left" class="etiquetaCabecera" style="text-align:left;">dd/MM/yyyy</td>
                                                        <td align="right">&nbsp;<asp:Label ID="Label1" runat="server" CssClass="etiquetaCabeceraFormulario" Font-Size="Medium" Text="Estado : "></asp:Label>
                                                        </td>
                                                        <td class="etiquetaFormulario" style="text-align:right;">
                                                            <asp:DropDownList ID="cmbEstado" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged" Width="150px">
                                                                <asp:ListItem Selected="True" Value="P">Pendiente</asp:ListItem>
                                                                <asp:ListItem Value="R">Entregado</asp:ListItem>
                                                                <asp:ListItem Value="A">Anulado</asp:ListItem>
                                                                <asp:ListItem>No Definido</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblTipoNotifi" runat="server" Visible="False"></asp:Label>
                                                            <asp:Label ID="lblfechaCompromiso" runat="server" style="display: none"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>

                                            <fieldset class="col-10" style="margin-bottom: 20px;">
                                                <legend>GARANTES</legend>
                                                <div>
                                                    <asp:Panel ID="Panel2" runat="server" CssClass="scroll-y scroll-x col-10" style="max-height: 250px;">
                                                        <asp:GridView ID="grdGarantes" runat="server"
                                                            CssClass="table col-10" EmptyDataText="No Hay Datos...">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Cedu" HeaderText="Cedula" />
                                                                <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                                                                <asp:BoundField DataField="direccion_gar" HeaderText="Direccion" />
                                                                <asp:BoundField DataField="gara_telefonos" HeaderText="Telefono" />
                                                            </Columns>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                            <SelectedRowStyle CssClass="bg-nyc-taxi color-blue-horizon" />
                                                        </asp:GridView>
                                                    </asp:Panel>
                                                </div>
                                            </fieldset>

                                        </div>

                                        <div style="width: calc(40% - 34px);">
                                            <fieldset class="col-10" style="transform: translateY(-10px);">
                                                <legend>Números Telefonicos</legend>

                                                <asp:Panel ID="Panel4" runat="server" style="max-height: 400px;" CssClass="scroll-y">
                                                    <asp:GridView ID="grdNumTelSocioGaran" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnSelectedIndexChanged="grdNumTelSocioGaran_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
                                                        <Columns>

                                                        <asp:TemplateField HeaderText="Codigo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Numero">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNumeroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Compania">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCompaniaGGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COMPANIA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                            <asp:CommandField ShowSelectButton="True" >

                                                            <ItemStyle CssClass="sizeMod" />
                                                            </asp:CommandField>

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header col-10 bg-high-blue color-white" />
                                                    </asp:GridView>
                                                    
                                                </asp:Panel>

                                                <div style="margin-top: 15px;" class="flex flex-wrap">
                                                    <asp:Label ID="lblIP" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:Label ID="lblNumTel" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:Label ID="lblExtension" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:Label ID="lblDireccion" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                                                    <asp:LinkButton ID="lnkDireccion" runat="server" OnClick="lnkDireccion_Click" CssClass="col-10"></asp:LinkButton>
                                                </div>
                                            </fieldset>

                                            <div class="col-10 caja">
                                                <div class="col-10 flex flex-align-items-center" style="margin-bottom: 8px;">
                                                    <p style="margin-right: 5px; width: 130px;">Usuario Entrega:</p>
                                                    <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                                </div>

                                                <div class="col-10 flex flex-align-items-center" style="margin-bottom: 8px;">
                                                    <p style="margin-right: 5px; width: 130px;">Observaciones:</p>
                                                    <asp:TextBox ID="txtObservaciones" runat="server" CssClass="configuracionControles" Height="50px" TextMode="MultiLine" Width="100%"></asp:TextBox>
                                                </div>

                                                <div class="col-10 flex flex-just-center">
                                                    <asp:Button ID="cmdNueva" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="cmdNueva_Click" Text="Nueva" style="margin-right: 8px;" />
                                                    <asp:Button ID="cmdGrabar" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="cmdGrabar_Click" Text="Grabar" Width="90px" style="margin-right: 8px;" />
                                                    <asp:Button ID="cmdImprimir" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="cmdImprimir_Click" Text="Imprimir" Width="90px" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="col-10 flex">
                                        <div style="margin-right: 10px;"><asp:Label ID="lblMensaje" runat="server" Font-Size="Large"></asp:Label></div>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td><strong>En caso de NO seleccionar esta opción, el documento irá directamente a la impresora:
                                                    <br />
                                                    <br />
                                                    <asp:CheckBox ID="chkWord" runat="server" Checked="True" Text="Imprimir a Word" />
                                                    </strong></td>
                                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                                <td>
                                                    <label class="checkbox">
                                                    <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                                    <strong>Impresora por defecto</strong>
                                                    </label>
                                                    <br />
                                                    <div id="loadPrinters">
                                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                                        <br />
                                                    </div>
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
                                                    <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="    javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="False" />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</input></input></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </div>
                                </fieldset>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DATOS">
                            <HeaderTemplate>
                                Busqueda
                            </HeaderTemplate>
                            <ContentTemplate>
                                <div class="col-10">
                                    <div class="col-10 flex flex-align-items-center" style="margin-bottom: 12px;">
                                        <p style="margin-right: 5px;">NÚMERO DE NOTIFICACIONES:</p>
                                        <asp:TextBox ID="txtNumNot" runat="server" Width="50px" Font-Bold="True" BackColor="#EFF4F9" CssClass="color-turquoise-topaz txt-big" ReadOnly="True"></asp:TextBox>
                                    </div>

                                    <fieldset class="col-10">
                                        <legend>BUSQUEDA</legend>

                                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 15px;">
                                            <p style="margin-right: 5px;">Seleccionar</p>
                                            <asp:DropDownList ID="cmdBusEstado" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="cmdBusEstado_SelectedIndexChanged" Width="200px">
                                                <asp:ListItem Selected="True" Value="R">Recibidos</asp:ListItem>
                                                <asp:ListItem Value="P">Pendientes</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" style="max-height: 300px;" CssClass="tablaFija col-10">
                                        <asp:GridView ID="grdNotificaciones" runat="server"  
                                            OnRowCommand="grdNotificaciones_RowCommand" CssClass="table col-10 tablaOculta" EmptyDataText="No Hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="#Not">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNot" Text='<%# Eval("NUMERO_NOTIFICACION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFecha" Text='<%# Eval("FECHA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValor" Text='<%# Eval("VALOR") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Obser Recibidas">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObserR" Text='<%# Eval("OBSERVACIONES_E") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="OBSERVACIONES_R" HeaderText="Obser Realizadas" >
                                                <HeaderStyle CssClass="mostrarTabla" />
                                                <ItemStyle CssClass="mostrarTabla" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="USUARIO_E" HeaderText="Realizado Por" >
                                                <HeaderStyle CssClass="mostrarTabla" />
                                                <ItemStyle CssClass="mostrarTabla" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="USUARIO_R" HeaderText="Aprobado Por" >
                                                <HeaderStyle CssClass="mostrarTabla" />
                                                <ItemStyle CssClass="mostrarTabla" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ESTADO" HeaderText="Est" >
                                                <HeaderStyle CssClass="mostrarTabla" />
                                                <ItemStyle CssClass="mostrarTabla" />
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="Tipo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipo" Text='<%# Eval("TIPO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Fecha Comp Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaCompPago" Text='<%# Eval("FECHA_COMP_PAGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Notif.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodNotifGRD" Text='<%# Eval("CODIGO_NOTIFICACION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="mostrarTabla" />
                                                    <ItemStyle CssClass="mostrarTabla" />
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" >
                                                <HeaderStyle CssClass="mostrarTabla" />
                                                <ItemStyle CssClass="mostrarTabla sizeMod" />
                                                </asp:ButtonField>
                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" >
                                                <HeaderStyle CssClass="mostrarTabla" />
                                                <ItemStyle CssClass="mostrarTabla sizeMod" />
                                                </asp:ButtonField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                            <SelectedRowStyle CssClass="bg-nyc-taxi color-blue-horizon" />
                                        </asp:GridView>
                                        </asp:Panel>
                                    </fieldset>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DATOS">

                            <HeaderTemplate>
                                Cuadre Diario
                            </HeaderTemplate>
                            <ContentTemplate>
                                <asp:UpdatePanel ID="updateCuadre" runat="server">
                                    <ContentTemplate>
                                        <div class="col-3 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="Label2" runat="server" Text="Fecha Cuadre:"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtFechaI" CssClass="col-4" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender
                                                        ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                                                        PopupButtonID="Image3" TargetControlID="txtFechaI">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                </div>
                                            </div>

                                        </div>

                                        <div class="col-10 flex flex-just-center">
                                            <asp:Button ID="cmdImprimirCuadre" runat="server" CssClass="botonesFormularios" Height="30px" Text="GENERAR PDF" Width="90px" OnClick="cmdImprimirCuadre_Click" />
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="cmdImprimirCuadre" />
                                    </Triggers>

                                </asp:UpdatePanel>

                            </ContentTemplate>

                        </asp:TabPanel>

						<asp:TabPanel ID="TabPanel4" runat="server" HeaderText="DATOS">
							<HeaderTemplate>
								Gestión Extrajudicial 
							</HeaderTemplate>
							<ContentTemplate>
								<asp:UpdatePanel ID="UpdateNotifExtaJud" runat="server">
									<ContentTemplate>
										<fieldset>
											<legend class="etiquetaCabeceraFormulario">NOTIFICACIONES EXTRAJUDICIALES</legend>
											<div class="col-10 flex flex-wrap flex-just-s-between">
												<div class="col-6">
													<div class="flex flex-just-s-between col-10" style="margin-bottom: 20px;">
														<div class="flex flex-align-items-center">
															<p style="margin-right: 5px;">Crédito:</p>
															<asp:TextBox ID="txtNumeroCreditoExjud" runat="server" CssClass="configuracionControles" OnBlur="CargarDatosExJud()" Width="60px"></asp:TextBox>
															<asp:LinkButton ID="lnkSocioExJud" runat="server"><i class="fa fa-ellipsis-h txt-big color-blue-horizon" style="margin-left: 3px;"></i></asp:LinkButton>
															<asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" CancelControlID="btnCancelJ" Drag="True" OkControlID="btnOkayJ" OnCancelScript="CancelarExJud();" OnOkScript="NewExpanseOkayExJud();" PopupControlID="Panel10" TargetControlID="lnkSocioExJud" DynamicServicePath="" Enabled="True">
															</asp:ModalPopupExtender>
															<input id="hidCodigoCreditoExJud" type="hidden" />
														</div>
														<div class="flex flex-align-items-center">
															<p style="margin-right: 5px;">Valor:</p>
															<asp:TextBox ID="txtValorExJud" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnTextChanged="txtValorExJud_TextChanged" Width="60px"></asp:TextBox>
														</div>
														<div class="flex flex-align-items-center">
															<p style="margin-right: 5px;">No. Notificación:</p>
															<asp:TextBox ID="txtNotificacionExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="80px"></asp:TextBox>
														</div>
													</div>
													<div class="col-10 caja" style="margin-bottom: 20px;">
														<div class="flex flex-align-items-center" style="margin-bottom: 10px;">
															<p style="margin-right: 5px; width: 170px;">Socio:</p>
															<div class="flex" style="width: calc(100% - 175px);">
																<asp:TextBox ID="txtCodigoSocioExJud" runat="server" ReadOnly="True" Width="90px" Style="margin-right: 5px;"></asp:TextBox>
																<asp:TextBox ID="txtNombreSocioExJud" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
															</div>
														</div>

														<div class="flex flex-align-items-center" style="margin-bottom: 10px;">
															<p style="margin-right: 5px; width: 170px;"># Archivo y dirección:</p>
															<div class="flex" style="width: calc(100% - 175px);">
																<asp:TextBox ID="txtNumArchivoExJud" runat="server" ReadOnly="True" Width="90px" Style="margin-right: 5px;"></asp:TextBox>
																<asp:TextBox ID="txtDireccionExJud" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
															</div>
														</div>

														<div class="flex flex-align-items-center">
															<p style="margin-right: 5px; width: 170px;"># Celular y Cédula:</p>
															<div class="flex" style="width: calc(100% - 175px);">
																<asp:TextBox ID="txtCelularExJud" runat="server" ReadOnly="True" Style="margin-right: 5px;" Width="90px"></asp:TextBox>
																<asp:TextBox ID="txtCedulaExJud" runat="server" ReadOnly="True" Width="112px"></asp:TextBox>
															</div>
														</div>
													</div>
													<div class="col-10 caja" style="margin-bottom: 20px;">
														<div class="col-10 flex flex-just-s-between">
															<div style="margin-bottom: 8px;">
																<p style="margin-right: 5px;">Tipo Notificación:</p>
																<asp:TextBox ID="txtCodTipoNotificaExJud" runat="server" AutoPostBack="True" Style="margin-right: 4px;" OnTextChanged="txtCodTipoNotificaExJud_TextChanged" ReadOnly="True" Width="25px"></asp:TextBox>
																<asp:DropDownList ID="cmbTiposNotificacionesExJud" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTiposNotificacionesExJud_SelectedIndexChanged" Width="256px"></asp:DropDownList>
															</div>

															<div>
																<p style="margin-right: 5px;">Fecha:</p>
																<asp:TextBox ID="txtFechaExJud" runat="server" CssClass="configuracionControles" Width="90px"></asp:TextBox>
															</div>
														</div>

														<div class="col-10 flex flex-just-s-between">
															<div style="margin-bottom: 8px;">
																<p style="margin-right: 5px;">Producto:</p>
																<asp:TextBox ID="txtProductoExJud" runat="server" AutoPostBack="True" Style="margin-right: 5px;" ReadOnly="True" Width="25px"></asp:TextBox>
																<asp:TextBox ID="txtNombreProductoExJud" runat="server" ReadOnly="True"></asp:TextBox>
															</div>

															<div>
																<p style="margin-right: 5px;">Moneda:</p>
																<asp:TextBox ID="txtMonedaExJud" runat="server" AutoPostBack="True" Style="margin-right: 5px;" ReadOnly="True" Width="25px"></asp:TextBox>
																<asp:TextBox ID="txtNomMonedaExJud" runat="server" CssClass="configuracionControles" ReadOnly="True"></asp:TextBox>
															</div>
														</div>

														<table class="col-10" style="margin-bottom: 8px;">
															<tr>
																<td class="etiquetaFormulario" style="text-align: right;">Capital Mora:</td>
																<td>
																	<asp:TextBox ID="txtCapitaMoraExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
																</td>
																<td class="etiquetaFormulario" style="text-align: right;">Saldo Capital:</td>
																<td>
																	<asp:TextBox ID="txtSaldoCapitalExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
																</td>
																<td class="etiquetaFormulario" style="text-align: right;">Valor Capital:</td>
																<td>
																	<asp:TextBox ID="txtValorCapitalExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
																</td>
															</tr>
															<tr>
																<td class="etiquetaFormulario" style="text-align: right;">Dias Mora:</td>
																<td>
																	<asp:TextBox ID="txtDiasMoraExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
																</td>
																<td class="etiquetaFormulario" style="text-align: right;">Costos Judiciales:</td>
																<td>
																	<asp:TextBox ID="txtCostosJudicialesExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
																</td>
																<td class="etiquetaFormulario" style="text-align: right;">Valor Mora:</td>
																<td>
																	<asp:TextBox ID="txtValorMoraExJud" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="60px"></asp:TextBox>
																</td>
															</tr>
															<tr>
																<td class="etiquetaFormulario" style="text-align: right;">Fecha Compromiso Pago: </td>
																<td>
 																<asp:TextBox ID="txtFechComproPagoExJud" runat="server" CssClass="configuracionControles" Width="90px" AutoPostBack="True" OnTextChanged="txtFechComproPagoExJud_TextChanged"></asp:TextBox>
																	<asp:CalendarExtender ID="txtFechComproPagoExJud_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechComproPagoExJud">
																	</asp:CalendarExtender>
																	<asp:Image ID="Image2" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
																</td>
																<td align="left" class="etiquetaCabecera" style="text-align: left;">dd/MM/yyyy</td>
																<td align="right">&nbsp;<asp:Label ID="Label3" runat="server" CssClass="etiquetaCabeceraFormulario" Font-Size="Medium" Text="Estado : "></asp:Label>
																</td>
																<td class="etiquetaFormulario" style="text-align: right;">
																	<asp:DropDownList ID="cmbEstadoExJud" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="cmbEstadoExJud_SelectedIndexChanged" Width="150px">
																		<asp:ListItem Selected="True" Value="P">Pendiente</asp:ListItem>
																		<asp:ListItem Value="R">Entregado</asp:ListItem>
																		<asp:ListItem Value="A">Anulado</asp:ListItem>
																		<asp:ListItem>No Definido</asp:ListItem>
																	</asp:DropDownList>
																</td>
																<td>
																	<asp:Label ID="lblTipoNotifiExJud" runat="server" Visible="False"></asp:Label>
																	<asp:Label ID="lblfechaCompromisoExJud" runat="server" Style="display: none"></asp:Label>
																</td>
															</tr>
														</table>
													</div>
													<fieldset class="col-10" style="margin-bottom: 20px;">
														<legend>GARANTES</legend>
														<div>
															<asp:Panel ID="Panel5" runat="server" CssClass="scroll-y scroll-x col-10" Style="max-height: 250px;">
																<asp:GridView ID="grdGarantesExJud" runat="server"
																	CssClass="table col-10" EmptyDataText="No Hay Datos...">
																	<Columns>
																		<asp:TemplateField>
																			<ItemTemplate>
																				<asp:CheckBox ID="CheckBox1" runat="server" />
																			</ItemTemplate>
																		</asp:TemplateField>
																		<asp:BoundField DataField="Cedu" HeaderText="Cedula" />
																		<asp:BoundField DataField="nombre" HeaderText="Nombre" />
																		<asp:BoundField DataField="direccion_gar" HeaderText="Direccion" />
																		<asp:BoundField DataField="gara_telefonos" HeaderText="Telefono" />
																	</Columns>
																	<HeaderStyle CssClass="table-header color-white bg-high-blue" />
																	<SelectedRowStyle CssClass="bg-nyc-taxi color-blue-horizon" />
																</asp:GridView>
															</asp:Panel>
														</div>
													</fieldset>
												</div>

												<div style="width: calc(40% - 34px);">
													<fieldset class="col-10" style="transform: translateY(-10px);">
														<legend>Números Telefonicos</legend>

														<asp:Panel ID="Panel6" runat="server" Style="max-height: 400px;" CssClass="scroll-y">
															<asp:GridView ID="grdNumTelSocioGaranExJud" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnSelectedIndexChanged="grdNumTelSocioGaranExJud_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
																<Columns>

																	<asp:TemplateField HeaderText="Codigo">
																		<ItemTemplate>
																			<asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO")%> '></asp:Label>
																		</ItemTemplate>
																	</asp:TemplateField>

																	<asp:TemplateField HeaderText="Tipo">
																		<ItemTemplate>
																			<asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
																		</ItemTemplate>
																	</asp:TemplateField>

																	<asp:TemplateField HeaderText="Numero">
																		<ItemTemplate>
																			<asp:Label ID="lblNumeroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO")%> '></asp:Label>
																		</ItemTemplate>
																	</asp:TemplateField>

																	<asp:TemplateField HeaderText="Compania">
																		<ItemTemplate>
																			<asp:Label ID="lblCompaniaGGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COMPANIA")%> '></asp:Label>
																		</ItemTemplate>
																	</asp:TemplateField>

																	<asp:TemplateField HeaderText="Observaciones">
																		<ItemTemplate>
																			<asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
																		</ItemTemplate>
																	</asp:TemplateField>

																	<asp:CommandField ShowSelectButton="True">

																		<ItemStyle CssClass="sizeMod" />
																	</asp:CommandField>

																</Columns>
																<HeaderStyle CssClass="table-header col-10 bg-high-blue color-white" />
															</asp:GridView>

														</asp:Panel>

														<div style="margin-top: 15px;" class="flex flex-wrap">
															<asp:Label ID="lblIPExJud" runat="server" Visible="False" CssClass="col-10"></asp:Label>
															<asp:Label ID="lblNumTelExJud" runat="server" Visible="False" CssClass="col-10"></asp:Label>
															<asp:Label ID="lblExtensionExJud" runat="server" Visible="False" CssClass="col-10"></asp:Label>
															<asp:Label ID="lblDireccionExJud" runat="server" Visible="False" CssClass="col-10"></asp:Label>
															<asp:LinkButton ID="lnkDireccionExJud" runat="server" OnClick="lnkDireccionExJud_Click" CssClass="col-10"></asp:LinkButton>
														</div>
													</fieldset>

													<div class="col-10 caja">
														<div class="col-10 flex flex-align-items-center" style="margin-bottom: 8px;">
															<p style="margin-right: 5px; width: 130px;">Usuario Entrega:</p>
															<asp:TextBox ID="txtNombreUsuarioExJud" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
														</div>

														<div class="col-10 flex flex-align-items-center" style="margin-bottom: 8px;">
															<p style="margin-right: 5px; width: 130px;">Observaciones:</p>
															<asp:TextBox ID="txtObservacionesExJud" runat="server" CssClass="configuracionControles" Height="50px" TextMode="MultiLine" Width="100%"></asp:TextBox>
														</div>

														<div class="col-10 flex flex-just-center">
															<asp:Button ID="cmdNuevaExJud" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="cmdNuevaExJud_Click" Text="Nueva" Style="margin-right: 8px;" />
															<asp:Button ID="cmdGrabarExJud" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="cmdGrabarExJud_Click" Text="Grabar" Width="90px" Style="margin-right: 8px;" />
															<asp:Button ID="cmdImprimirExJud" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="cmdImprimirExJud_Click" Text="Imprimir" Width="90px" />
														</div>
													</div>
												</div>
											</div>
											<div class="col-10 flex">
												<div style="margin-right: 10px;">
													<asp:Label ID="lblMensajeExJud" runat="server" Font-Size="Large"></asp:Label>
												</div>
												<table style="width: 100%;">
													<tr>
														<td><strong>En caso de NO seleccionar esta opción, el documento irá directamente a la impresora:
                                                    <br />
															<br />
															<asp:CheckBox ID="chkWordExJud" runat="server" Checked="True" Text="Imprimir a Word" />
														</strong></td>
														<td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
														<td>
															<label class="checkbox">
																<input type="checkbox" id="useDefaultPrinterExJud" checked="checked" />
																<strong>Impresora por defecto</strong>
															</label>
															<br />
															<div id="loadPrintersExJud">
																<input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
																<br />
															</div>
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
															<input id="Button5" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="    javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="False" />
															&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</input></input></td>
													</tr>
													<tr>
														<td></td>
													</tr>
												</table>
											</div>
										</fieldset>
									</ContentTemplate>
								</asp:UpdatePanel>
							</ContentTemplate>
						</asp:TabPanel>
                    </asp:TabContainer>
                </div>

          </ContentTemplate>
      </asp:UpdatePanel>

        
     <asp:Button ID="cmdBuscaCredito" runat="server" Text="Button" OnClick="cmdBuscaCredito_Click" style="display: none"/>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoCreditos.aspx"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;"></iframe>
            </div>
               

     <asp:Button ID="cmdBuscaCreditoExJud" runat="server" Text="Button" OnClick="cmdBuscaCreditoExJud_Click" style="display: none"/>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayJ" value="Done" type="button" />
                <input id="btnCancelJ" value="Cancel" type="button" />
            </div>
            <div id="Panel10" style="display: none;">
                <iframe id="frameeditexpanseExJUd" frameborder="0" src="listadoCreditosExJud.aspx"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;"></iframe>
            </div>
      
</asp:Content>

