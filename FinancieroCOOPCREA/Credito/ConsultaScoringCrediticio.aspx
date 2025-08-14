<%@ Page Title="Consulta Scoring Crediticio" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ConsultaScoringCrediticio.aspx.cs" Inherits="Credito_ConsultaScoringCrediticio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery-1.8.2.js"></script>
    <script language="javascript" type="text/javascript">


        function CargarDatos() {
            if (document.getElementById('<%=txtIdentificacion.ClientID %>').value != '')
                __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
            else {
                document.getElementById('<%=txtIdentificacion.ClientID %>').value = "";
                document.getElementById('<%=txtNorIdentificacion.ClientID %>').value = "Cuenta no Existe";
                document.getElementById('<%=txtNombreSocio.ClientID %>').value = "";
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <contenttemplate>
                <div class="col-10 flex flex-just-center">
                    <div class="col-4">
                        <fieldset>
                            <legend>Consulta de Scoring Crediticio</legend>
                            <div class="col-10 flex flex-just-center caja">
                                <div class="col-7 txt-align-center">
                                    <div class="col-7 txt-align-center">

                                        <div class="col-10 flex flex-just-s-between">
                                            <div>
                                                <asp:Label ID="Label38" runat="server" Text="Cédula:"></asp:Label>
                                            </div>
                                            <div>
                                                <asp:TextBox ID="txtIdentificacion" runat="server" OnBlur="CargarDatos()" Width="120px" CssClass="configuracionControles" OnTextChanged="txtIdentificacion_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtIdentificacion_FilteredTextBoxExtender" FilterType="Numbers"
                                                    runat="server" TargetControlID="txtIdentificacion">
                                                </asp:FilteredTextBoxExtender>

                                                <asp:Button ID="cmdBuscarSocio" runat="server" Text="Button" OnClick="cmdBuscarSocio_Click"
                                                    Style="display: none;" />

                                                <asp:Button ID="btnConsultarScoring" runat="server" Text="Buscar" OnClick="btnConsultarScoring_Click" />
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblRatingScoring" runat="server"></asp:Label>
                                                <asp:Label ID="lblCalificacionScoring" runat="server"></asp:Label>
                                                <asp:Label ID="lblFecha" runat="server"></asp:Label>
                                                <asp:Label ID="lblHora" runat="server"></asp:Label>
                                                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div id="divDatosSocio" runat="server">
                                            <div class="col-10 flex flex-just-s-between" style="margin-top: 3%">
                                                <div>
                                                    <asp:Label ID="Label1" runat="server" Text="Código: "></asp:Label>
                                                </div>
                                                <div>
                                                    <asp:Label ID="txtCodigoSocio" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-s-between" style="margin-top: 3%">
                                                <div>
                                                    <asp:Label ID="Label2" runat="server" Text="Nombre: "></asp:Label>
                                                </div>
                                                <div>
                                                    <asp:Label ID="txtNombreSocio" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-s-between" style="margin-top: 3%">
                                                <div>
                                                    <asp:Label ID="Label9" runat="server" Text="Identificación: "></asp:Label>
                                                </div>
                                                <div>
                                                    <asp:Label ID="txtNorIdentificacion" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-just-s-between" style="margin-top: 3%">
                                                <div>
                                                    <asp:Label ID="Label3" runat="server" Text="Es socio: "></asp:Label>
                                                </div>
                                                <div>
                                                    <asp:RadioButton ID="rbtnSi" runat="server" GroupName="SiNoGroup" Text="Sí" Enabled="false" />
                                                    <asp:RadioButton ID="rbtnNo" runat="server" GroupName="SiNoGroup" Text="No" Enabled="false"/>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-10 flex flex-just-center" style="margin-top: 5%">
                                            <div>
                                                <asp:Button ID="btnGenerarPdf" runat="server" OnClick="GenerarYDescargarPDF_Click" Text="Descargar PDF" AutoPostBack="false" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </fieldset>
                    </div>
                </div>
            </contenttemplate>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGenerarPdf" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

