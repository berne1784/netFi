<%@ Page Language="C#" AutoEventWireup="true" CodeFile="crearretencionforma1.aspx.cs"
    Inherits="crearretencionforma1"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('Hidden1').value = codigo;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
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


    


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <style type="text/css">
        .modalPopup
        {
            border: 3px solid Gray;
            background-color: #ffffdd;
            padding: 3px;
        }

        .modalPopup
        {
            background-color: #ffffdd;
            border-width: 3px;
            border-style: solid;
            border-color: Gray;
            padding: 3px;
            width: 250px;
        }

            .modalPopup p
            {
                padding: 5px;
            }

            .modalPopup p
            {
                padding: 5px;
            }

        p
        {
            margin-bottom: 10px;
            line-height: 1.6em;
        }

        .popup_Container
        {
            background-color: #fffeb2;
            border: 2px solid #000000;
            padding: 0px 0px 0px 0px;
        }

        .popup_Titlebar
        {
            background: url(../Images/titlebar_bg.jpg);
            height: 29px;
        }

        .ModalPopupBG
        {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .TitlebarLeft
        {
            float: left;
            padding-left: 5px;
            padding-top: 5px;
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: 12px;
            color: #FFFFFF;
        }

        .TitlebarRight
        {
            background: url(../Images/cross_icon_normal.png);
            background-position: right;
            background-repeat: no-repeat;
            height: 15px;
            width: 16px;
            float: right;
            cursor: pointer;
            margin-right: 5px;
            margin-top: 5px;
        }

        .auto-style1
        {
            width: 100px;
        }

        .auto-style2
        {
            width: 75px;
        }

        .auto-style4
        {
            width: 204px;
        }

        .auto-style6
        {
            height: 17px;
        }
        .auto-style7 {
            width: 86px;
        }
        .auto-style15
        {
            width: 32px;
        }
        .auto-style14
        {
            width: 34px;
        }
    </style>


</head>
<body style="height: 1086px">
    <form id="form1" runat="server">
        <div style="height: 555px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="popup_Container">
                        <div class="popup_Titlebar" id="PopupHeader">
                            <div class="TitlebarLeft">
                                Retencion
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td style="font-size: small; font-weight: bold;" class="auto-style1"># Reten.</td>
                                                        <td class="auto-style7" colspan="3">
                                                            <asp:Label ID="txtNumRetencion" runat="server"></asp:Label>
                                                        </td>
                                                        <td class="auto-style2" style="font-size: small; font-weight: bold;">Estado</td>
                                                        <td class="auto-style4">
                                                            <asp:Label ID="lblEstadoRetencion" runat="server" Style="font-size: large; font-weight: 700;
                                                                color: #0000CC"></asp:Label>
                                                        </td>
                                                        <td rowspan="6">
                                                            <asp:Panel ID="Panel1" runat="server" Height="142px" Width="100%">
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <div style="width: 100%; height: 116px; overflow: scroll;">
                                                                                <asp:GridView ID="grdRetencionBus" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                    ForeColor="#333333" GridLines="None" OnRowCommand="grdRetencionBus_RowCommand"
                                                                                    Style="font-size: small" Width="100%">
                                                                                    <AlternatingRowStyle BackColor="White" />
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
                                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">&nbsp;</td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="auto-style6">
                                                                            <asp:Button ID="cmdNuevoRet" runat="server" OnClick="cmdNuevoRet_Click"
                                                                                Text="Crear Retención" />
                                                                        </td>
                                                                        <td class="auto-style6">
                                                                            <asp:Button ID="cmdImprimirRet0" runat="server" OnClick="cmdImprimirRet0_Click"
                                                                                Text="Imprimir RetenciónTXT" />
                                                                        </td>
                                                                        <td style="text-align: right" class="auto-style6">
                                                                            <asp:Button ID="cmdImprimirRet" runat="server" OnClick="cmdImprimirRet_Click"
                                                                                Text="Imprimir Retención" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="font-size: small; font-weight: bold;" class="auto-style1">Comprobante
                                                        </td>
                                                        <td class="auto-style7" colspan="3">
                                                            <asp:Label ID="txtNumComprobante" runat="server"></asp:Label>
                                                        </td>
                                                        <td class="auto-style2" style="font-size: small; font-weight: bold;">Fecha</td>
                                                        <td class="auto-style4">
                                                            <asp:TextBox ID="txtFechaRet" runat="server"></asp:TextBox>
                                                            <asp:CalendarExtender
                                                                ID="txtFechaRet_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                                                                PopupButtonID="Image3" TargetControlID="txtFechaRet">
                                                            </asp:CalendarExtender>
                                                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="font-size: small; font-weight: bold;" class="auto-style1"># Reten. Doc:
                                                        </td>
                                                        <td class="auto-style15" >
                                                            <asp:TextBox ID="txtEstablecimiento" runat="server" AutoPostBack="True" BorderColor="#FFFF66" Font-Bold="True" Height="21px" MaxLength="3" OnTextChanged="txtEstablecimiento_TextChanged" Width="30px"></asp:TextBox>
                                                        </td>
                                                        <td class="auto-style14">
                                                            <asp:TextBox ID="txtPuntoEmision" runat="server" AutoPostBack="True" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" MaxLength="3" ToolTip="Punto de Emision" Width="32px"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 50px">
                                                            <asp:TextBox ID="txtSecuencial" runat="server" AutoPostBack="True" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" MaxLength="9" ToolTip="Secuencial" Width="98px"></asp:TextBox>
                                                        </td>
                                                        <td class="auto-style2" style="font-size: small; font-weight: bold;">Razon Social
                                                        </td>
                                                        <td class="auto-style4">
                                                            <asp:TextBox ID="txtRazonSocial" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="font-size: small; font-weight: bold;" class="auto-style1"># Autoz. Comp
                                                        </td>
                                                        <td class="auto-style7" colspan="3">
                                                            <asp:TextBox ID="txtNumAutComp" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" runat="server" Enabled="False" Width="182px"></asp:TextBox>
                                                        </td>
                                                        <td class="auto-style2" style="font-size: small; font-weight: bold;">Calle No.</td>
                                                        <td class="auto-style4">
                                                            <asp:TextBox ID="txtNumCalle" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="font-size: small; font-weight: bold;" class="auto-style1">#Autoz. Reten.
                                                        </td>
                                                        <td class="auto-style7" colspan="3">
                                                            <asp:TextBox ID="txtNumAutRet" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC" runat="server" Enabled="False" Width="182px"></asp:TextBox>
                                                        </td>
                                                        <td class="auto-style2" style="font-size: small; font-weight: bold;">Telefono: </td>
                                                        <td class="auto-style4">
                                                            <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="font-size: small; font-weight: bold;" class="auto-style1">Concepto</td>
                                                        <td class="auto-style7" colspan="3">
                                                            <asp:Label ID="lblMonedaRet" runat="server"></asp:Label>
                                                        </td>
                                                        <td class="auto-style2" style="font-size: small; font-weight: bold;">Num. Casa</td>
                                                        <td class="auto-style4">
                                                            <asp:TextBox ID="txtNumCasa" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Panel ID="pnlcrearRegistros" runat="server">
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td style="width: 300px">
                                                                            <asp:TextBox ID="txtConceptoRet" runat="server" Height="50px" TextMode="MultiLine"
                                                                                Width="100%"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <table style="width: 100%;">
                                                                                <tr>
                                                                                    <td style="font-size: small; font-weight: bold;">Identificación</td>
                                                                                    <td style="width: 150px;">
                                                                                        <asp:RadioButtonList ID="optIdentificacion" runat="server" RepeatDirection="Horizontal"
                                                                                            Style="font-size: small; font-weight: 700">
                                                                                            <asp:ListItem Selected="True" Value="0">RUC</asp:ListItem>
                                                                                            <asp:ListItem Value="1">CEDULA</asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </td>
                                                                                    <td style="width: 100px;">
                                                                                        <asp:TextBox ID="txtNumIdentificacion" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="width: 100px;">
                                                                                        <asp:Button ID="cmbRetElect" runat="server" OnClick="cmbRetElect_Click" OnClientClick="this.disabled = true" Text="Generar Ret. Elect." UseSubmitBehavior="false" Width="137px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Button ID="cmdGrabarRetencion" OnClientClick="this.disabled = true" UseSubmitBehavior="false"
                                                                                            runat="server" Text="Grabar Retención" Width="120px" OnClick="cmdGrabarRetencion_Click" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="font-size: small; font-weight: bold">Documento</td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtCodigoDocumento" runat="server" OnTextChanged="txtCodigoDocumento_TextChanged"
                                                                                            Width="50px" AutoPostBack="True"></asp:TextBox>
                                                                                        <asp:Label ID="lblMensajeDocumento" runat="server" Style="font-size: x-small; font-weight: 700"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="cmbDocumento" runat="server" OnSelectedIndexChanged="cmbDocumento_SelectedIndexChanged"
                                                                                            Width="200px" AutoPostBack="True">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtNumeroDocumento" runat="server" Width="100px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Button ID="cmdEliminarRetencion" runat="server" Text="Eiminar Retención" Width="120px"
                                                                                            OnClick="cmdEliminarRetencion_Click" />
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td style="font-size: small; font-weight: bold">Tipo</td>
                                                                        <td style="font-size: small; font-weight: bold">Clase</td>
                                                                        <td style="font-size: small; font-weight: bold">Descripcion</td>
                                                                        <td style="font-size: small; font-weight: bold">Base</td>
                                                                        <td style="font-size: small; font-weight: bold">Proc.</td>
                                                                        <td style="font-size: small; font-weight: bold">Valor</td>
                                                                        <td rowspan="3" style="font-size: small; font-weight: bold">
                                                                            <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar"
                                                                                Width="80px" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="cmbTipos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipos_SelectedIndexChanged"
                                                                                Width="80px">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCodigoClase" runat="server" OnTextChanged="txtCodigoClase_TextChanged"
                                                                                Width="50px"></asp:TextBox>
                                                                            <asp:Label ID="lblMensajeClaseRet" runat="server" Style="font-size: x-small; font-weight: 700"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="cmbClase" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbClase_SelectedIndexChanged"
                                                                                Width="350px">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtBaseRet" runat="server" OnTextChanged="txtBaseRet_TextChanged"
                                                                                Width="100px" AutoPostBack="True"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="txtProcRet" runat="server" Width="100px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="txtValorRet" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="6" style="font-size: x-large; text-align: center">
                                                                            <asp:Label ID="lblMensajeRet" runat="server" Style="font-weight: 700"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <div style="width: 100%; height: 100px; overflow: scroll;">
                                                                    <asp:GridView ID="grdDetalleRet" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                        ForeColor="#333333" GridLines="None" Style="font-size: small; font-weight: 700"
                                                                        Width="100%">
                                                                        <AlternatingRowStyle BackColor="White" />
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
                                                                        <EditRowStyle BackColor="#2461BF" />
                                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                        <RowStyle BackColor="#EFF3FB" />
                                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td>Pais<asp:TextBox ID="txtPais" runat="server"></asp:TextBox>
                                                                        </td>
                                                                        <td>Provincia<asp:TextBox ID="txtProvincia" runat="server"></asp:TextBox>
                                                                        </td>
                                                                        <td>Ciudad<asp:TextBox ID="txtCiudad" runat="server"></asp:TextBox>
                                                                        </td>
                                                                        <td>Canton<asp:TextBox ID="txtCanton" runat="server"></asp:TextBox>
                                                                        </td>
                                                                        <td>Total:</td>
                                                                        <td>
                                                                            <asp:Label ID="lblTotalRet" runat="server" Style="font-size: x-large; font-weight: 700"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="6">
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <label class="checkbox">
                                                                                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                                                                                            <strong>Impresora por defecto</strong>
                                                                                        </label>
                                                                                        <div id="loadPrinters">
                                                                                            <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..."
                                                                                                style="width: 122px" cssclass="botonesFormularios" />
                                                                                        </div>
                                                                                        <hr />
                                                                                        <asp:CheckBox ID="chkImpD" runat="server" Text="Impresión Directa" Checked="True"
                                                                                            Enabled="False" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <div id="installedPrinters" style="visibility: hidden">
                                                                                            <br />
                                                                                            <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                                                                            <select name="installedPrinterName" id="installedPrinterName"></select>
                                                                                        </div>
                                                                                        <br />
                                                                                        <br />
                                                                                        <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server"
                                                                                            onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());"
                                                                                            value="Imprime Bloque de texto..." visible="false" />
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlimpRetencion" runat="server">
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <iframe id="frameImprRete" runat="server"
                                                                    style="height: 400px; width: 900px;"></iframe>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>

</html>
