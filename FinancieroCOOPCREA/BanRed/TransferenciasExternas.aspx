<%@ Page Language="C#" Title="Transferencia Externa Pago Directo" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TransferenciasExternas.aspx.cs" Inherits="BanRed_TransferenciasExternas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%><%--<script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>--%>

    <script src="../jquery/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNoCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            /* document.getElementById('<=txtNoCuenta.ClientID %>').value = "";
             __doPostBack("<= Button1.UniqueID %>", "");*/
        }
        function Carcular() {
            __doPostBack("<%= Button3.UniqueID %>", "");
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
        function decimal(e) {
            tecla = (document.all) ? e.keyCode : e.which;
            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }
            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[0-9.]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }
        function letrasNumeros(e) {
            tecla = (document.all) ? e.keyCode : e.which;
            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }
            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z0-9]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }
        
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
      <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
             <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
             <uc1:OKMessageBox ID="OKMessageBox4" runat="server" />
             <uc1:OKMessageBox ID="OKMessageBoxLCIMP" runat="server" />

             <div style="display:none">
                <asp:Label ID="lblLicitud" runat="server"></asp:Label>
                <asp:Label ID="lblSecuenciaLicitud" runat="server"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Trasferencia Externa (Pago Directo)" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 flex flex-wrap">
                    <div class="col-2">
                        <asp:Label ID="Label1Nro" runat="server" Text="Nro. Transferencia:"></asp:Label>
                    </div>
                    <div class="col-8">
                        <asp:TextBox ID="txtCodigo" runat="server" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                    </div>
                </div>
                <div class="col-5 flex flex-wrap flex-just-end">
                    <div class="col-2">
                        <asp:Label ID="Label2Fec" runat="server" Text="FECHA:"></asp:Label>
                    </div>
                    <div class="col-3">
                        <asp:TextBox ID="txtFecha" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="DATOS ORIGEN" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <asp:Panel ID="Panel2" runat="server">
                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1mon" runat="server" Text="Moneda:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtMoneda_TextChanged" TabIndex="1"></asp:TextBox>
                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Label ID="lblMenMoneda" runat="server" ForeColor="#FF6600"></asp:Label>
                            </div>
                        </div>--%>

                       <%-- <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Tipo Persona:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTipoPersona" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtTipoPersona_TextChanged" TabIndex="2"></asp:TextBox>
                                <asp:DropDownList ID="cmbTipoPersona" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="cmbTipoPersona_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Label ID="lblTipoPersona" runat="server" ForeColor="#FF6600"></asp:Label>
                            </div>
                        </div>--%>

                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Producto:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" CssClass="col-2" TabIndex="3" OnTextChanged="txtProducto_TextChanged"></asp:TextBox>
                                <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Label ID="lblProducto" runat="server" ForeColor="#FF6600"></asp:Label>
                            </div>
                        </div>--%>

                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Código Trx:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoTRX" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtCodigoTRX_TextChanged" TabIndex="4"></asp:TextBox>
                                <asp:DropDownList ID="cmbCodigoTRX" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="cmbCodigoTRX_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Label ID="lblCodigoTRX" runat="server" ForeColor="#FF6600"></asp:Label>
                            </div>
                        </div>--%>

                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Concepto:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtConceptoTRX" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtConceptoTRX_TextChanged" TabIndex="5"></asp:TextBox>
                                <asp:DropDownList ID="cmbConceptoTRX" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="cmbConceptoTRX_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Label ID="lblConceptoTRX" runat="server" ForeColor="#FF6600"></asp:Label>
                            </div>
                        </div>--%>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label9" runat="server" Text="Nro. Cuenta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNoCuenta" runat="server" OnBlur="CargarDatos()" TabIndex="6" CssClass="col-2"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtNoCuenta"
                                 FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNoCuenta">
                                </asp:FilteredTextBoxExtender>
                                <asp:Label ID="lblCodigoSocio" runat="server" style="Display: none"></asp:Label>
                                <asp:TextBox ID="txtNombreCuenta" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                                <asp:Button ID="btnSocio" runat="server" Text="..." />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="panelSocios"
                                    TargetControlID="btnSocio">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Nro. Libreta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNorLibreta" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            </div>
                            <div style="display: none">
                                <asp:Label ID="Label1" runat="server" Text="Secuencia : " Visible="False"></asp:Label>
                                <asp:TextBox ID="txtSecuencial" runat="server" ReadOnly="True" CssClass="configuracionControles" Visible="False"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label11" runat="server" Text="Cliente:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCliente" runat="server" ReadOnly="True" CssClass="col-5"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label12" runat="server" Text="Saldo Disponible:"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:TextBox ID="txtSaldoDisponible" runat="server" ReadOnly="True" CssClass="col-9 txt-align-right"></asp:TextBox>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label13" runat="server" Text="Cédula:"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label14" runat="server" Text="Saldo Total:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTotal" runat="server" ReadOnly="True" CssClass="col-2 txt-align-right"></asp:TextBox>
                            </div>
                        </div>

                         <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Telefono:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-4" onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtTelefono"
                                 FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTelefono">
                                </asp:FilteredTextBoxExtender>

                                <asp:TextBox ID="txtMail" runat="server" CssClass="col-4" Visible="false"></asp:TextBox>
                            </div>
                        </div>

                    </asp:Panel>
                </div>
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label15" runat="server" Text="DATOS DESTINO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <asp:Panel ID="Panel3" runat="server">
                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label16" runat="server" Text="Origen Orden Pago:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodOriOrdenPago" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="ddlOriOrdenPago" runat="server" CssClass="col-5" AutoPostBack="True" OnSelectedIndexChanged="ddlOriOrdenPago_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>--%>

                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label17" runat="server" Text="Concepto Orden Pago:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodConcepOrdenPago" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="ddlConcepOrdenPago" runat="server" CssClass="col-5" AutoPostBack="True" OnSelectedIndexChanged="ddlConcepOrdenPago_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>--%>

                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label18" runat="server" Text="Tipo Inst. Finan:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodTipInsFinan" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                <asp:DropDownList ID="ddlTipInsFinan" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="ddlTipInsFinan_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>--%>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label19" runat="server" Text="Inst. Finan:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodInstitucion" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="ddlInstitucion" runat="server" CssClass="col-5" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Button ID="btnBuscaIns" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaIns_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label20" runat="server" Text="Tipo Cta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodTipCuenta" runat="server" ReadOnly="True" CssClass="col-2" onpaste="return false" oncut="return false" oncopy="return false"></asp:TextBox>
                                <asp:DropDownList ID="ddlTipCuentas" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="ddlTipCuentas_SelectedIndexChanged">
                                </asp:DropDownList>
                                <input id="Hidden2" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label21" runat="server" Text="Cuenta Inst. FInan:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCtaInsFinan" runat="server" CssClass="col-4" onpaste="return false" oncut="return false" oncopy="return false" MaxLength="25"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtCtaInsFinan"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCtaInsFinan">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label22" runat="server" Text="Nombre Dueño Cta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCliCtaInsFinan" runat="server" CssClass="col-7" onkeypress="return letras(event)"  onpaste="return false" oncut="return false" oncopy="return false" MaxLength="31"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label23" runat="server" Text="Nro. Identificación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtIDDestino" runat="server" CssClass="col-4" onpaste="return false" oncut="return false" oncopy="return false" onkeypress="return letrasNumeros(event)" MaxLength="13"></asp:TextBox>                                
                            </div>
                        </div>        
                        
                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Telefono:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTelDestino" runat="server" CssClass="col-4" onpaste="return false" oncut="return false" oncopy="return false" MaxLength="15"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtTelDestino"
                                 FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTelDestino">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                       
                    </asp:Panel>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <asp:Panel ID="Panel1" runat="server">
                        <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label24" runat="server" Text="Valor de la Transferencia" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label25" runat="server" Text="Nro. Comprobante"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNorComrobante" runat="server" CssClass="col-4" TabIndex="7" Enabled ="false"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label26" runat="server" Text="Valor a Transferir:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValorTransferir" runat="server" TabIndex="8" OnTextChanged="txtValorTransferir_TextChanged" onkeypress="return decimal(event)"
                                    CssClass="col-2 txt-align-right" AutoPostBack="True"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Comisión:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtValorComision" runat="server" CssClass="col-2 txt-align-right" AutoPostBack="True" Enabled="false"></asp:TextBox>
                            </div>
                        </div>

                        <%--<div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Comisión:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtComision" runat="server" Text="1.92" ReadOnly="True" CssClass="col-2 txt-align-right txt-big" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                            </div>
                        </div>--%>
                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="lblTotal" runat="server" Text="Total a Debitar:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTotalTransferir" runat="server" ReadOnly="True" CssClass="col-2 txt-align-right txt-big" ForeColor="#000066" Font-Bold="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label27" runat="server" Text="Observaciones:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtObservacion" runat="server" TabIndex="9" TextMode="MultiLine" Height="50px" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>
                        <asp:LinkButton ID="LinkButtonLICIFONDOS" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
                                            <asp:ModalPopupExtender ID="ModalPopupExtenderLICIFONDOS" runat="server" BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="CancelarLF();" OnOkScript="NewExpanseOkay1();"
                                                PopupControlID="pnlConcep1" TargetControlID="LinkButtonLICIFONDOS">
                                            </asp:ModalPopupExtender>

                                            <div id="pnlConcep1" style="display: none;">
                                                <iframe id="IframeLICIFONDOS" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                            </div>
                    </asp:Panel>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-just-center">
                        <div class="col-3 caja">
                            <asp:Button ID="btnBusTran" runat="server" Text="Buscar Transferencias" OnClick="btnBusTran_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <asp:Panel ID="Panel5" runat="server">
                        <div class="col-10">
                            <div class="col-10 flex flex-just-center">
                                <div class="col-3 caja">
                                    <asp:Button ID="btnGrabar" runat="server" Text="Grabar Transaccion" CssClass="col-10" TabIndex="16" OnClick="btnGrabar_Click" />
                                    <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" Style="display: none" Text="NUEVO" CssClass="col-10" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <div class="col-3 caja">
                                    <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton4"
                                        BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                                        PopupControlID="pnlCargaBusqueda" runat="server">
                                    </asp:ModalPopupExtender>
                                    <asp:Button ID="cmdImprimir" runat="server" Text="IMPRIMIR" CssClass="col-10" OnClick="cmdImprimir_Click" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <div class="col-3 caja">
                                    <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" OnClick="btnNuevo_Click" Text="NUEVO" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <div class="col-3 caja">
                                    <asp:Button ID="cmdImprimirPDF" runat="server" Text="IMPRIMIR PDF" CssClass="col-10" OnClick="cmdImprimirPDF_Click" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-2">

                    <label class="checkbox txt-small">
                        <input type="checkbox" id="useDefaultPrinter" class="txt-small" checked="checked" />
                        <strong class="txt-small">Impresora por defecto</strong>
                    </label>
                </div>

                <div id="loadPrinters" class="txt-small col-2">

                    <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" class="txt-small" />

                </div>

                <div id="installedPrinters" style="visibility: hidden" class="txt-small col-2">
                    <label for="installedPrinterName" class="txt-small">Seleccione una impresora instalada:</label>
                    <select name="installedPrinterName" class="txt-small" id="installedPrinterName"></select>
                </div>

                <div class="col-2">
                    <input id="Button4" class="txt-small" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                </div>
            </div>

             <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="panelSocios" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%="1"%>&moneda=<%="1"%>&tipopersona=<%="1"%>"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;"></iframe>
            </div>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none" />
            <asp:Button ID="Button2" runat="server" Text="Button"
                Style="display: none" />
            <asp:Button ID="Button3" runat="server" Text="Button" OnClick="Button3_Click"
                Style="display: none" />

               <asp:Panel ID="pnlCargaBusqueda" CssClass="modal" runat="server">
                <div id="Div1" class="modal-container">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h3>Listado de Transferencias</h3>
                        </div>
                        <div class="TitlebarRight" onclick="cancel1();">
                        </div>
                    </div>
                    <div class="modal-content">
                        <asp:Panel ID="Panel4" CssClass="col-10 scroll-y" runat="server" Style="max-height: 200px; min-height: 100px;">
                            <asp:GridView ID="grdBusqueda"
                                Style="border-collapse: inherit !important;"
                                runat="server"
                                Width="100%"
                                AutoGenerateColumns="False"
                                CssClass="table"
                                HeaderStyle-CssClass="table-header color-white txt-medium"
                                OnRowCommand="grdBusqueda_RowCommand" EmptyDataText="No Hay Datos...">
                                <AlternatingRowStyle />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Movimiento" HeaderStyle-CssClass="table-header color-white txt-normal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodMoviGRD" Text='<%# Eval("CODIGO_MOVIMIENTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Comprobante" HeaderStyle-CssClass="table-header color-white txt-medium">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMovNumComGRD" Text='<%#Eval("MOVI_NUMERO_COMPROB") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Cuenta" HeaderStyle-CssClass="table-header color-white txt-medium">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaGRD" Text='<%# Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Efectivo" HeaderStyle-CssClass="table-header color-white txt-medium">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotEfecGRD" Text='<%# Eval("MOVI_TOTAL_EFEC") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha" HeaderStyle-CssClass="table-header color-white txt-medium">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaMoviGRD" CssClass="txt-small" Text='<%# Eval("MOVI_FECHA_TRANSA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-Font-Size="12px" HeaderStyle-CssClass="table-header" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="txt-small">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>

                                </Columns>

                            </asp:GridView>
                        </asp:Panel>
                    </div>
                    <div class="modal-footer">
                        <input id="btnOkpnlBuscar" value="Cancelar" type="button" class="btn" />
                    </div>
                </div>
            </asp:Panel>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    height="400px" width="1000px" scrolling="auto"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton1" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" TargetControlID="LinkButton1"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                PopupControlID="pnlBuscaInstituciones" runat="server">
            </asp:ModalPopupExtender>

               <asp:Panel ID="pnlBuscaInstituciones" CssClass="modal" runat="server">
                <div id="Div1" style="" class="modal-container">
                    <div class="modal-header" id="Div2">
                        <h3>Busqueda de Instituciones</h3>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 20px;">
                            <asp:Label ID="Label2" Style="margin-right: 10px;" CssClass="txt-medium" runat="server" Text="Nombre de la Institución: "></asp:Label>
                            <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" Width="300px" Style="margin-right: 10px;"></asp:TextBox>
                            <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon" Height="30px" OnClick="btnBuscar_Click" Text="Buscar" Width="100px" />
                        </div>
                        <asp:Panel ID="Panel6" runat="server" CssClass="col-10" Style="max-height: 250px;" ScrollBars="Vertical">
                            <asp:GridView ID="grdBusquedaInsituciones"
                                runat="server"
                                Width="100%"
                                AutoGenerateColumns="False"
                                GridLines="None"
                                CssClass="table"
                                Style="border-collapse: inherit;"
                                HeaderStyle-CssClass="table-header color-white"
                                OnRowCommand="grdBusquedaInsituciones_RowCommand" EmptyDataText="No Hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cuenta Corriente" HeaderStyle-CssClass="table-header color-white">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCtaCorrienteGRDINS" Text='<%# Eval("ENT") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre Ins.Financiera" HeaderStyle-CssClass="table-header color-white">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMovNumComGRD" Text='<%#Eval("NOMBRE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>

                                </Columns>
                                <HeaderStyle CssClass="table-header color-white" />
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="modal-footer">
                        <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" />
                    </div>
                </div>
            </asp:Panel>

        </ContentTemplate>
         <Triggers>
            <asp:PostBackTrigger ControlID="cmdImprimirPDF" />
        </Triggers>
    </asp:UpdatePanel>

</asp:Content>