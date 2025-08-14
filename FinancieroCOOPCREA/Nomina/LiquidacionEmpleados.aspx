<%@ Page Title="Liquidacion de Empleados" Language="C#" AutoEventWireup="true" CodeFile="LiquidacionEmpleados.aspx.cs" MasterPageFile="~/principal.master" Inherits="Nomina_LiquidacionEmpleados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodEmpleado.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodEmpleado.UniqueID %>", "");
        }

        function TotalLiquidacion() {
            __doPostBack("<%= btnTotalLiquidacion.UniqueID %>", "");
        }
    </script>    
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label1" runat="server" Text="Liquidacion de Empleados" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap flex flex-just-center" style="margin-top: 10px;">
                    <div class="col-6 caja flex flex-wrap">
                        <div class="col-10 flex flex-wrap">
                            <asp:Label ID="Label4" runat="server" Text="Empleado:" CssClass="col-2"></asp:Label>
                            <asp:TextBox ID="txtCodEmpleado" runat="server" Width="50px" Enabled="false" OnTextChanged="txtCodEmpleado_TextChanged"></asp:TextBox>
                            <asp:Button ID="btnModalEmpleado" runat="server" Width="30px" Text="..." style="margin-left: 5px; margin-right: 5px;" OnClick="btnModalEmpleado_Click" />
                            <asp:TextBox ID="txtNombresEmpleado" runat="server" CssClass="col-6" Enabled="false"></asp:TextBox>
                            <input id="Hiddeni" type="hidden" />
                        </div>

                        <div class="col-10 flex flex-wrap flex flex-just-s-between">
                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label22" runat="server" Text="Tipo de Liquidacion:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:DropDownList ID="cmbTipoLiquidacion" runat="server" Width="170px" AutoPostBack="true" OnSelectedIndexChanged="cmbTipoLiquidacion_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Seleccionar--</asp:ListItem>
                                    <asp:ListItem Value="1">Por Periodo de Prueba</asp:ListItem>
                                    <asp:ListItem Value="2">Deshaucio</asp:ListItem>
                                    <asp:ListItem Value="3">Despido Intempestivo</asp:ListItem>
                                    <asp:ListItem Value="4">Visto Bueno</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label2" runat="server" Text="Remuneracion Mensual:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtRemuneracionMensual" CssClass="txt-align-right" OnBlur="TotalLiquidacion();" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtRemuneracionMensual"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtRemuneracionMensual" Enabled="True">
                                </asp:FilteredTextBoxExtender>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label3" runat="server" Text="Decimo Tercer Sueldo:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtDecimoTercerSueldo" runat="server" CssClass="txt-align-right" Enabled="false"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtDecimoTercerSueldo"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtDecimoTercerSueldo" Enabled="True">
                                </asp:FilteredTextBoxExtender>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label5" runat="server" Text="Decimo Cuarto Sueldo:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtDecimoCuartoSueldo" runat="server" CssClass="txt-align-right" Enabled="false"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtDecimoCuartoSueldo"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtDecimoCuartoSueldo" Enabled="True">
                                </asp:FilteredTextBoxExtender>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label6" runat="server" Text="Vacaciones No Gozadas:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtVacacionesNoGozadas" CssClass="txt-align-right" runat="server" Enabled="false"></asp:TextBox>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label7" runat="server" Text="Otros Ingresos:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtOtrosIngresos" CssClass="txt-align-right" OnBlur="TotalLiquidacion();" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtOtrosIngresos"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtOtrosIngresos" Enabled="True">
                                </asp:FilteredTextBoxExtender>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label8" runat="server" Text="Descuentos:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtDescuentos" CssClass="txt-align-right" OnBlur="TotalLiquidacion();" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtDescuentos"
                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtDescuentos" Enabled="True">
                                </asp:FilteredTextBoxExtender>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label9" runat="server" Text="Bonificacion:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtBonificacion" CssClass="txt-align-right" runat="server" Enabled="false"></asp:TextBox>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label10" runat="server" Text="Valor Despido Intempestivo:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtValorDespidoIntempestivo" CssClass="txt-align-right" runat="server" Enabled="false"></asp:TextBox>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label12" runat="server" Text="Total Liquidación" Font-Bold="true" CssClass="col-2 txt-medium"></asp:Label>

                                <asp:Label ID="lblTotalLiquidacion" runat="server" ForeColor="#000066" style="margin-left:117px" Font-Bold="true" CssClass="txt-big"></asp:Label>
                                <asp:Button ID="btnTotalLiquidacion" runat="server" style="display:none" OnClick="btnTotalLiquidacion_Click" Text="Button" />
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                <asp:Label ID="Label11" runat="server" Text="Observaciones:" CssClass="col-2 txt-small"></asp:Label>
                                <asp:TextBox ID="txtObservaciones" runat="server" Width="300px" Rows="3"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-2 caja flex flex-wrap flex-just-center">
                        <div class="col-10 flex flex-wrap" style="margin-right: 5px; max-height: 80px;">
                            <div class="caja col-10">
                                <asp:Button ID="btnLimpiarCampos" runat="server" Text="Limpiar Campos" CssClass="col-10" OnClick="btnLimpiarCampos_Click" />
                            </div>

                            <div class="caja col-10">
                                <asp:Button ID="btnGrabarLiquidacion" runat="server" Text="Grabar Liquidacion" CssClass="col-10" Enabled="false" OnClick="btnGrabarLiquidacion_Click" />
                            </div>
                        </div>
                    </div>
                </div>                                
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>

            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;" scrolling="auto"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>