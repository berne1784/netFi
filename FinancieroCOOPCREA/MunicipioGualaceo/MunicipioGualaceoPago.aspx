<%@ Page Language="C#" Title="Pago dE Impuestos del GAD Municipal del Macas" EnableEventValidation="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MunicipioGualaceoPago.aspx.cs" Inherits="MunicipioGualaceo_MunicipioGualaceoPago" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="../jquery/jquery.min.js"></script>
    
    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNoCuentaDebito.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function AbrirGRD() {
            var input = document.getElementById('MainContent_TabContainer1_TabPanel1_claves');
            var divs = input.value.split(',');
            if (divs.length > 1) {
                divs.pop();
                divs.forEach(divname => {
                    var div = document.getElementById(divname);
                    var img = document.getElementById('img' + divname);
                    div.style.display = "inline";
                    img.src = "../Images/minus.gif";
                })
            }
        }

        function ObtenerFila(e) {
            var chk = e;
            var parent = chk.parentElement;
            var row = parent.parentElement;
            var claveCatastral = row.childNodes[4].childNodes[1].innerText
            var inputClave = document.getElementById('MainContent_TabContainer1_TabPanel1_deudaIDSel');

            inputClave.value = claveCatastral
        }

        function ObtenerFilaRD(e) {
            var chk = e;
            var parent = chk.parentElement;
            var row = parent.parentElement;
            var claveCatastral = row.childNodes[3].childNodes[1].innerText
            var inputClave = document.getElementById('MainContent_TabContainer1_TabPanel1_claveIDSel');

            inputClave.value = claveCatastral
        }

        function divexpandcollapse(divname) {
            var input = document.getElementById('MainContent_TabContainer1_TabPanel1_claves');

            var div = document.getElementById(divname);
            var img = document.getElementById('img' + divname);
            if (div.style.display == "none") {
                input.value += divname + ',';
                div.style.display = "inline";
                img.src = "../Images/minus.gif";
            } else {
                var val = input.value;
                input.value = val.replace(divname + ',', '');
                div.style.display = "none";
                img.src = "../Images/plus.gif";
            }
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
            var a1 = 0;
            var a2 = 0;

            if (document.getElementById('<%=txtValorRecibido.ClientID %>') != null) {
                document.getElementById('<%=txtValorRecibido.ClientID %>').value = document.getElementById('<%=TotalTotal.ClientID %>').value;
            }

            if (!isNaN(parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value))) {
                a1 = parseFloat(document.getElementById('<%=txtValorRecibido.ClientID %>').value);
            }
        }

        function botonok() {
            CalculoTotal()
        }

        function check(e) {
            tecla = (document.all) ? e.keyCode : e.which;
            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }
            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z0-9 ]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }

        function letras(e) {
            tecla = (document.all) ? e.keyCode : e.which;
            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }
            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z ]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }       

    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <script type="text/javascript">       
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRubros();
            setScrollPosPagos();
        }

        function saveScrollPostRubros() {
            try {
                document.getElementById("<%=scrollPosRubros.ClientID%>").value = document.getElementById("divRubros").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRubros() {
            try {
                document.getElementById("divRubros").scrollTop = document.getElementById("<%=scrollPosRubros.ClientID%>").value;
            }
            catch (ex1) { };
        }
        function saveScrollPosPagos() {
            try {
                document.getElementById("<%=scrollPosPagos.ClientID%>").value = document.getElementById("divScrollPagos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPagos() {
            try {
                document.getElementById("divScrollPagos").scrollTop = document.getElementById("<%=scrollPosPagos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>

    <input type="hidden" id="scrollPosRubros" name="scrollPosRubros" value="0" runat="server" />
    <input type="hidden" id="scrollPosPagos" name="scrollPosPagos" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Pago de Impuestos GAD Gualaceo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            
            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRAR PAGOS">
                    <ContentTemplate>

                        <div style="display: none">
                            <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>

                            <asp:Label ID="lblCodigoProductoTN" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoTransaccionTN" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoTN" runat="server"></asp:Label>
                            <asp:Label ID="lblCuentaDeposito" runat="server"></asp:Label>
                            <asp:Label ID="lblIdentificacionDeposito" runat="server"></asp:Label>

                            <asp:Label ID="lblCodigoTransaccionOT" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoOT" runat="server"></asp:Label> 
                            <asp:Label ID="lblCodigoProductoOT" runat="server"></asp:Label> 
                            
                            <asp:Label ID="lblCodigoTransaccionDT" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoDT" runat="server"></asp:Label> 
                            <asp:Label ID="lblCodigoProductoDT" runat="server"></asp:Label>

                            <asp:Label ID="lblCodigoTransaccionOTSI" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoConceptoOTSI" runat="server"></asp:Label>
                            +
                            <asp:Label ID="lblValorComisionAUX" runat="server"></asp:Label>
                            <asp:Label ID="lblValorComisionAUXValor" runat="server"></asp:Label>
                            <asp:Label ID="lblComisionCoop" runat="server"></asp:Label>
                        </div>

                        <div id="panelSocios" style="display: none;">
                            <iframe id="frameeditexpanse" frameborder="0" src="../BanRed/ListadoSocioPopup.aspx?tipo=0&producto=<%="1"%>&moneda=<%="1"%>&tipopersona=<%="1"%>"
                                style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;"></iframe>
                        </div>                         

                        <div class="col-10 flex flex-wrap">
                             <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Información del Contribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 20px">
                                    <div class="col-3" style="text-align: right; padding-right: 3%;">
                                        <asp:Label ID="Label4" runat="server" Text="Tipo Búsqueda:"></asp:Label>
                                         </div>
                                      <div class="col-7">
                                          <asp:DropDownList ID="ddlTipoImpuesto" runat="server" AutoPostBack="true" style="width: 70%;"  OnSelectedIndexChanged="ddlTipoImpuesto_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3" style="text-align: right; padding-right: 3%;">
                                        <asp:Label ID="lblbusqueda" runat="server" Text="Id:"></asp:Label>
                                    </div>
                                   <div class="col-7">
                                        <asp:TextBox ID="txtReferencia" CssClass="col-8" runat="server" style="width: 70%;"></asp:TextBox>
                                       <asp:TextBox ID="txtSeleccion" CssClass="col-8" runat="server" Visible="false"></asp:TextBox>
                                       <asp:TextBox ID="txtSeleccionTipo" CssClass="col-8" runat="server" Visible="false"></asp:TextBox>
                                    </div>                                   
                                </div>
                                <div class="col-6" style="margin: auto;padding-top: 20px;padding-bottom: 10px;">
                                    <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10 txt-small" OnClick="btnConsultar_Click"/>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 15px">
                                    <div class="col-10">
                                        <asp:Label ID="Label3" runat="server" Text="Contribuyente:"></asp:Label>
                                    </div>                                    
                                </div>

                                  <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px">
                                   <div class="col-10" style="padding-left: 20%;">
                                        <asp:Label ID="lblNombreContribuyente" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>
                                 
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 15px">
                                    <div class="col-10">
                                        <asp:Label ID="Label19" runat="server" Text="Identificación:"></asp:Label>
                                    </div>                                    
                                </div>

                                  <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px">
                                    <div class="col-10" style="padding-left: 20%;">
                                        <asp:Label ID="lblIdentificacionContribuyente" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none"> 
                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                        <div class="col-2">
                                            <asp:Label ID="Label13" runat="server" Text="IVA:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:DropDownList ID="ddlPorcentajeIVA" CssClass="col-4" Enabled="false" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                 <br />

                                 <div class="col-10 flex flex-wrap caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                        <asp:Label ID="Label8" runat="server" Text="Valores Totales" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                    </div>
                                

                                    <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 20px;text-align: center;padding: 0 20%;">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-10">
                                                    <asp:Label ID="Label9" runat="server" Text="Total Rubros"></asp:Label>
                                                     <br />
                                                    <asp:TextBox ID="txtTotalRubros" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                           <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                               <div class="col-10">
                                                   <asp:Label ID="Label25" runat="server" Text="Comisión"></asp:Label>
                                                   <br />
                                                    <asp:TextBox ID="txtValorComision" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                                </div>
                                           </div>

                                           <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                               <div class="col-10">
                                                    <asp:Label ID="Label26" runat="server" Text="Total a Pagar"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtTotalPagar" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                               </div>
                                          </div> 
                                     </div>
                                  </div>
                                 
                                 <input id="deudaIDSel" runat="server" value="" style="display:none"/>
                                 <input id="claveIDSel" runat="server" value="" style="display:none"/>
                             </div>

                             
                             <input id="claves" runat="server" value="" style="display:none"/>

                            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />

                              <div class="col-6 caja"> 
                                   <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                        <asp:Label ID="Label37" runat="server" Text="Modo de Pago" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 20px">
                                        <div class="col-5" style="text-align: right; padding-right: 5%;">
                                             <asp:RadioButton ID="chkEfectivo" runat="server" Text="Pago Efectivo" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkEfectivo_CheckedChanged"/>
                                        </div>
                                        <div class="col-5">
                                           <asp:RadioButton ID="chkDebito" runat="server" Text="Débito a la Cuenta" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkDebito_CheckedChanged"  />
                                        </div>
                                    </div>
                                </div>

                                 <div class="col-10 flex flex-wrap">
                                    <div class="col-10 caja" style="margin-top: 10px">
                                        <asp:TabContainer ID="TabPago" runat="server" ActiveTabIndex="2" Height="435px" Width="100%" CssClass="tabs col-10 flex-wrap">
                                            <asp:TabPanel ID="TabPagoEfectivo" runat="server" HeaderText="PAGO EFECTIVO">
                                                <ContentTemplate>                                                

                                                     <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                        <asp:Label ID="Label24" runat="server" Text="Datos del Beneficiario del Servicio" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                     </div>

                                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 20px">
                                                         <div class="col-5">
                                                            <asp:Label ID="Label10" runat="server" Text="Tipo Identificación:"></asp:Label>                                    
                                                            <asp:DropDownList ID="ddlTipoIdentificacion" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoIdentificacion_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </div>                                
                                                        <div class="col-5">
                                                            <asp:Label ID="lbltxtcedulaSocio" runat="server" Text="Cédula/RUC/Pasaporte:"></asp:Label>                                    
                                                            <asp:TextBox ID="txtcedulaSocioEfectivo" runat="server" AutoPostBack="True" OnTextChanged="txtcedulaSocio_TextChanged" onkeypress="return check(event)"
                                                                onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>    
                                                        </div>
                                                     </div>

                                                     <div class="col-10 flex flex-wrap">
                                                        <div class="col-5">
                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label12" runat="server" Text="Es Socio:"></asp:Label>
                                                                    <br />
                                                                    <asp:DropDownList ID="ddlSocioEfectivo" Enabled="false" CssClass="col-9" runat="server">
                                                                        <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label11" runat="server" Text="Código:"></asp:Label>
                                                                    <br />
                                                                    <asp:TextBox ID="txtCodigoSocioEfectivo" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-10" style="margin-top: 5px">
                                                                <asp:Label ID="Label14" runat="server" Text="Nombres:"></asp:Label>
                                                                <br />
                                                                <asp:TextBox ID="txtNombreSocioEfectivo" CssClass="col-9" Enabled="false" runat="server" onkeypress="return letras(event)"
                                                                                onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                                            </div>

                                                            <div class="col-10" style="margin-top: 5px">
                                                                <asp:Label ID="Label15" runat="server" Text="Apellidos:"></asp:Label>
                                                                <br />
                                                                <asp:TextBox ID="txtApellidosEfectivo" CssClass="col-9" Enabled="false" runat="server" onkeypress="return letras(event)"
                                                                onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-5">

                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label16" runat="server" Text="Teléfono:"></asp:Label>
                                                                    <br />
                                                                    <asp:TextBox ID="txtTelefonoEfectivo" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtTelefonoEfectivo"
                                                                        FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTelefonoEfectivo">
                                                                    </asp:FilteredTextBoxExtender>
                                                                </div>                                
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label18" runat="server" Text="Celular:"></asp:Label>
                                                                    <br />
                                                                    <asp:TextBox ID="txtCelularEfectivo" CssClass="col-9" MaxLength="10" Enabled="false" runat="server"></asp:TextBox>
                                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCelularEfectivo"
                                                                        FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCelularEfectivo">
                                                                    </asp:FilteredTextBoxExtender>
                                                                </div>
                                                            </div>

                                                            <div class="col-10" style="margin-top: 5px">
                                                                <asp:Label ID="Label17" runat="server" Text="E-mail:"></asp:Label>
                                                                <br />
                                                                <asp:TextBox ID="txtEmailEfectivo" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                                                            </div>

                                                            <div class="col-10" style="margin-top: 5px">                             
                                                                    <asp:Label ID="Label5" runat="server" Text="Dirección:"></asp:Label>
                                                                <br />
                                                                    <asp:TextBox ID="txtDireccionEfectivo" Enabled="false" CssClass="col-9" runat="server" onkeypress="return check(event)"
                                                                    onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                                            </div>
                                                        </div>                                    
                                                </div>

                                                     <div class="col-10 flex flex-wrap">
                                                        <div class="col-10" style="margin-top: 10px">
                                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                                <asp:Label ID="Label34" runat="server" Text="Persona que realiza la transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                            </div>

                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 15px">
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label32" runat="server" Text="Nombre:"></asp:Label>                                                       
                                                                    <asp:TextBox ID="txtNombrePerRealTRX" runat="server" onkeypress="return letras(event)" style="width: 85%;"
                                                                        onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                                                </div>
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label33" runat="server" Text="Cédula:"></asp:Label>
                                                                    <asp:TextBox ID="txtIDPersonaRealiTRX" runat="server"  onkeypress="return check(event)"
                                                                        onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                                                </div>
                                                            </div> 
                                                       </div>
                                                    </div> 
                                                    <br />

                                                   <div class="col-10 flex flex-wrap caja">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                        <asp:Label ID="Label36" runat="server" Text="Detalle de efectivo" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                   <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                               
                                                            <div class="col-2">
                                                               <asp:Label ID="Label27" runat="server" Text="Valor Recibido:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server"  style="width: 20%;"></asp:TextBox>
                                                                <asp:Button ID="LinkButton1"
                                                                    CssClass="botonesAbrePopUp"
                                                                    Text="..."
                                                                    runat="server"
                                                                    OnClientClick="document.getElementById('DivEfectivo').style.visibility = 'visible'" />
                                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1"
                                                                        runat="server"
                                                                        BackgroundCssClass="ModalPopupBG"
                                                                        CancelControlID="btnCancel"
                                                                        OkControlID="btnOkay"
                                                                        OnOkScript="botonok()"
                                                                        PopupControlID="pnlEfectivo1"
                                                                        TargetControlID="LinkButton1" Enabled="True" DynamicServicePath="">
                                                                    </asp:ModalPopupExtender>
                                                                    <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server"
                                                                        ControlToValidate="txtValorRecibido" ErrorMessage="Only Decimal Value"
                                                                        SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                                                            </div>                                                   
                                                
                                                  </div>
                                             </div>
					
					                            </ContentTemplate>
                                            </asp:TabPanel>

                                        <asp:TabPanel ID="TabPagoDebito" runat="server" HeaderText="PAGO DEBITO A LA CUENTA">
                                            <ContentTemplate>
                                            <div class="col-10 flex flex-wrap flex flex-align-items-center">
                                                <div class="col-8">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 7px">
                                                    <asp:Label ID="Label35" runat="server" Text="Datos de la cuenta a debitar" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                                </div>
					                        
                                                <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 25px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label6" runat="server" Text="Nro. Cuenta:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNoCuentaDebito" runat="server" OnBlur="CargarDatos()" TabIndex="6" CssClass="col-2"></asp:TextBox>
                                                        <asp:Label ID="lblCodigoSocioDebito" runat="server" style="Display: none"></asp:Label>
                                                        <asp:TextBox ID="txtNombreCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                                        <asp:Button ID="btnSocio" runat="server" Text="..." />
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                                            BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                            OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                            OnOkScript="NewExpanseOkay();" PopupControlID="panelSocios"
                                                            TargetControlID="btnSocio">
                                                        </asp:ModalPopupExtender>
                                                        <input id="Hidden1" type="hidden" />
                                                    </div>
                                                </div>
                                                <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label7" runat="server" Text="Nro. Libreta:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNorLibretaDebito" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                    </div>   
                                                </div>

                                                <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label39" runat="server" Text="Cédula:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                         <asp:TextBox ID="txtCedulaDebito" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label28" runat="server" Text="Cliente:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtClienteDebito" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                    </div>
                                                </div>
                                        
                                                <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">
                                                    <div class="col-2">
                                                    <asp:Label ID="Label38" runat="server" Text="E-mail:"></asp:Label>
                                                      </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtMailDebito" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                    </div>
                                                </div>

                                               <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">                                           
                                                    <div class="col-2">
                                                        <asp:Label ID="Label41" runat="server" Text="Celular:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCeluDebito" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                   </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">
                                            
                                                    <div class="col-2">
                                                        <asp:Label ID="Label29" runat="server" Text="Saldo Disponible:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtSaldoDisponible" runat="server" ReadOnly="True" CssClass="col-7 txt-align-right"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:Label ID="Label31" runat="server" Text="Saldo Total:"></asp:Label>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:TextBox ID="txtTotal" runat="server" ReadOnly="True" CssClass="col-7"></asp:TextBox>
                                                    </div>
                                                </div>
                                                </div>
                                                <div class="col-2">
                                                    <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 7px">                                                  
                                                        <asp:Label ID="Label30" runat="server" Text="Firma Socio:"></asp:Label>
                                                        <br />
                                                        <asp:Image ID="ImgFotoFirma" runat="server" Style="width: 70%" Visible="false"/>                                                    
                                                    </div>
                                                </div>
                                              </div>
					                        </ContentTemplate>
                                      </asp:TabPanel>
                                    </asp:TabContainer>                                        
                                  </div>
                                 </div>
                              </div>

                        </div>


                       <asp:Panel ID="Panel1" runat="server" Height="70px">
                                    <asp:GridView ID="grdSDTDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Id">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSecunciaGRDDATOS" Text='<%# Bind ("id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificacion">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre1GRDDATOS" Text='<%# Bind ("identificacion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Razon Social">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre2GRDDATOS" Text='<%# Bind ("razonsocial") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Ciudad" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre2GRDDATOS" Text='<%# Bind ("ciudad") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Direccion">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre2GRDDATOS" Text='<%# Bind ("direccion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Telefono" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombre2GRDDATOS" Text='<%# Bind ("telefono") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                     

                                            <asp:TemplateField HeaderText="TOTAL" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDDATOS" Font-Bold="true" Style="font-size: 15px !important" Text='<%# Bind ("total") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>

                      <div id="divRubros" onscroll="saveScrollPostRubros();" class="col-10" style=" overflow-y: scroll; height: 320px">
                                    <asp:GridView ID="grdSDTCABSERV" runat="server" AutoGenerateColumns="false" ShowFooter="true" Width="100%"
                                        OnRowDataBound="grdSDTCABSERV_RowDataBound" CssClass="table" Font-Bold="true" RowStyle-BackColor="#ffff99" 
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-Width="20px">
                                                <ItemTemplate>
                                                    <a href="JavaScript:divexpandcollapse('div<%# Eval("deudaId") %>');">
                                                        <img id="imgdiv<%# Eval("deudaId") %>" width="9px" border="0" src="../Images/plus.gif"
                                                            alt="" /></a>
                                                </ItemTemplate>
                                                <ItemStyle Width="20px" VerticalAlign="Middle"></ItemStyle>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaRC" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaRC_CheckedChanged" OnClick="ObtenerFila(this);"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                            <asp:TemplateField HeaderText="Deuda Id">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDeudaIdGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "deudaId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rubro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRubroIdPasarGRDCABSER" Font-Bold="false" Style="font-size: 15px !important" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rubro") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                            <asp:TemplateField HeaderText="Impuesto ID" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpuestoIdGRDCABSER" Font-Bold="true" Style="font-size: 15px !important" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "impuestoId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Emisión">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaEmisionGRDCABSER" Font-Bold="false" Style="font-size: 15px !important; width:100px" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "emision") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Referencia">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReferenciaPasarGRDCABSER" Font-Bold="false" Style="font-size: 15px !important" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "referencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dirección">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>  

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "valor") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descuento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescuentooGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "descuento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Multas" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMultasGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "multa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Mora">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMoraGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "mora") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Intereses">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIVAGRDCABSER" Font-Bold="true" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "iva") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TOTAL">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDCABSER" Font-Bold="true" Style="font-size: 15px !important" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "valorAPagar") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td colspan="100%" id ="column">
                                                            <div id="div<%# Eval("deudaId") %>" style="overflow: auto; display: none; position: relative; left: 15px; overflow: auto">
                                                                <asp:GridView ID="grdSDTDETSERV" runat="server" Width="95%" AutoGenerateColumns="false" DataKeyNames="clave"
                                                                    OnRowDataBound="grdSDTDETSERV_RowDataBound" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                                                    <Columns>

                                                                        <asp:TemplateField ItemStyle-Width="20px">
                                                                            <ItemTemplate>
                                                                                <a href="JavaScript:divexpandcollapse('div<%# Eval("deudaId") %>');">
                                                                                    <img id="imgdiv<%# Eval("deudaId") %>" width="9px" border="0" src="../Images/plus.gif"
                                                                                     alt="" /></a>
                                                                            </ItemTemplate>
                                                                            <ItemStyle Width="20px" VerticalAlign="Middle"></ItemStyle>
                                                                         </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="chkSeleccionaRD" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaRD_CheckedChanged" OnClick="ObtenerFilaRD(this);"/>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Clave">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblClaveGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "clave") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Direccion">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDenominacionGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "denominacion") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Descuento">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblIDescuentoGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "descuento") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Multa">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblMultasGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "multa") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Mora">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblMoraGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "mora") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="IVA">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblIvaGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "iva") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Valor">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblTotalGRDDETSERV" Font-Bold="true" Style="font-size: 15px !important" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "valorAPagar") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Deuda Id">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDeudaIdGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "deudaIdPrincipal") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Deuda Id" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDeudaIdDetalleGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "deudaId") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Impuesto ID" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblImpuestoIDGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "impuestoId") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                         <asp:TemplateField HeaderText="Impuesto" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblImpuestoNomIDGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "impuestoNom") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField> 
                                                                        
                                                                        <asp:TemplateField HeaderText="RubroID" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblRubroIdPasarGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rubroId") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Fecha" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblFechaGRDDETSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "fecha") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                       
                                                                        <asp:TemplateField>
                                                                            <ItemTemplate>
                                                                                <tr>
                                                                                    <td colspan="100%">
                                                                                        <div id="div<%# Eval("deudaId") %>" style="overflow: auto; display: none; position: relative; left: 15px; overflow: auto">
                                                                                            <asp:GridView ID="grdSDTTITSERV" runat="server" Width="95%" AutoGenerateColumns="false" DataKeyNames="concepto"
                                                                                                CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                                                                                <Columns>

                                                                                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:CheckBox ID="chkSeleccionaSD" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaSD_CheckedChanged"/>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="Fecha">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblFechaGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "concepto") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="Desc">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblIDescuentoGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "descuento") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="Multa">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblMultasGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "multa") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>                            

                                                                                                    <asp:TemplateField HeaderText="Mora">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblMoraGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "mora") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="IVA">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblIvaGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "iva") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="Valor">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblTotalGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "total") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="Valor A Pagar">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblValorApagarGRDTITSERV" Font-Bold="true" Style="font-size: 15px !important" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "valorAPagar") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                     <asp:TemplateField HeaderText="Clave" Visible="false" >
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblClaveGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "clave") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                    <asp:TemplateField HeaderText="Ordinal" Visible="false">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblOrdinalGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ordinal") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>                                                                                                    

                                                                                                    <asp:TemplateField HeaderText="DeudaId" Visible="false">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblDeudaIdGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "deudaId") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                     <asp:TemplateField HeaderText="Impuesto ID" Visible="false">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblImpuestoIDGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "impuestoId") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                     <asp:TemplateField HeaderText="Impuesto" Visible="false">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblImpuestoNomIDGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "impuestoNom") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                     <asp:TemplateField HeaderText="Direccion" Visible="false">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblDireccionGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "direccion") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    
                                                                                                    <asp:TemplateField HeaderText="Rubro Id" Visible="false">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblRubroIdPasarGRDTITSERV" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rubroId") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                       
                                                                                                </Columns>
                                                                                                 <HeaderStyle BackColor="#4D92C1" ForeColor="White" />
                                                                                            </asp:GridView>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                     <HeaderStyle BackColor="#4D92C1" ForeColor="White" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle BackColor="#0063A6" ForeColor="White" />
                                    </asp:GridView>
                                

                                      <asp:GridView ID="grdDetallePagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna registro..."
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Clave">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblClaveCatastralGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("referencia") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rubro">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionRubroGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descripcion") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descuento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescuentoGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descuento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Multa">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMultaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("multa") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Iva" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIvaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("iva") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="TOTAL">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("valor_adeudado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                                    </asp:GridView>
                              </div>   

                               <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                       <div class="col-3 caja">
                                            <asp:Button ID="btNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btNuevo_Click" />
                                        </div>

                                        <div class="col-3 caja">
                                            <asp:Button ID="btnGuardarPago" runat="server" Text="Guardar Pago" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false"
                                            CssClass="col-10 bg-high-blue" OnClick="btnGuardarPago_Click" style="padding: 5px 10px;"/> 
                                        </div>

                                        <div class="col-3 caja">
                                             <asp:Button ID="btnRegBilletes" runat="server" CssClass="col-10" Text="Reg billetes serie" OnClick="btnRegBilletes_Click" />
                                              <asp:Button ID="btnImprimir" runat="server" CssClass="col-10" Text="Imprimir" OnClick="btnImprimir_Click" /> 
                                        </div>
                                </div>
                                 
                               <div class="col-10 flex flex-wrap">
                                    <div class="col-5">
                                           <label class="checkbox">
                                              <input type="checkbox" id="useDefaultPrinter" checked="checked" /><strong>Impresora por defecto</strong>
                                           </label>
                                             <div id="loadPrinters">
                                                  <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />
                                             </div>
                                    </div>
                                    <div class="col-5">
                                         <div id="installedPrinters" style="visibility: hidden">
                                               <br />
                                               <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                               <select name="installedPrinterName" id="installedPrinterName"></select>
                                         </div>
                                    </div>
                              </div>

                             <div style="display: none">
                                <asp:Label ID="lblCantidadBilletes" runat="server"></asp:Label>
                                <asp:Label ID="lblCantidadBilletes50" runat="server"></asp:Label>
                                 <asp:Label ID="lblCodigoTRXComisionOT" runat="server"></asp:Label>
                            </div>     
                      

                        <div class="col-10 flex flex-wrap">
                            <div style="display: none">
                            <asp:GridView ID="grdDetRubros" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Id Rubro">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdRubroGRDRUBRO" runat="server" ReadOnly="true" Text='<%# Eval("Id") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescRubroGRDRUBRO" runat="server" ReadOnly="true" Text='<%# Eval("Descripcion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>                                 

                                </Columns>
                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                            </asp:GridView>
                            </div>
                        </div> 
                    </ContentTemplate>
                </asp:TabPanel>                              

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="PAGOS REALIZADOS">
                    <ContentTemplate>
                        <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdRegistroPagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna transacción..."
                                OnRowCommand="grdRegistroPagos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Secuencia Pago">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaPagoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("SECUENCIA_PAGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cédula/RUC">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedulaRucGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("ID_CONTRIBUYENTE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Contribuyente">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreContribuyenteGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE_CONTRIBUYENTE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Rubros">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalRubrosGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("TOTAL_RUBROS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Comisión">
                                        <ItemTemplate>
                                            <asp:Label ID="lblComisionGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("COMISION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Pagado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPagadoGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("TOTAL_PAGAR") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Código Movi. Transa.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMovimientoTNGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Movi. Comisión">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMovimientoOTGRDREGPAG" runat="server" ReadOnly="true" Text='<%# Eval("CODIGO_MOVIMIENTO_OT") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="verPago" Text="Ver Pago">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

            </asp:TabContainer>

            <asp:Panel ID="pnlEfectivo1" CssClass="modal" runat="server">
                <div id="DivEfectivo" class="modal-container col-5">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2>DESGLOSE DE EFECTIVO</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10">
                                <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                            </div>

                            <div class="col-10">
                                <asp:GridView ID="grdBilletes"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table col-10"
                                    GridLines="None"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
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
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-just-center" style="margin-top: 15px;">
                                <asp:TextBox ID="TotalTotal" runat="server" CssClass="EstiloCajaTextos" Enabled="False"></asp:TextBox>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" Style="margin-right: 5px;" class="botonesFormularios" OnClick="btnAceptar_Click" />
                                <input id="btnOkay" value="Aceptar" style="display: none" type="button" class="botonesFormularios" />
                                <input id="btnCancel" value="Cancelar" type="button" class="botonesFormularios" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <div id="divSerie" class="modal">
                <div id="Div1Serie" class="modal-container col-7">
                    <div class="modal-header" id="Div3Serie">
                        <div class="TitlebarLeft">
                            <h2>Ingreso de Serie de Billetes</h2>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10">
                            <asp:Label ID="lblMensajeDesglose" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <asp:Label ID="Label20" runat="server" Text="Nro.Billetes $ 100: "></asp:Label>

                                    <asp:TextBox ID="txtNumeroBilletes100" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes100_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes100_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes100" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <div>
                                        <asp:Label ID="Label21" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel2" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                            <asp:GridView ID="grdSeries" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries_RowCommand">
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
                                                            <asp:TextBox ID="txtSerieGRDSERIES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%>'></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="eliminar100" Text="X" ItemStyle-Width="100px">
                                                        <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <asp:Label ID="Label22" runat="server" Text="Nro.Billetes $ 50: "></asp:Label>
                                    <asp:TextBox ID="txtNumeroBilletes50" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtNumeroBilletes50_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtNumeroBilletes50_FilteredTextBoxExtender"
                                        runat="server"
                                        TargetControlID="txtNumeroBilletes50" FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>

                                    <div>
                                        <asp:Label ID="Label23" runat="server" Text="Total : "></asp:Label>
                                        <asp:Label ID="lblValorDesgloseSeries50" Visible="true" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                    </div>
                                    <div>
                                        <asp:Button ID="btnGenerarFilas" runat="server" Text="Generar" CssClass="botonesFormularios" OnClick="btnGenerarFilas_Click" Visible="False" />
                                    </div>

                                    <div class="col-10">
                                        <asp:Panel ID="Panel5" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                            <asp:GridView ID="grdSeries50" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" EmptyDataText="No hay registros..." OnRowCommand="grdSeries50_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_desglose")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Denominación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDenominacionGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "denominacion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Serie">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtSerieGRDSERIES50" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "serie_billete")%> '></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="eliminar50" Text="X" ItemStyle-Width="100px">
                                                        <ItemStyle Width="30px" CssClass="color-desire txt-medium" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center">
                                <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                                <asp:Button ID="btnSalir" runat="server" Text="Aceptar" OnClick="btnSalir_Click" CssClass="auto-style41" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlSerie"
                PopupControlID="divSerie" runat="server">
            </asp:ModalPopupExtender>            

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>