<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="crearretencion.aspx.cs" Inherits="crearretencion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCod').value = codigo;
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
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

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>RETENCIÓN</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div id="cho" class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label18" runat="server" Text="Informacion de la Retención" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="# Reten.:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:Label ID="txtNumRetencion" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label8" runat="server" Text="Estado:"></asp:Label>
                                </div>
                                <div class="col-2">
                                    <asp:Label ID="lblEstadoRetencion" runat="server" Style="font-size: large; font-weight: 700; color: #0000CC"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label9" runat="server" Text="Fecha:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtFechaRet" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender
                                        ID="txtFechaRet_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                                        PopupButtonID="Image3" TargetControlID="txtFechaRet"
                                        DaysModeTitleFormat="dd/MM/yyyy" TodaysDateFormat="dd/MM/yyyy">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label3" runat="server" Text="Comprobante:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="txtNumComprobante" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label4" runat="server" Text="# Reten. Doc:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtEstablecimiento" runat="server" AutoPostBack="True" MaxLength="3" OnTextChanged="txtEstablecimiento_TextChanged" CssClass="col-2 txt-align-right" BorderColor="#FFFF66" Font-Bold="True" Enabled="false"></asp:TextBox>

                                    <asp:TextBox ID="txtPuntoEmision" runat="server" AutoPostBack="True" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" MaxLength="3" ToolTip="Punto de Emision" CssClass="col-2 txt-align-right" Enabled="false"></asp:TextBox>

                                    <asp:TextBox ID="txtSecuencial" runat="server" AutoPostBack="True" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" MaxLength="9" ToolTip="Secuencial" CssClass="col-5 txt-align-right" OnTextChanged="txtSecuencial_TextChanged" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label5" runat="server" Text="#Autoz. Reten.:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumAutRet" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label6" runat="server" Text="# Autoz. Comp:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumAutComp" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label7" runat="server" Text="Concepto:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblMonedaRet" Visible="false" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtConceptoRet" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-3 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label19" runat="server" Text="Informacion del Proveedor" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label10" runat="server" Text="Razon Social:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtRazonSocial" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="Label14" runat="server" Text="Tipo Indentificación:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:RadioButtonList ID="optIdentificacion" runat="server" RepeatDirection="Horizontal" CssClass="txt-small">
                                        <asp:ListItem Selected="True" Value="0">RUC</asp:ListItem>
                                        <asp:ListItem Value="1">CEDULA</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label15" runat="server" Text="Indentificación:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumIdentificacion" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>


                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label11" runat="server" Text="Calle No.:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumCalle" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label12" runat="server" Text="Telefono:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtTelefono" CssClass="col-5" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label13" runat="server" Text="Num. Casa:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumCasa" CssClass="col-5" runat="server"></asp:TextBox>
                                    <asp:Label ID="lblCodigoProveedor" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-3 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label20" runat="server" Text="Informacion de la Compra" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Cod. Compra:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblCodCompra" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label16" runat="server" Text="Documento:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCodigoDocumento" runat="server" OnTextChanged="txtCodigoDocumento_TextChanged" CssClass="col-2" AutoPostBack="True"></asp:TextBox>
                                    <asp:Label ID="lblMensajeDocumento" runat="server" Style="font-size: x-small; font-weight: 700"></asp:Label>
                                    <asp:DropDownList ID="cmbDocumento" runat="server" OnSelectedIndexChanged="cmbDocumento_SelectedIndexChanged" CssClass="col-7" AutoPostBack="True">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label17" runat="server" Text="Nro.Factura:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtNumeroDocumento" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-8 caja">
                            <div id="divCabecera" runat="server" class="col-10">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label21" runat="server" Text="Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div style="width: 100%; height: 116px; overflow: scroll; margin-top: 5px">
                                    <asp:GridView ID="grdRetencionBus" runat="server" AutoGenerateColumns="False" OnRowCommand="grdRetencionBus_RowCommand" CssClass="table col-10" Width="100%">
                                        <AlternatingRowStyle BackColor="White" />
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Num." ItemStyle-Width="50px">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoRetBus" runat="server" Text='<%# Eval("ret_numero") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ret_concepto" HeaderText="Concepto" HeaderStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="ret_fecha" HeaderText="Fecha" ItemStyle-Width="80px" />
                                            <asp:ButtonField CommandName="salir" ItemStyle-Width="80px" Text="Seleccionar">
                                                <ItemStyle Width="80px" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label22" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-1">
                                            <asp:Label ID="Label23" runat="server" Text="Tipo"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbTipos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipos_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label24" runat="server" Text="Clase"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtCodigoClase" runat="server" OnTextChanged="txtCodigoClase_TextChanged" CssClass="col-9"></asp:TextBox>
                                            <asp:Label ID="lblMensajeClaseRet" runat="server" Style="font-size: x-small; font-weight: 700"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:Label ID="Label25" runat="server" Text="Descripción"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="cmbClase" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbClase_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label26" runat="server" Text="Base"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtBaseRet" runat="server" OnTextChanged="txtBaseRet_TextChanged" CssClass="col-9" AutoPostBack="True"></asp:TextBox>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label27" runat="server" Text="Proc."></asp:Label>
                                            <br />
                                            <asp:Label ID="txtProcRet" runat="server" CssClass="col-9"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <asp:Label ID="Label28" runat="server" Text="Valor"></asp:Label>
                                            <br />
                                            <asp:Label ID="txtValorRet" runat="server" CssClass="col-9"></asp:Label>
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" CssClass="col-10" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10">
                                    <asp:Label ID="lblBusNumComprobante" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblMensajeRet" runat="server" Style="font-weight: 700"></asp:Label>
                                </div>
                            </div>
                            <div class="col-10">
                                <asp:Panel ID="pnlimpRetencion" runat="server" Height="416px" CssClass="col-10">
                                    <div class="col-10 flex flex-just-end">
                                        <div class="col-2 caja flex flex-just-center">
                                            <asp:LinkButton ID="lnkCerrarPDF" OnClick="lnkCerrarPDF_Click" CssClass="txt-small" ForeColor="#990033" Font-Bold="true" runat="server">Cerrar PDF</asp:LinkButton>
                                        </div>
                                    </div>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <iframe id="frameImprRete" runat="server"
                                                    style="height: 400px; width: 100%;"></iframe>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="col-2 caja">
                            <div class="col-10 caja">
                                <asp:Button ID="cmdNuevoRet" runat="server" OnClick="cmdNuevoRet_Click" Text="Crear Retención" CssClass="col-10" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdGrabarRetencion" OnClientClick="this.disabled = true" UseSubmitBehavior="false" runat="server" Text="Grabar Retención" CssClass="col-10 bg-blue-horizon" OnClick="cmdGrabarRetencion_Click" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdEliminarRetencion" runat="server" Text="Eiminar Retención" CssClass="col-10 bg-desire" OnClick="cmdEliminarRetencion_Click" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdImprimirRet0" runat="server" OnClick="cmdImprimirRet0_Click" Text="Imprimir RetenciónTXT" CssClass="col-10" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdImprimirRet" runat="server" OnClick="cmdImprimirRet_Click" Text="Imprimir Retención PDF" CssClass="col-10" />
                            </div>
                        </div>
                    </div>

                    <div id="divDetalle" runat="server" class="col-10 caja" style="margin-top: 5px">
                        <div style="width: 100%; height: 100px; overflow: scroll;">
                            <asp:GridView ID="grdDetalleRet" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table col-10" OnRowCommand="grdDetalleRet_RowCommand">
                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                <Columns>
                                    <asp:BoundField DataField="Tipo" HeaderText="Tipo" ItemStyle-Width="50px">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Clase" HeaderText="Clase" ItemStyle-Width="50px">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" />
                                    <asp:BoundField DataField="Base" HeaderText="Base" ItemStyle-Width="50px">
                                        <ItemStyle Width="50px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Porcentaje" HeaderText="Porcentaje" ItemStyle-Width="50px">
                                        <ItemStyle Width="50px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Valor" HeaderText="Valor" ItemStyle-Width="50px">
                                        <ItemStyle Width="50px" />
                                    </asp:BoundField>
                                    <asp:ButtonField CommandName="eliminarRete" ItemStyle-Width="100px" Text="Eliminar">
                                        <ItemStyle Width="100px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div id="divBases" runat="server" class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label29" runat="server" Text="Pais:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtPais" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label30" runat="server" Text="Provincia:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtProvincia" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label31" runat="server" Text="Ciudad:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCiudad" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label32" runat="server" Text="Canton:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtCanton" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label37" runat="server" Text="Bases de Retención" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label33" runat="server" Text="Neto Con Iva:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblConIva" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label34" runat="server" Text="Neto Sin Iva:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblSinIva" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label35" runat="server" Text="Valor Iva:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblValorIva" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-3 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label36" runat="server" Text="TOTAL" CssClass="txt-big col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Label ID="lblTotalRet" runat="server" CssClass="col-10 flex flex-just-center" ForeColor="#000066" Font-Bold="true" Font-Size="30px"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div>
                        <table>
                            <tr>
                                <td class="auto-style13">
                                    <label class="checkbox">
                                        <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                        <strong>Impresora por defecto</strong>
                                    </label>
                                    <div id="loadPrinters">
                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..."
                                            style="width: 122px" cssclass="botonesFormularios" />
                                    </div>
                                </td>
                                <td class="auto-style12">
                                    <asp:CheckBox ID="chkImpD" runat="server" Checked="True" Enabled="False"
                                        Text="Impresión Directa" />
                                </td>
                                <td class="auto-style13">
                                    <hr style="width: 129px" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
