<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CierreCajasServicios.aspx.cs" Inherits="Caja_CierreCajasServicios" Title="CierresCajas" MasterPageFile="~/principal.master" UICulture="es" Culture="es-MX" %>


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
                 <asp:Label ID="lblCodCierre" runat="server"></asp:Label>
                 <asp:Label ID="lblTipCodCierre" runat="server"></asp:Label>
                 <asp:Label ID="lblCodAnulacion" runat="server"></asp:Label>
                 <asp:Label ID="lblTipCodAnulacion" runat="server"></asp:Label>
                 <asp:Label ID="lblProcedimientoCierre" runat="server"></asp:Label>
             </div>             

             <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="CIERRES Y ANULACIONES DE CAJA PAGO DE SERVICIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>                     
            
              <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap">

                  <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CIERRES DE CAJA">
                       <ContentTemplate>                         
                            <div class="col-10 flex flex-just-center">
                                <div class="col-5 flex flex-just-center">
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                        <div class="col-3">
                                            <asp:Label ID="Label2" Font-Bold="true" runat="server" Text="Instituciones: "></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:DropDownList ID="ddlInstitucionesCierre" OnSelectedIndexChanged="ddlInstitucionesCierre_SelectedIndexChanged" AutoPostBack="true"
                                                Font-Bold="true" CssClass="txt-medium col-9" runat="server" AppendDataBoundItems="true" style="width: 100%;">
                                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>

                           <div class="col-10 flex flex-just-center">
                                <div class="col-5 flex flex-just-center">
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                        <div class="col-3">
                                            <asp:Label ID="Label3" Font-Bold="true" runat="server" Text="Fecha Cierre: "></asp:Label>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-5"></asp:TextBox>
                                            <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                            </asp:CalendarExtender>
                                            <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                            <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial" >
                                            </asp:MaskedEditExtender>
                                        </div>
                                    </div>
                                </div>
                            </div>

                           <div class="col-10 flex flex-just-center">
                                <div class="col-5 flex flex-just-center">
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                        <div class="col-3">
                                            <asp:Label ID="Label9" Font-Bold="true" runat="server" Text="Total a Cerrar Caja:"></asp:Label>
                                        </div>
                                        <div class="col-5">
                                             <asp:TextBox ID="txtTotalCierre" CssClass="col-7 txt-align-right" runat="server"></asp:TextBox> 
                                        </div>
                                    </div>
                                </div>
                            </div>

                        <div class="col-5 flex flex-just-center flex" style="margin: auto">                                                                  
                              <div class="col-5 caja">
                                        <asp:Button ID="btnConsultarValor" runat="server" CssClass="col-10" Text="Consultar Valor" OnClick="btnConsultarValor_Click" />    
                                  </div>
                               <div class="col-5 caja">
                                        <asp:Button ID="btnCerrarCaja" runat="server" CssClass="col-10" Text="Cerrar Caja" OnClick="btnCerrarCaja_Click" />             
                                   </div>                                
                        </div>
                            </ContentTemplate>
                      </asp:TabPanel>
                   <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="ANULACION DE CIERRE">
                       <ContentTemplate>                                
                           
                            <div class="col-10 flex flex-just-center">
                            <div class="col-5 flex flex-just-center">
                                <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label4" Font-Bold="true" runat="server" Text="Instituciones: "></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlInstitucionesAnulacion" OnSelectedIndexChanged="ddlInstitucionesAnulacion_SelectedIndexChanged" AutoPostBack="true"
                                            Font-Bold="true" CssClass="txt-medium col-9" runat="server" AppendDataBoundItems="true" style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>

                            <div class="col-12 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">         
                                    <div class="col-3 caja" style="text-align: center;">
                                        <asp:Label ID="Label5" runat="server" Text="Total para la anulación:"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtTotalAnulacion" CssClass="col-7 txt-align-right" runat="server"></asp:TextBox>              
                                        </div>
                                </div>


                                <div class="col-12 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">    
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAnularCaja" runat="server" Text="ANULAR CAJA" CssClass="col-10" OnClick="btnConsultar_Click"/>                       
                                        </div>
                                </div>
                       </ContentTemplate>
                    </asp:TabPanel>

                   </asp:TabContainer>

         </ContentTemplate>
     </asp:UpdatePanel>
</asp:Content>

