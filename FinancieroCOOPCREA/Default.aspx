<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="login" Culture="es-ES" UICulture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    <title>Sistema Financiero</title>
    <link type="text/css" href="Styles/estilos.css" rel="stylesheet" />
</head>
<body>
    <script>
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }
    </script>

    <div class="login">
        <form id="form1" class="form" runat="server" style="padding-bottom: 0; margin: 15px 0; max-width: 400px;">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel1" class="flex j-space" runat="server">
                <ContentTemplate>
                    <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
                    <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />

                    <span class="container-login-logo col-big">
                        <img id="imagenLogin" class="col-big" style="display: block; max-width: 210px; margin: 0 auto;" src="imagenes/logoCoopCREA.png" alt="vimasistem" />
                    </span>
                    <div class="col-big center">

                        <div id="srblSelec" runat="server" class="col-big">
                            <asp:Label ID="Label3" runat="server" Text="Contraseña de Registro" Font-Bold="true" ForeColor="White" CssClass="col-big lbl-form label"></asp:Label>
                        </div>

                        <div id="sPasswordFinanUni" runat="server" class="col-big">
                            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" autocomplete="off" CssClass="col-big lbl-form label" placeholder="Contraseña"></asp:TextBox>
                            <asp:Button ID="btnConfirmar" runat="server" Text="OK" CssClass="botonesAbrePopUp btn naranja pointer" OnClick="btnConfirmar_Click" />
                        </div>
                    </div>

                    <div class="col-big">
                        <p class="col-big lbl-form" id="sNomEmp" style="display: none;" runat="server">Empresa:</p>
                        <br>
                        <div id="sNomEmp1" runat="server">

                            <asp:DropDownList ID="cmbEmpresa" runat="server" AutoPostBack="True" CssClass="col-big input-form" Style="text-align: center; color: #0362a6; font-weight: bold;"
                                OnSelectedIndexChanged="cmbEmpresa_SelectedIndexChanged">
                            </asp:DropDownList>

                        </div>
                    </div>
                    <p style="width: 100%; display: block; height: 5px;"></p>
                    <div class="col-medium">

                        <p class="col-big lbl-form" id="sNomSuc" runat="server">Sucursal:</p>
                        <div id="sNomSuc1" runat="server">
                            <asp:DropDownList ID="cmbSucursal" runat="server" AutoPostBack="True" CssClass="col-big input-form" OnSelectedIndexChanged="cmbSucursal_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>

                    </div>
                    <div class="col-medium">

                        <p class="col-big lbl-form" id="sNomAgen" runat="server">Agencia:</p>
                        <p class="col-big lbl-form flex" style="color: #00317b; font-size: 16px; margin-top: -10px;" id="sNomAgen1" runat="server">
                            <asp:Label ID="lblAgencia" runat="server"></asp:Label>
                            <asp:Label ID="lblCodAgencia" runat="server"></asp:Label>
                        </p>

                    </div>
                    <div class="col-big lbl-form" id="sPeriodos" runat="server">

                        <asp:ListBox ID="lstPeriodos" runat="server" CssClass="col-big input-form"></asp:ListBox>
                        <p style="width: 100%; display: block; height: 5px;"></p>
                        <div id="sPeridosAnt" runat="server" class="col-big flex a-center">
                            <asp:Label ID="Label2" runat="server" Text="Periodos Anteriores:" CssClass="lbl-form" Style="font-size: 15px;"></asp:Label>
                            <asp:CheckBox ID="chkPerAnteriores" Style="margin: 3px; margin-bottom: -8px;" runat="server" AutoPostBack="True" Text="" />
                        </div>

                    </div>
                    <div class="col-medium">
                        <p class="col-big lbl-form" id="sUser" runat="server">Usuario:</p>
                        <div id="sUser1" runat="server">
                            <asp:DropDownList ID="cmbUsuarios" runat="server" CssClass="col-big input-form">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-medium">
                        <p class="col-big lbl-form" id="sContrasena" runat="server">Contraseña:</p>
                        <div id="sConttrasena1" runat="server">
                            <asp:TextBox ID="txtPassword" runat="server" autocomplete="off" CssClass="col-big input-form" TextMode="Password" />
                        </div>
                    </div>

                    <p style="width: 100%; display: block; height: 5px;"></p>
                    <div class="col-big lbl-form" id="forzarCierre" runat="server">
                        <div class="col-big flex a-center">
                            <asp:Label ID="Label1" runat="server" Text="Forzar cierre sesiones V4:" CssClass="lbl-form" Style="font-size: 15px;"></asp:Label>
                            <asp:CheckBox ID="chkCerrarSesionesV4" Style="margin: 3px; margin-bottom: -8px;" runat="server" AutoPostBack="True" Text="" />
                        </div>
                    </div>


                    <p style="width: 100%; display: block; height: 5px;"></p>
                    <div class="col-big flex j-center" id="sBtnIngresar" runat="server">
                        <asp:Button ID="cmdAceptar" runat="server" CssClass="btn naranja pointer" OnClick="cmdAceptar_Click" Text="Entrar" />
                    </div>
                    <td class="centrarTxt" style="display: none;" colspan="2">
                        <asp:Label ID="lblMensaje" Style="display: none;" runat="server" CssClass="col-big description txt-medium center" Text="Label"></asp:Label>
                        <asp:TextBox ID="txtArchivo" runat="server" Style="display: none" CssClass="col-big description txt-medium" TextMode="MultiLine"></asp:TextBox>
                    </td>
                    <div class="col-big center">
                        <asp:Label ID="lblIpMaquina" runat="server" Visible="False" CssClass="col-big description txt-medium"></asp:Label>
                    </div>
                    <asp:Label ID="lblCodigoIns" runat="server" Visible="False" CssClass="col-big description txt-medium"></asp:Label>

                    <a class="description txt-medium center col-big" href="http://vimasistem.com/" target="_blank" style="color: #FFFFFF; font-size: 11px;">
                        <img style="max-width: 130px;" src="imagenes/Logo.png">
                        Cia. Ltda.
                        <p class="col-big">Analisis, desarrollo y gestion en proyectos de software.</p>
                    </a>

                    <div style="display:none">
                        <asp:Label ID="lblMensajeInformativo" runat="server"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlActividad" runat="server" CssClass="modal">
                        <div id="Div2" runat="server" class="modal-container" style="min-width: 500px;">
                            <div class="modal-header">
                                <h2>MENSAJE</h2>
                                <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                            </div>

                            <div class="modal-content">
                                <div class="col-big flex" style="margin-top: 5px">
                                    <asp:Panel ID="Panel7" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 250px; overflow-y: auto; width: 100%;">
                                        <asp:GridView ID="grdMensaje" runat="server" Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-blue-horizon"
                                            AutoGenerateColumns="False" CssClass="table" EmptyDataText="No hay mensajes...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código Mensaje">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoMensajeGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MENSAJE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Sis Envia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaSistemaEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_SISTEMA_ENVIA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Usuario Envia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoUsuarioEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO_ENVIA") %>'></asp:Label>
                                                        <asp:Label ID="lblNombreUsuarioEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_ENVIA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mensaje">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMensajeGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MENSAJE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>

                                <div style="display: flex; justify-content: center; margin-top: 20px;">
                                    <asp:Button ID="btnIngresar" OnClick="btnIngresar_Click" runat="server" Text="Ingresar" />
                                </div>
                            </div>
                        </div>
                        <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                    </asp:Panel>


                    <asp:LinkButton ID="LinkButton7" runat="server" Style="display: none">......</asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtender9"
                        runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancelLC" OkControlID="btnOkLNA"
                        PopupControlID="pnlActividad"
                        TargetControlID="LinkButton7" OnCancelScript="CancelarLN();">
                    </asp:ModalPopupExtender>

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkLNA" value="Done" type="button" />
                        <input id="Button5A" value="Cancel" type="button" />
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

            <asp:UpdateProgress ID="UpdateProgress1" runat="server" ClientIDMode="AutoID" EnableViewState="false">
            <ProgressTemplate>
                <div class="modal">
                    <p><i class="txt-big color-white">Procesando Información...</i></p>
                    <span class="fa fa-times-circle close-preloader"></span>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        </form>
    </div>
</body>
</html>
