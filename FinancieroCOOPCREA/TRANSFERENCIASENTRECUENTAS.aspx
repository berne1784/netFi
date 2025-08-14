<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TRANSFERENCIASENTRECUENTAS.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="UserControls/OKMessageBox.ascx" tagname="OKMessageBox" tagprefix="uc1" %>
<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
   
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function cancel1() {
            window.parent.document.getElementById('btnOkpnlBuscar').click();
        }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNoCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtNoCuenta.ClientID %>').value = "";
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function CargarDatos1() {
            __doPostBack("<%= Button2.UniqueID %>", "");
        }
        function NewExpanseOkay1() {
            document.getElementById('<%=txtNoCuenta0.ClientID %>').value = window.parent.document.getElementById('Hidden2').value;
            __doPostBack("<%= Button2.UniqueID %>", "");
        }
        function Cancelar1() {
            document.getElementById('<%=txtNoCuenta0.ClientID %>').value = "";
            __doPostBack("<%= Button2.UniqueID %>", "");
        }
        function Carcular() {
            __doPostBack("<%= Button3.UniqueID %>", "");
        }

        ////////////IMPRESIONES NEO

        ////////////IMPRESIONES NEO

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess(){
            <%-- Display client installed printers --%>
            if(arguments[0].length > 0){
                var p=arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                alert(options);

                $('#installedPrinters').css('visibility','visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();                                                        
            }else{
                alert("No printers are installed in your system.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No printers are installed in your system.");
        }
        
    </script>
    <style type="text/css">
        .auto-style01 {
            width: 66px;
        }
        .auto-style40 {
            width: 245px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div style="display:none">
                <asp:Label ID="lblSecuenciaLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblTieneLicitud" runat="server"></asp:Label>
            </div>
            <table style="width:100%;">
                <tr>
                    <td>
                        <table style="width:100%;">
                            <tr>
                                <td class="etiquetaFormulario">
                                    Nro. Transferencia:</td>
                                <td>
                                    <asp:TextBox ID="txtCodigo" runat="server" ReadOnly="True" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                                </td>
                                <td class="etiquetaFormulario">
                                    FECHA:</td>
                                <td>
                                    <asp:TextBox ID="txtFecha" runat="server" ReadOnly="True" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="width:100%;">
                            <tr>
                                <td class="style23">


                                    <fieldset style="width:550px">
                                    
                                        <legend class="etiquetaCabeceraFormulario">DATOS ORIGEN</legend>

                                    <asp:Panel ID="Panel2" runat="server">
                                        <table>
                                           
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Moneda:</td>
                                                <td class="style28">
                                                    <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="30px"
                                                        ontextchanged="txtMoneda_TextChanged" TabIndex="1"></asp:TextBox>
                                               
                                                    <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        onselectedindexchanged="cmbMoneda_SelectedIndexChanged" 
                                                        Width="90px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                
                                                
                                                    <asp:Label ID="lblMenMoneda" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Tipo Producto:</td>
                                                <td class="style28">
                                                    <asp:TextBox ID="txtTipoPersona" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="30px"
                                                        ontextchanged="txtTipoPersona_TextChanged" TabIndex="2"></asp:TextBox>
                                              
                                                    <asp:DropDownList ID="cmbTipoPersona" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        onselectedindexchanged="cmbTipoPersona_SelectedIndexChanged" 
                                                        Width="90px">
                                                    </asp:DropDownList>
                                                  </td>
                                                  <td>

                                                    <asp:Label ID="lblTipoPersona" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Producto:</td>
                                                <td class="style28">
                                                    <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="30px"
                                                        ontextchanged="txtProducto_TextChanged" TabIndex="3"></asp:TextBox>
                                               
                                                    <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        onselectedindexchanged="cmbProducto_SelectedIndexChanged" 
                                                        Width="205px">
                                                    </asp:DropDownList>
                                                 </td>
                                                <td>
                                                    <asp:Label ID="lblProducto" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Código Trx:</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoTRX" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="30px"
                                                        ontextchanged="txtCodigoTRX_TextChanged" TabIndex="4"></asp:TextBox>
                                                
                                                    <asp:DropDownList ID="cmbCodigoTRX" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        onselectedindexchanged="cmbCodigoTRX_SelectedIndexChanged" 
                                                        Width="205px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCodigoTRX" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="etiquetaFormulario">
                                                    Concepto:</td>
                                                <td class="style28">
                                                    <asp:TextBox ID="txtConceptoTRX" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="30px"
                                                        ontextchanged="txtConceptoTRX_TextChanged" TabIndex="5"></asp:TextBox>
                                               
                                                    <asp:DropDownList ID="cmbConceptoTRX" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        onselectedindexchanged="cmbConceptoTRX_SelectedIndexChanged" 
                                                        Width="205px">
                                                    </asp:DropDownList>
                                                 </td>
                                                <td>
                                                    <asp:Label ID="lblConceptoTRX" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Nro. Cuenta:</td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtNoCuenta" runat="server" OnBlur="CargarDatos()" TabIndex="6" CssClass="configuracionControles" Width="30px"></asp:TextBox>
                                                
                                                    <asp:TextBox ID="txtNombreCuenta" runat="server" Width="200px" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                    <asp:LinkButton ID="lnkSocio" runat="server">......</asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" 
                                                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true" 
                                                        OkControlID="btnOkay" OnCancelScript="Cancelar();" 
                                                        OnOkScript="NewExpanseOkay();" PopupControlID="panelSocios" 
                                                        TargetControlID="lnkSocio">
                                                    </asp:ModalPopupExtender>
                                                    <input id="Hidden1" type="hidden" />
                                                     <asp:Label ID="lblauxLicitud" Visible="false" runat="server" Text="Label"></asp:Label>
                                                    <asp:Label ID="lblCodigoSocio" Visible="false" runat="server" Text="Label"></asp:Label>
                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <table style="width:100%;">
                                                        <tr>
                                                            <td  class="etiquetaFormulario">
                                                                Nro. Libreta:</td>
                                                            <td class="style12">
                                                                <asp:TextBox ID="txtNorLibreta" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                            <td  class="auto-style01">
                                                                Secuencia:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtSecuencial" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Cliente:</td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtCliente" runat="server" Width="98%" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style16" colspan="3">
                                                    <table style="width:100%;">
                                                        <tr>
                                                            <td  class="etiquetaFormulario">
                                                                Saldo Disponible:</td>
                                                            <td class="style18">
                                                                <asp:TextBox ID="txtSaldoDisponible" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                            <td  class="auto-style01">
                                                                Cédula:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Saldo Total:</td>
                                                <td class="style28">
                                                    <asp:TextBox ID="txtTotal" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                </td>
                                                <td>
                                                    &nbsp;</td>
                                            </tr>
                                        </table>
                                    </asp:Panel>

                                     </fieldset>








                                </td>
                                <td>
                                    <asp:Panel ID="Panel3" runat="server">

                                        <fieldset style="width:550px">
                                            <legend class="etiquetaCabeceraFormulario">DATOS DESTINO</legend>
                                        
                                       

                                        <table >
                                          
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Moneda:</td>
                                                <td class="auto-style40">
                                                    <asp:TextBox ID="txtMoneda0" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        ontextchanged="txtMoneda0_TextChanged" TabIndex="10" Width="30px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbMoneda0" runat="server" AutoPostBack="True" CssClass="configuracionControles" onselectedindexchanged="cmbMoneda0_SelectedIndexChanged" Width="90px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblMenMoneda0" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Tipo Producto:</td>
                                                <td class="auto-style40">
                                                    <asp:TextBox ID="txtTipoPersona0" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        ontextchanged="txtTipoPersona0_TextChanged" TabIndex="11" Width="30px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbTipoPersona0" runat="server" AutoPostBack="True" CssClass="configuracionControles" onselectedindexchanged="cmbTipoPersona0_SelectedIndexChanged" Width="90px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblTipoPersona0" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Producto:</td>
                                                <td class="auto-style40">
                                                    <asp:TextBox ID="txtProducto0" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        ontextchanged="txtProducto0_TextChanged" TabIndex="12" Width="30px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbProducto0" runat="server" AutoPostBack="True" CssClass="configuracionControles" onselectedindexchanged="cmbProducto0_SelectedIndexChanged" Width="205px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblProducto0" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Código Trx:</td>
                                                <td class="auto-style40">
                                                    <asp:TextBox ID="txtCodigoTRX0" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        ontextchanged="txtCodigoTRX0_TextChanged" TabIndex="13" Width="30px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbCodigoTRX0" runat="server" AutoPostBack="True" CssClass="configuracionControles" onselectedindexchanged="cmbCodigoTRX0_SelectedIndexChanged" Width="205px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCodigoTRX0" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Concepto:</td>
                                                <td class="auto-style40">
                                                    <asp:TextBox ID="txtConceptoTRX0" runat="server" AutoPostBack="True" CssClass="configuracionControles"
                                                        ontextchanged="txtConceptoTRX0_TextChanged" TabIndex="14" Width="30px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbConceptoTRX0" runat="server" AutoPostBack="True" CssClass="configuracionControles" onselectedindexchanged="cmbConceptoTRX0_SelectedIndexChanged" Width="205px">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblConceptoTRX0" runat="server" ForeColor="#FF6600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Nro. Cuenta:</td>
                                                <td>
                                                    <asp:TextBox ID="txtNoCuenta0" runat="server" OnBlur="CargarDatos1()" CssClass="configuracionControles"
                                                        TabIndex="15" Width="30px"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreCuenta0" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="200px"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="LinkButton1" runat="server">......</asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" 
                                                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true" 
                                                        OkControlID="btnOkay1" OnCancelScript="Cancelar1();" 
                                                        OnOkScript="NewExpanseOkay1();" PopupControlID="panelSocios1" 
                                                        TargetControlID="LinkButton1">
                                                    </asp:ModalPopupExtender>
                                                    <input id="Hidden2" type="hidden" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <table style="width:100%;">
                                                        <tr>
                                                            <td  class="etiquetaFormulario">
                                                                Nro. Libreta:</td>
                                                            <td class="style12">
                                                                <asp:TextBox ID="txtNorLibreta0" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                            <td  class="auto-style01">
                                                                Secuencia:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtSecuencial0" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Cliente:</td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtCliente0" runat="server" Width="98%" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style22" colspan="3">
                                                    <table style="width:100%;">
                                                        <tr>
                                                            <td  class="etiquetaFormulario"">
                                                                Saldo Disponible:</td>
                                                            <td class="style18">
                                                                <asp:TextBox ID="txtSaldoDisponible0" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                            <td  class="auto-style01">
                                                                Cédula:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCedula0" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td  class="etiquetaFormulario">
                                                    Saldo Total:</td>
                                                <td class="auto-style40">
                                                    <asp:TextBox ID="txtTotal0" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCodSocio" runat="server" Visible="False"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                         </fieldset>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel1" runat="server">
                            <table style="width:100%;">
                                <tr>
                                    <td>

                                        <fieldset style="width:550px">
                                            <legend class="etiquetaCabeceraFormulario">VALOR DE TRANSFERENCIA</legend>
                                        
                                        

                                        <table>
                                           
                                            <tr>
                                                <td class="etiquetaFormulario">
                                                    Nor. Comprobante</td>
                                                <td>
                                                    <asp:TextBox ID="txtNorComrobante" runat="server" Width="300px" CssClass="configuracionControles"
                                                        TabIndex="7"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="etiquetaFormulario">
                                                    Valor a Transferir:</td>
                                                <td>
                                                    <asp:TextBox ID="txtValorTransferir" runat="server" OnBlur="Carcular()" Width="300px" TabIndex="8" CssClass="configuracionControles"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtValorTransferir_FilteredTextBoxExtender" TargetControlID="txtValorTransferir" 
                                                        FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                    </asp:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="etiquetaFormulario">
                                                    Observacion:</td>
                                                <td>
                                                    <asp:TextBox ID="txtObservacion" runat="server" Width="300px" TabIndex="9" CssClass="configuracionControles"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="font-size: x-large">
                                                    Total:
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTotalTransferir" runat="server" ReadOnly="True" CssClass="configuracionControles"
                                                        style="font-size: x-large" Width="300px" ></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>

                                        </fieldset>
                                    </td>
                                    <td>
                                        <table style="width:100%;">
                                            <tr>
                                                <td align="center">
                                                    <asp:Button ID="cmdTransferir" runat="server" Text="TRANSFERIR" Width="150px" CssClass="botonesFormularios"
                                                        TabIndex="16" onclick="cmdTransferir_Click" OnClientClick="this.disabled = true" UseSubmitBehavior="false"/>
                                                    <asp:Button ID="cmdNuevo" runat="server" onclick="cmdNuevo_Click" style="Display: none" Text="NUEVO" CssClass="botonesFormularios"
                                                        Width="150px" />
                                                </td>
                                           
                                                <td align="center">
                                                    <asp:Button ID="cmdBuscar" runat="server" Text="BUSCAR" Width="150px" CssClass="botonesFormularios"
                                                        onclick="cmdBuscar_Click" />
                                                    <asp:LinkButton ID="LinkButton4" style="Display: none" runat="server">......</asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton4"
                                                        BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar" 
                                                        PopupControlID="pnlCargaBusqueda" runat="server">
                                                    </asp:ModalPopupExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <asp:Button ID="cmdImprimir" runat="server" Text="IMPRIMIR" Width="150px" CssClass="botonesFormularios" OnClick="cmdImprimir_Click"/>
                                                </td>
                                           
                                                <td align="center">
                                                    <asp:Button ID="cmdImprimirLibreta" runat="server" Text="IMPRIMIR LIBRETA" CssClass="botonesFormularios"
                                                        Width="150px" onclick="cmdImprimirLibreta_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">

                                                    <asp:Button ID="btnImpPDF" runat="server" Text="IMPRIMIR PDF" CssClass="botonesFormularios" OnClick="btnImpPDF_Click" Width="150px" />

                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td align="center">

                                                    <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" CssClass="botonesFormularios" OnClick="btnNuevo_Click" Width="150px" />

                                                </td>
                                            </tr>
                                        </table>

                                        <table style="width:100%;">
                              

                                <tr>
                                    
                                     <td>
                                                   
                                        <label class="checkbox">
                                            <input type="checkbox" id="useDefaultPrinter" checked="checked" /> <strong>Impresora por defecto</strong>
                                        </label>
                                        <div id="loadPrinters">
                                                                            
                                        <input type="button" onclick="javascript:jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px"  CssClass="botonesFormularios"/>
                    
                                        <br />
                                         </div>

                                     </td>      
                                    <td>         
                                        <div id="installedPrinters" style="visibility:hidden">
                                        <br />
                                        <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                        <select name="installedPrinterName" id="installedPrinterName"></select>
                                        </div>

                                        <br /><br />
                                        <input id="Button4" type="button" style="font-size:1px; width: 1px;" runat="server" value="Imprime Bloque de texto..." visible="false"/>
                                                
                                            
                                    </td>                        
                                </tr>
                            
                            </table>


                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="panelSocios" style="display: none;">
                    <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=<%= txtTipoPersona.Text %>"
                         scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="panelSocios1" style="display: none;">
                    <iframe id="Iframe1" frameborder="0" src="ListadoSocioPopupAux.aspx?tipo=0&producto=<%= txtProducto0.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=<%= txtTipoPersona.Text %>"
                         scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" onclick="Button1_Click" 
                style="display: none" />
            <asp:Button ID="Button2" runat="server" Text="Button" onclick="Button2_Click" 
                style="display: none" />

            <asp:Button ID="Button3" runat="server" Text="Button" onclick="Button3_Click" 
                style="display: none" />

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-5">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Busqueda de Cession</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                        </div>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel4" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdBusqueda"
                                runat="server"
                                Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                AutoGenerateColumns="False"
                                GridLines="None"
                                CssClass="table"
                                OnRowCommand="grdBusqueda_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" Visible="false" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumtransfer" Text='<%# Eval("numero_transfer") %>' Visible="false" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="numero_transfer" HeaderText="Num. Trans." ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="fecha" HeaderText="Fecha" ItemStyle-HorizontalAlign="Center" />
                                    
                                    <asp:TemplateField HeaderText="Valor" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRD" Text='<%# Eval("valor_transf") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Codigo" Visible="false" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodMonedaOGRD" Text='<%# Eval("codigo_moneda_o") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoTipoClioGRD" Text='<%# Eval("codigo_tipo_cli_o") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoProdOGRD" Text='<%# Eval("codigo_producto_o") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoTransaOGRD" Text='<%# Eval("codigo_transaccion_o") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoConceptoOGRD" Text='<%# Eval("codigo_concepto_o") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtSecuenciaOGRD" Text='<%# Eval("secuencia_ori") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoMonedaDGRD" Text='<%# Eval("codigo_moneda_d") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoTipoCliDGRD" Text='<%# Eval("codigo_tipo_cli_d") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoProdDGRD" Text='<%# Eval("codigo_producto_d") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoTransaDGRD" Text='<%# Eval("codigo_transaccion_d") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoConceptoDGRD" Text='<%# Eval("codigo_concepto_d") %>' Visible="false" runat="server"></asp:TextBox>
                                            <%--<asp:TextBox ID="txtSecuenciaDestDGRD" Text='<%# Eval("secuencia_dest") %>' Visible="false" runat="server"></asp:TextBox>--%>
                                            <asp:TextBox ID="txtCodigoMoviDGRD" Text='<%# Eval("codigo_movimiento_d") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtNumComprobanteDGRD" Text='<%# Eval("num_comprobante") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtObservacionesGRD" Text='<%# Eval("observaciones") %>' Visible="false" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtTotalTransaGRD" Text='<%# Eval("total_transaccion") %>' Visible="false" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center" />


                                </Columns>
                            </asp:GridView>
                        </asp:Panel>

                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <input id="btnOkpnlBuscar" class="col-10 bg-high-blue" value="Cancelar" type="button" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />


            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="Cancelar1();"  OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImpPDF"/>
        </Triggers>
    </asp:UpdatePanel>
    </asp:Content>

