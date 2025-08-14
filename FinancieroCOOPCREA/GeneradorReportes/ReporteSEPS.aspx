<%@ Page Language="C#" MasterPageFile="~/MasterPopup.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ReporteSEPS.aspx.cs" Inherits="ReporteSEPS" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp"%>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1"%>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2"%>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
     <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script languaje="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }
        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkayG').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelG').click();
        }
    </script>

     <style type="text/css">
         .auto-style1 {
             height: 22px;
         }
         .auto-style2 {
             height: 50px;
         }
         .auto-style3 {
             height: 14px;
         }
     </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager> <%--36000--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
             <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td>
                         <div class="anchoPopup">
                            <div  id="PopupHeader">
                                <div class="TitlebarLeft">REPORTES SEPS</div>
                                <div class="TitlebarRight" onclick="cancel();">
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>

            <table width="100%" style="font-size:small">
                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td>
                                    
                                    <asp:Label ID="Label1" runat="server" Text="SELECCIONE REPORTE"></asp:Label>
                                    
                                </td>
                                <td>

                                    <asp:CheckBox ID="chkbtodos" runat="server" Text="Marcar Todos" OnCheckedChanged="chkbtodos_CheckedChanged" Visible="False" />

                                </td>
                            </tr>
                        </table>
                        <table width="100%">
                            
                             <tr>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb1" runat="server" Text="R01" OnCheckedChanged="chkb1_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label5" runat="server" Text="(Sujetos de Riesgo)"></asp:Label>

                                </td>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb7" runat="server" Text="R07" OnCheckedChanged="chkb7_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label11" runat="server" Text="(Garantias Reales)"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb2" runat="server" Text="R02" OnCheckedChanged="chkb2_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label6" runat="server" Text="(Operaciones Concedidas)"></asp:Label>

                                </td>
                                <td>

                                    <asp:CheckBox ID="chkb8" runat="server" Text="R08" OnCheckedChanged="chkb8_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label12" runat="server" Text="(Bienes Adjudicados)"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb3" runat="server" Text="R03" OnCheckedChanged="chkb3_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label7" runat="server" Text="(Operaciones Anteriores)" Enabled="False"></asp:Label>

                                </td>
                                <td>

                                    <asp:CheckBox ID="chkb9" runat="server" Text="R09" OnCheckedChanged="chkb9_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label13" runat="server" Text="(Titulos valores adjudicados)"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb4" runat="server" Text="R04" OnCheckedChanged="chkb4_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label8" runat="server" Text="(Saldos de Operaciones)"></asp:Label>

                                </td>
                                <td class="auto-style1">

                                    <asp:CheckBox ID="chkb20" runat="server" Text="R20" OnCheckedChanged="chkb20_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label14" runat="server" Text="(Apertura Tarjetas de Credito)"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb5" runat="server" Text="R05" OnCheckedChanged="chkb5_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label9" runat="server" Text="(Cancelaciones y c. de calific)"></asp:Label>

                                </td>
                                <td>

                                    <asp:CheckBox ID="chkb21" runat="server" Text="R21" OnCheckedChanged="chkb21_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label15" runat="server" Text="(Consumo Tarjetas de Credito)"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td class="auto-style2">

                                    <asp:CheckBox ID="chkb6" runat="server" Text="R06" OnCheckedChanged="chkb6_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label10" runat="server" Text="(Garantes y Codeudores)"></asp:Label>

                                </td>
                                <td>

                                    <asp:CheckBox ID="chkb22" runat="server" Text="R22" OnCheckedChanged="chkb22_CheckedChanged" AutoPostBack="True" />

                                    <asp:Label ID="Label16" runat="server" Text="(Provisiones Tarjetas de Credito)"></asp:Label>

                                </td>
                            </tr>
                             <tr>
                                <td>

                                </td>
                                <td>

                                </td>
                            </tr>
                             <tr>
                                <td>

                                </td>
                                <td>

                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <table width="100%">
                            <tr>
                                <td class="auto-style2">

                                    <asp:Label ID="Label2" runat="server" Text="FECHA INICIAL : "></asp:Label>

                                </td> 
                                <td>
                                    <asp:TextBox ID="txtFechaInicial" runat="server"></asp:TextBox>
                                                                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaInicial">
                                                                            </asp:CalendarExtender>
                                                                            <asp:Image ID="Image2" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                                            <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                                            </asp:MaskedEditExtender>
                                </td>                               
                            </tr>
                             <tr>
                                <td class="auto-style2">

                                    <asp:Label ID="Label3" runat="server" Text="FECHA FINAL : "></asp:Label>

                                </td> 
                                 <td>
                                      <asp:TextBox ID="txtFechaFinal" runat="server"></asp:TextBox>
                                                                            <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFechaFinal">
                                                                            </asp:CalendarExtender>
                                                                            <asp:Image ID="Image3" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                                            <asp:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                                            </asp:MaskedEditExtender>
                                 </td>                               
                            </tr>                            
                            <tr>
                                <td>

                                    <asp:CheckBox ID="chbxproteger" runat="server" Text="Proteger Archivo" Visible="False" />

                                </td>
                                <td>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label4" runat="server" Text="CONTRASEÑA : " Visible="False"></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="tbxpass" runat="server" Visible="False"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    &nbsp;</td>
                                <td>

                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td>

                                </td>
                                <td>

                                    &nbsp;</td>
                            </tr>
                        </table>
                        <table width="100%">
                            <tr>
                                <td>

                                    &nbsp;</td>
                                <td>

                                    <asp:Button ID="btnGenerarZip" runat="server" OnClick="btnGenerarZip_Click" Text="GENERAR .ZIP" CssClass="botonesFormularios" Height="30px" Width="150px" />

                                </td>
                                <td>

                                    <asp:Button ID="btnExcel" runat="server" Text="GENERAR EXCEL" OnClick="btnExcel_Click" CssClass="botonesFormularios" Height="30px" Width="150px" />

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    

                                </td>
                                <td>
                                    
                                </td>
                            </tr>
                        </table>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:Label ID="Label18" runat="server" Text="CERRAR ESTRUCTURAS E HISTORICO"></asp:Label>
                                    <br />
                                    <asp:Button ID="btnGenerarHistorico" runat="server" Text="GENERAR" CssClass="botonesFormularios" OnClick="btnGenerarHistorico_Click" />
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td class="auto-style3">

                        <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblRuta" runat="server"></asp:Label>

                        <asp:Label ID="Label17" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>