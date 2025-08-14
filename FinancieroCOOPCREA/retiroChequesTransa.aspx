<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="retiroChequesTransa.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/jscript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono   

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

        function NewExpanseOkay() {

            document.getElementById('<%=txtCuenta1.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtCuenta1.ClientID %>').value = "";

        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">


    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="caja col-10 flex flex-wrap">
                <div class="col-10 flex flex-wrap">
                    <h3 class="txt-big" style="color: #000066; font-weight: bold;">RETIRO DE CHEQUES</h3>

                    <div class="col-8" style="margin: 15px 10%">
                        <table class="table col-10">
                            <tr>
                                <th scope="col" class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">Ofi.Origen</th>
                                <th scope="col" class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">Suc.Origen</th>
                                <th colspan="2" scope="col" class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">Sucursal Destino</th>
                                <th colspan="2" scope="col" class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">Oficina Destino</th>
                                <th colspan="2" scope="col" class="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">Cuenta Banco</th>

                                <td>
                                    <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="celdasTablaCertificadoDepositos">
                                    <asp:Label ID="lblOfiOrigen" runat="server"></asp:Label>
                                </td>
                                <td class="celdasTablaCertificadoDepositos">
                                    <asp:Label ID="lblSucOrigen" runat="server"></asp:Label>
                                </td>

                                <td width="40" class="celdasTablaCertificadoDepositos">
                                    <asp:TextBox ID="txtSucDestinoCod" runat="server" Width="30px"
                                        AutoPostBack="True" ReadOnly="True" CssClass="configuracionControles"
                                        OnTextChanged="txtSucDestinoCod_TextChanged"></asp:TextBox>
                                </td>
                                <td class="celdasTablaCertificadoDepositos">
                                    <asp:DropDownList ID="ddlSucDestino" runat="server" Width="180px"
                                        AutoPostBack="True" CssClass="configuracionControles"
                                        OnTextChanged="ddlSucDestino_TextChanged" OnSelectedIndexChanged="ddlSucDestino_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </td>

                                <td width="40" class="celdasTablaCertificadoDepositos">
                                    <asp:TextBox ID="txtOfiDestinoCod" runat="server" Width="30px"
                                        AutoPostBack="True" ReadOnly="True" CssClass="configuracionControles"
                                        OnTextChanged="txtOfiDestinoCod_TextChanged"></asp:TextBox>
                                </td>
                                <td class="celdasTablaCertificadoDepositos">
                                    <asp:DropDownList ID="ddlOfiDestino" runat="server" Width="180px"
                                        AutoPostBack="True" CssClass="configuracionControles"
                                        OnTextChanged="ddlOfiDestino_TextChanged" OnSelectedIndexChanged="ddlOfiDestino_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </td>



                                <td width="40" class="celdasTablaCertificadoDepositos">
                                    <asp:TextBox ID="txtCodBanco" runat="server" Width="30px" AutoPostBack="True"
                                        CssClass="configuracionControles" OnTextChanged="txtCodBanco_TextChanged"></asp:TextBox>

                                </td>
                                <td class="celdasTablaCertificadoDepositos">
                                    <asp:DropDownList ID="ddlNomBanco" runat="server" Width="180px"
                                        AutoPostBack="True" CssClass="configuracionControles"
                                        OnTextChanged="ddlNomBanco_TextChanged">
                                    </asp:DropDownList>
                                </td>

                                <td>
                                    <asp:Button ID="cmdTrae"
                                        runat="server"
                                        Text="Buscar"
                                        CssClass="botonesFormularios"
                                        Height="20px" OnClick="cmdTrae_Click" />
                                </td>

                            </tr>
                        </table>
                    </div>

                    <div id="listache" runat="server" class="caja col-3 flex flex-wrap">
                        <div class="col-10">
                            <label class="txt-medium" style="color: #000066; font-weight: bold;">Cheques Pendientes</label>
                        </div>
                        <div class="tablaFija col-10" id="vegrill" runat="server" style="max-height: 250px; overflow: auto;">
                            <asp:GridView ID="grdCheques"
                                runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table col-10"
                                GridLines="None"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                OnRowCommand="grdCheques_RowCommand">
                                <Columns>
                                    <asp:BoundField HeaderText="Número de Cheque" DataField="NUMERO_CHEQUE" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField HeaderText="Secuencia" DataField="SECUENCIA_ID" ItemStyle-HorizontalAlign="Center" />
                                    <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-7 flex flex-wrap" id="tcumple" runat="server">
                        <div class="col-5 flex flex-wrap">
                            <div class="caja col-10 flex flex-wrap">
                                <div class="col-10">
                                    <label class="txt-medium" style="color: #000066; font-weight: bold;">Datos del cheque</label>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                    <label class="txt-small">Banco</label>
                                    <asp:TextBox ID="txtDet0" runat="server" Width="200px" ForeColor="#0000CC"
                                        AutoPostBack="True"></asp:TextBox>

                                    <asp:TextBox ID="txtDet0_1" runat="server" Width="5px"
                                        Visible="false"></asp:TextBox>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                    <label class="txt-small">Cuenta del Banco</label>
                                    <asp:TextBox ID="txtDet1" runat="server" Width="100px" ForeColor="#0000CC"
                                        CssClass="configuracionControles" AutoPostBack="True"></asp:TextBox>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                    <label class="txt-small"># del Cheque</label>
                                    <asp:TextBox ID="txtDet2" runat="server" Width="100px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                    <label class="txt-small">Sucursal</label>
                                    <asp:TextBox ID="txtDet3" runat="server" Width="100px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                    <label class="txt-small">Oficina</label>
                                    <asp:TextBox ID="txtDet4" runat="server" Width="100px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                                </div>
                                <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                    <label class="txt-small">Fecha Ingreso</label>
                                    <asp:TextBox ID="txtDet5" runat="server" Width="100px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                                </div>
                            </div>
                            <div class="caja col-10 flex flex-wrap">
                                <label class="txt-medium col-10" style="color: #000066; font-weight: bold;">Saldo Disponible</label>
                                <asp:TextBox ID="txtSaldoDispo" runat="server" Width="100px"
                                    CssClass="configuracionControles" ForeColor="#0000CC" Font-Size="Large"></asp:TextBox>
                            </div>
                        </div>

                        <div class="caja col-5 flex flex-wrap">
                            <label class="col-10 txt-medium" style="color: #000066; font-weight: bold;">Datos del Retiro</label>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Moneda</label>
                                <div class="flex flex-just-start">
                                    <asp:TextBox ID="txtMoneda0" runat="server" Width="25px" AutoPostBack="True"></asp:TextBox>

                                    <asp:DropDownList ID="cmbMoneda" runat="server" Width="100px" AutoPostBack="True"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Código del Socio</label>

                                <div class="flex flex-just-start">
                                    <asp:TextBox ID="txtCuenta1" runat="server" Width="60px"
                                        CssClass="configuracionControles" AutoPostBack="True"
                                        OnTextChanged="txtCuenta1_TextChanged"></asp:TextBox>
                                    <asp:TextBox ID="txtCuenta2" runat="server" Width="200px" ForeColor="#0000CC"
                                        CssClass="configuracionControles" AutoPostBack="True"></asp:TextBox>
                                    <input id="Hidden1" type="hidden" />


                                    <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>
                                    <asp:LinkButton ID="lnkSocio0"
                                        CssClass="botonesAbrePopUp"
                                        runat="server"
                                        Style="margin-left: 5px; font-weight: bold;"
                                        OnClick="lnkSocio0_Click">...</asp:LinkButton>

                                    <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender" runat="server"
                                        BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCancel"
                                        OkControlID="btnOkay"
                                        PopupControlID="Panel1"
                                        Drag="true"
                                        OnCancelScript="Cancelar();"
                                        OnOkScript="NewExpanseOkay();"
                                        TargetControlID="lnkSocio">
                                    </asp:ModalPopupExtender>
                                </div>
                            </div>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Cédula</label>
                                <asp:TextBox ID="txtId" runat="server" Width="100px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Número de Cuenta</label>
                                <div class="flex flex-just-start">
                                    <asp:TextBox ID="txtCuenA" runat="server" Width="50px"
                                        CssClass="configuracionControles" OnTextChanged="txtCuenA_TextChanged"></asp:TextBox>

                                    <asp:DropDownList ID="ddlCuenB" runat="server" Width="100px"
                                        CssClass="configuracionControles"
                                        OnSelectedIndexChanged="ddlCuenB_SelectedIndexChanged" AutoPostBack="True">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small"># Comprobante</label>
                                <asp:TextBox ID="txtComprobanteN" runat="server" Width="100px" CssClass="configuracionControles"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtComprobanteN_FilteredTextBoxExtender"
                                    runat="server" FilterType="Numbers" TargetControlID="txtComprobanteN">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Valor</label>
                                <asp:TextBox ID="txtValor" runat="server" Width="100px" CssClass="configuracionControles"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtValor_FilteredTextBoxExtender"
                                    FilterType="Custom, Numbers"
                                    ValidChars="."
                                    runat="server" TargetControlID="txtValor">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Beneficiario</label>
                                <asp:TextBox ID="txtBenef" runat="server" Width="270px" CssClass="configuracionControles"></asp:TextBox>
                            </div>
                             <div class="col-10 flex flex-just-s-between" style="margin: 3px 0;">
                                <label class="txt-small">Observaciones Retiro</label>
                                <asp:TextBox ID="txtobservaciones" runat="server" Width="270px" CssClass="configuracionControles"></asp:TextBox>
                            </div>
                            <div class="col-10 flex flex-just-center" style="margin: 3px 0;">
                                <label class="txt-small">Fecha Retiro</label>
                                <div class="flex flex-just-start">
                                    <asp:TextBox ID="txtFechaFix" runat="server" Width="100px" Style="margin-right: 3px;"></asp:TextBox>


                                    <asp:CalendarExtender ID="txtFechaFix_CalendarExtender"
                                        runat="server"
                                        Enabled="true"
                                        Format="dd/MM/yyyy hh:mm:ss"
                                        PopupButtonID="Image4"
                                        TargetControlID="txtFechaFix">
                                    </asp:CalendarExtender>

                                    <asp:MaskedEditExtender ID="txtFechaFix_MaskedEditExtender"
                                        runat="server"
                                        Mask="99/99/9999 99:99:99"
                                        MaskType="DateTime"
                                        TargetControlID="txtFechaFix">
                                    </asp:MaskedEditExtender>

                                    <asp:Image ID="Image4" runat="server"
                                        ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                            </div>
                            <div class="col-10 flex flex-just-center" style="margin: 3px 0;">
                                <asp:Button ID="cmdRPagoTotal"
                                    runat="server"
                                    Text="REGISTRAR PAGO TOTAL"
                                    OnClientClick="this.disabled = true" UseSubmitBehavior="false"
                                    Height="25px"
                                    Width="260px" OnClick="cmdRPagoTotal_Click"></asp:Button>
                            </div>
                        </div>
                    </div>

                    <div class="col-10">
                        <asp:TextBox ID="srfrodo" runat="server" Visible="false"></asp:TextBox>
                    </div>
                </div>
            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse"
                    frameborder="0"
                    src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=<%= txtMoneda0.Text %>&tipopersona=1"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>                
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
        </ContentTemplate>
    </asp:UpdatePanel>  


</asp:Content>

