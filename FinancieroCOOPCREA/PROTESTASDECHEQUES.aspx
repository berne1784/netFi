<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="PROTESTASDECHEQUES.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <fieldset>
                <legend class="etiquetaCabeceraFormulario">PROTESTO DE CHEQUES</legend>

                <table>

                    <tr>
                        <td>

                            <fieldset id="listache" runat="server">
                                <legend class="etiquetaCabeceraFormulario">Ingrese los datos</legend>


                                <table>

                                    <tr>
                                        <td class="etiquetaFormulario">Moneda</td>
                                        <td>
                                            <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True"
                                                OnTextChanged="txtMoneda_TextChanged" TabIndex="1" CssClass="configuracionControles" Width="30px"></asp:TextBox>
                                            <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" Width="150px"
                                                CssClass="configuracionControles" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblMenMoneda" runat="server" ForeColor="#FF6600" Width="60px"></asp:Label>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td class="etiquetaFormulario">Banco
                                        </td>

                                        <td>
                                            <asp:TextBox ID="txtBanco" runat="server" AutoPostBack="True"
                                                OnTextChanged="txtBanco_TextChanged" Width="30px" TabIndex="2" CssClass="configuracionControles"></asp:TextBox>
                                            <asp:DropDownList ID="cmbBanco" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnSelectedIndexChanged="cmbBanco_SelectedIndexChanged" Width="150px">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblMenBanco" runat="server" ForeColor="#FF6600"></asp:Label>
                                        </td>

                                    </tr>

                                    <tr>

                                        <td colspan="2">
                                            <table border="1px">
                                                <tr>
                                                    <td class="etiquetaFormulario">#Cta. del Cheque
                                                    </td>

                                                    <td class="etiquetaFormulario">Num. del Cheque
                                                    </td>

                                                    <td class="etiquetaFormulario">Valor del Cheque
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtNumCuentaCheque" runat="server" Width="90px" TabIndex="3" CssClass="configuracionControles"></asp:TextBox>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox ID="txtNumCheque" runat="server" Width="90px" TabIndex="4" CssClass="configuracionControles"></asp:TextBox>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox ID="txtValorCheque" runat="server" Width="90px" TabIndex="5" CssClass="configuracionControles"></asp:TextBox>
                                                    </td>

                                                </tr>

                                            </table>

                                        </td>


                                    </tr>

                                    <tr>
                                        <td class="etiquetaFormulario">Observaciones:
                                        </td>

                                        <td>
                                            <asp:TextBox ID="txtObservaciones" runat="server" Width="247px" TabIndex="6" CssClass="configuracionControles"></asp:TextBox>
                                        </td>

                                    </tr>

                                    <tr>
                                        <td align="center" colspan="2">
                                            <asp:Button ID="cmdCargaCheque" runat="server" OnClick="cmdCargaCheque_Click"
                                                Text="Cargar Cheque" TabIndex="7" CssClass="botonesFormularios"
                                                Width="150px" />
                                        </td>
                                    </tr>

                                </table>

                            </fieldset>
                        </td>

                        <td>
                            <table>
                                <tr>
                                    <td>
                                        <fieldset id="Panel1" runat="server">
                                            <legend class="etiquetaCabeceraFormulario">Datos del Socio</legend>
                                            <table>
                                                <tr>
                                                    <td class="etiquetaFormulario">Socio:
                                                    </td>

                                                    <td>
                                                        <asp:TextBox ID="txtCodigoSocio" runat="server" Width="50px" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>

                                                        <asp:TextBox ID="txtNombreSocio" runat="server" Width="200px" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                    </td>

                                                </tr>

                                                <tr>
                                                    <td class="etiquetaFormulario"># Identidad:
                                                    </td>

                                                    <td>
                                                        <asp:TextBox ID="txtNumIdentificacion" runat="server" Width="200px"
                                                            ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                    </td>

                                                </tr>

                                                <tr>

                                                    <td colspan="2">
                                                        <table>
                                                            <tr>
                                                                <td class="etiquetaFormulario">Cuenta #
                                                                </td>

                                                                <td class="etiquetaFormulario">Saldo Disponible
                                                                </td>

                                                                <td class="etiquetaFormulario">Saldo Bloqueado
                                                                </td>

                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtNumCuenta" runat="server" Width="90px" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                </td>

                                                                <td>
                                                                    <asp:TextBox ID="txtSaldoDisponible" runat="server" Width="90px"
                                                                        ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                </td>

                                                                <td>
                                                                    <asp:TextBox ID="txtSaldoBloqueado" runat="server" Width="90px"
                                                                        ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                </td>

                                                            </tr>


                                                        </table>

                                                    </td>

                                                </tr>

                                            </table>

                                        </fieldset>
                                    </td>
                                </tr>

                            </table>

                        </td>

                    </tr>
                </table>

            </fieldset>

            <fieldset id="Panel2" runat="server">
                <legend class="etiquetaCabeceraFormulario">Información de Cheques</legend>

                <table width="100%">
                    <tr>
                        <td>
                            <asp:GridView ID="grdCheques" runat="server" AutoGenerateColumns="False" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="# Cheq">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCheque" Text='<%# Eval("numero_cheque") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fec Dep Banco">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaDepBanco" Text='<%# Eval("FECHA_GUIA_DEPOSITOS_BANCO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fec Transa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTransa" Text='<%# Eval("movi_fecha_transa") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fec Efecti">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecEfecti" Text='<%# Eval("fecha_efectiviza") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Dias">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDias" Text='<%# Eval("pech_dias") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="# Transaccion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumTransaccion" Text='<%# Eval("CODIGO_MOVIMIENTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Valor Prot Banco">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtProtValorBanco" runat="server" Width="70px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Valor Prot Coop">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtValorProtCoop" runat="server" Width="70px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Debitar Protesto">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="cmbDibitarProtesto" runat="server">
                                                <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Contabilizar">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="cmbContabiliza" runat="server">
                                                <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="# Cta Cte">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaCte" Text='<%# Eval("numero_cuenta") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="OTROS" Visible="false" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaCheque" Text='<%# Eval("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNumCuentaSocio" Text='<%# Eval("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblCodigoTransaccion" Text='<%# Eval("codigo_transaccion") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblCodigoConcepto" Text='<%# Eval("codigo_concepto") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblCodigoBanco" Text='<%# Eval("cuenta_banco_deposito") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblActividadFinanciera" Text='<%# Eval("codigo_act_financiera") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblCodigoProducto" Text='<%# Eval("codigo_producto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sele">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelecciona" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="cmdGrabar" runat="server" CssClass="botonesFormularios" OnClick="cmdGrabar_Click" OnClientClick="this.disabled = true" Text="Grabar Datos" UseSubmitBehavior="false" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMensaje" runat="server" style="font-size: large"></asp:Label>
                        </td>
                    </tr>
                </table>
            </fieldset>



        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

