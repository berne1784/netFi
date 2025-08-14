<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ImpresionComprobantesRetencion.aspx.cs" Inherits="ImpresionComprobantesRetencion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
     <script language="javascript" type="text/javascript">
         document.onkeypress = KeyPressed;

         function ValidNum(e) {
             var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
             return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
         }


         function KeyPressed(e)
         { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

         function CheckOtherIsCheckedByGVID(spanChk) {

             var IsChecked = spanChk.checked;
             if (IsChecked) {
                 spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                 spanChk.parentElement.parentElement.style.color = 'white';
             }
             var CurrentRdbID = spanChk.id;
             var Chk = spanChk;
             Parent = document.getElementById("<%=grdImpComReten.ClientID%>");
             var items = Parent.getElementsByTagName('input');
             for (i = 0; i < items.length; i++) {
                 if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                     if (items[i].checked) {
                         items[i].checked = false;
                         items[i].parentElement.parentElement.style.backgroundColor = 'white'

                         items[i].parentElement.parentElement.style.color = 'black';
                     }
                 }
             }
         }

         function KeyPressed(e)
         { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

         function abrirImp(snumC, sProd, sMod) {
             window.returnValue = undefined;
             var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:700px;modal=yes"
             var WindowObject = window.showModalDialog("Impresiones/rptImprConcep.aspx?sNumC=" + snumC + "&sProd=" + sProd + "&sMod=" + sMod, window, WinSettings);
         }

         function ImpReporte(url) {
             window.returnValue = undefined;
             var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
             var WindowObject = window.open(url, window, WinSettings);
             //WindowObject.close();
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
         .auto-style40
         {
             width: 206px;
         }
     </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">

                        <asp:Label ID="Label1" runat="server" CssClass="etiquetaCabeceraFormulario" Text="IMPRESION COMPROBANTES DE RETENCION"></asp:Label>

                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlPrincipal" runat="server">
            <table width="100%">
                <tr>
                    <td>
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="300px">
                        <asp:GridView ID="grdImpComReten" runat="server" CssClass="mGrid" AutoGenerateColumns="False">
                            <Columns>     
                                
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Fecha Pago">
                                  <ItemTemplate>
                                   <asp:Label ID="lblFechaPagoPagoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_PAGO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="# Pago">
                                  <ItemTemplate>
                                   <asp:Label ID="lblNumeroPagoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NRO_PAGO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo Plazo">
                                  <ItemTemplate>
                                   <asp:Label ID="lblCodigoPlazoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PLAZO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Nombres Socios">
                                  <ItemTemplate>
                                   <asp:Label ID="lblNomSociosGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SOCIO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Capital">
                                  <ItemTemplate>
                                   <asp:Label ID="lblCapitalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CAPITAL")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Interes">
                                  <ItemTemplate>
                                   <asp:Label ID="lblInteresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INTERES_ACREDITADO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Retc. Imp. Renta">
                                  <ItemTemplate>
                                   <asp:Label ID="lblRectImpRentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RETENCION_IMP_RENTA")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="# Aut.">
                                  <ItemTemplate>
                                   <asp:TextBox ID="txtAUTGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NRO_AUTORIZACION_SRI")%> '></asp:TextBox>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="# Comprobante">
                                  <ItemTemplate>
                                   <asp:TextBox ID="txtNumComprobanteGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NRO_COMPROBANTE")%> '></asp:TextBox>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="ID" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblIDRUCGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MCLI_NUMERO_ID")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="DIRECCION" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblDireccionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIRECCION")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="TELEFONO" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblTelefonoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TELEFONO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="CONCETOCAB" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblConcepCabGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CONCEPTO_CAB")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="PERIODOFISCAL" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblPeriodoFiscalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODO_FISCAL")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="TIPO" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="CLASE" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblClaseGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CLASE")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="CONCEPTO_DET" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblConcepto_detalleGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CONCEPTO_DET")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="PORCENTAJE" Visible="false">
                                  <ItemTemplate>
                                   <asp:Label ID="lblPorcentajeGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PORCENTAJE")%> '></asp:Label>
                                  </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Selección">
                                    <ItemTemplate>                                                               
                                        <asp:RadioButton ID="rbSelecciona" runat="server" AutoPostBack="true"  OnCheckedChanged="rbSelecciona_CheckedChanged"
                                                                            onclick="javascript:CheckOtherIsCheckedByGVID(this);" />                                                                                                                                             
                                    </ItemTemplate>
                                    <ItemStyle Width="20px" />
                                </asp:TemplateField>

                        </Columns>
                        </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>

            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnImprimir" runat="server" Text="IMPRIMIR COMPROBANTE" CssClass="botonesGrandesFormularios" Height="40px" OnClick="btnImprimir_Click" />
                    </td>
                </tr>
                <tr>
                    <td>

                        <table>
                            <tr>
                                <td>
                                    <label class="checkbox">
                                    <input type="checkbox" id="useDefaultPrinter"/>
                                    <strong>Impresora por defecto</strong>
                                    </label>
                                    <div id="loadPrinters">
                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" />
                                    </div>
                                </td>
                                <td class="auto-style40">
                                    <div id="installedPrinters" style="visibility: hidden">
                                        <br />
                                        <label for="installedPrinterName">
                                        Seleccione una impresora instalada:</label>
                                        <select id="installedPrinterName" name="installedPrinterName">
                                        </select>
                                    </div>
                                    <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblCodPlazo" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNumComprobante" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNPago" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNumAut" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>

                        <asp:Label ID="lblPerioFisAnioFecPa" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNomSocioRS" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblDireccionSocion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCedRuc" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblConCabecera" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblTelefo" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblTip" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblClas" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblConDet" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblBas" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblRen" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblPorcen" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblValRete" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
            </asp:Panel>
             
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
