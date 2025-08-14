<%@ Page Language="C#" EnableEventValidation="false" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="SaldosProvision.aspx.cs" Inherits="SaldosProvision" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            /*document.getElementById('<=txtNumeroCuenta.ClientID %>').value = "";
            __doPostBack("<= Button1.UniqueID %>", "");*/
        }
    </script>

    <style>
        .list-group li {
            list-style: none;
            width: 100%;
            padding: 10px;
            border-bottom: 1px solid #cecece;
            display: block;
            position: relative;
        }

        .list-group li:last-child {border-bottom: none;}

        .list-group li a {
            text-decoration: none;
            outline: 0;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-end" style="margin-bottom: 10px;">
                <asp:Label ID="lblRuta" runat="server" Visible="False"></asp:Label>
                <asp:Button ID="btnRegresar" runat="server" Text="Regresar" OnClick="btnRegresar_Click" CssClass="botonesFormularios" Height="25px" Width="130px" />
            </div>

            <div class="col-10 flex">
                <div class="col-3">
                <asp:Menu ID="NavigationMenu" runat="server" StaticMenuStyle-CssClass="list-group" StaticMenuItemStyle-CssClass="color-blue-horizon"
                    EnableViewState="false" IncludeStyleBlock="false" OnMenuItemClick="NavigationMenu_MenuItemClick">
                    <DynamicSelectedStyle />
                    <Items>
                        <asp:MenuItem Text="REPORTE DE PROVISIÓN, REVERSIÓN <br>Y RECUPERACIÓN DE INTERES" Value="1"><%--NavigateUrl="~/SaldosProvision.aspx"--%>
                        </asp:MenuItem>
                        <asp:MenuItem Text="CUADRE FINANCIERO <br>(CAPTACIONES COLOCACIONES)" Value="3" />
                        <%--<asp:MenuItem Text="ACTIVAR CUENTAS" Value="2"/>--%>
                    </Items>
                </asp:Menu>
            </div>
            
            <div class="col-7">
                <asp:Panel ID="pnlReporteProvision" runat="server" Visible="false" CssClass="PanelColor" Width="800px" Height="361px">
                            <table width="100%" style="height: 360px">
                                <tr>
                                    <td align="center">
                                        <table>
                                            <tr>
                                                <td align="center">
                                                    <asp:Label ID="lblNomReporte" runat="server" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <fieldset style="width: 500px; height: 100px;">
                                            <table width="50%">
                                                <tr style="text-align: center">
                                                    <td class="auto-style41">

                                                        <asp:Label ID="Label1" runat="server" Text="FECHA INICIAL : "></asp:Label>

                                                    </td>
                                                    <td class="auto-style41">

                                                        <asp:TextBox ID="txtFechaIni" runat="server" Width="80px"></asp:TextBox>

                                                        <asp:Label ID="Label3" runat="server" Text="dd/MM/yyyy"></asp:Label>

                                                    </td>
                                                </tr>
                                                <tr style="text-align: center">
                                                    <td>

                                                        <asp:Label ID="Label2" runat="server" Text="FECHA FINAL : "></asp:Label>

                                                    </td>
                                                    <td>

                                                        <asp:TextBox ID="txtFechaFin" runat="server" Width="80px"></asp:TextBox>

                                                        <asp:Label ID="Label4" runat="server" Text="dd/MM/yyyy"></asp:Label>

                                                    </td>
                                                </tr>
                                            </table>
                                            <table width="50%">
                                                <tr>
                                                    <td align="center">

                                                        <asp:Button ID="btnGenerar" runat="server" OnClick="btnGenerar_Click" Text="GENERAR" CssClass="botonesFormularios" />

                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlActivarCuentas" runat="server">
                            <table>
                                <tr>
                                    <td valign="top" class="auto-style53">
                                        <fieldset style="width: 280px">
                                            <%--class="auto-style42"--%>
                                            <legend class="etiquetaCabeceraFormulario">Ingreso de Datos</legend>
                                            <table class="ancho" width="100%">
                                                <tr>
                                                    <td class="auto-style47">Moneda</td>
                                                    <td>
                                                        <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True"
                                                            OnTextChanged="txtMoneda_TextChanged" Width="25px" CssClass="configuracionControles" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True"
                                                            OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" CssClass="configuracionControles">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style47">Producto</td>
                                                    <td>
                                                        <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True"
                                                            OnTextChanged="txtProducto_TextChanged" Width="25px" CssClass="configuracionControles" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True"
                                                            OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged" CssClass="configuracionControles" Width="135px">
                                                        </asp:DropDownList><%--MODIFICADO SE AGREGO Width="175px"--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style47">Num. Cuenta</td>
                                                    <td>
                                                        <asp:TextBox ID="txtNumeroCuenta" runat="server" OnBlur="CargarDatos()"
                                                            Width="40px" CssClass="configuracionControles"></asp:TextBox>
                                                        <asp:TextBox ID="txtNombreCuenta" runat="server" ReadOnly="True" CssClass="configuracionControles" Width="108px"></asp:TextBox>
                                                        <asp:LinkButton ID="lnkSocio" runat="server" CssClass="botonesAbrePopUp" Text="..."></asp:LinkButton>
                                                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                            CancelControlID="btnCancel" Drag="true"
                                                            OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                            OnOkScript="NewExpanseOkay();" PopupControlID="Panel1"
                                                            TargetControlID="lnkSocio">
                                                        </asp:ModalPopupExtender>
                                                        <input id="Hidden1" type="hidden" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style47">Origen Cuenta</td>
                                                    <td class="relleno">
                                                        <table style="width: 100%">
                                                            <%--class="anchoTotal"--%>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtCodigoSucursal" runat="server" Width="30px" ReadOnly="True" CssClass="configuracionControles" Enabled="False"></asp:TextBox>
                                                                    <asp:TextBox ID="txtNombreSucursal" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="80px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtCodigoAgencia" runat="server" Width="30px" ReadOnly="True" CssClass="configuracionControles" Enabled="False"></asp:TextBox>
                                                                    <asp:TextBox ID="txtNombreAgencia" runat="server" CssClass="configuracionControles" ReadOnly="True" Width="80px"></asp:TextBox>
                                                                    <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                                                                </td>
                                                            </tr>

                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Estado</td>
                                                    <td>
                                                        <asp:TextBox ID="txtCodEstado" runat="server" Width="20px" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlEstado" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged" Width="130px">
                                                        </asp:DropDownList>

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <table style="width: 100%">
                                                            <%--class="anchoTotal"--%>
                                                            <tr>
                                                                <td class="auto-style48">&nbsp;</td>
                                                                <td class="auto-style46">
                                                                    <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="configuracionControles" Width="70px" Visible="False"></asp:TextBox>
                                                                    <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server"
                                                                        Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3"
                                                                        TargetControlID="txtFechaInicio">
                                                                    </asp:CalendarExtender>
                                                                    <asp:Image ID="Image3" runat="server"
                                                                        ImageUrl="~/Images/Calendar_scheduleHS.png" Visible="False" />
                                                                </td>
                                                                <td rowspan="2">&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style48">&nbsp;</td>
                                                                <td class="auto-style46">
                                                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="configuracionControles" Width="70px" Visible="False"></asp:TextBox>
                                                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server"
                                                                        Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4" OnClientDateSelectionChanged="ProperCheckedDate"
                                                                        TargetControlID="txtFechaFinal">
                                                                    </asp:CalendarExtender>
                                                                    <asp:Image ID="Image4" runat="server"
                                                                        ImageUrl="~/Images/Calendar_scheduleHS.png" Visible="False" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                    <td valign="top">
                                        <fieldset width="254">
                                            <legend class="etiquetaCabeceraFormulario">Datos del Socio y de la Cuenta</legend>
                                            <table class="anchoTotal">
                                                <tr>
                                                    <td colspan="2" class="auto-style54">
                                                        <table>
                                                            <tr>
                                                                <td class="relleno">
                                                                    <table style="width: 286px;">

                                                                        <tr>
                                                                            <td class="auto-style50">Socio</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtCodigoSocio" runat="server" Width="30px" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                                <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="configuracionControles" Width="150px"></asp:TextBox>
                                                                            </td>
                                                                        </tr>

                                                                        <tr>
                                                                            <td class="auto-style50">Cedula/Ruc:</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtCedulaSocio" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style50">Nombre Cuenta:</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtNombreCuenta1" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style50">Benef Cuenta:</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtNombreBeneficiario" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style50">Cedula/Ruc</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtCedulaBeneficiario" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style50">Num Libreta</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtNumLibreta" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                                <td valign="top">
                                                                    <table style="width: 92%;">
                                                                        <tr>
                                                                            <td colspan="2">
                                                                                <fieldset>
                                                                                    <table style="width: 100%">
                                                                                        <%--MODIFICADO ORI.class="anchoTotal"--%>
                                                                                        <tr>
                                                                                            <td class="etiquetaFormulario">DISPONIBLE:</td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtDisponible" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="etiquetaFormulario">BLOQUEADO:</td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtBloqueado" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="etiquetaFormulario">SALDO TOTAL:</td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtSaldoTotal" runat="server" ReadOnly="True" CssClass="configuracionControles"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>
                                                                        </tr>

                                                                        <tr>

                                                                            <td class="auto-style55"></td>
                                                                            <td>
                                                                                <fieldset>
                                                                                    Estado Cuenta <br>
                                                                                    <asp:TextBox ID="txtCodigoEstado" runat="server" ReadOnly="True" Width="30px" CssClass="EstiloCajaTextos"></asp:TextBox>
                                                                                    <asp:TextBox ID="txtNombreEstado" runat="server" CssClass="EstiloCajaTextos" ReadOnly="True" Width="170px" Height="22px"></asp:TextBox>
                                                                                </fieldset>
                                                                            </td>

                                                                        </tr>

                                                                        <tr>

                                                                            <td class="auto-style55">&nbsp;</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtTotalInicial" runat="server"
                                                                                    CssClass="configuracionControles" ReadOnly="True" Font-Size="Large" Width="110px" Visible="False"></asp:TextBox>
                                                                            </td>


                                                                        </tr>



                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                        <table width="100%">
                                            <tr>
                                                <td align="center">

                                                    <asp:Button ID="btnGuardarCambio" runat="server" Text="GUARDAR" CssClass="botonesFormularios" OnClick="btnGuardarCambio_Click" Width="150px" />

                                                    <asp:Button ID="btnNuevo" runat="server" CssClass="botonesFormularios" OnClick="btnNuevo_Click" Text="NUEVO" Width="150px" />

                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                </tr>
                            </table>
                        </asp:Panel>

                        <asp:Panel ID="pnCuadreCartera" runat="server">
                            <table width="100%">
                                <tr>
                                    <td align="center">
                                        <asp:Label ID="lblTituloCC" runat="server" Text="CUADRE FINANCIERO&lt;br&gt;(CAPTACIONES COLOCACIONES)" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                                        <br /><br />
                                        <asp:Label ID="Label6" runat="server" Text="FECHA FINAL: "></asp:Label>
                                        <asp:TextBox ID="txtFechaCuadre" runat="server" Width="80px"></asp:TextBox>
                                        
                                                        <asp:Label ID="Label5" runat="server" Text="dd/MM/yyyy"></asp:Label>
                                        <br />
                                        <br />

                                        <asp:Button ID="btnExcelCuaCar" runat="server" Text="GENERAR" CssClass="botonesGrandesFormularios" OnClick="btnExcelCuaCar_Click" Height="40px" Width="200px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="300px" Width="800px">
                                        <asp:GridView ID="grdCuadreCartera" runat="server" CssClass="mGrid" EmptyDataText="No hay Datos..."></asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
            </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1"
                    height="400px" width="700px" scrolling="auto"></iframe>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none;" />


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
