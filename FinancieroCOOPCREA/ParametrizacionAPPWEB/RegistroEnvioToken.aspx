<%@Page Language="C#" Title="Registro Envio Token" EnableEventValidation="false" MasterPageFile="~/principal.master"  AutoEventWireup="true" CodeFile="RegistroEnvioToken.aspx.cs" Inherits="ParametrizacionAPPWEB_RegistroEnvioToken" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server"> 
     <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script language="javascript" type="text/javascript">
        function cargardatos() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
             __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
        function Cancelari() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = "";
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
               <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
          
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Registro de Envio de TOKEN APP/WEB" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
             </div>
      <!--DATOS DEL SOCIO-->
                        <div class="col-5 flex flex-wrap flex-just-center flex-align-items-center caja" style="margin: auto;">
                            <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2;">
                                <asp:Label ID="Label37" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label26" runat="server" Text="Código Socio: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-3" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                    <input id="Hiddeni" type="hidden" />
                                    <asp:Label ID="lblFechaRegistroSocio" Visible="false" runat="server" Text="Label"></asp:Label>
                                </div>
                            </div>       
                            
                            <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                             <div class="col-2" style="margin-top: 5px">
                                <asp:Label ID="Label3NID" runat="server" Text="Número de Id: "></asp:Label>
                            </div>
                            <div class="col-8" style="margin-top: 5px">
                                <asp:TextBox ID="txtNumeroId" runat="server" CssClass="col-3" AutoPostBack="True" ReadOnly="True"></asp:TextBox>
                            </div>   
                                </div>
                                                        
                            <!--DATOS PERSONA NATURAL-->
                            <asp:Panel ID="pnlNatural" runat="server" CssClass="flex flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-2" style="margin-top: 5px">
                                    <asp:Label ID="Label43" runat="server" Text="Nombres: "></asp:Label>
                                </div>
                                <div class="col-8" style="margin-top: 5px">
                                    <asp:TextBox ID="txtNombres" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label44" runat="server" Text="Apellido Pat.: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtApellidoPat" CssClass="col-10" runat="server" ReadOnly="True"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label45" runat="server" Text="Apellido Mat.: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtApellidoMat" CssClass="col-10" runat="server" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:Panel>

                            <!--DATOS PERSONA JURIDICA-->
                            <asp:Panel ID="pnlJuridico" runat="server" CssClass="flex flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2" style="margin-top: 5px">
                                    <asp:Label ID="Label46" runat="server" Text="Razon Social: "></asp:Label>
                                </div>
                                <div class="col-8" style="margin-top: 5px">
                                    <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                                </div>
                                    </div>

                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2" style="margin-top: 5px">
                                        <asp:Label ID="Label47" runat="server" Text="Fecha Constitución: "></asp:Label>
                                    </div>
                                    <div class="col-8" style="margin-top: 5px">
                                        <cc1:DatePicker ID="txtFechaConst" runat="server" Width="85px" Enabled="false" />
                                    </div>
                                </div>

                                 

                            </asp:Panel>

                            <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 20px">
                                    <div class="col-5" style="text-align: right; padding-right: 5%;">
                                             <asp:Label ID="Label4" runat="server" Text="Modo de envio actual de token: "></asp:Label>
                                        </div>
                                        <div class="col-5">
                                           <asp:Label ID="lblModoEnvio" runat="server" style="font-weight: bold; font-size: unset;"></asp:Label>
                                        </div>                                    
                                    </div>
                           

                                 
                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                        <asp:Label ID="Label2" runat="server" Text="Cambiar Modo de Envio de TOKEN" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    
                                   

                                    
                                    <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 20px">
                                        <div class="col-5" style="text-align: right; padding-right: 5%;">
                                             <asp:RadioButton ID="chkSMS" runat="server" Text="         SMS" GroupName="tipovivi" AutoPostBack="True" Font-Bold="true" CssClass="txt-small"/>
                                        </div>
                                        <div class="col-5">
                                           <asp:RadioButton ID="chKEMAIL" runat="server" Text="     EMAIL" GroupName="tipovivi" AutoPostBack="True" Font-Bold="true" CssClass="txt-small" />
                                        </div>
                                    </div>

                                     <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 20px">
                                        <div class="col-3" style="margin-top: 5px; text-align: right; padding-right: 5%;">
                                            <asp:Label ID="Label3" runat="server" Text="Observaciones: "></asp:Label>
                                        </div>
                                        <div class="col-7" style="margin-top: 5px">
                                            <asp:TextBox ID="txtObservaciones" runat="server" CssClass="col-10"></asp:TextBox>
                                        </div>
                                    </div>

                                </div> 

                             <div class="col-6 caja" style="margin-top: 20px; ">
                                 <asp:Button ID="btnCambiar" runat="server" Text="Realizar Cambio" CssClass="col-10 txt-small" OnClick="btnCambiar_Click"/>
                             </div>

                            <div class="col-6 caja" style="margin-top: 20px; ">
                                 <asp:Button ID="btnImpDocumentpPdf" runat="server" Text="PDF" CssClass="col-10 txt-small" OnClick="btnImpDocumentpPdf_Click"/>
                             </div>

   <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />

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
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

              </ContentTemplate>
         <Triggers>
            <asp:PostBackTrigger ControlID="btnImpDocumentpPdf" />
        </Triggers>
        </asp:UpdatePanel>
</asp:Content>