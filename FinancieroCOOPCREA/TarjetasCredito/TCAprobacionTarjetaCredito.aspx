<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="TCAprobacionTarjetaCredito.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function cancel() {
            window.parent.document.getElementById('btnCancelC').click();
        }

        function download(data, filename, formato) {

            const base64ToArrayBuffer = (base64) => {
                const binaryString = window.atob(base64);
                const binaryLen = binaryString.length;
                const bytes = new Uint8Array(binaryLen);
                for (let i = 0; i < binaryLen; i++) {
                    const ascii = binaryString.charCodeAt(i);
                    bytes[i] = ascii;
                }
                return bytes;
            };

            const saveByteArray = (fileName, byte) => {
                const blob = new Blob([byte], { type: "application/" + formato });
                const link = document.createElement("a");
                link.href = window.URL.createObjectURL(blob);
                link.download = fileName;
                link.click();
            };

            const sampleArr = base64ToArrayBuffer(data);
            saveByteArray(filename, sampleArr);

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
            <div class="modal">

                <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
                <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />
                <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
                <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

                <div style="display: none">
                    <asp:Label ID="lblURL" runat="server"></asp:Label>
                    <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                    <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                </div>

                <div style="display: none">
                    <asp:Label ID="lblIdentificacion" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoSocioTarjeta" runat="server"></asp:Label>
                    <asp:Label ID="lblCuentaSocio" runat="server"></asp:Label>
                    <asp:Label ID="lblNombreNuevoPlastico" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoVendedor" runat="server"></asp:Label>
                    <asp:Label ID="lblAfinidad" runat="server"></asp:Label>
                    <asp:Label ID="lblModoDebito" runat="server"></asp:Label>
                    <asp:Label ID="lblFormaPago" runat="server"></asp:Label>
                    <asp:Label ID="lblNumCelularEje" runat="server"></asp:Label>
                    <asp:Label ID="lblCodUsuEjecutivo" runat="server"></asp:Label>
                    <asp:Label ID="lblEstado" runat="server"></asp:Label>
                    <asp:Label ID="lblModulo" runat="server"></asp:Label>
                    <asp:Label ID="lblMostrar" runat="server"></asp:Label>
                    <asp:Label ID="lblTipoSolicitud" runat="server"></asp:Label>
                    <asp:Label ID="lblVinculado" runat="server"></asp:Label>
                </div>
                <div class="modal-container col-6">
                    <div class="modal-header" id="PopupHeader">
                        <div>
                            <h2 id="tituloAN" runat="server"></h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content col-10 flex flex-wrap">

                        <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                            <div class="col-8 caja flex flex-wrap flex-align-items-center">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="Nro de Solicitud : " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtNumSolicitud" runat="server" Font-Bold="True" ReadOnly="True" CssClass="col-5" Style="left: 0px; top: 0px"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label1" runat="server" Text="Código Socio : " ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSocio" runat="server" Font-Bold="True" ReadOnly="True" CssClass="col-5" Style="left: 0px; top: 0px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>



                            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-8 caja flex flex-wrap flex-align-items-center">
                                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                        <asp:Label ID="Label16" runat="server" Text="Información de la Tarjeta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <label class="col-10 txt-small">BIN:</label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtBin" runat="server" Font-Bold="True" CssClass="col-5" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <label class="col-10 txt-small">MARCA:</label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtMarca" runat="server" Font-Bold="True" CssClass="col-5" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div id="divCupoPreaprobado" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <label class="col-8 txt-small">Cupo Preaprobado:</label>
                                            </div>
                                            <div class="col-4">
                                                <asp:TextBox ID="txtCupoPreaprobado" runat="server" Font-Bold="True" CssClass="col-5" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCupoPreaprobado" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <label class="col-8 txt-small">Cupo Solicitado:</label>
                                            </div>
                                            <div class="col-4">
                                                <asp:TextBox ID="txtCupoSolicitado" runat="server" Font-Bold="True" CssClass="col-5" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCupoSolicitado" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div id="divCupoAprobado" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <label class="col-10 txt-small">Cupo Aprobado:</label>
                                            </div>
                                            <div class="col-4">
                                                <asp:TextBox ID="txtCupoAprobado" runat="server" Font-Bold="True" CssClass="col-5"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtCupoAprobado" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <label class="col-10 txt-small">Observación:</label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtObservacion" TextMode="MultiLine" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label3" runat="server" Text="Estado: " Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:DropDownList ID="ddlEstados" CssClass="col-5" runat="server" Font-Bold="true">
                                                   <%--<asp:ListItem Selected="True" Value="0">-seleccionar--</asp:ListItem>
                                                    <asp:ListItem Value="A">APROBADO</asp:ListItem>
                                                    <asp:ListItem Value="N">NEGADO</asp:ListItem>
                                                    <asp:ListItem Value="D">DEVOLUCIÓN</asp:ListItem>
                                                    <asp:ListItem Value="V">VINCULADO</asp:ListItem>--%>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                            <div class="col-3 caja flex flex-just-center" style="margin-top: 5px">
                                                <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Procesar" OnClick="btnGuardar_Click" />
                                            </div>

                                            <div class="col-10 caja flex flex-just-center" style="display: none">
                                                <asp:Button ID="btnNegar" runat="server" CssClass="col-10" Text="Negar" OnClick="btnNegar_Click" />
                                            </div>

                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

