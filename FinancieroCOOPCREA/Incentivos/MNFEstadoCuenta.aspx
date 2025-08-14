<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MNFEstadoCuenta.aspx.cs" Inherits="Incentivos_MNFEstadoCuenta" UICulture="es" Culture="es-MX" %>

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

        function NewExpanseOkayi() {

            document.getElementById('<%= txtCodSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtCodSocio.ClientID %>').value = "";

        }

        function ImpReporte(url) {
            window.returnValue = undefined;
            var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
            var WindowObject = window.open(url, window, WinSettings);
            //WindowObject.close();
        }

    </script>
    <style type="text/css">
        .auto-style40 {
            width: 540px;
        }

        .EstiloLabel1 {
            Font-Size: 13pt;
            color: #000066;
            font-weight: bold;
        }

         .EstiloCajaTextos {
            font-weight: bold;
            Font-Size: 12pt;
            color: #000066;
            background: #FFFF66;
        }

    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="ESTADO DE CUENTA" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td class="auto-style40">
                        <fieldset style="width:530px">
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label2" runat="server" Text="SOCIO: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtCodSocio" runat="server" Width="70px" AutoPostBack="True" OnTextChanged="txtCodSocio_TextChanged" CssClass="EstiloCajaTextos"></asp:TextBox>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtNombresSocio" runat="server" Width="380px" Enabled="False" CssClass="EstiloCajaTextos"></asp:TextBox>

                                </td>
                                <td>
                                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />

                                    <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                        BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                        PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                        TargetControlID="btnBuscaSocio">
                                    </asp:ModalPopupExtender>

                                    <div class="popup_Buttons" style="display: none">
                                        <input id="btnOkay_1" value="Done" type="button" />
                                        <input id="btnCancel_1" value="Cancel" type="button" />
                                        <input id="btnCanceli" value="Cancel" type="button" />
                                        <input id="btnOkayi" value="Cancel" type="button" />
                                    </div>

                                    <div id="Div1" style="display: none;">

                                        <iframe id="Iframe4"
                                            frameborder="0"
                                            src="ListadoSocioPopupIngre.aspx?tipo=1"
                                           scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                                    </div>
                                    <input id="Hiddeni" type="hidden" />
                                    <input id="Nombre" type="hidden" />
                                </td>
                                <td>
                                    <asp:Button ID="Button1" runat="server" Text="Button" Style="Display: none; height: 26px" OnClick="Button1_Click" />
                                </td>
                            </tr>
                        </table>
                        
                        <table>
                            <tr>
                                <td>
                                    <fieldset style="width:260px">
                                    <table>
                                        <tr>
                                            <td>

                                                <asp:Label ID="Label3" runat="server" Text="Cédula: "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtCedula" runat="server" Enabled="False"></asp:TextBox>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>

                                                <asp:Label ID="Label4" runat="server" Text="Sucursal: "></asp:Label>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodSucursal" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtDesSucursal" runat="server" Enabled="False"></asp:TextBox>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>

                                                <asp:Label ID="Label5" runat="server" Text="Agencia: "></asp:Label>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodAgencia" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtDesAgencia" runat="server" Enabled="False"></asp:TextBox>

                                            </td>
                                        </tr>
                                    </table>
                                        </fieldset>
                                </td>
                                <td>
                                    <fieldset style="width:180px">
                                    <table>
                                        <tr>
                                            <td>

                                                <asp:Label ID="Label6" runat="server" Text="Fecha Inicial: "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtFechaIni" runat="server" Width="75px"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaIni_CalendarExtender" runat="server" 
                                                        Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3"
                                                        TargetControlID="txtFechaIni">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image3" runat="server" 
                                                        ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>

                                                <asp:Label ID="Label7" runat="server" Text="Fecha Final: "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtFechaFin" runat="server" Width="75px"></asp:TextBox>
                                                <asp:CalendarExtender ID="txtFechaFin_CalendarExtender" runat="server" 
                                                        Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image4"
                                                        TargetControlID="txtFechaFin">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="Image4" runat="server" 
                                                        ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                            </td>
                                        </tr>
                                    </table>
                                        </fieldset>
                                </td>
                                <td align="center">
                                    <fieldset style="width:70px">
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/icon/buscar.png" Width="45px" OnClick="ImageButton1_Click" ToolTip="Buscar" />
                                    <br />
                                    <asp:Label ID="Label12" runat="server" Text="Buscar"></asp:Label>
                                        </fieldset>
                                </td>
                            </tr>
                        </table>
</fieldset>
                    </td>
                    <td valign="middle">
                        <fieldset style="width: 555px">
                            <table width="100%">
                                <tr>
                                    <td align="center">
                                        <fieldset style="width: 100px">
                                            <asp:Label ID="Label11" runat="server" Text="Saldo Inicial" Font-Size="12pt"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblSaldoInicial" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                        </fieldset>
                                    </td>
                                    <td align="center">
                                        <fieldset style="width: 125px">
                                            <asp:Label ID="Label9" runat="server" Text="Total Ingresos" Font-Size="12pt"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblTotalIngresos" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                        </fieldset>
                                    </td>
                                    <td align="center">
                                        <fieldset style="width: 125px">
                                            <asp:Label ID="Label10" runat="server" Text="Total Egresos" Font-Size="12pt"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblTotalEgresos" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                        </fieldset>
                                    </td>
                                    <td align="center">
                                        <fieldset style="width: 125px">
                                            <asp:Label ID="Label8" runat="server" Text="Saldo Total" Font-Bold="True" Font-Size="12pt"></asp:Label>
                                            <br />
                                            <asp:Label ID="lblSaldoTotal" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td>
                        <asp:DataList ID="DataList1" runat="server" OnSelectedIndexChanged="DataList1_SelectedIndexChanged">
                            <HeaderTemplate>
                                <tr>
                                    <td style="border: 1px solid black; width: 90px; height: 20px" align="center" bgcolor="#3399ff">
                                        <asp:Label ID="lblFecha" runat="server" Text="FECHA TRANSA."></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 90px" align="center" bgcolor="#3399ff">
                                        <asp:Label ID="lblTran" runat="server" Text="COD. INCEN./OBS"></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 150px" align="center" bgcolor="#3399ff">
                                        <asp:Label ID="lblConcepto" runat="server" Text="DES. INCEN./OBS"></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 67px" align="center" bgcolor="#3399ff">
                                        <asp:Label ID="Label2" runat="server" Text="INGRESOS"></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 58px" align="center" class="style10" bgcolor="#3399ff">
                                        <asp:Label ID="Label3" runat="server" Text="EGRESOS"></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 86px" align="center" class="style10" bgcolor="#3399ff">
                                        <asp:Label ID="Label4" runat="server" Text="SALDO TRANSA."></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 95px" align="center" class="style10" bgcolor="#3399ff">
                                        <asp:Label ID="Label5" runat="server" Text="# COMPROBANTE"></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 282px" align="center" class="style10" bgcolor="#3399ff">
                                        <asp:Label ID="Label14" runat="server" Text="OBSERVACIONES"></asp:Label>
                                    </td>
                                    <td style="border: 1px solid black; width: 94px" align="center" class="style10" bgcolor="#3399ff">
                                        <asp:Label ID="Label15" runat="server" Text="AUDITORIA"></asp:Label>
                                    </td>
                                </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                            </ItemTemplate>
                        </asp:DataList>
                        <div style="OVERFLOW: auto; WIDTH: 1038px; HEIGHT: 180px">
                            <asp:Panel ID="Panel2" runat="server">
                                <table style="width: 100%; border-collapse: collapse;" id="centrarBloque"
                                    bgcolor="White">
                                    <asp:DataList ID="dtLstTransaccion" runat="server"
                                        OnItemDataBound="dtLstTransaccion_ItemDataBound">
                                        <ItemTemplate>
                                            <tr>
                                                <td style="border: 1px solid black; width: 92px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblFecha" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_TRANSA")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 98px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblIdTran" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_INCENT_OBSEQUIO")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 157px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblTran" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "DESC_INCENT_OBSEQUIO")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 70px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblIdConcepto" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "INGRESOS")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 60px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblConcepto" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "EGRESOS")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 90px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblTransaccion" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "SALDO_TRANSA")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                    <asp:Label ID="lblEfecIng" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "COMPROBANTE")%> '></asp:Label>
                                                </td>
                                                <td style="border: 1px solid black; width: 300px" bgcolor="#ffffff">
                                                    <asp:Label ID="Label13" runat="server"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                </td>

                                                <td style="border: 1px solid black; width: 100px" bgcolor="#ffffff">
                                                    <asp:Image ID="ImageButtonDetalles" runat="server" ImageUrl="~/Images/find.png"
                                                        Width="18px" Style="cursor: pointer;" />
                                                    <asp:PopupControlExtender ID="PopupDetalles" runat="server"
                                                        DynamicServiceMethod="GetDynamicContent"
                                                        DynamicContextKey='<%#Eval("FECHA_SISTEMA") + "$" + Eval("USUARIO") + "$" + Eval("TERMINAL") + "$" + Eval("NUM_MOVIMIENTO") + "$"%>'
                                                        TargetControlID="ImageButtonDetalles"
                                                        Position="Right"
                                                        DynamicControlID="detallesgridPanel"
                                                        PopupControlID="detallesgridPanel">
                                                    </asp:PopupControlExtender>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </table>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="detallesgridPanel" runat="server" 
                  style="display:none; background-color:#FFFFCC; 
                  font-size:11px; border:solid 1px Black;">
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
