<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="VentanillasCompartidasDeposito.aspx.cs" Inherits="VentanillasCompartidas_VentanillasCompartidasDeposito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {

            document.getElementById('<%= txtNumCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= txtNumCuenta.UniqueID %>", "");
        }

        function Cancelari() {

        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="VENTANILLAS COMPARTIDAS TRANSACCIONES" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table>
                            <tr>
                                <td>
                                    <fieldset style="width:500px">
                                        <legend class="etiquetaCabeceraFormulario">DATOS ORIGEN</legend>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label2" runat="server" Text="Nro. Cuenta: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtNumCuenta" runat="server" Width="60px" AutoPostBack="True" OnTextChanged="txtNumCuenta_TextChanged"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtNombreCuenta" runat="server" Width="200px"></asp:TextBox>
                                                    <asp:Button ID="btnBuscSocio" runat="server" Text="..." CssClass="botonesAbrePopUp" />

                                                    <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel" OkControlID="btnOkay"
                                                        PopupControlID="Div1" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                                        TargetControlID="btnBuscSocio">
                                                    </asp:ModalPopupExtender>

                                                    <div class="popup_Buttons" style="display: none">
                                                        <input id="btnOkay_1" value="Done" type="button" />
                                                        <input id="btnCancel_1" value="Cancel" type="button" />
                                                        <input id="btnCancel" value="Cancel" type="button" />
                                                        <input id="btnOkay" value="Cancel" type="button" />
                                                    </div>

                                                    <div id="Div1" style="display: none;">

                                                        <iframe id="Iframe4"
                                                            frameborder="0"
                                                            src="ListadoSocioPopup.aspx?tipo=0&producto=1&moneda=1&tipopersona=1"
                                                            height="400px"
                                                            width="700px"
                                                            scrolling="auto"></iframe>

                                                    </div>
                                                    <input id="Hidden1" type="hidden" />
                                                    <input id="Nombre" type="hidden" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label3" runat="server" Text="Socio: "></asp:Label>
                                                </td>
                                                <td colspan="2">

                                                    <asp:TextBox ID="txtNombreSocio" runat="server" Width="290px"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <asp:Label ID="Label12" runat="server" Text="Tipo ID: "></asp:Label>

                                                </td>
                                                <td colspan="2">

                                                    <asp:TextBox ID="txtCodTipoPersona" runat="server" Width="60px" ReadOnly="True"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoPersona" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoPersona_SelectedIndexChanged" Width="230px">
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label4" runat="server" Text="Cédula: "></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtCedulaSocio" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label runat="server" Text="Tipo Cuenta: "></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtCodIdCuentaOrigen" runat="server" Width="60px" ReadOnly="True"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoCuentaOrigen" runat="server" Width="230px" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoCuentaOrigen_SelectedIndexChanged"></asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="ctl45" runat="server" Text="Tipo Transacción:"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtCodTransaccion" runat="server" ReadOnly="True" Width="60px"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTransaccion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTransaccion_SelectedIndexChanged" Width="230px"></asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td colspan="2">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label5" runat="server" Text="SALDO DISPONIBLE: "></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblSaldoDiponible" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label7" runat="server" Text="SALDO TOTAL:"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblSaldoTotal" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <asp:Label ID="Label8" runat="server" Text="Valor: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtValor" runat="server" Width="60px"></asp:TextBox>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                                <td valign="top">
                                    <fieldset style="width:500px">
                                        <legend class="etiquetaCabeceraFormulario">DATOS DESTINO</legend>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label6" runat="server" Text="Institución: "></asp:Label>
                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtCodigoInstitucion" runat="server" Width="60px" ReadOnly="True"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlInstitucion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged" Width="230px"></asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <asp:Label ID="Label9" runat="server" Text="Nombres: "></asp:Label>

                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtNombreDestino" runat="server" Width="290px"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label13" runat="server" Text="Tipo ID: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTipoIDOrg" runat="server" ReadOnly="True" Width="60px"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoIdOrg" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIdOrg_SelectedIndexChanged" Width="230px"></asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label10" runat="server" Text="Cédula: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCedulaDestino" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label14" runat="server" Text="Tipo Cuenta: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCodTipoCtaDestino" runat="server" Width="60px" ReadOnly="True"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlCuentaDestino" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCuentaDestino_SelectedIndexChanged" Width="230px"></asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label11" runat="server" Text="Nro. Cuenta: "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtNumCuentaDestino" runat="server" Width="90px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <table>
                                        <tr>
                                            <td>

                                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="botonesFormularios" Height="35px" OnClick="btnNuevo_Click" Width="120px" />

                                            </td>
                                            <td>
                                                <asp:Button ID="btnRegistrarPago" runat="server" Text="Registrar Pago" CssClass="botonesFormularios" Height="35px" OnClick="btnRegistrarPago_Click" Width="120px" />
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

                        <asp:Label ID="lblCodigoDeposito" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoInsFinan" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblSttlmMtd" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCD" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCtaCorrienteCoop" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblCodigoBICBCE" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoCHRGBR" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoCCY" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
