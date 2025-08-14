<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SEPSSocios.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>


<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <fieldset class="col-10 flex flex-just-s-between">
        <legend>REPORTES SEPS</legend>

        <div class="col-10 flex flex-just-s-between">
            <fieldset class="col-3">
                <legend>Socios</legend>

                <div class="flex flex-wrap">
                    <p class="col-10" style="margin-bottom: 10px;">Ingrese Rango de Fecha de ingreso:</p>
                    <div class="col-5 flex flex-align-items-center" style="margin-bottom: 10px;">
                        <p style="margin-right: 7px;">Inicio:</p>
                        <asp:TextBox ID="dpSoc1" style="margin-right: 4px;"
                            runat="server"
                            CssClass="configuracionControles"
                            Width="80px" AutoPostBack="True"                                      
                            ></asp:TextBox>

                        <asp:CalendarExtender ID="dpSoc1_CalendarExtender" 
                        runat="server"                                        
                        Format="dd/MM/yyyy" 
                        PopupButtonID="Image4"                                        
                        TargetControlID="dpSoc1" Enabled="True"></asp:CalendarExtender>

                        <asp:Image ID="Image4" runat="server" 
                            ImageUrl="~/Images/Calendar_scheduleHS.png" />

                        <asp:MaskedEditExtender ID="dpSoc1_MaskedEditExtender" 
                            runat="server" 
                            Mask="99/99/9999"
                            MaskType="Date"
                            TargetControlID="dpSoc1" 
                            Enabled="True"></asp:MaskedEditExtender>
                    </div>
                    <div class="col-5 flex flex-align-items-center" style="margin-bottom: 10px;">
                        <p style="margin-right: 7px;">Fin:</p>
                        <asp:TextBox ID="dpSoc2" style="margin-right: 4px;"
                            runat="server"
                            CssClass="configuracionControles"
                            Width="80px" AutoPostBack="True"                                      
                            ></asp:TextBox>

                         <asp:CalendarExtender ID="dpSoc2_CalendarExtender" 
                            runat="server"                                        
                            Format="dd/MM/yyyy" 
                            PopupButtonID="Image5"                                        
                            TargetControlID="dpSoc2" Enabled="True"></asp:CalendarExtender>
                        <asp:Image ID="Image5" runat="server" 
                            ImageUrl="~/Images/Calendar_scheduleHS.png" />

                            <asp:MaskedEditExtender ID="dpSoc2_MaskedEditExtender" 
                            runat="server" 
                            Mask="99/99/9999"
                            MaskType="Date"
                            TargetControlID="dpSoc2" 
                            Enabled="True"></asp:MaskedEditExtender>
                    </div>

                    <div class="flex flex-align-items-center col-10" style="margin-bottom: 10px;">
                        <p style="margin-right: 7px;">Fecha de Registro (Empresa):</p>
                        <asp:TextBox ID="txtFecReg" style="margin-right: 4px;"
                        runat="server"
                        CssClass="configuracionControles"
                        Width="80px" AutoPostBack="True"                                      
                        ></asp:TextBox>

                        <asp:CalendarExtender ID="txtFecReg_CalendarExtender" 
                        runat="server"                                        
                        Format="dd/MM/yyyy" 
                        PopupButtonID="Image1"                                        
                        TargetControlID="txtFecReg" Enabled="True"></asp:CalendarExtender>
                        <asp:Image ID="Image1" runat="server" 
                        ImageUrl="~/Images/Calendar_scheduleHS.png" />

                        <asp:MaskedEditExtender ID="MaskedEditExtender1" 
                        runat="server" 
                        Mask="99/99/9999"
                        MaskType="Date"
                        TargetControlID="txtFecReg" 
                        Enabled="True"></asp:MaskedEditExtender>
                    </div>

                    <asp:CheckBox ID="chkBaja" runat="server" Text="Descargar Archivo" Checked="true" CssClass="col-10 txt-medium flex flex-align-items-center" style="margin-bottom: 10px;" />

                    <div class="col-10" style="margin-bottom: 10px;"><asp:Button ID="cmdXML" runat="server" Text="Generar XML para Socios" OnClick="cmdXML_Click" Width="200px"/></div>

                    <asp:Label ID="lblMensaje" CssClass="col-10" runat="server" Text=""></asp:Label>
                </div>
            </fieldset>

            <fieldset class="col-3">
                <legend>Balance SFPS</legend>

                <div class="col-10 flex flex-wrap">
                    <asp:CheckBox ID="chkBaja1" runat="server" Text="Descargar Archivo" CssClass="col-10 flex flex-align-items-center txt-medium" Checked="true" style="margin-bottom: 10px;" />
                    <asp:DropDownList ID="ddlPeri1" CssClass="col-10 txt-medium" style="margin-bottom: 10px;" runat="server">
                        <asp:ListItem>Anual</asp:ListItem>
                        <asp:ListItem>Semestral</asp:ListItem>
                        <asp:ListItem>Trimestral</asp:ListItem>
                        <asp:ListItem>Mensual</asp:ListItem>
                        <asp:ListItem>Quincenal</asp:ListItem>
                        <asp:ListItem>Semanal</asp:ListItem>
                        <asp:ListItem>Diario</asp:ListItem>
                    </asp:DropDownList>
                    <div class="col-10" style="margin-bottom: 10px;"><asp:Button ID="cmdBalances" runat="server" Text="Generar XML para SFPS" CssClass="botonesFormularios" OnClick="cmdBalances_Click" Width="200px"/></div>
                    <asp:Label ID="lblMensaje1" runat="server" CssClass="col-10" Text=""></asp:Label>
                </div>
            </fieldset>

            <fieldset class="col-3">
                <legend>Balance EPS</legend>

                <div class="col-10 flex flex-wrap">
                    <asp:CheckBox ID="chkBaja2" runat="server" Text="Descargar Archivo" CssClass="col-10 flex flex-align-items-center txt-medium" style="margin-bottom: 10px;" Checked="true"/>
                    <asp:DropDownList ID="ddlPeri2" runat="server" CssClass="col-10 txt-medium" style="margin-bottom: 10px;">
                        <asp:ListItem>Anual</asp:ListItem>
                        <asp:ListItem>Semestral</asp:ListItem>
                        <asp:ListItem>Trimestral</asp:ListItem>
                        <asp:ListItem>Mensual</asp:ListItem>
                        <asp:ListItem>Quincenal</asp:ListItem>
                        <asp:ListItem>Semanal</asp:ListItem>
                        <asp:ListItem>Diario</asp:ListItem>
                    </asp:DropDownList>

                    <div class="col-10" style="margin-bottom: 10px;"><asp:Button ID="cmdEPS" runat="server" Text="Generar XML para EPS" CssClass="botonesFormularios" Width="200px" OnClick="cmdEPS_Click"/></div>

                    <asp:Label ID="lblMensaje2" runat="server" class="col-10" Text=""></asp:Label>
                </div>
            </fieldset>
        </div>
    </fieldset>


</asp:Content>

