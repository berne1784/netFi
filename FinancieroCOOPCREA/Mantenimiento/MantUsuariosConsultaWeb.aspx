<%@ Page Language="C#" MasterPageFile="~/principal.master" Title="Usuarios Consulta" AutoEventWireup="true" CodeFile="MantUsuariosConsultaWeb.aspx.cs" Inherits="Mantenimiento_MantUsuariosConsultaWeb" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnBuscaDatosSocio.UniqueID %>", "");
        }

        function DatosSocio() {
            var txt1 = document.getElementById('<%=txtCodigoSocio.ClientID%>').value;
            if (txt1.lemgth != 0) {
                __doPostBack("<%= btnBuscaDatosSocio.UniqueID %>", "");
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Usuarios Consulta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Es Socio:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:RadioButtonList ID="rblEsSocio" CssClass="txt-small" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblEsSocio_SelectedIndexChanged">
                                <asp:ListItem Value="S" Selected="True">SI</asp:ListItem>
                                <asp:ListItem Value="N">NO</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-1">
                            <asp:Label ID="lblEtiquetaSocio" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtCodigoSocio" CssClass="col-2" OnBlur="DatosSocio();" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                            <asp:Button ID="btnBuscaDatosSocio" runat="server" OnClick="btnBuscaDatosSocio_Click" Text="Button" style="display:none" />
                            <input id="Hiddeni" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Indentificación:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtIdentificacion" CssClass="col-3" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Nombres:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombres" CssClass="col-6" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Apellidos:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtApellidos" CssClass="col-6" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Tipo Usuario:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTiposUsuario" CssClass="col-3" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Celular:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCelular" CssClass="col-3" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="E-mail:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtEmail" CssClass="col-3" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Dirección:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDireccion" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="Usuario:"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtUsuarioWeb" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label11" runat="server" Text="Contraseña:"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtContrasena" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:LinkButton ID="lnkGenerarClave" runat="server">Generar</asp:LinkButton>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" CssClass="col-10" runat="server" Text="Guardar" />
                        </div>
                    </div>
                </div>
                <div class="col-5 caja"></div>
            </div>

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
    </asp:UpdatePanel>
</asp:Content>
