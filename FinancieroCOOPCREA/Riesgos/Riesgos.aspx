<%@ Page Language="C#" Title="Administración de Riesgos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Riesgos.aspx.cs" Inherits="Riesgos_Riesgos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script type="text/javascript">
        function cancelPC() {
            window.parent.document.getElementById('btnCancelPRECANCRED').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRiesgos();
        }

        //************************************************************************************
        function saveScrollPosRiesgos() {
            try {
                document.getElementById("<%=scrollPosRiesgos.ClientID%>").value = document.getElementById("divRiesgos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRiesgos() {
            try {
                document.getElementById("divRiesgos").scrollTop = document.getElementById("<%=scrollPosRiesgos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosRiesgos" name="scrollPosRiesgos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="700px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Administración de Riesgos">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-10">
                                        <div class="col-10 flex flex-wrap flex-just-end">
                                            <div class="col-2 flex">
                                                <asp:Label ID="Label2" runat="server" Text="Número de Riesgo:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-2 flex flex-just-center ">
                                                <asp:Label ID="lblNumeroRiesgo" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-2 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                                <div class="col-2 flex">
                                                    <asp:Label ID="Label1" runat="server" Text="Fecha:"></asp:Label>
                                                </div>
                                                <div class="col-8 flex flex-just-center">
                                                    <asp:TextBox ID="TxtFechaRiesgo" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskFechaI" runat="server" TargetControlID="TxtFechaRiesgo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="TxtFechaRiesgo_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaRiesgo" />
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                <div class="col-10 flex">
                                                    <asp:Label ID="Label5" runat="server" Text="Evento Riesgo"></asp:Label>
                                                </div>
                                                <div class="col-10">
                                                    <asp:TextBox ID="txtEventoRiesgo" runat="server" TextMode="MultiLine" Style="min-height: 50px" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                <div class="col-10 flex">
                                                    <asp:Label ID="Label6" runat="server" Text="Posible Causa"></asp:Label>
                                                </div>
                                                <div class="col-10">
                                                    <asp:TextBox ID="txtPosibleCausa" runat="server" TextMode="MultiLine" Style="min-height: 50px" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                <div class="col-10 flex">
                                                    <asp:Label ID="Label7" runat="server" Text="Consecuencia"></asp:Label>
                                                </div>
                                                <div class="col-10">
                                                    <asp:TextBox ID="txtConsecuencia" runat="server" TextMode="MultiLine" Style="min-height: 50px" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-8">
                                            <asp:Panel ID="pnlNiveles" CssClass="col-10" runat="server">
                                                <!--NIVEL 1-->
                                                <asp:Panel ID="pnlNivel1" CssClass="col-10 caja" runat="server" Style="margin-top: 5px">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="lblTituloNivel1" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>

                                                    <div id="divNivel1" class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div id="divNivel11" class="col-3">
                                                            <asp:Label ID="lblNivel11" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel11" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel11_SelectedIndexChanged" CssClass="col-9" runat="server"></asp:DropDownList>
                                                        </div>

                                                        <div id="divNivel12" class="col-3">
                                                            <asp:Label ID="lblNivel12" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel12" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel12_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>

                                                        <div id="dviNivel13" class="col-2">
                                                            <asp:Label ID="lblNivel13" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel13" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel13_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>

                                                        <div id="divNivel14" class="col-2">
                                                            <asp:Label ID="lblNivel14" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel14" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel14_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                                        </div>

                                                        <div id="divNivel15" class="col-2">
                                                            <asp:Label ID="lblNivel15" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel15" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <!--NIVEL 2-->
                                                <asp:Panel ID="pnlNivel2" CssClass="col-10 caja" runat="server" Style="margin-top: 5px">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="lblTituloNivel2" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>
                                                    <div id="divNivel2" class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div id="divNivel21" class="col-3">
                                                            <asp:Label ID="lblNivel21" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel21" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel21_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel22" class="col-3">
                                                            <asp:Label ID="lblNivel22" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel22" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel22_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel23" class="col-2">
                                                            <asp:Label ID="lblNivel23" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel23" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel23_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel24" class="col-2">
                                                            <asp:Label ID="lblNivel24" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel24" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel24_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel25" class="col-2">
                                                            <asp:Label ID="lblNivel25" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel25" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <!--NIVEL 3-->
                                                <asp:Panel ID="pnlNivel3" CssClass="col-10 caja" runat="server" Style="margin-top: 5px">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="lblTituloNivel3" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>
                                                    <div id="divNivel3" class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div id="divNivel31" class="col-3">
                                                            <asp:Label ID="lblNivel31" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel31" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel31_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel32" class="col-3">
                                                            <asp:Label ID="lblNivel32" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel32" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel32_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel33" class="col-2">
                                                            <asp:Label ID="lblNivel33" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel33" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel33_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel34" class="col-2">
                                                            <asp:Label ID="lblNivel34" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel34" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel34_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel35" class="col-2">
                                                            <asp:Label ID="lblNivel35" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel35" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <!--NIVEL 4-->
                                                <asp:Panel ID="pnlNivel4" CssClass="col-10 caja" runat="server" Style="margin-top: 5px">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="lblTituloNivel4" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>
                                                    <div id="divNivel4" class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div id="divNivel41" class="col-3">
                                                            <asp:Label ID="lblNivel41" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel41" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel41_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel42" class="col-3">
                                                            <asp:Label ID="lblNivel42" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel42" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel42_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel43" class="col-2">
                                                            <asp:Label ID="lblNivel43" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel43" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel43_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel44" class="col-2">
                                                            <asp:Label ID="lblNivel44" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel44" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel44_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel45" class="col-2">
                                                            <asp:Label ID="lblNivel45" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel45" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <!--NIVEL 5-->
                                                <asp:Panel ID="pnlNivel5" CssClass="col-10 caja" runat="server" Style="margin-top: 5px">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="lblTituloNivel5" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>
                                                    <div id="divNivel5" class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div id="divNivel51" class="col-3">
                                                            <asp:Label ID="lblNivel51" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel51" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel51_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel52" class="col-3">
                                                            <asp:Label ID="lblNivel52" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel52" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel52_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel53" class="col-2">
                                                            <asp:Label ID="lblNivel53" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel53" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel53_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel54" class="col-2">
                                                            <asp:Label ID="lblNivel54" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel54" AutoPostBack="true" OnSelectedIndexChanged="ddlNivel54_SelectedIndexChanged" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                        <div id="divNivel55" class="col-2">
                                                            <asp:Label ID="lblNivel55" runat="server" Text="Label"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlNivel55" runat="server" CssClass="col-9"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                        <div class="col-5 caja">
                                            <div id="divSeguridadInformacion" runat="server" class="col-10">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label16" runat="server" Text="Seguridad de la Información" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                    <div class="col-10" style="margin-top: 5px">
                                                        <asp:Label ID="Label9" runat="server" Text="Valoración del activo de seguridad de la información"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtValoracionActSeg" Height="50px" CssClass="col-9" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-10 flex flex-wrap">
                                                    <div class="col-5">
                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-10">
                                                                <asp:Label ID="Label10" runat="server" Text="Vulnerabilidades"></asp:Label>
                                                                <br />
                                                                <asp:TextBox ID="txtVulnerabilidades" Height="50px" CssClass="col-9" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-10">
                                                                <asp:Label ID="Label11" runat="server" Text="Amenazas"></asp:Label>
                                                                <br />
                                                                <asp:TextBox ID="txtAmenazas" Height="50px" CssClass="col-9" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="col-5">
                                                        <div class="col-10 caja">
                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label12" runat="server" Text="Confidencialidad:"></asp:Label>
                                                                </div>
                                                                <div class="col-5">
                                                                    <asp:DropDownList ID="ddlConfidencialidad" AutoPostBack="true" OnSelectedIndexChanged="ddlConfidencialidad_SelectedIndexChanged" CssClass="col-9" runat="server"></asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label13" runat="server" Text="Integridad:"></asp:Label>
                                                                </div>
                                                                <div class="col-5">
                                                                    <asp:DropDownList ID="ddlIntegridad" AutoPostBack="true" OnSelectedIndexChanged="ddlIntegridad_SelectedIndexChanged" CssClass="col-9" runat="server"></asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                                <div class="col-5">
                                                                    <asp:Label ID="Label14" runat="server" Text="Disponibilidad:"></asp:Label>
                                                                </div>
                                                                <div class="col-5">
                                                                    <asp:DropDownList ID="ddlDisponibilidad" AutoPostBack="true" OnSelectedIndexChanged="ddlDisponibilidad_SelectedIndexChanged" CssClass="col-9" runat="server"></asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="col-10 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                                <asp:Label ID="Label15" runat="server" Text="IMPACTO" CssClass="col-10 flex flex-just-center" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:DropDownList ID="ddlImpactoResultado" Enabled="false" CssClass="col-9" runat="server" ForeColor="#000066" Font-Bold="true" BackColor="#ffff66"></asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-5 caja">
                                            <div class="col-10 flex flex-wrap">

                                                <div class="col-5 caja">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label17" runat="server" Text="Valoración del evento" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div class="col-4 flex">
                                                            <label class="txt-small">Probabilidad:</label>
                                                        </div>
                                                        <div class="col-6 flex flex-just-center">
                                                            <asp:DropDownList ID="ddlProbabilidad" CssClass="col-9" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlProbabilidad_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div class="col-4 flex">
                                                            <label class="txt-small">Impacto:</label>
                                                        </div>
                                                        <div class="col-6 flex flex-just-center">
                                                            <asp:DropDownList ID="ddlImpacto" CssClass="col-9" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlImpacto_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                        <div class="col-4 flex">
                                                            <label class="txt-small">Riesgo Inherente:</label>
                                                        </div>
                                                        <div class="col-6 flex flex-just-center">
                                                            <asp:Label ID="lblCodigoRiesgoInherente" runat="server" CssClass="txt-medium color-blue-horizon" Style="margin-right: 10px"></asp:Label>
                                                            <asp:Label ID="lblDescripcionRiesgoInherente" runat="server" CssClass="txt-medium color-blue-horizon"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 caja" style="margin-top: 5px">
                                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                            <asp:Label ID="Label18" runat="server" Text="Definición del evento" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                        </div>
                                                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                            <asp:RadioButtonList ID="rblRiesgoOportunidad" CssClass="col-10 txt-small" TextAlign="Left" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblRiesgoOportunidad_SelectedIndexChanged" runat="server">
                                                                <asp:ListItem Selected="True" Value="R" Text="Riesgo"></asp:ListItem>
                                                                <asp:ListItem Value="O" Text="Oportunidad"></asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </div>

                                                        <div id="divOportunidad" runat="server" class="col-10 flex flex-wrap" style="margin-top: 5px;">
                                                            <div class="col-10 flex">
                                                                <asp:Label ID="Label8" runat="server" Text="Oportunidad de Mejora"></asp:Label>
                                                            </div>
                                                            <div class="col-10">
                                                                <asp:TextBox ID="txtOportunidadMejora" runat="server" TextMode="MultiLine" Style="min-height: 50px" CssClass="col-9"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-5 caja">
                                                    <div class="col-10 caja">
                                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                                                    </div>
                                                    <div class="col-10 caja">
                                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-1 caja">
                                    </div>
                                </div>
                                <%--<asp:ModalPopupExtender ID="btnFactorRiesgo_ModalPopupExtender"
                                    runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancelPRECANCRED"
                                    OkControlID="btnOkay"
                                    TargetControlID="btnFactorRiesgo"
                                    PopupControlID="modalFR"
                                    Drag="true"
                                    OnOkScript="NewExpanseOkay();">
                                </asp:ModalPopupExtender>--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Consulta Riesgos">
                    <ContentTemplate>
                        <div class="col-10 caja">
                            <div class="col-10 flex flex-wrap flex flex-just-center flex-align-items-center">
                                <div class="col-1">
                                    <asp:Label ID="Label3" runat="server" Text="Fecha Inicial:"></asp:Label>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtFechaIncial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaIncial" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaIncial_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIncial" />
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label4" runat="server" Text="Fecha Final:"></asp:Label>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscar_Click" />
                                </div>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <div id="divRiesgos" onscroll="saveScrollPosRiesgos();" class="col-10 tablaFija" style="overflow-y: scroll; height: 350px">
                                    <asp:GridView ID="grdRiesgos" AutoGenerateColumns="false" Width="100%"
                                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No se han encontrado registros..." OnRowCommand="grdRiesgos_RowCommand" runat="server">
                                        <Columns>
                                            <asp:ButtonField CommandName="seleccionar_riesgo" Text="Selecionar">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>

                                            <asp:ButtonField CommandName="eliminar_riego" Text="Eliminar">
                                                <ItemStyle ForeColor="#cc0000" />
                                            </asp:ButtonField>

                                            <asp:TemplateField HeaderText="# Riesgo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroRiesgoGRDRIES" Text='<%# Eval("NUMERO_RIESGO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                             <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaRiesgoGRDRIES" Text='<%# Convert.ToDateTime(Eval("FECHA_RIESGO")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--NIVEL 1--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo1CodGRDRIES" Text='<%# Eval("nivel1_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proceso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo1DescripGRDRIES" Text='<%# Eval("nivel1_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo2CodGRDRIES" Text='<%# Eval("nivel1_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proc. Nivel 1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo2DescripGRDRIES" Text='<%# Eval("nivel1_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo3CodGRDRIES" Text='<%# Eval("nivel1_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proc. Nivel 2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo3DescripGRDRIES" Text='<%# Eval("nivel1_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo4CodGRDRIES" Text='<%# Eval("nivel1_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proc. Nivel 3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo4DescripGRDRIES" Text='<%# Eval("nivel1_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo5CodGRDRIES" Text='<%# Eval("nivel1_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N1" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel1Combo5DescripGRDRIES" Text='<%# Eval("nivel1_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                            <%--NIVEL 2--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo1CodGRDRIES" Text='<%# Eval("nivel2_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Etapa Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo1DescripGRDRIES" Text='<%# Eval("nivel2_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo2CodGRDRIES" Text='<%# Eval("nivel2_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ER. Nivel 1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo2DescripGRDRIES" Text='<%# Eval("nivel2_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo3CodGRDRIES" Text='<%# Eval("nivel2_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ER. Nivel 2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo3DescripGRDRIES" Text='<%# Eval("nivel2_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo4CodGRDRIES" Text='<%# Eval("nivel2_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ER. Nivel 3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo4DescripGRDRIES" Text='<%# Eval("nivel2_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo5CodGRDRIES" Text='<%# Eval("nivel2_combo5") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Combo 5 N2" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel2Combo5DescripGRDRIES" Text='<%# Eval("nivel2_combo5_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                            <%--NIVEL 3--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo1CodGRDRIES" Text='<%# Eval("nivel3_combo1") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Riesgo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo1DescripGRDRIES" Text='<%# Eval("nivel3_combo1_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo2CodGRDRIES" Text='<%# Eval("nivel3_combo2") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TR. Nivel. 1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo2DescripGRDRIES" Text='<%# Eval("nivel3_combo2_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo3CodGRDRIES" Text='<%# Eval("nivel3_combo3") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TR. Nivel. 2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo3DescripGRDRIES" Text='<%# Eval("nivel3_combo3_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo4CodGRDRIES" Text='<%# Eval("nivel3_combo4") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TR. Nivel. 3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel3Combo4DescripGRDRIES" Text='<%# Eval("nivel3_combo4_descrip") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--FIN NIVEL 3--%>



                                            <asp:TemplateField HeaderText="Evento Riesgo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEventoRiesgoGRDRIES" Text='<%# Eval("EVENTO_RIESGO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Posible Causa">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPosibleCausaProGRDRIES" Text='<%# Eval("POSIBLE_CAUSA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Consecuencia">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConsecuenciaGRDRIES" Text='<%# Eval("CONSECUENCIA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Probabilidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProbabilidadGRDRIES" Text='<%# Eval("CODIGO_PROBABILIDAD") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblDescripcionProbabilidadGRDRIES" Text='<%# Eval("DESCRIP_PROBABILIDAD") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Impacto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoImpactoGRDRIES" Text='<%# Eval("CODIGO_IMPACTO") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblDescripcionImpactoGRDRIES" Text='<%# Eval("DESCRIP_IMPACTO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Riesgo Inherente">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoRiesgoInherenteGRDRIES" Text='<%# Eval("CODIGO_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblDescripRiesgoInherenteGRDRIES" Text='<%# Eval("DESCRIP_RIESGO_INHERENTE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel3Combo5CodGRDRIES" Text='<%# Eval("nivel3_combo5") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Combo 5 N3" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel3Combo5DescripGRDRIES" Text='<%# Eval("nivel3_combo5_descrip") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--NIVEL 4--%>
                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo1CodGRDRIES" Text='<%# Eval("nivel4_combo1") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Combo 1 N4" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo1DescripGRDRIES" Text='<%# Eval("nivel4_combo1_descrip") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo2CodGRDRIES" Text='<%# Eval("nivel4_combo2") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Combo 2 N4" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo2DescripGRDRIES" Text='<%# Eval("nivel4_combo2_descrip") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo3CodGRDRIES" Text='<%# Eval("nivel4_combo3") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Combo 3 N4" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo3DescripGRDRIES" Text='<%# Eval("nivel4_combo3_descrip") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo4CodGRDRIES" Text='<%# Eval("nivel4_combo4") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Combo 4 N4" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo4DescripGRDRIES" Text='<%# Eval("nivel4_combo4_descrip") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo5CodGRDRIES" Text='<%# Eval("nivel4_combo5") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Combo 5 N4" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNivel4Combo5DescripGRDRIES" Text='<%# Eval("nivel4_combo5_descrip") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valoración Act.Seg.Info.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValoracionActSegInfoGRDRIES" Text='<%# Eval("valora_activo_seg_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Vulnerabilidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblVulnerabilidadGRDRIES" Text='<%# Eval("vulnerab_seg_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Amenaza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAmenazaGRDRIES" Text='<%# Eval("amenaza_seg_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Confidencialidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConfidencialidadGRDRIES" Text='<%# Eval("cali_confiden_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Integridad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIntegridadGRDRIES" Text='<%# Eval("cali_integridad_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dsiponibilidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDisponibilidadGRDRIES" Text='<%# Eval("cali_disponib_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoImpactoInfoGRDRIES" Text='<%# Eval("codigo_impacto_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción Impacto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionImpactoInfoGRDRIES" Text='<%# Eval("desc_impacto_info") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Estado" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRDRIES" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Riesgo Inherente" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRiesgoInherenteGRDRIES" Text='<%# Eval("riesgo_inherente") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Sub.Ori">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSubOriGRDRIES" Text='<%# Eval("codigo_sub_ori_r") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="O/R">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOportunidadRiesgoCodGRDRIES" Visible="false" Text='<%# Eval("oport_o_riesgo")%>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblOportunidadRiesgoDesGRDRIES" Text='<%# Eval("oport_o_riesgo").Equals("R")?"Riesgo" : "Oportunidad" %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Oportunidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOportunidadMejoraGRDRIES" Text='<%# Eval("oportunidad_mejora") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div style="display: none">
                                    <asp:Label ID="lblNumRegistroGRD" runat="server" Text="0"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel4" value="Done" type="button" />
                <input id="btnCancel5" value="Done" type="button" />
                <input id="btnCancelPC" value="Done" type="button" />
            </div>

            <div class="modal" id="modalFR" style="display: none;" runat="server">
                <div class="modal-container" style="width: 500px; height: 400px;">
                    <div class="modal-header" id="Div4">
                        <div>
                            <h2>FACTOR DE RIESGO</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelPC();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10">
                            <input id="btnCancelPRECANCRED" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                            <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                        </div>
                        <div class="col-10">
                            <label>Descripcion: </label>
                            <asp:TextBox ID="txtFiltroFR" runat="server"></asp:TextBox>
                            <asp:Button ID="btnConsultaFR" runat="server" Text="Buscar" OnClick="btnConsultaFR_Click" />
                        </div>
                        <div class="col-10" style="max-height: 300px; overflow-x: auto; margin-top: 20px;">
                            <asp:GridView ID="grdFR" runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table col-10"
                                GridLines="None"
                                EmptyDataText="No hay registros"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                Width="100%" OnRowCommand="grdFR_RowCommand">

                                <Columns>
                                    <asp:BoundField HeaderText="Codigo" DataField="CODIGO_FACTOR_R" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Descripcion" DataField="DESCRIPCION" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
