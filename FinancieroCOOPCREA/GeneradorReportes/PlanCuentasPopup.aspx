<%@ Page Language="C#" MasterPageFile="MasterPopupSmall.master" AutoEventWireup="true" CodeFile="PlanCuentasPopup.aspx.cs" Inherits="PlanCuentas" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script languaje="javascript" type="text/javascript">
   
        //function ValidNum(e) {
        //    var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
        //    return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        //}
        
        //function mostrarMensaje(me) {
        //    window.parent.document.getElementById('Hiddeni').value = me;
        //    window.parent.document.getElementById('btnOkayi').click();
        //}
        //function cancel() {
        //    window.parent.document.getElementById('btnCanceli').click();
        //}



        //function CancelarG() {
        //}
     </script> 

</asp:Content>

<asp:Content ID="Conten2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td>
                        <div class="anchoPopupSmall">
                            <div id="PopupHeader">
                                <div class="TitlebarLeft">PLAN DE CUENTAS</div>
                               <%-- <div class="TitlebarRight" onclick="cancel();"></div>--%>
                            </div>

                        </div>

                    </td>
                </tr>
            </table>

            <table width="100%">
                <tr>
                    <td>
                       <fieldset>
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto" Width="554px" Height="150px">
                            <asp:GridView ID="grdPlanCuentas" runat="server" CssClass="mGrid" Width="537" AutoGenerateColumns="False" OnSelectedIndexChanged="grdPlanCuentas_SelectedIndexChanged">
                                <Columns>
                                    <asp:TemplateField HeaderText="NUM. CTA.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodCuenta" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("cue_codigo") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    <asp:TemplateField HeaderText="DESCRIPCION">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuenDes" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("cue_descripcion") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TIPO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCueGrupoMov" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("cue_grup_mov") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    
                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                </Columns>
                                <SelectedRowStyle BorderColor="Yellow" BorderStyle="Solid" />
                            </asp:GridView>
                        </asp:Panel>
                      </fieldset>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                      <fieldset>
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:Label ID="Label1" runat="server" Text="Número Cuenta : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtNumCuenta" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                   
                                    <asp:Label ID="Label2" runat="server" Text="Nombre Cuenta : "></asp:Label>
                                   
                                </td>
                                <td>

                                    <asp:TextBox ID="txtNomCuenta" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                        </table>
                       </fieldset>

                        
                       <fieldset>
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:RadioButton ID="rbMovimiento" runat="server" Text="Movimiento" AutoPostBack="True" Checked="True" OnCheckedChanged="rbMovimiento_CheckedChanged" />

                                </td>
                                <td>

                                    <asp:RadioButton ID="rbGrupo" runat="server" Text="Grupo" AutoPostBack="True" OnCheckedChanged="rbGrupo_CheckedChanged" />

                                </td>
                                <td>

                                    <asp:RadioButton ID="rbTodo" runat="server" Text="Todo" AutoPostBack="True" OnCheckedChanged="rbTodo_CheckedChanged" />

                                </td>
                            </tr>
                        </table>
                       </fieldset>
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Button ID="btnAceptar" runat="server" Text="ACEPTAR" OnClick="btnAceptar_Click" CssClass="botonesFormularios" Height="30px" Width="100px" />
                                </td>
                                <td>
                                    <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" OnClick="btnBuscar_Click" CssClass="botonesFormularios" Height="30px" Width="100px" />
                                </td>
                                <td>

                                    <asp:Button ID="btnSalir" runat="server" CssClass="botonesFormularios" Height="30px" OnClick="btnSalir_Click" Text="Salir" Width="100px" />

                                </td>
                            </tr>
                           
                        </table>

                    </td>
                    <td valign="middle" align="center">
                      <fieldset>
                       <asp:Panel ID="Panel2" runat="server" Height="100px">
                        <table width="100%">
                            <tr>
                                <td align="center">

                                    <asp:Label ID="Label3" runat="server" Text="Periodo Contable"></asp:Label>

                                </td>                                
                            </tr>
                            <tr>
                                <td align="center">

                                    <asp:Label ID="lblPeriodo" runat="server"></asp:Label>

                                </td>
                            </tr>
                        </table>
                      </asp:Panel>
                     </fieldset>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>

                        <asp:Label ID="lblNumCuentaI" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNomCuentaI" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblOpciones" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblI" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblF" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNumCuentaF" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNomCuentaF" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCod" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
            </table>
           <%-- <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel1" Drag="true" OkControlID="btnOkay1" PopupControlID="PanelRepEsp" TargetControlID="LinkButton1">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay1" value="Done" type="button" />
                        <input id="btnCancel1" value="Cancel" type="button" />
                    </div>

                    <div id="PanelRepEsp" style="display: none;">
                        <iframe id="Iframe1" runat="server" frameborder="0"
                            height="650px" width="750px" scrolling="auto"></iframe>--%>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>