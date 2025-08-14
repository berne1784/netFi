<%@ Page Language="C#" Title="ConciliacionServicios" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ConciliacionServicios.aspx.cs" Inherits="Caja_ConciliacionServicios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <input type="hidden" id="scrollPosPagos" name="scrollPosPagos" value="0" runat="server"/>
     <asp:UpdatePanel ID="UpdatePanel1" runat="server" style="max-height: 100%;padding-top: 20px;padding-bottom: 130px;">
         <ContentTemplate>
             <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
             <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

             <div style="display: none">
                 <asp:Label ID="lblCodConciliacion" runat="server"></asp:Label>
                 <asp:Label ID="lblTipCodConciliacion" runat="server"></asp:Label>

             </div>

             <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="CONCILIACIÓN DE SERVICIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
             </div>

             <div class="col-10 flex flex-just-center">
                <div class="col-5 flex flex-just-center">
                    <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" Font-Bold="true" runat="server" Text="Instituciones: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlInstituciones" Font-Bold="true" CssClass="txt-medium col-9" runat="server" AppendDataBoundItems="true" style="width: 100%;">
                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-just-center flex">
                <div class="col-4 caja" style="margin-top: 5px">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                        <div class="col-2">
                            <asp:Label ID="Label3" Font-Bold="true" runat="server" Text="Fecha Conciliación: "></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                            <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                            </asp:MaskedEditExtender>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Button ID="btnGenerar" runat="server" Text="GENERAR ARCHIVO" CssClass="col-10" OnClick="btnGenerar_Click" />
                        </div>
                    </div>
                </div>
            </div>

         </ContentTemplate>
     </asp:UpdatePanel>
</asp:Content>

