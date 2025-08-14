<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ConciliacionCertificados.aspx.cs" Inherits="Caja_ConciliacionCertificados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>
<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">

                <div class="col-10">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label1" runat="server" Text="REPORTE CONCILIACION DE CERTIFICADOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-center caja flex-align-items-center">
                        <asp:Panel ID="PnlChk" CssClass="col-10 flex flex-wrap flex-just-center" runat="server">
                            <div class="col-6 flex flex-wrap flex-just-s-between">
                            </div>
                        </asp:Panel>
                       <%-- <div class="col-7 flex">
                            <asp:Label ID="lblcodsucursal" runat="server" Text="Sucursales"></asp:Label>
                            <asp:TextBox ID="txtcodsucursal" runat="server" AutoPostBack="True" CssClass="col-1" OnTextChanged="txtcodsucursal_TextChanged" TabIndex="3" Style="margin-right: 3px;"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" runat="server" AutoPostBack="True" CssClass="col-3" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged">
                            </asp:DropDownList>

                        </div>--%>
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="Label3" runat="server" Text="FECHA INICIAL : "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-3" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="Label2" runat="server" Text="FECHA FINAL: " Visible="false"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-3" Font-Bold="True" Visible="false"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server"  Enabled ="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" Visible="false"/>
                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                </asp:MaskedEditExtender>
                            </div>

                        </div>
                        <div class="col-6 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5 caja">
                                <asp:Button ID="btnGenerarPDF" runat="server" OnClick="btnGenerarPDF_Click" Text="GENERAR PDF" CssClass="col-10" />
                            </div>
                            <div class="col-5 caja">
                                <asp:Button ID="btnExcel" runat="server" OnClick="btnGenExcel_Click" Text="GENERAR EXCEL" CssClass="col-10" />
                            </div>
                        </div>


                        <div class="col-10" style="display: none">
                            <asp:Label ID="lblDia" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblMes" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblAnio" runat="server" Visible="False"></asp:Label>


                            <asp:Label ID="lblar1" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr2" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr3" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblr4" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>


        </ContentTemplate>
         <Triggers>
            <asp:PostBackTrigger ControlID="btnGenerarPDF"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
