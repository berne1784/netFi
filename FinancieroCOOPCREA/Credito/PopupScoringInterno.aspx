<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupScoringInterno.aspx.cs" Inherits="Credito_PopuScoringInterno" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCodDOCUPDF').value = codigo;
            window.parent.document.getElementById('btnOkayDOCUPDF').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelScore').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container">
                <div class="modal-header" id="PopupHeader">
                    <div style="text-align: center">
                        <h2>SCORING INTERNO</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content" style="width: 550px">
                    <div class="col-10 flex flex-just-center">
                        <div class="col-3">
                            <asp:Label ID="Label1" runat="server" Text="Numero de Crédito:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblNumeroCredito" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10"></asp:Label>
                        </div>
                    </div>


                    <div class="acordeon-item" id="dvAcordeonTitular" runat="server">
                        <div class="acordeon-header txt-align-center">SCORING TITULAR</div>
                        <div class="acordeon-content" id="acordeonTitular" runat="server">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label42" runat="server" Text="Identificación:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtIdentificacion" Enabled="false" runat="server" CssClass="txt-medium"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label6" runat="server" Text="Nombres:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombreSocio" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label4" runat="server" Text="Calificación Equifax:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionEquifax" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label2" runat="server" Text="Calificación Scoring:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionScoring" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label3" runat="server" Text="Segmento Scoring:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSegmentoScoring" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label5" runat="server" Text="Oficial Consulta:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodigoOficial" Enabled="false" runat="server" CssClass="col-1" Visible="false"></asp:TextBox>
                                        <asp:TextBox ID="txtOficial" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label7" runat="server" Text="Fecha Consulta:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtFechaConsulta" Enabled="false" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="acordeon-item" id="dvAcordeonConyuge" runat="server">
                        <div class="acordeon-header txt-align-center">SCORING CÓNYUGE</div>
                        <div class="acordeon-content">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label8" runat="server" Text="Identificación:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtIdentificacionCony" Enabled="false" runat="server" CssClass="txt-medium"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label9" runat="server" Text="Nombres:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombreSocioCony" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label10" runat="server" Text="Calificación Equifax:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionEquifaxCony" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Calificación Scoring:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionScoringCony" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label12" runat="server" Text="Segmento Scoring:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSegmentoScoringCony" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label13" runat="server" Text="Oficial Consulta:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodigoOficialCony" Enabled="false" runat="server" CssClass="col-1" Visible="false"></asp:TextBox>
                                        <asp:TextBox ID="txtOficialCony" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label14" runat="server" Text="Fecha Consulta:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtFechaConsultaCony" Enabled="false" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="acordeon-item" id="dvAcordeonGarante" runat="server">
                        <div class="acordeon-header txt-align-center">SCORING GARANTE</div>
                        <div class="acordeon-content">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label15" runat="server" Text="Identificación:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtIdentificacionGar1" Enabled="false" runat="server" CssClass="txt-medium"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label16" runat="server" Text="Nombres:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombreSocioGar1" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label17" runat="server" Text="Calificación Equifax:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionEquifaxGar1" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label18" runat="server" Text="Calificación Scoring:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionScoringGar1" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label19" runat="server" Text="Segmento Scoring:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSegmentoScoringGar1" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label20" runat="server" Text="Oficial Consulta:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodigoOficialGar1" Enabled="false" runat="server" CssClass="col-1" Visible="false"></asp:TextBox>
                                        <asp:TextBox ID="txtOficialGar1" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label21" runat="server" Text="Fecha Consulta:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtFechaConsultaGar1" Enabled="false" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="acordeon-item" id="dvAcordeonConyugeGarante" runat="server">
                        <div class="acordeon-header txt-align-center">SCORING CONYUGE GARANTE</div>
                        <div class="acordeon-content">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 10px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label22" runat="server" Text="Identificación:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtIdentificacionConyGar1" Enabled="false" runat="server" CssClass="txt-medium"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label23" runat="server" Text="Nombres:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombreSocioConyGar1" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label24" runat="server" Text="Calificación Equifax:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionEquifaxConyGar1" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label25" runat="server" Text="Calificación Scoring:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalificacionScoringConyGar1" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label26" runat="server" Text="Segmento Scoring:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSegmentoScoringConyGar1" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label27" runat="server" Text="Oficial Consulta:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodigoOficialConyGar1" Enabled="false" runat="server" CssClass="col-1" Visible="false"></asp:TextBox>
                                        <asp:TextBox ID="txtOficialConyGar1" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 8px;">
                                    <div class="col-3">
                                        <asp:Label ID="Label28" runat="server" Text="Fecha Consulta:" Font-Bold="true" CssClass=" txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtFechaConsultaConyGar1" Enabled="false" runat="server" CssClass="col-5"></asp:TextBox>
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
