<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="MasterPopupSmall.master" EnableEventValidation="false" CodeFile="ReporteSociosClientes.aspx.cs" Inherits="ReporteSociosClientes"  UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp"%>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1"%>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2"%>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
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
         .auto-style2 {
             height: 79px;
         }
         .auto-style3 {
             height: 40px;
         }
        .auto-style4 {
            height: 21px;
        }
     </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
             <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td>
                        <div class="anchoPopup">
                            <div  id="PopupHeader">
                                <div class="TitlebarLeft">REPORTE DE SOCIOS Y CLIENTES</div>
                                <div class="TitlebarRight" onclick="cancel();">
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>

            <table width="100%">
                <tr>
                    <td style="height:330px; font-size:medium" align="center">
                        <table width="100%">
                            <tr>
                                <td class="auto-style3" align="center">

                                    <asp:Label ID="Label1" runat="server" Text="FECHA INICIAL: "></asp:Label>

                                </td>
                                <td align="center">
                                    <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True" Height="25px" Width="90px" Font-Bold="True"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                    <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                    </asp:MaskedEditExtender>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style3" align="center">

                                    <asp:Label ID="Label2" runat="server" Text="FECHA FINAL: "></asp:Label>

                                </td>
                                <td align="center">
                                    <asp:TextBox ID="txtFechaFinal" runat="server" AutoPostBack="True" Height="25px" Width="90px" Font-Bold="True"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                    <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                    </asp:MaskedEditExtender>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style3" align="center">

                                    <asp:Button ID="btnGenerarZip" runat="server" Text="GENERAR ZIP" CssClass="botonesFormularios" OnClick="btnGenerarZip_Click" Height="50px" Width="200px" />

                                </td>
                                <td align="center">

                                    <asp:Button ID="btnGenerarExcel" runat="server" Text="GENERAR EXCEL" CssClass="botonesFormularios" OnClick="btnGenerarExcel_Click" Height="50px" Width="200px" />

                                </td>
                            </tr>
                        </table>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:Label ID="Label3" runat="server" Text="Cierre de Estructura"></asp:Label>
                                    <br />
                                    <asp:Button ID="btnCierreStruc" runat="server" Text="CERRAR" CssClass="botonesGrandesFormularios" Height="35px" OnClick="btnCierreStruc_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>               
            </table>
            <table width="100%">
                <tr>
                    <td>

                        <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>